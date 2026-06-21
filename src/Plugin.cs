using System.IO;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;
using DuskCityRebind.Bindings;
using DuskCityRebind.UI;

namespace DuskCityRebind
{
    /// <summary>
    /// Composition root. Wires the store, the service and the F1 overlay together, then steps out
    /// of the way — all behaviour lives in the small classes it assembles. The overlay's periodic
    /// tick is what keeps freshly-loaded GameInput assets in sync.
    /// </summary>
    [BepInPlugin(Guid, "Dusk City Rebind", "1.0.0")]
    public sealed class Plugin : BasePlugin
    {
        public const string Guid = "duskcity.rebind";
        private static ManualLogSource _log;

        public override void Load()
        {
            _log = Log;

            var configFile = Path.Combine(Paths.ConfigPath, "DuskCityRebind.cfg");
            var store = new RebindStore(configFile, Warn);
            store.Load();
            RebindService.Initialize(store, Info, Warn);

            ClassInjector.RegisterTypeInIl2Cpp<RebindMenu>();
            var host = new GameObject("DuskCityRebindMenu") { hideFlags = HideFlags.HideAndDontSave };
            Object.DontDestroyOnLoad(host);
            host.AddComponent(Il2CppType.Of<RebindMenu>());

            Log.LogInfo("Dusk City Rebind ready — press F1 in game to rebind keys.");
        }

        private static void Info(string message) => _log?.LogInfo(message);
        private static void Warn(string message) => _log?.LogWarning(message);
    }
}
