using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace BeetleBulls
{
    public enum TakeOffBehaviour { HopOff, RideToOrbit }

    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency(LethalLib.Plugin.ModGUID)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "JesseOSteele.BeetleBulls";
        public const string Name = "BeetleBulls";
        public const string Version = "0.1.0";

        internal static ManualLogSource Log = null!;
        internal static ConfigEntry<TakeOffBehaviour> TakeOff = null!;

        private void Awake()
        {
            Log = Logger;
            TakeOff = Config.Bind("Bulls", "TakeOffBehaviour", TakeOffBehaviour.HopOff,
                "What a bull aboard the ship does at take-off.");
            var rarity = Config.Bind("Bulls", "SpawnWeight", 40,
                "Outdoor spawn weight on every moon. Raise it (e.g. 1000) while testing.");

            BullPrefab.Register(rarity.Value);
            var harmony = new Harmony(Guid);
            harmony.PatchAll(typeof(Stowaways));
            harmony.PatchAll(typeof(Bridges));

            Log.LogInfo($"{Name} {Version} loaded. Moo.");
        }
    }
}
