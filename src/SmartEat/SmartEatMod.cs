using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace SmartEat
{
    public class SmartEatMod : MelonMod
    {
        public override void OnInitializeMelon()
        {
            Settings.OnLoad();
        }

        public override void OnUpdate()
        {
            KeyCode key = Settings.settings.eatKey;
            if (key == KeyCode.None) return;
            if (GameManager.IsMainMenuActive() || !GameManager.HasPlayerObject() || InputManager.instance == null) return;

            // a focused text box (Crafting Search, Mod Settings fields and search) owns the keyboard
            if (UIInput.selection != null) return;
            if (!InputManager.GetKeyDown(InputManager.m_CurrentContext, key)) return;

            // inventory, map, journal, crafting, pause, and other overlay panels
            if (InterfaceManager.IsOverlayActiveImmediate() || InterfaceManager.IsPanelLoadingEnabledOrLoading()) return;
            if (CinematicManager.s_IsCutsceneActive) return;

            PlayerManager pm = GameManager.GetPlayerManagerComponent();
            if (pm.IsInPlacementMode() || GameManager.GetHungerComponent().IsEatingInProgress()) return;

            GearItem food = FoodPicker.Pick(out string reason);
            if (food == null)
            {
                GameAudioManager.PlayGUIError();
                Report("NOTHING TO EAT");
                return;
            }
            Report(food.DisplayName.ToUpperInvariant() + " (" + food.GetRoundedCondition() + "%, " + Mathf.RoundToInt(food.m_FoodItem.m_CaloriesRemaining) + " CAL)" + (reason != null ? " - " + reason : ""));
            pm.UseInventoryItem(food, false);
        }

        private void Report(string text)
        {
            LoggerInstance.Msg(text);
            // ignoreOverlayActive so the eating progress panel doesn't hold the message back
            if (Settings.settings.showPicked) HUDMessage.AddMessage("SMART EAT: " + text, false, true);
        }
    }
}
