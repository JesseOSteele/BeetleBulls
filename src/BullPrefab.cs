using LethalLib.Modules;
using UnityEngine;
using UnityEngine.AI;

namespace BeetleBulls
{
    // Builds a boxy placeholder bull in code, so no Unity Editor or asset bundle is needed yet.
    internal static class BullPrefab
    {
        private const int EnemiesLayer = 19;
        private const int ScanNodeLayer = 22;

        internal static EnemyType Type = null!;

        internal static void Register(int rarity)
        {
            GameObject prefab = NetworkPrefabs.CreateNetworkPrefab("BeetleBull");

            Type = ScriptableObject.CreateInstance<EnemyType>();
            Type.name = Type.enemyName = "Beetle Bull";
            Type.enemyPrefab = prefab;
            Type.isOutsideEnemy = true;
            Type.canDie = false;
            Type.canBeStunned = false;
            Type.PowerLevel = 1f;
            Type.MaxCount = 2;
            Type.probabilityCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);
            Type.numberSpawnedFalloff = AnimationCurve.Linear(0f, 1f, 1f, 0.5f);

            Part(prefab, "Body", new Vector3(0f, 2f, 0f), new Vector3(1.6f, 1.4f, 2.8f));
            Part(prefab, "Head", new Vector3(0f, 2.3f, 1.8f), new Vector3(1f, 1f, 0.9f));
            Part(prefab, "HornLeft", new Vector3(-0.7f, 2.9f, 1.9f), new Vector3(0.7f, 0.18f, 0.18f));
            Part(prefab, "HornRight", new Vector3(0.7f, 2.9f, 1.9f), new Vector3(0.7f, 0.18f, 0.18f));
            foreach (float x in new[] { -0.55f, 0.55f })
                foreach (float z in new[] { -1f, 1f })
                    Part(prefab, "Leg", new Vector3(x, 0.65f, z), new Vector3(0.4f, 1.3f, 0.4f));

            var agent = prefab.AddComponent<NavMeshAgent>();
            agent.enabled = false; // switched on once spawned onto a moon
            agent.radius = 0.8f;
            agent.height = 3f;
            agent.angularSpeed = 200f;
            agent.acceleration = 12f;

            var ai = prefab.AddComponent<BeetleBullAI>();
            ai.enemyType = Type;
            ai.agent = agent;
            ai.eye = Child(prefab, "Eye", new Vector3(0f, 2.4f, 2.3f), 0).transform;
            ai.creatureVoice = prefab.AddComponent<AudioSource>();
            ai.creatureSFX = prefab.AddComponent<AudioSource>();
            ai.skinnedMeshRenderers = new SkinnedMeshRenderer[0];
            ai.meshRenderers = prefab.GetComponentsInChildren<MeshRenderer>();
            ai.AIIntervalTime = 0.2f;
            ai.updatePositionThreshold = 0.5f;
            ai.syncMovementSpeed = 0.2f;
            ai.enemyBehaviourStates = new[]
            {
                new EnemyBehaviourState { name = "Wandering" },
                new EnemyBehaviourState { name = "Visiting" },
                new EnemyBehaviourState { name = "Warning" },
                new EnemyBehaviourState { name = "Charging" },
            };

            // Touching and shovel hits both go through this trigger.
            GameObject hitbox = Child(prefab, "Hitbox", new Vector3(0f, 1.6f, 0.4f), EnemiesLayer);
            hitbox.tag = "Enemy";
            var box = hitbox.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(1.9f, 2.8f, 3.9f);
            hitbox.AddComponent<Rigidbody>().isKinematic = true;
            hitbox.AddComponent<EnemyAICollisionDetect>().mainScript = ai;

            GameObject scan = Child(prefab, "ScanNode", new Vector3(0f, 2f, 0f), ScanNodeLayer);
            scan.AddComponent<BoxCollider>().isTrigger = true;
            var node = scan.AddComponent<ScanNodeProperties>();
            node.headerText = "Beetle Bull";
            node.subText = "Mostly metal, mostly harmless";
            node.nodeType = 1;
            node.minRange = 1;
            node.maxRange = 40;
            node.requiresLineOfSight = true;

            Enemies.RegisterEnemy(Type, rarity, Levels.LevelTypes.All, Enemies.SpawnType.Outside, null, null);
        }

        private static GameObject Child(GameObject parent, string name, Vector3 position, int layer)
        {
            var child = new GameObject(name) { layer = layer };
            child.transform.SetParent(parent.transform, false);
            child.transform.localPosition = position;
            return child;
        }

        private static void Part(GameObject parent, string name, Vector3 position, Vector3 size)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.layer = EnemiesLayer;
            Object.DestroyImmediate(part.GetComponent<Collider>());
            part.transform.SetParent(parent.transform, false);
            part.transform.localPosition = position;
            part.transform.localScale = size;
        }
    }
}
