using HarmonyLib;
using UnityEngine;

namespace BeetleBulls
{
    // Bridges ignore anything belonging to a bull, so bulls never add weight or set one off.
    internal static class Bridges
    {
        private static bool IsBull(Collider other) => other.GetComponentInParent<BeetleBullAI>() != null;

        [HarmonyPatch(typeof(BridgeTrigger), nameof(BridgeTrigger.OnTriggerStay))]
        [HarmonyPrefix]
        private static bool IgnoreOnRopeBridge(Collider other) => !IsBull(other);

        [HarmonyPatch(typeof(BridgeTriggerType2), nameof(BridgeTriggerType2.OnTriggerEnter))]
        [HarmonyPrefix]
        private static bool IgnoreOnCatwalk(Collider other) => !IsBull(other);
    }
}
