using Eql.Common.Services.Settings;
using Eql.Common.Services.Settings.UI;
using UnityEngine;

namespace Eql.Domain.Common.Settings.UI.Binders
{
    /// <summary>
    /// Биндер для кнопок с командами
    /// </summary>
    public class ButtonCommandBinder : BaseSettingBinder<ButtonItem, VoidValue>
    {
        private CommandSetting m_CommandSetting;
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoRegister()
        {
            BinderRegistry.Register(new ButtonCommandBinder());
            Debug.Log("[Binders] Registered EqlButtonBinder");
        }
        
        protected override void SetupUI()
        {
            m_CommandSetting = setting as CommandSetting;
            
            if(m_CommandSetting == null) return;
            
            if (uiElement.ButtonText != null)
                uiElement.ButtonText.text = m_CommandSetting.DisplayText;
        }


        public override bool CanBind(ISetting setting, ISettingUIElement uiElement)
        {
            return setting is CommandSetting && base.CanBind(setting, uiElement);
        }

        protected override void UpdateUI(VoidValue value)
        {
            if (uiElement.Button != null)
                uiElement.Button.interactable = m_CommandSetting.CanExecute;
        }

        protected override void SubscribeToUI()
        {
            if (uiElement.Button != null)
                uiElement.Button.onClick.AddListener(OnButtonClicked);
        }

        private void OnButtonClicked()
        {
            if(!m_CommandSetting.CanExecute) return;
            Debug.Log($"[Binder] Executed {m_CommandSetting.Key}");
            m_CommandSetting.Execute();
            UpdateUI(setting.DefaultValue);
        }

        protected override void UnsubscribeFromUI()
        {
            if (uiElement.Button != null)
                uiElement.Button.onClick.RemoveListener(OnButtonClicked);
        }
    }
}