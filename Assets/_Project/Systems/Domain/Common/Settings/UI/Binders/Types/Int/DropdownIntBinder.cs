using System.Linq;
using Eql.Common.Services.Settings;
using UnityEngine;

namespace Eql.Domain.Common.Settings.UI.Binders
{
    /// <summary>
    /// Биндер для int настроек с dropdown (например, для пресетов)
    /// </summary>
    public class DropdownIntBinder : BaseSettingBinder<DropdonwItem, int>
    {
        private string[] m_Options;

        public DropdownIntBinder()
        {
            m_Options = null;
        }

        public DropdownIntBinder(string[] options = null)
        {
            m_Options = options;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoRegister()
        {
            BinderRegistry.Register(new DropdownIntBinder());
            Debug.Log("[Binders] Registered DropdownIntBinder");
        }

        protected override void SetupUI()
        {
            if (uiElement.Dropdown == null) return;

            // Если есть кастомные опции
            if (m_Options != null && m_Options.Length > 0)
            {
                uiElement.Dropdown.ClearOptions();
                uiElement.Dropdown.AddOptions(m_Options.ToList());
            }
            else if (setting is IRangeSetting<int> rangeSetting)
            {
                // Генерируем опции из диапазона
                var options = Enumerable.Range(rangeSetting.MinValue,
                        rangeSetting.MaxValue - rangeSetting.MinValue + 1)
                    .Select(i => i.ToString())
                    .ToList();

                uiElement.Dropdown.ClearOptions();
                uiElement.Dropdown.AddOptions(options);
            }
        }

        protected override void UpdateUI(int value)
        {
            if (uiElement.Dropdown != null)
            {
                if (setting is IRangeSetting<int> rangeSetting)
                {
                    int index = value - rangeSetting.MinValue;
                    uiElement.Dropdown.SetValueWithoutNotify(index);
                }
                else
                {
                    uiElement.Dropdown.SetValueWithoutNotify(value);
                }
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
            if (setting is IRangeSetting<int> rangeSetting)
            {
                setting.Value = rangeSetting.MinValue + index;
            }
            else
            {
                setting.Value = index;
            }
        }
    }
}