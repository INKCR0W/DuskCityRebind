using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace DuskCityRebind.Bindings
{
    /// <summary>
    /// Holds the current control path chosen for each rebindable key and persists it to a flat
    /// "Key=path" config file. Deliberately free of Unity/Input System dependencies so the binding
    /// state can be reasoned about (and tested) on its own.
    /// </summary>
    public sealed class RebindStore
    {
        private readonly Dictionary<string, string> _paths = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _defaults = new Dictionary<string, string>();
        private readonly string _file;
        private readonly Action<string> _warn;

        public RebindStore(string file, Action<string> warn = null)
        {
            _file = file;
            _warn = warn;
            foreach (var e in RebindCatalog.Entries)
            {
                _defaults[e.Key] = e.DefaultPath;
                _paths[e.Key] = e.DefaultPath;
            }
        }

        /// <summary>The control path currently chosen for a key (default if never changed).</summary>
        public string PathFor(string key) => _paths.TryGetValue(key, out var p) ? p : DefaultFor(key);

        public string DefaultFor(string key) => _defaults.TryGetValue(key, out var p) ? p : null;

        /// <summary>True when the key's path differs from its stock default.</summary>
        public bool IsOverridden(Rebindable e) => PathFor(e.Key) != e.DefaultPath;

        public void Set(string key, string path)
        {
            if (!string.IsNullOrEmpty(path)) _paths[key] = path;
        }

        public void ResetAll()
        {
            foreach (var e in RebindCatalog.Entries) _paths[e.Key] = e.DefaultPath;
        }

        public void Load()
        {
            try
            {
                if (!File.Exists(_file)) return;
                foreach (var raw in File.ReadAllLines(_file))
                {
                    var line = raw.Trim();
                    if (line.Length == 0 || line[0] == '#') continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    var key = line.Substring(0, eq).Trim();
                    var path = line.Substring(eq + 1).Trim();
                    if (_defaults.ContainsKey(key) && path.Length > 0) _paths[key] = path;
                }
            }
            catch (Exception e) { _warn?.Invoke("load config failed: " + e.Message); }
        }

        public void Save()
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("# Dusk City Rebind — keyboard bindings for the Game action map.");
                sb.AppendLine("# Format: Key=<Keyboard>/controlName   (or just rebind in-game with F1)");
                foreach (var e in RebindCatalog.Entries)
                    sb.Append(e.Key).Append('=').AppendLine(PathFor(e.Key));
                File.WriteAllText(_file, sb.ToString());
            }
            catch (Exception e) { _warn?.Invoke("save config failed: " + e.Message); }
        }
    }
}
