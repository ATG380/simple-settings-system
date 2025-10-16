using TMPro;
using UnityEngine;

namespace Eql.Domain.Common.Settings.UI.Binders
{
    /// <summary>
    /// Биндер для string настроек с input field
    /// </summary>
    public class InputFieldStringBinder : BaseSettingBinder<InputFieldItem, string>
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoRegister()
        {
            BinderRegistry.Register(new InputFieldStringBinder());
            Debug.Log("[Binders] Registered InputFieldStringBinder");
        }
        
        protected override void SetupUI()
        {
            if (uiElement.InputField != null)
            {
                uiElement.InputField.contentType = TMP_InputField.ContentType.Standard;
            }
        }
        
        protected override void UpdateUI(string value)
        {
            if (uiElement.InputField != null)
                uiElement.InputField.SetTextWithoutNotify(value ?? "");
        }
        
        protected override void SubscribeToUI()
        {
            if (uiElement.InputField != null)
                uiElement.InputField.onEndEdit.AddListener(OnInputChanged);
        }
        
        protected override void UnsubscribeFromUI()
        {
            if (uiElement.InputField != null)
                uiElement.InputField.onEndEdit.RemoveListener(OnInputChanged);
        }
        
        private void OnInputChanged(string value)
        {
            setting.Value = value;
        }
    }
}