using Il2Cpp;
using Il2CppTLD.Cooking;
using Il2CppTLD.Gear;
using System.Collections.Generic;

namespace SmartEat
{
    internal static class FoodPicker
    {
        // ranks compare lowest first, so "first" rules use 0 for yes and 1 for no
        private struct Rank
        {
            public int satchel, preferred, opened;
            public float order;

            public bool BetterThan(Rank o)
            {
                if (satchel != o.satchel) return satchel < o.satchel;
                if (preferred != o.preferred) return preferred < o.preferred;
                if (opened != o.opened) return opened < o.opened;
                return order < o.order;
            }
        }

        internal static GearItem Pick(out string reason)
        {
            SmartEatSettings s = Settings.settings;
            if (s.skipRecipeIngredients) RefreshRecipeIngredients();
            if (s.usePreferred) PreferredFoods.Refresh();
            Il2CppSystem.Collections.Generic.List<GearItemObject> items = GameManager.GetInventoryComponent().m_Items;

            GearItem best = null;
            Rank bestRank = default;
            for (int i = 0; i < items.Count; i++)
            {
                GearItem gi = items[i].m_GearItem;
                if (gi == null || !Qualifies(gi, s)) continue;
                Rank r = RankOf(gi, s);
                if (best == null || r.BetterThan(bestRank))
                {
                    best = gi;
                    bestRank = r;
                }
            }
            reason = best == null ? null : bestRank.satchel == 0 ? "SATCHEL" : s.usePreferred && bestRank.preferred != PreferredFoods.None ? "PREFERRED #" + (bestRank.preferred + 1) : null;
            return best;
        }

        private static bool Qualifies(GearItem gi, SmartEatSettings s)
        {
            FoodItem f = gi.m_FoodItem;
            if (f == null || gi.m_EnergyBoost != null) return false;
            if (s.skipDrinks && f.m_IsDrink) return false;
            if (s.skipRaw && IsRaw(gi)) return false;
            if (s.skipBenefits && HasBenefit(gi)) return false;
            // a food in PreferredFoods.txt is one you've asked to eat, so the ingredient filters leave it be
            bool preferred = s.usePreferred && PreferredFoods.Rank(gi) != PreferredFoods.None;
            if (s.skipTeaIngredients && !preferred && IsTeaIngredient(gi)) return false;
            // raw meat and fish are left to SKIP RAW
            if (s.skipRecipeIngredients && !preferred && !IsRaw(gi) && IsRecipeIngredient(gi)) return false;
            // vanilla's radial only lists worn-out food when it's in the satchel
            if (gi.IsWornOut() && !gi.m_IsInSatchel) return false;
            return gi.GetNormalizedCondition() * 100f >= s.minCondition;
        }

        private static bool IsRaw(GearItem gi)
        {
            string n = gi.name;
            return gi.m_FoodItem.m_IsRawMeat || n.StartsWith("GEAR_Raw") || n.StartsWith("GEAR_Uncooked");
        }

        private static bool HasBenefit(GearItem gi)
        {
            if (gi.m_FirstAidItem != null || gi.GearItemData.IsGearType(GearType.FirstAid)) return true;
            // the buffs GearItem.ApplyBuffs runs on eating, minus FreezingBuff (warmth) and energy (always skipped)
            if (gi.m_FatigueBuff != null || gi.m_ConditionRestBuff != null || gi.m_ConditionOverTimeBuff != null) return true;
            // recipe buffs, judged the way the dish info icons do: only a Benefit result counts, so calories, thirst and warmth stay neutral
            foreach (FoodMaxStatBuff b in gi.GetComponents<FoodMaxStatBuff>()) if (Good(b.GetEffect)) return true;
            foreach (FoodStatEffect b in gi.GetComponents<FoodStatEffect>()) if (Good(b.GetEffect)) return true;
            foreach (CabinFeverReductionBuff b in gi.GetComponents<CabinFeverReductionBuff>()) if (Good(b.GetEffect)) return true;
            foreach (ResistInsomniaBuff b in gi.GetComponents<ResistInsomniaBuff>()) if (Good(b.GetEffect)) return true;
            foreach (IngestedCarryCapacityBuff b in gi.GetComponents<IngestedCarryCapacityBuff>()) if (Good(b.GetEffect)) return true;
            // pemmican's buffs couldn't be checked in the game data, so catch it by name too
            return gi.name.StartsWith("GEAR_CookedBarPemmican");
        }

