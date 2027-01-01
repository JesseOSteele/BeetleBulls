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

            // Two overlapping domes make the wing cases, with a groove down the middle.
            Ball(prefab, "ShellLeft", new Vector3(-0.32f, 1.75f, -0.45f), new Vector3(2f, 2f, 3.3f));
            Ball(prefab, "ShellRight", new Vector3(0.32f, 1.75f, -0.45f), new Vector3(2f, 2f, 3.3f));
            Ball(prefab, "Belly", new Vector3(0f, 1.35f, -0.2f), new Vector3(2.2f, 1.1f, 3f));
            Ball(prefab, "Thorax", new Vector3(0f, 1.75f, 1.3f), new Vector3(2.1f, 1.45f, 1.2f));

            GameObject head = Child(prefab, "HeadPivot", new Vector3(0f, 1.55f, 1.8f), 0);
            Ball(head, "Head", new Vector3(0f, 0f, 0.25f), new Vector3(1.15f, 0.85f, 0.85f));
            foreach (float side in new[] { -1f, 1f })
            {
                Ball(head, "Eye", new Vector3(side * 0.45f, 0.12f, 0.55f), Vector3.one * 0.3f);
                // Bull horns: out, then forwards and up.
                Limb(head, "Horn", new Vector3(side * 0.35f, 0.3f, 0.3f), new Vector3(side * 1.15f, 0.55f, 0.45f), 0.28f);
                Limb(head, "HornTip", new Vector3(side * 1.15f, 0.55f, 0.45f), new Vector3(side * 1.25f, 1.15f, 0.95f), 0.17f);
                Limb(head, "Antenna", new Vector3(side * 0.18f, 0.3f, 0.6f), new Vector3(side * 0.35f, 0.75f, 1.15f), 0.07f);
                Ball(head, "AntennaEnd", new Vector3(side * 0.35f, 0.75f, 1.15f), Vector3.one * 0.18f);
                Limb(head, "Jaw", new Vector3(side * 0.3f, -0.25f, 0.55f), new Vector3(side * 0.12f, -0.35f, 0.95f), 0.14f);
            }

            // Six legs. Alternate ones move together: left front to back, then right front to back.
            foreach (float side in new[] { -1f, 1f })
                foreach (float z in new[] { 0.9f, -0.15f, -1.2f })
                {
                    GameObject hip = Child(prefab, "LegPivot", new Vector3(side * 0.8f, 1.3f, z), 0);
                    float reach = (z + 0.15f) * 0.45f;
                    var knee = new Vector3(side * 0.8f, 0.2f, reach);
                    var foot = new Vector3(side * 1.15f, -1.2f, reach * 1.6f);
                    Limb(hip, "Thigh", Vector3.zero, knee, 0.3f);
                    Ball(hip, "Knee", knee, Vector3.one * 0.34f);
                    Limb(hip, "Shin", knee, foot, 0.2f);
                    Ball(hip, "Foot", foot, new Vector3(0.32f, 0.2f, 0.42f));
                }

            var agent = prefab.AddComponent<NavMeshAgent>();
            agent.enabled = false; // switched on once spawned onto a moon
            agent.radius = 1f;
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
            box.size = new Vector3(3f, 2.8f, 4.2f);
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
                "An enormous beetle with the horns of a bull, seemingly made of rusting metal. It goes about its own business and " +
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

        // A cylinder stretched between two points.
        private static void Limb(GameObject parent, string name, Vector3 from, Vector3 to, float thickness)
        {
            Vector3 along = to - from;
            Part(PrimitiveType.Cylinder, parent, name, (from + to) / 2f,
                new Vector3(thickness, along.magnitude / 2f, thickness),
                Quaternion.FromToRotation(Vector3.up, along).eulerAngles);
        }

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
