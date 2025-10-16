using Eql.Common.Services.Settings;
using Eql.Common.Services.Settings.UI;
using Eql.Common.Services.Settings.UI.Binders;
using UnityEngine;

namespace Eql.Domain.Common.Settings.UI.Binders
{
    /// <summary>
    /// Базовый generic биндер
    /// </summary>
    public abstract class BaseSettingBinder<TUIElement, TValue> : ISettingBinder where TUIElement : class, ISettingUIElement
    {
        public virtual int Priority => 100;
        
        protected TUIElement uiElement;
        protected ISetting<TValue> setting;
        
        public virtual bool CanBind(ISetting setting, ISettingUIElement uiElement)
        {
            return setting is ISetting<TValue> && uiElement is TUIElement;
        }
        
        public void Bind(ISetting setting, ISettingUIElement baseUIElement)
        {
            this.setting = setting as ISetting<TValue>;
            uiElement = baseUIElement as TUIElement;
            
            if (this.setting == null || uiElement == null)
            {
                Debug.LogError("[Binder] Type mismatch in binding");
                return;
            }
            
            SetupUI();
            UpdateUI(this.setting.Value);
            
            this.setting.Changed.AddListener(OnSettingChanged);
            SubscribeToUI();
            
            Debug.Log($"[Binder] Bound {this.setting.Key} to {GetType().Name}");
        }
        
        public virtual void Unbind()
        {
            if (setting != null)
            {
                setting.Changed.RemoveListener(OnSettingChanged);
                UnsubscribeFromUI();
            }
            
            setting = null;
            uiElement = null;
        }
        
        /// <summary>
        /// Вызывается при изменении настройки
        /// </summary>
        private void OnSettingChanged(TValue value)
        {
            UpdateUI(value);
        }
        
        /// <summary>
        /// Настроить UI элемент (установить min/max и т.д.)
        /// </summary>
        protected abstract void SetupUI();
        
        /// <summary>
        /// Обновить UI элемент новым значением
        /// </summary>
        protected abstract void UpdateUI(TValue value);
        
        /// <summary>
        /// Подписаться на изменения UI элемента
        /// </summary>
        protected abstract void SubscribeToUI();
        
        /// <summary>
        /// Отписаться от изменений UI элемента
        /// </summary>
        protected abstract void UnsubscribeFromUI();
    }
}