using System;
using System.Linq;

namespace Eql.Domain.Common.Settings.UI.Binders
{
    public sealed class ToggleGroupEnumBinder <TEnum> : BaseSettingBinder<ToggleGroupItem, TEnum> where TEnum : Enum
    {
        protected override void SetupUI()
        {
            if (uiElement.Group == null) return;
            
            var names = Enum.GetNames(typeof(TEnum)).ToList();
            uiElement.Group.ClearValues();
            uiElement.Group.SetValues(names);
        }
        
        protected override void UpdateUI(TEnum value)
        {
            if (uiElement.Group != null)
            {
                int index = Convert.ToInt32(value);
                uiElement.Group.SetValueWithoutNotify(index);
            }
        }
        
        protected override void SubscribeToUI()
        {
            if (uiElement.Group != null)
                uiElement.Group.onValueChanged.AddListener(GroupChanged);
        }
        
        protected override void UnsubscribeFromUI()
        {
            if (uiElement.Group != null)
                uiElement.Group.onValueChanged.RemoveListener(GroupChanged);
        }
        
        private void GroupChanged(int index)
        {
            setting.Value = (TEnum)Enum.ToObject(typeof(TEnum), index);
        }
    }
}