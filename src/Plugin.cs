using BepInEx;
using BepInEx.Logging;

namespace BeetleBulls
{
    [BepInPlugin(Guid, Name, Version)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "JesseOSteele.BeetleBulls";
        public const string Name = "BeetleBulls";
        public const string Version = "0.1.0";

        internal static ManualLogSource Log = null!;

        private void Awake()
        {
            Log = Logger;
            Log.LogInfo($"{Name} {Version} loaded. Moo.");
        }
    }
}
