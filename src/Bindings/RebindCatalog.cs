namespace DuskCityRebind.Bindings
{
    /// <summary>
    /// Every gameplay key the player can rebind, with its stock default and the concrete bindings
    /// it drives. Indices were read from the game's embedded .inputactions asset:
    ///   - movement directions feed several actions at once (Horizontal/Move/Left/Right/DroneRace),
    ///   - "跳跃" also feeds Climb's secondary binding, "暂停" also feeds PauseClose,
    /// so remapping any one of them stays consistent everywhere.
    /// </summary>
    public static class RebindCatalog
    {
        /// <summary>Name of the Input System action map these bindings live in.</summary>
        public const string MapName = "Game";

        private static BindingTarget T(string action, int index) => new BindingTarget(action, index);

        public static readonly Rebindable[] Entries =
        {
            // --- movement ---
            new Rebindable("Up",    "上 / 攀爬 Up",  "<Keyboard>/upArrow",    T("Climb", 0), T("Move", 1), T("DroneRace", 2)),
            new Rebindable("Down",  "下 Down",       "<Keyboard>/downArrow",  T("Down", 0),  T("Move", 2), T("DroneRace", 3)),
            new Rebindable("Left",  "左 Left",       "<Keyboard>/leftArrow",  T("Horizontal", 1), T("Left", 0),  T("Move", 3), T("DroneRace", 4)),
            new Rebindable("Right", "右 Right",      "<Keyboard>/rightArrow", T("Horizontal", 2), T("Right", 0), T("Move", 4), T("DroneRace", 5)),

            // --- actions ---
            new Rebindable("Jump",        "跳跃 Jump",     "<Keyboard>/x",         T("Jump", 0), T("Climb", 1)),
            new Rebindable("Dodge",       "翻滚 Dodge",    "<Keyboard>/space",     T("Dodge", 0)),
            new Rebindable("Dash",        "冲刺 Dash",     "<Keyboard>/leftShift", T("Dash", 0)),
            new Rebindable("Attack",      "攻击 Attack",   "<Keyboard>/c",         T("Attack", 0)),
            new Rebindable("Action",      "互动 Action",   "<Keyboard>/z",         T("Action", 0)),
            new Rebindable("Special",     "特殊 Special",  "<Keyboard>/v",         T("Special", 0)),
            new Rebindable("PrevSpecial", "上一特殊 Prev", "<Keyboard>/a",         T("PrevSpecial", 0)),
            new Rebindable("NextSpecial", "下一特殊 Next", "<Keyboard>/s",         T("NextSpecial", 0)),
            new Rebindable("Lantern",     "提灯 Lantern",  "<Keyboard>/d",         T("Lantern", 0)),
            new Rebindable("Pause",       "暂停 Pause",    "<Keyboard>/escape",    T("Pause", 0), T("PauseClose", 0)),
        };
    }
}
