namespace DuskCityRebind.Bindings
{
    /// <summary>One concrete Input System binding to override: an action plus the binding's index.</summary>
    public sealed class BindingTarget
    {
        public string ActionId { get; }      // Input System action name, e.g. "Horizontal"
        public int BindingIndex { get; }     // index of the keyboard binding within that action

        public BindingTarget(string actionId, int bindingIndex)
        {
            ActionId = actionId;
            BindingIndex = bindingIndex;
        }
    }

    /// <summary>
    /// A single logical key the player can rebind (e.g. "向左移动"). It points at every binding that
    /// shares the same default key, so remapping it stays consistent no matter which underlying
    /// action the game happens to read (the same arrow key feeds Horizontal, Move, Left, ...).
    /// </summary>
    public sealed class Rebindable
    {
        /// <summary>Stable unique id used as the config key and menu identity.</summary>
        public string Key { get; }

        /// <summary>Human-friendly label shown in the menu.</summary>
        public string Label { get; }

        /// <summary>Default keyboard control path, e.g. "&lt;Keyboard&gt;/x".</summary>
        public string DefaultPath { get; }

        /// <summary>All bindings this logical key drives.</summary>
        public BindingTarget[] Targets { get; }

        public Rebindable(string key, string label, string defaultPath, params BindingTarget[] targets)
        {
            Key = key;
            Label = label;
            DefaultPath = defaultPath;
            Targets = targets;
        }
    }
}
