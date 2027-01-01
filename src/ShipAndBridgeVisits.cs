using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BeetleBulls
{
    // Runs after the bull's own thinking (host only). Calm bulls now and then visit a bridge or the ship.
    internal static class ShipAndBridgeVisits
    {
        private const float WanderSeconds = 45f;
        private const float VisitSeconds = 30f;

        private class Visit
        {
            public float Since = Time.time;
            public bool Visiting;
            public bool Riding;
            public Vector3 Spot;
        }

        private static readonly ConditionalWeakTable<EnemyAI, Visit> visits = new ConditionalWeakTable<EnemyAI, Visit>();

        private static MethodBase TargetMethod() => AccessTools.Method(Bull.Type, "DoAIInterval");

        private static void Postfix(EnemyAI __instance)
        {
            Visit visit = visits.GetValue(__instance, _ => new Visit());
            StartOfRound round = StartOfRound.Instance;

            if (round.shipIsLeaving && round.shipBounds.bounds.Contains(__instance.transform.position))
            {
                if (Plugin.TakeOff.Value == TakeOffBehaviour.HopOff) HopOff(__instance);
                else if (!visit.Riding)
                {
                    visit.Riding = true;
                    Stowaways.Add(__instance.enemyType);
                }
                return;
            }

            // Never interrupt a charge or a fleeing herd.
            if (__instance.currentBehaviourStateIndex != Bull.GrazingState) return;

            if (Time.time - visit.Since > (visit.Visiting ? VisitSeconds : WanderSeconds))
            {
                visit.Since = Time.time;
                visit.Visiting = !visit.Visiting;
                if (visit.Visiting) visit.Spot = PickSpot();
            }

            if (visit.Visiting) __instance.SetDestinationToPosition(visit.Spot);
        }

        private static Vector3 PickSpot()
        {
            var spots = Object.FindObjectsOfType<BridgeTrigger>().Select(b => b.transform.position).ToList();
            spots.Add(StartOfRound.Instance.middleOfShipNode.position);
            return spots[Random.Range(0, spots.Count)];
        }

        private static void HopOff(EnemyAI bull)
        {
            Vector3 ship = StartOfRound.Instance.middleOfShipNode.position;
            GameObject? exit = RoundManager.Instance.outsideAINodes
                .Where(n => !StartOfRound.Instance.shipBounds.bounds.Contains(n.transform.position))
                .OrderBy(n => Vector3.Distance(ship, n.transform.position))
                .FirstOrDefault();
            if (exit == null) return;

            bull.agent.Warp(exit.transform.position);
            bull.serverPosition = bull.transform.position;
            bull.SyncPositionToClients();
        }
    }
}
