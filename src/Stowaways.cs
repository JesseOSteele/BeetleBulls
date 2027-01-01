using HarmonyLib;
using UnityEngine;

namespace BeetleBulls
{
    // The game despawns every enemy on leaving a moon, so riders are counted and respawned on landing.
    // The count is not saved: quitting the game forgets any bulls still aboard.
    internal static class Stowaways
    {
        private static EnemyType? type;
        private static int count;

        internal static void Add(EnemyType bull)
        {
            type = bull;
            count++;
        }

        [HarmonyPatch(typeof(StartOfRound), nameof(StartOfRound.OnShipLandedMiscEvents))]
        [HarmonyPostfix]
        private static void Disembark()
        {
            if (!StartOfRound.Instance.IsServer || !StartOfRound.Instance.currentLevel.spawnEnemiesAndScrap) return;

            Vector3 ship = StartOfRound.Instance.middleOfShipNode.position;
            for (; count > 0 && type != null; count--)
                RoundManager.Instance.SpawnEnemyGameObject(ship, 0f, -1, type);
        }
    }
}
