using System;
using HarmonyLib;

namespace BeetleBulls
{
    // Found by name at runtime, so building this add-on does not need the original mod.
    internal static class Bull
    {
        internal static readonly Type? Type = AccessTools.TypeByName("Y4NGZBeetleBull.AI.BeetleBullAI");

        internal static readonly int GrazingState =
            Type == null ? 0 : Convert.ToInt32(AccessTools.Field(Type, "StateGraze").GetValue(null));
    }
}
