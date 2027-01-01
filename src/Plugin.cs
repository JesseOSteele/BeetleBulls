using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace BeetleBulls
{
    public enum TakeOffBehaviour { HopOff, RideToOrbit }

    // An add-on for the Beetle Bull by Y4NGZ313. It contains none of that mod's files.
    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency(BullGuid)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "JesseOSteele.BeetleBulls";
        public const string Name = "BeetleBulls";
        public const string Version = "0.2.0";
        private const string BullGuid = "y4ngz.lethalcompany.beetlebull";

        internal static ManualLogSource Log = null!;
        internal static ConfigEntry<TakeOffBehaviour> TakeOff = null!;

        private void Awake()
        {
            Log = Logger;
            TakeOff = Config.Bind("Bulls", "TakeOffBehaviour", TakeOffBehaviour.HopOff,
                "What a bull aboard the ship does at take-off.");

            if (Bull.Type == null)
            {
                Log.LogError("Beetle Bull not found, so the add-on is doing nothing.");
                return;
            }

            var harmony = new Harmony(Guid);
            harmony.PatchAll(typeof(ShipAndBridgeVisits));
            harmony.PatchAll(typeof(Stowaways));
            harmony.PatchAll(typeof(Bridges));

            Log.LogInfo($"{Name} {Version} loaded. Moo.");
        }
    }
}
