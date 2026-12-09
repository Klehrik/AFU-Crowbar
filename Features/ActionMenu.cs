using HarmonyLib;
using Il2CppHUD;

namespace Crowbar.Features;

/// <summary>
/// Allows for adding new options to the action menu.
/// </summary>
/// <remarks>
/// Works by hijacking <see cref="Il2CppQuantum.SpecialActionCommand"/> and using unique IDs.
/// </remarks>
public static class ActionMenu
{
    private static readonly Dictionary<int, string> indexToLabel = new();
    private static bool collecting = false;
    private static int currentIndex = 0;
    private static RadialMenu_Component.Actions instance;

    /// <summary>
    /// Occurs when option collection happens for the menu.
    /// </summary>
    public static event Action? Collection;

    /// <summary>
    /// Adds an option to the action menu.
    /// </summary>
    /// <param name="selectable"><see langword="false"/> to gray out the option; otherwise, <see langword="true"/>.</param>
    /// <exception cref="InvalidOperationException"></exception>
    public static void AddOption(Option option, string label, bool selectable = true)
    {
        if (!collecting)
        {
            throw new InvalidOperationException("Cannot add options outside of collection time.");
        }
        instance.AddItem(option.ID, !selectable);
        indexToLabel[currentIndex++] = label;
    }

    /// <summary>
    /// Adds an option to the action menu.
    /// </summary>
    /// <param name="selectable"><see langword="false"/> to gray out the option; otherwise, <see langword="true"/>.</param>
    /// <exception cref="InvalidOperationException"></exception>
    public static void AddOption(Option option, bool selectable = true)
    {
        AddOption(option, option.Label, selectable);
    }

    private static void CollectOptions()
    {
        currentIndex = instance.items.Count;
        collecting = true;
        Collection?.Invoke();
        collecting = false;
    }

    /// <summary>
    /// Represents an action menu option.
    /// </summary>
    public class Option
    {
        private static int idCounter = 10000;
        internal static readonly Dictionary<int, Option> options = new();

        /// <summary>
        /// The unique action ID of the option.
        /// </summary>
        /// <remarks>
        /// These start at <c>10000</c>.
        /// </remarks>
        public int ID { get; }

        /// <summary>
        /// The default label for the option.
        /// </summary>
        /// <remarks>
        /// Used if one is not explicitly passed to <c>AddOption</c>.
        /// </remarks>
        public string Label { get; set; }

        /// <summary>
        /// Occurs when the option is selected.
        /// </summary>
        public event Action? Selected;

        /// <param name="label">The default label for the option.</param>
        public Option(string label)
        {
            ID = idCounter++;
            Label = label;
            options[ID] = this;
        }

        public Option() : this("unknown") { }

        internal void Invoke()
        {
            Selected?.Invoke();
        }
    }

    [HarmonyPatch(typeof(RadialMenu_Component.Actions))]
    public static class RadialMenu_Component_ActionsPatch
    {
        [HarmonyPostfix]
        [HarmonyPatch(nameof(RadialMenu_Component.Actions.RefreshItems))]
        static void RefreshItemsPostfix(RadialMenu_Component.Actions __instance)
        {
            // `RadialMenu_Component.RefreshItems()` calls `RM_C.Actions.RefreshItems()`
            // first before `SetItem`, so collect options in here.
            instance = __instance;
            CollectOptions();
        }

        [HarmonyPostfix]
        [HarmonyPatch(nameof(RadialMenu_Component.Actions.GetOptionName))]
        static void GetOptionNamePostfix(RadialMenu_Component.Actions __instance, ref string __result, ref int index)
        {
            // This runs multiple times after
            // `RM_C.Actions.RefreshItems()` for every option.
            if (indexToLabel.TryGetValue(index, out string label))
            {
                __result = label;
            }
        }
    }

    [HarmonyPatch(typeof(RadialMenu_Component))]
    public static class RadialMenu_ComponentPatch
    {
        [HarmonyPostfix]
        [HarmonyPatch(nameof(RadialMenu_Component.HandleSelection))]
        static void HandleSelectionPostfix(RadialMenu_Component __instance, ref int selectedItemIndex, ref int selectedItemValue)
        {
            // Intercept action IDs that are used here
            if (Option.options.ContainsKey(selectedItemValue))
            {
                Option.options[selectedItemValue].Invoke();

                // Set these to `-1` so they don't end
                // up doing anything for other players.
                // Intercepting this method does not prevent DeterministicCommands
                // from being queued, since that happens in the body.
                // I tried to fix this by intercepting Serialize writing but despite
                // my attempts I have no idea what the format is for the BitStream.
                selectedItemIndex = -1;
                selectedItemValue = -1;
            }
        }
    }
}