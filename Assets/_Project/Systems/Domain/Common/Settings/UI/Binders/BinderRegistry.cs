using System;
using System.Linq;
using System.Collections.Generic;
using Eql.Common.Services.Settings;
using Eql.Common.Services.Settings.UI;
using Eql.Common.Services.Settings.UI.Binders;
using UnityEngine;

namespace Eql.Domain.Common.Settings.UI.Binders
{
    /// <summary>
    /// Реестр всех биндеров в системе
    /// </summary>
    public static class BinderRegistry
    {
        private static readonly List<ISettingBinder> m_Binders = new List<ISettingBinder>();
        private static readonly object m_Lock = new object();
        
        /// <summary>
        /// Зарегистрировать биндер
        /// </summary>
        public static void Register(ISettingBinder binder)
        {
            if (binder == null)
            {
                Debug.LogError("[BinderRegistry] Cannot register null binder");
                return;
            }
            
            lock (m_Lock)
            {
                // Проверяем, нет ли уже такого биндера
                var existingBinder = m_Binders.FirstOrDefault(b => b.GetType() == binder.GetType());
                if (existingBinder != null)
                {
                    Debug.LogWarning($"[BinderRegistry] Binder {binder.GetType().Name} already registered");
                    return;
                }
                
                m_Binders.Add(binder);
                
                // Сортируем по приоритету (больший приоритет первый)
                m_Binders.Sort((a, b) => b.Priority.CompareTo(a.Priority));
                
                Debug.Log($"[BinderRegistry] Registered {binder.GetType().Name} with priority {binder.Priority}");
            }
        }
        
        /// <summary>
        /// Найти подходящий биндер для настройки и UI элемента
        /// </summary>
        public static ISettingBinder FindBinder(ISetting setting, ISettingUIElement uiElement)
        {
            lock (m_Lock)
            {
                foreach (var binder in m_Binders)
                {
                    if (binder.CanBind(setting, uiElement))
                    {
                        Debug.Log($"[BinderRegistry] Found {binder.GetType().Name} for {setting.Key}");
                        var newInstance = Activator.CreateInstance(binder.GetType()) as ISettingBinder;
                        return newInstance;
                    }
                }
            }
            
            Debug.LogWarning($"[BinderRegistry] No binder found for {setting.Key} with UI type {uiElement.GetType().Name}");
            return null;
        }
        
        /// <summary>
        /// Получить все зарегистрированные биндеры
        /// </summary>
        public static IReadOnlyList<ISettingBinder> GetAll()
        {
            lock (m_Lock)
            {
                return m_Binders.ToList();
            }
        }
        
        /// <summary>
        /// Очистить реестр (для тестов)
        /// </summary>
        public static void Clear()
        {
            lock (m_Lock)
            {
                m_Binders.Clear();
                Debug.Log("[BinderRegistry] Cleared all binders");
            }
        }
    }
}