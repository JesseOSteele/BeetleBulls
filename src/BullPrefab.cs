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
        internal static TerminalNode Bestiary = null!;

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

            Ball(prefab, "Body", new Vector3(0f, 2f, -0.15f), new Vector3(1.9f, 1.7f, 3f));
            Ball(prefab, "Shoulders", new Vector3(0f, 2.25f, 0.7f), new Vector3(2.1f, 1.9f, 1.5f));
            Ball(prefab, "Rump", new Vector3(0f, 2.05f, -1.15f), new Vector3(1.7f, 1.6f, 1.3f));
            Rod(prefab, "Tail", new Vector3(0f, 1.6f, -1.8f), new Vector3(0.14f, 0.5f, 0.14f), new Vector3(20f, 0f, 0f));

            GameObject head = Child(prefab, "HeadPivot", new Vector3(0f, 2.3f, 1.3f), 0);
            Ball(head, "Head", new Vector3(0f, 0f, 0.5f), new Vector3(1.15f, 1.1f, 1.05f));
            Ball(head, "Snout", new Vector3(0f, -0.28f, 0.95f), new Vector3(0.8f, 0.6f, 0.65f));
            foreach (float side in new[] { -1f, 1f })
            {
                Rod(head, "Horn", new Vector3(side * 0.68f, 0.35f, 0.5f), new Vector3(0.22f, 0.3f, 0.22f), new Vector3(0f, 0f, 90f));
                Ball(head, "HornBend", new Vector3(side * 0.96f, 0.36f, 0.5f), Vector3.one * 0.24f);
                Rod(head, "HornTip", new Vector3(side * 1.04f, 0.6f, 0.5f), new Vector3(0.17f, 0.25f, 0.17f), new Vector3(0f, 0f, side * -20f));
                Ball(head, "HornEnd", new Vector3(side * 1.125f, 0.83f, 0.5f), Vector3.one * 0.17f);
            }

            // Order matters for the walk: front left, back left, front right, back right.
            foreach (float x in new[] { -0.6f, 0.6f })
                foreach (float z in new[] { 0.75f, -1.05f })
                {
                    GameObject hip = Child(prefab, "LegPivot", new Vector3(x, 1.5f, z), 0);
                    Rod(hip, "Leg", new Vector3(0f, -0.6f, 0f), new Vector3(0.45f, 0.7f, 0.45f), Vector3.zero);
                    Ball(hip, "Hoof", new Vector3(0f, -1.33f, 0.05f), new Vector3(0.6f, 0.36f, 0.65f));
                }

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

            prefab.AddComponent<BullBody>();

            // Touching and shovel hits both go through this trigger.
            GameObject hitbox = Child(prefab, "Hitbox", new Vector3(0f, 1.6f, 0.4f), EnemiesLayer);
            hitbox.tag = "Enemy";
            var box = hitbox.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(2.2f, 2.8f, 4f);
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

            Bestiary = ScriptableObject.CreateInstance<TerminalNode>();
            Bestiary.creatureName = "Beetle Bull";
            Bestiary.clearPreviousText = true;
            Bestiary.maxCharactersToType = 2000;
            Bestiary.displayText = "BEETLE BULL\n\nSigurd's Danger Level: 10%\n\n" +
                "A large animal that seems to be made of metal. It goes about its own business and " +
                "has a fondness for bridges and parked ships.\n\nIf you hit one, it will lower its head " +
                "and moo. That is your moment to leave.\n\n";

            var keyword = ScriptableObject.CreateInstance<TerminalKeyword>();
            keyword.word = "beetle bull";

            Enemies.RegisterEnemy(Type, rarity, Levels.LevelTypes.All, Enemies.SpawnType.Outside, Bestiary, keyword);
        }

        private static GameObject Child(GameObject parent, string name, Vector3 position, int layer)
        {
            var child = new GameObject(name) { layer = layer };
            child.transform.SetParent(parent.transform, false);
            child.transform.localPosition = position;
            return child;
        }

        private static void Ball(GameObject parent, string name, Vector3 position, Vector3 size) =>
            Part(PrimitiveType.Sphere, parent, name, position, size, Vector3.zero);

        // A cylinder is two units tall, so its height is twice size.y.
        private static void Rod(GameObject parent, string name, Vector3 position, Vector3 size, Vector3 rotation) =>
            Part(PrimitiveType.Cylinder, parent, name, position, size, rotation);

        private static void Part(PrimitiveType shape, GameObject parent, string name, Vector3 position, Vector3 size, Vector3 rotation)
        {
            GameObject part = GameObject.CreatePrimitive(shape);
            part.name = name;
            part.layer = EnemiesLayer;
            Object.DestroyImmediate(part.GetComponent<Collider>());
            part.transform.SetParent(parent.transform, false);
            part.transform.localPosition = position;
            part.transform.localRotation = Quaternion.Euler(rotation);
            part.transform.localScale = size;
        }
    }
}
