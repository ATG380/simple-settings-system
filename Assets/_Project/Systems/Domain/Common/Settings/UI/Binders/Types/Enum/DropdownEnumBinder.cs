using System;
using System.Linq;

namespace Eql.Domain.Common.Settings.UI.Binders
{
    public class DropdownEnumBinder<TEnum> : BaseSettingBinder<DropdonwItem, TEnum> where TEnum : Enum
    {
        protected override void SetupUI()
        {
            if (uiElement.Dropdown == null) return;
            var names = Enum.GetNames(typeof(TEnum)).ToList();
            uiElement.Dropdown.ClearOptions();
            uiElement.Dropdown.AddOptions(names);
        }
        
        protected override void UpdateUI(TEnum value)
        {
            if (uiElement.Dropdown != null)
            {
                int index = Convert.ToInt32(value);
                uiElement.Dropdown.SetValueWithoutNotify(index);
            }
        }
        
        protected override void SubscribeToUI()
        {
            if (uiElement.Dropdown != null)
                uiElement.Dropdown.onValueChanged.AddListener(OnDropdownChanged);
        }
        
        protected override void UnsubscribeFromUI()
        {
            if (uiElement.Dropdown != null)
                uiElement.Dropdown.onValueChanged.RemoveListener(OnDropdownChanged);
        }
        
        private void OnDropdownChanged(int index)
        {
            setting.Value = (TEnum)Enum.ToObject(typeof(TEnum), index);
        }
    }
}