        // the prepared plants by name too, in case their tea isn't set up as a cooked result
        private static readonly HashSet<string> teaPlants = new HashSet<string> { "GEAR_BurdockPrepared", "GEAR_RosehipsPrepared", "GEAR_ReishiPrepared", "GEAR_BirchbarkPrepared" };

        // food that cooks into a tea or a medicine, like prepared burdock into burdock tea
        private static bool IsTeaIngredient(GearItem gi)
        {
            string n = Il2Cpp.Utils.SanitizePrefabName(gi.name);
            Cookable c = gi.m_Cookable;
            GearItem cooked = c != null ? c.m_CookedPrefab : null;
            // a prefab never ran Awake, so read its components instead of the cached m_ fields
            FoodItem cf = cooked != null ? cooked.GetComponent<FoodItem>() : null;
            bool tea = cooked != null && Il2Cpp.Utils.SanitizePrefabName(cooked.name) != n
                && (cf != null && cf.m_IsDrink || cooked.GetComponent<FirstAidItem>() != null);
            return tea || teaPlants.Contains(n);
        }

        private static readonly HashSet<string> recipeIngredients = new HashSet<string>();
        private static string knownRecipes;

        // ingredients of the recipe card recipes you've unlocked, like cattails and carrots for Porter's Soup
        private static bool IsRecipeIngredient(GearItem gi)
        {
            return recipeIngredients.Contains(Il2Cpp.Utils.SanitizePrefabName(gi.name));
        }

        // rebuilt whenever the recipe cards you know change
        private static void RefreshRecipeIngredients()
        {
            RecipeBook rb = RecipeBook.Instance;
            if (rb == null || rb.AllRecipes == null) return;
            // IsRecipeUnlocked is true for every base recipe, so only count the special ones you've found
            var known = new List<RecipeData>();
            foreach (RecipeData r in rb.AllRecipes)
                if (rb.IsRecipeSpecialAndUnlocked(r)) known.Add(r);
            // keyed by name so a different save with the same number of cards still rebuilds
            string key = string.Join(", ", known.ConvertAll(r => r.name));
            if (key != knownRecipes)
            {
                knownRecipes = key;
                recipeIngredients.Clear();
                foreach (RecipeData r in known)
                {
                    BlueprintData bp = r.DishBlueprint;
                    if (bp == null || bp.m_RequiredGear == null) continue;
                    foreach (BlueprintData.RequiredGearItem req in bp.m_RequiredGear)
                        if (req != null && req.m_Item != null) recipeIngredients.Add(Il2Cpp.Utils.SanitizePrefabName(req.m_Item.name));
                }
            }
        }

        private static bool Good(System.Func<IFoodEffect.EffectType, IFoodEffect.Effect> getEffect)
        {
            for (int t = (int)IFoodEffect.EffectType.MaxCondition; t <= (int)IFoodEffect.EffectType.Headache; t++)
                if (getEffect((IFoodEffect.EffectType)t) == IFoodEffect.Effect.Benefit) return true;
            return false;
        }

        private static Rank RankOf(GearItem gi, SmartEatSettings s)
        {
            FoodItem f = gi.m_FoodItem;
            Rank r = new Rank
            {
                satchel = s.satchelFirst && gi.m_IsInSatchel ? 0 : 1,
                preferred = s.usePreferred ? PreferredFoods.Rank(gi) : 0,
                opened = s.openedFirst && f.m_Opened ? 0 : 1,
            };
            switch (s.pickOrder)
            {
                case PickOrder.LowestCondition: r.order = gi.GetNormalizedCondition(); break;
                case PickOrder.HighestCondition: r.order = -gi.GetNormalizedCondition(); break;
                case PickOrder.FewestCalories: r.order = f.m_CaloriesRemaining; break;
                case PickOrder.WorstCaloriesPerWeight:
                    // m_CaloriesRemaining is per unit but GetItemWeightKG is the whole stack, so use one unit's weight
                    float kg = gi.GetSingleItemWeightKG(false).ToQuantity(1f);
                    r.order = kg > 0f ? f.m_CaloriesRemaining / kg : float.MaxValue;
                    break;
            }
            return r;
        }
    }
}
