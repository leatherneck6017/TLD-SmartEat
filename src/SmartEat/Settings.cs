using System;
using System.IO;
using ModSettings;
using UnityEngine;

namespace SmartEat
{
    internal enum PickOrder { LowestCondition, HighestCondition, FewestCalories, WorstCaloriesPerWeight }

    internal class SmartEatSettings : JsonModSettings
    {
        // keep the json next to the dll in Mods/SmartEat instead of the Mods root
        public SmartEatSettings() : base(Path.Combine("SmartEat", "SmartEat")) { }

        [Section("Hotkey")]
        [Name("Eat key")]
        [Description("Press this key to eat the best food you're carrying. Unbound by default, so pick a key that isn't already in use.")]
        public KeyCode eatKey = KeyCode.None;

        [Name("Show picked food")]
        [Description("Shows what was picked on screen, with its condition and calories. Every pick is also written to the MelonLoader log.")]
        public bool showPicked = true;

        [Section("Preferred foods")]
        [Name("Use preferred foods")]
        [Description("When on, food listed in Mods/SmartEat/PreferredFoods.txt is picked before anything else, top line first. In-game names and partial names work, and changes apply on the next key press.")]
        public bool usePreferred = false;

        [Section("Filters")]
        [Name("Skip drinks")]
        [Description("Leaves coffee, tea, soda and other drinks alone. Energy drinks are always skipped.")]
        public bool skipDrinks = true;

        [Name("Skip raw meat and fish")]
        [Description("Leaves raw meat, raw fish and uncooked dishes alone.")]
        public bool skipRaw = true;

        [Name("Skip foods with benefits")]
        [Description("Leaves first aid items and food with buffs alone, like pemmican and cooked recipes with buffs. Plain warmth from hot food doesn't count.")]
        public bool skipBenefits = true;

        [Name("Skip tea and medicine ingredients")]
        [Description("Leaves prepared plants alone that you'd brew into tea or medicine, like prepared burdock, rose hips, reishi and birch bark. Food in your preferred foods file is still eaten.")]
        public bool skipTeaIngredients = true;

        [Name("Skip ingredients for known recipes")]
        [Description("Leaves food alone that a recipe card recipe you've found asks for, like cattail stalks and carrots once you know Porter's Soup. Raw meat follows the raw setting, and food in your preferred foods file is still eaten.")]
        public bool skipRecipeIngredients = false;

        [Name("Minimum condition (%)")]
        [Description("Food below this condition is never picked. Vanilla's higher food poisoning risk starts below 20%.")]
        [Slider(0, 100)]
        public int minCondition = 20;

        [Section("Ordering")]
        [Name("Satchel first")]
        [Description("Food in your satchel is picked before anything else, like the radial does.")]
        public bool satchelFirst = true;

        [Name("Opened items first")]
        [Description("Finishes opened cans and packages before starting new ones.")]
        public bool openedFirst = true;

        [Name("Pick order")]
        [Description("How to choose between foods that are still tied after the rules above.")]
        [Choice("Lowest condition", "Highest condition", "Fewest calories", "Worst calories per weight")]
        public PickOrder pickOrder = PickOrder.WorstCaloriesPerWeight;
    }

    internal static class Settings
    {
        internal static SmartEatSettings settings;

        public static void OnLoad()
        {
            string dir = Path.Combine(MelonLoader.Utils.MelonEnvironment.ModsDirectory, "SmartEat");
            string dest = Path.Combine(dir, "SmartEat.json");
            string legacy = Path.Combine(MelonLoader.Utils.MelonEnvironment.ModsDirectory, "SmartEat.json");
            Directory.CreateDirectory(dir);
            // move an older Mods/SmartEat.json into the folder if we haven't already
            if (File.Exists(legacy) && !File.Exists(dest))
                File.Move(legacy, dest);
            try
            {
                settings = new SmartEatSettings();
            }
            catch (Exception e)
            {
                // an unreadable json would leave us with no settings, so start fresh
                MelonLoader.MelonLogger.Warning("Couldn't read SmartEat.json, resetting to defaults: " + e.GetBaseException().Message);
                File.Delete(Path.Combine(dir, "SmartEat.json"));
                settings = new SmartEatSettings();
            }
            settings.AddToModSettings("Smart Eat");
            PreferredFoods.EnsureFile();
        }
    }
}
