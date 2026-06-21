using System;
using UnityEngine;
using UnityEngine.InputSystem;
using DuskCityRebind.Bindings;
using DuskCityRebind.Input;

namespace DuskCityRebind.UI
{
    /// <summary>
    /// Injected MonoBehaviour driving the rebind overlay. F1 toggles it (and frees the mouse
    /// cursor); click a row then press a key to rebind. Drawn with the fixed-rect IMGUI API
    /// (GUI.*), the most reliable shape under Il2Cpp. All state changes go through
    /// <see cref="RebindService"/>; the periodic tick keeps freshly-loaded assets in sync.
    /// </summary>
    public sealed class RebindMenu : MonoBehaviour
    {
        // Required ctor for Il2Cpp-injected components.
        public RebindMenu(IntPtr ptr) : base(ptr) { }

        private const float Width = 380f, Row = 24f, Pad = 12f;
        private const float LabelW = 170f, ButtonW = 170f;
        private const float ScanInterval = 2f;

        private bool _open;
        private int _listening = -1; // index into RebindCatalog.Entries, or -1
        private float _nextScan;

        private bool _prevCursorVisible;
        private CursorLockMode _prevCursorLock;

        private void Update()
        {
            // Keep newly-loaded GameInput assets in sync, menu open or not.
            if (Time.unscaledTime >= _nextScan)
            {
                _nextScan = Time.unscaledTime + ScanInterval;
                RebindService.Instance?.Sync(false);
            }

            var kb = Keyboard.current;
            if (kb == null) return;

            if (kb.f1Key.wasPressedThisFrame)
            {
                SetOpen(!_open);
                return; // don't also treat F1 as a captured key this frame
            }

            if (!_open || _listening < 0) return;

            if (kb.escapeKey.wasPressedThisFrame)
            {
                _listening = -1;
                return;
            }

            if (KeyCapture.TryCapture(kb, out var path))
            {
                RebindService.Instance?.Rebind(RebindCatalog.Entries[_listening], path);
                _listening = -1;
            }
        }

        // The game re-asserts cursor state every frame; LateUpdate (after game Update) wins.
        private void LateUpdate()
        {
            if (_open) ApplyCursor();
        }

        private void OnGUI()
        {
            if (!_open) return;
            var service = RebindService.Instance;
            if (service == null) return;

            int count = RebindCatalog.Entries.Length;
            float height = Pad + 24f + count * Row + 12f + Row + Pad;
            float x = (Screen.width - Width) * 0.5f;
            float top = (Screen.height - height) * 0.5f;
            GUI.Box(new Rect(x, top, Width, height), "Dusk City 改键    (F1 开 / 关)");

            float y = top + Pad + 24f;
            for (int i = 0; i < count; i++)
            {
                var entry = RebindCatalog.Entries[i];
                GUI.Label(new Rect(x + Pad, y, LabelW, Row), entry.Label);

                string text = _listening == i ? "< 按下新键… >" : Display(service.Store.PathFor(entry.Key));
                if (GUI.Button(new Rect(x + Pad + LabelW, y, ButtonW, Row - 2f), text))
                    _listening = (_listening == i) ? -1 : i;

                y += Row;
            }

            y += 12f;
            if (GUI.Button(new Rect(x + Pad, y, ButtonW, Row), "重置为默认"))
            {
                service.ResetAll();
                _listening = -1;
            }
            if (GUI.Button(new Rect(x + Pad + LabelW, y, ButtonW, Row), "关闭"))
            {
                SetOpen(false);
            }
        }

        private void SetOpen(bool open)
        {
            if (open == _open)
            {
                _listening = -1;
                return;
            }

            if (open)
            {
                _prevCursorVisible = Cursor.visible;
                _prevCursorLock = Cursor.lockState;
            }

            _open = open;
            _listening = -1;

            if (open) ApplyCursor();
            else RestoreCursor();
        }

        private static void ApplyCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void RestoreCursor()
        {
            Cursor.visible = _prevCursorVisible;
            Cursor.lockState = _prevCursorLock;
        }

        // Show just the control name (the part after the last '/').
        private static string Display(string path)
        {
            if (string.IsNullOrEmpty(path)) return "?";
            int slash = path.LastIndexOf('/');
            return slash >= 0 ? path.Substring(slash + 1) : path;
        }
    }
}
