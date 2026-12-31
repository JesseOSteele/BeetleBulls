using System.Linq;
using GameNetcodeStuff;
using UnityEngine;

namespace BeetleBulls
{
    // Behaviour for the bull built in BullPrefab.
    public class BeetleBullAI : EnemyAI
    {
        private enum State { Wandering, Visiting, Warning, Charging }

        private const float WanderSpeed = 3f;
        private const float ChargeSpeed = 9f;
        private const float WarningSeconds = 1.5f;
        private const float ChargeSeconds = 4f;
        private const float VisitSeconds = 30f;
        private const float WanderSeconds = 45f;
        private const int ShoveDamage = 10;
        private const float ShoveForce = 45f;

        private float stateTimer;
        private float shoveCooldown;
        private Vector3 favouriteSpot;
        private bool riding;

        public override void Start()
        {
            agent.enabled = true;
            PaintMetal();
            base.Start();

            var scan = GetComponentInChildren<ScanNodeProperties>();
            scan.creatureScanID = BullPrefab.Bestiary.creatureFileID;
        }

        // The game uses HDRP, so the default cube material has to be replaced.
        private void PaintMetal()
        {
            Shader shader = Shader.Find("HDRP/Lit");
            if (shader == null) return;

            var metal = new Material(shader) { color = new Color(0.35f, 0.38f, 0.42f) };
            metal.SetFloat("_Metallic", 0.9f);
            metal.SetFloat("_Smoothness", 0.55f);
            foreach (var part in meshRenderers) part.sharedMaterial = metal;
        }

        public override void Update()
        {
            base.Update();
            stateTimer += Time.deltaTime;
            shoveCooldown -= Time.deltaTime;
        }

        public override void DoAIInterval()
        {
            base.DoAIInterval();

            if (StartOfRound.Instance.shipIsLeaving && IsAboard())
            {
                LeaveWithShip();
                return;
            }

            switch ((State)currentBehaviourStateIndex)
            {
                case State.Wandering:
                    agent.speed = WanderSpeed;
                    if (!currentSearch.inProgress) StartSearch(transform.position);
                    if (stateTimer > WanderSeconds) PickFavouriteSpot();
                    break;

                case State.Visiting:
                    agent.speed = WanderSpeed;
                    SetDestinationToPosition(favouriteSpot);
                    if (stateTimer > VisitSeconds) ChangeState(State.Wandering);
                    break;

                case State.Warning:
                    agent.speed = 0f;
                    if (stateTimer > WarningSeconds) ChangeState(State.Charging);
                    break;

                case State.Charging:
                    agent.speed = ChargeSpeed;
                    if (targetPlayer == null || targetPlayer.isPlayerDead || stateTimer > ChargeSeconds)
                        ChangeState(State.Wandering);
                    else
                        SetDestinationToPosition(targetPlayer.transform.position);
                    break;
            }
        }

        public override void HitEnemy(int force = 1, PlayerControllerB? playerWhoHit = null, bool playHitSFX = false, int hitID = -1)
        {
            base.HitEnemy(force, playerWhoHit!, playHitSFX, hitID);
            if (!IsOwner || playerWhoHit == null) return;

            targetPlayer = playerWhoHit;
            ChangeState(State.Warning);
        }

        // Runs on the client of the player being touched, so damage and knockback apply locally.
        public override void OnCollideWithPlayer(Collider other)
        {
            base.OnCollideWithPlayer(other);
            if (currentBehaviourStateIndex != (int)State.Charging || shoveCooldown > 0f) return;

            PlayerControllerB player = MeetsStandardPlayerCollisionConditions(other);
            if (player == null) return;

            shoveCooldown = 3f;
            Vector3 away = (player.transform.position - transform.position).normalized;
            player.DamagePlayer(ShoveDamage);
            player.externalForceAutoFade += (away + Vector3.up * 0.5f) * ShoveForce;
        }

        private void ChangeState(State next)
        {
            stateTimer = 0f;
            if (currentSearch.inProgress) StopSearch(currentSearch);
            SwitchToBehaviourState((int)next);
        }

        private void PickFavouriteSpot()
        {
            var spots = FindObjectsOfType<BridgeTrigger>().Select(b => b.transform.position).ToList();
            spots.Add(StartOfRound.Instance.middleOfShipNode.position);
            favouriteSpot = spots[Random.Range(0, spots.Count)];
            ChangeState(State.Visiting);
        }

        private bool IsAboard() => StartOfRound.Instance.shipBounds.bounds.Contains(transform.position);

        private void LeaveWithShip()
        {
            if (Plugin.TakeOff.Value == TakeOffBehaviour.HopOff)
            {
                HopOff();
            }
            else if (!riding)
            {
                riding = true;
                agent.speed = 0f;
                Stowaways.Count++;
            }
        }

        private void HopOff()
        {
            Vector3 ship = StartOfRound.Instance.middleOfShipNode.position;
            GameObject? exit = RoundManager.Instance.outsideAINodes
                .Where(n => !StartOfRound.Instance.shipBounds.bounds.Contains(n.transform.position))
                .OrderBy(n => Vector3.Distance(ship, n.transform.position))
                .FirstOrDefault();
            if (exit == null) return;

            agent.Warp(exit.transform.position);
            serverPosition = transform.position;
            SyncPositionToClients();
            ChangeState(State.Wandering);
        }
    }
}
