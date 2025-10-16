using Eql.Common.Services.Settings;
using UnityEngine;

namespace Eql.Domain.Common.Settings.UI.Binders
{
    /// <summary>
    /// Биндер для float настроек со слайдером
    /// </summary>
    public class SliderFloatBinder : BaseSettingBinder<SliderItem, float>
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoRegister()
        {
            BinderRegistry.Register(new SliderFloatBinder());
            Debug.Log("[Binders] Registered SliderFloatBinder");
        }
        
        protected override void SetupUI()
        {
            if (uiElement.Slider == null) return;
            
            // Настраиваем слайдер
            if (setting is IRangeSetting<float> rangeSetting)
            {
                uiElement.Slider.minValue = rangeSetting.MinValue;
                uiElement.Slider.maxValue = rangeSetting.MaxValue;
            }
            else
            {
                uiElement.Slider.minValue = 0f;
                uiElement.Slider.maxValue = 1f;
            }
            
            uiElement.Slider.wholeNumbers = false;
        }
        
        protected override void UpdateUI(float value)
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
            setting.Value = value;
        }
    }
}