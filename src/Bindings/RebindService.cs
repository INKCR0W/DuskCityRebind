using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DuskCityRebind.Bindings
{
    /// <summary>
    /// Central coordinator. Owns the <see cref="RebindStore"/> and keeps every loaded GameInput
    /// asset in sync with the stored choices.
    ///
    /// Assets are located at runtime via <see cref="Resources.FindObjectsOfTypeAll"/> rather than
    /// hooking GameInput's constructor: Il2Cpp constructor patching is unreliable, and the
    /// underlying <see cref="InputActionAsset"/> is what actually drives input anyway. A single
    /// instance is wired up at startup and reached via <see cref="Instance"/> from the UI.
    /// </summary>
    public sealed class RebindService
    {
        public static RebindService Instance { get; private set; }

        public RebindStore Store { get; }

        private readonly Action<string> _info;
        private readonly Action<string> _warn;
        private readonly HashSet<int> _seen = new HashSet<int>();

        private RebindService(RebindStore store, Action<string> info, Action<string> warn)
        {
            Store = store;
            _info = info;
            _warn = warn;
        }

        public static RebindService Initialize(RebindStore store, Action<string> info, Action<string> warn)
            => Instance = new RebindService(store, info, warn);

        /// <summary>
        /// Push current overrides onto any loaded asset we haven't handled yet. Cheap to call on a
        /// timer — already-seen assets are skipped unless <paramref name="force"/> is set. This is
        /// what catches assets created later (e.g. after a scene change).
        /// </summary>
        public void Sync(bool force = false)
        {
            var assets = Resources.FindObjectsOfTypeAll<InputActionAsset>();
            int n = assets.Count;
            for (int i = 0; i < n; i++)
            {
                var asset = assets[i];
                if (asset == null) continue;

                int id = asset.GetInstanceID();
                if (!force && _seen.Contains(id)) continue;
                _seen.Add(id);
                ApplyAllTo(asset);
            }
        }

        /// <summary>User picked a new key: persist it and apply to every loaded asset now.</summary>
        public void Rebind(Rebindable entry, string path)
        {
            Store.Set(entry.Key, path);
            Store.Save();
            ApplyToAll(entry);
        }

        /// <summary>Restore every key to its stock default, persist, and apply.</summary>
        public void ResetAll()
        {
            Store.ResetAll();
            Store.Save();
            foreach (var e in RebindCatalog.Entries) ApplyToAll(e);
        }

        private void ApplyAllTo(InputActionAsset asset)
        {
            int applied = 0;
            foreach (var e in RebindCatalog.Entries)
                if (Store.IsOverridden(e) && BindingApplier.Apply(asset, e, Store.PathFor(e.Key), _warn))
                    applied++;

            if (applied > 0) _info?.Invoke($"applied {applied} override(s) to '{asset.name}'");
        }

        private void ApplyToAll(Rebindable entry)
        {
            var assets = Resources.FindObjectsOfTypeAll<InputActionAsset>();
            var path = Store.PathFor(entry.Key);
            int n = assets.Count, hits = 0;
            for (int i = 0; i < n; i++)
            {
                var asset = assets[i];
                if (asset == null) continue;
                if (BindingApplier.Apply(asset, entry, path, _warn))
                {
                    hits++;
                    _seen.Add(asset.GetInstanceID());
                }
            }
            _info?.Invoke($"rebind {entry.Key} -> {path} hit {hits} asset(s)");
        }
    }
}
