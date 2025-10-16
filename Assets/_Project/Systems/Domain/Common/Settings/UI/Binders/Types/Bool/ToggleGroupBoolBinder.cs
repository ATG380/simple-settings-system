using UnityEngine;

namespace Eql.Domain.Common.Settings.UI.Binders
{
    /// <summary>
    /// Биндер для bool настроек с toggle
    /// </summary>
    public class ToggleGroupBoolBinder : BaseSettingBinder<ToggleGroupItem, bool>
    {
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoRegister()
        {
            BinderRegistry.Register(new ToggleGroupBoolBinder());
            Debug.Log("[Binders] Registered ToggleBoolBinder");
        }
        
        protected override void SetupUI()
        {
            if (uiElement.Group != null)
            {
                //TODO: fix it
                uiElement.Group.SetValues(new[] { "Off", "On" });
                uiElement.Group.SetValueWithoutNotify(setting.Value ? 1 : 0);
            }
        }
        
        protected override void UpdateUI(bool value)
        {
            if (uiElement.Group != null)
                uiElement.Group.SetValueWithoutNotify(value ? 1 : 0);
        }
        
        protected override void SubscribeToUI()
        {
            if (uiElement.Group != null)
                uiElement.Group.onValueChanged.AddListener(OnToggleChanged);
        }
        
        protected override void UnsubscribeFromUI()
        {
            if (uiElement.Group != null)
                uiElement.Group.onValueChanged.RemoveListener(OnToggleChanged);
        }
        
        private void OnToggleChanged(int value)
        {
            setting.Value = value == 1;
        }
    }
}