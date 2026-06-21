using UnityEngine.InputSystem;

namespace DuskCityRebind.Input
{
    /// <summary>
    /// Reads "the key the user just pressed" straight from the Input System keyboard and turns
    /// it into a control path such as "&lt;Keyboard&gt;/c". Using the Input System directly (rather
    /// than legacy Input or IMGUI events) keeps this working even though the game runs with the
    /// new Input System as its only input backend.
    /// </summary>
    public static class KeyCapture
    {
        public static bool TryCapture(Keyboard keyboard, out string path)
        {
            path = null;
            if (keyboard == null) return false;

            var keys = keyboard.allKeys;
            int count = keys.Count;
            for (int i = 0; i < count; i++)
            {
                var key = keys[i];
                if (key == null || !key.wasPressedThisFrame) continue;

                var leaf = key.name; // e.g. "c", "space", "leftShift", "upArrow", "1"
                if (string.IsNullOrEmpty(leaf) || IsReserved(leaf)) continue;

                path = "<Keyboard>/" + leaf;
                return true;
            }
            return false;
        }

        // Keys with menu meaning that must never be captured as a binding.
        private static bool IsReserved(string leaf) => leaf == "f1" || leaf == "escape";
    }
}
