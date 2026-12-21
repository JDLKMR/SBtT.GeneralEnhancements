using UnityEngine;
using UnityEngine.UI;

namespace GeneralEnhancements
{
    /// <summary>
    /// "Simple Meditate Text": shortens the pause menu's "Meditate Until Next Loop" button to "Meditate",
    /// the same way the Archipelago Randomizer does it. Not a Feature, since those don't update while paused.
    /// ModMain calls Apply every frame that the pause menu is up.
    /// </summary>
    public static class MeditateText
    {
        private const string ShortText = "MEDITATE";
        private const string LabelPath = "PauseMenuCanvas/PauseMenuBlock/PauseMenuItems/PauseMenuItemsLayout/Button-EndCurrentLoop/HorizontalLayoutGroup/Text";

        private static Text label;
        private static string originalText;

        public static void Apply()
        {
            // The Randomizer already shortens this button, so leave it alone entirely.
            // That way turning this setting off can't undo the Randomizer's change.
            if (ModCompatibility.hasArchipelagoRandomizer) return;

            // Not SearchUtilities.Find: its fallback would match any object called "Text"
            var pauseMenu = GameObject.Find("PauseMenu");
            if (pauseMenu == null) return;
            var labelTransform = pauseMenu.transform.Find(LabelPath);
            if (labelTransform == null) return;
            var found = labelTransform.GetComponent<Text>();
            if (found == null) return;

            if (found != label)
            {
                label = found;
                originalText = null;
            }

            if (Settings.SimpleMeditateText)
            {
                if (label.text == ShortText) return;
                originalText = label.text;
                label.text = ShortText;
            }
            else if (originalText != null)
            {
                if (label.text == ShortText) label.text = originalText;
                originalText = null;
            }
        }
    }
}
