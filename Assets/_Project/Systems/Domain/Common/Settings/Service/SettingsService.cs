using System;
using System.Collections.Generic;
using System.Linq;
using Eql.Common.Services.Settings;
using UnityEngine;
using Zenject;

namespace Eql.Domain.Common.Settings
{
    /// <summary>
    /// Реестр всех настроек в системе
    /// </summary>
    public sealed class SettingsService : IInitializable
    {
        public IReadOnlyCollection<SettingCategory> Categories => m_Categories.Value;
        
        private bool m_Initialized;
        private readonly DiContainer m_DiContainer;
        private readonly Dictionary<Type, ISetting> m_SettingsByType = new();
        private readonly Dictionary<string, ISetting> m_SettingsByKey = new();
        private readonly Lazy<IReadOnlyCollection<SettingCategory>> m_Categories = new(() => Enum
            .GetValues(typeof(SettingCategory))
            .Cast<SettingCategory>()
            .ToArray());

        
        public SettingsService(DiContainer saveService)
        {
            m_DiContainer = saveService;
        }

        
        void IInitializable.Initialize()
        {
            AutoRegister();
        }
        
        private void AutoRegister()
        {
            if (m_Initialized) return;
            m_Initialized = true;
            
            Debug.Log("[Settings] Starting auto-registration...");
            
            var settingTypes = AppDomain.CurrentDomain
                .GetAssemblies()
                .SelectMany(asm => 
                {
                    try
                    {
                        return asm.GetTypes();
                    }
                    catch (Exception e)
                    {
                        Debug.LogWarning($"[Settings] Failed to load types from {asm.FullName}: {e.Message}");
                        return new Type[0];
                    }
                })
                .Where(t => !t.IsAbstract && 
                            !t.IsInterface &&
                            t.IsClass && 
                            typeof(ISetting).IsAssignableFrom(t));
            
            int count = 0;
            foreach (var type in settingTypes)
            {
                try
                {
                    var instance = (ISetting)Activator.CreateInstance(type);
                    m_DiContainer.Inject(instance);
                    Register(type, instance);
                    count++;
                }
                catch (Exception e)
                {
                    Debug.LogError($"[Settings] Failed to register {type.Name}: {e.Message}");
                }
            }
            
            Debug.Log($"[Settings] Registered {count} settings");
        }
        
        private void Register(Type type, ISetting setting)
        {
            if (m_SettingsByType.ContainsKey(type))
            {
                Debug.LogWarning($"[Settings] Setting {type.Name} already registered");
                return;
            }
            
            if (m_SettingsByKey.ContainsKey(setting.Key))
            {
                Debug.LogWarning($"[Settings] Setting with key '{setting.Key}' already registered");
                return;
            }
            
            m_SettingsByType[type] = setting;
            m_SettingsByKey[setting.Key] = setting;
            
            var metadata = SettingMeta.GetMetadata(setting);
            Debug.Log($"[Settings] Registered: {type.Name} | Key: '{setting.Key}' | Category: {metadata.Category}");
        }
        
        /// <summary>
        /// Получить настройку по типу
        /// </summary>
        public T Get<T>() where T : ISetting
        {
            if (!m_Initialized) AutoRegister();
            
            if (m_SettingsByType.TryGetValue(typeof(T), out var setting))
                return (T)setting;
            
            Debug.LogError($"[Settings] Setting {typeof(T).Name} not found");
            return default;
        }
        
        /// <summary>
        /// Получить настройку по ключу
        /// </summary>
        public ISetting Get(string key)
        {
            if (!m_Initialized) AutoRegister();
            
            if (m_SettingsByKey.TryGetValue(key, out var setting))
                return setting;
            
            Debug.LogError($"[Settings] Setting with key '{key}' not found");
            return null;
        }
        
        /// <summary>
        /// Получить все зарегистрированные настройки
        /// </summary>
        public IEnumerable<ISetting> GetAll()
        {
            if (!m_Initialized) AutoRegister();
            return m_SettingsByType.Values;
        }
        
        /// <summary>
        /// Получить настройки по категории
        /// </summary>
        public IEnumerable<ISetting> GetByCategory(SettingCategory category)
        {
            return GetAll().Where(s => 
            {
                var metadata = SettingMeta.GetMetadata(s);
                return metadata.Category == category;
            });
        }
        
        /// <summary>
        /// Сброс всех настроек на значения по умолчанию
        /// </summary>
        public void ResetAll()
        {
            foreach (var setting in GetAll())
            {
                if (setting is BaseSetting<object> baseSetting)
                {
                    baseSetting.Reset();
                }
            }
            
            Debug.Log("[Settings] All settings reset to defaults");
        }
    }
}