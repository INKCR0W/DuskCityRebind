using System;
using UnityEngine.InputSystem;

namespace DuskCityRebind.Bindings
{
    /// <summary>
    /// The only place that touches the Input System rebinding API. Given a loaded
    /// <see cref="InputActionAsset"/>, a logical key and a desired control path, it applies a
    /// binding override on every concrete binding the key drives. No-op for any target the asset
    /// doesn't contain, so it is safe to call against every loaded asset.
    /// </summary>
    public static class BindingApplier
    {
        /// <summary>Returns true if at least one binding was overridden on this asset.</summary>
        public static bool Apply(InputActionAsset asset, Rebindable entry, string path, Action<string> warn)
        {
            bool any = false;
            foreach (var target in entry.Targets)
            {
                var act = Resolve(asset, target.ActionId);
                if (act == null) continue;

                try
                {
                    bool wasEnabled = act.enabled;
                    if (wasEnabled) act.Disable();
                    InputActionRebindingExtensions.ApplyBindingOverride(act, target.BindingIndex, path);
                    if (wasEnabled) act.Enable();
                    any = true;
                }
                catch (Exception e)
                {
                    warn?.Invoke($"apply {entry.Key} [{target.ActionId}:{target.BindingIndex}] -> {path} failed: {e.Message}");
                }
            }
            return any;
        }

        private static InputAction Resolve(InputActionAsset asset, string actionId)
        {
            try
            {
                if (asset == null) return null;

                // Input System supports "Map/Action" lookup directly on the asset.
                var direct = asset.FindAction(RebindCatalog.MapName + "/" + actionId, false);
                if (direct != null) return direct;

                var map = asset.FindActionMap(RebindCatalog.MapName, false);
                return map != null ? map.FindAction(actionId, false) : null;
            }
            catch
            {
                return null;
            }
        }
    }
}
