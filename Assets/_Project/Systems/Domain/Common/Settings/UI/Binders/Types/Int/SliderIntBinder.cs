using Eql.Common.Services.Settings;
using UnityEngine;

namespace Eql.Domain.Common.Settings.UI.Binders
{
    /// <summary>
    /// Биндер для int настроек со слайдером
    /// </summary>
    public class SliderIntBinder : BaseSettingBinder<SliderItem, int>
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoRegister()
        {
            BinderRegistry.Register(new SliderIntBinder());
            Debug.Log("[Binders] Registered SliderIntBinder");
        }
        
        protected override void SetupUI()
        {
            if (uiElement.Slider == null) return;
            
            // Настраиваем слайдер
            if (setting is IRangeSetting<int> rangeSetting)
            {
                uiElement.Slider.minValue = rangeSetting.MinValue;
                uiElement.Slider.maxValue = rangeSetting.MaxValue;
            }
            else
            {
                uiElement.Slider.minValue = 0;
                uiElement.Slider.maxValue = 100;
            }
            
            uiElement.Slider.wholeNumbers = true;
        }
        
        protected override void UpdateUI(int value)
        {
            if (uiElement.Slider != null)
                uiElement.Slider.SetValueWithoutNotify(value);
        }
        
        protected override void SubscribeToUI()
        {
            if (uiElement.Slider != null)
                uiElement.Slider.onValueChanged.AddListener(OnSliderChanged);
        }
        
        protected override void UnsubscribeFromUI()
        {
            if (uiElement.Slider != null)
                uiElement.Slider.onValueChanged.RemoveListener(OnSliderChanged);
        }
        
        private void OnSliderChanged(float value)
        {
            setting.Value = Mathf.RoundToInt(value);
        }
    }
}