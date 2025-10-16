using System;
using System.Collections.Generic;
using System.Linq;
using Eql.Common.Services.Settings;
using UnityEngine;

namespace Eql.Domain.Common.Settings
{
    /// <summary>
    /// Вспомогательный класс для работы с метаданными
    /// </summary>
    public static class SettingMeta
    { 
        private static readonly Dictionary<string, Metadata> m_CachedMeta = new();
        
        public static Metadata GetMetadata(ISetting setting)
        {
            if(setting == null)
            {
                Debug.LogError("Failed to get metadata. argument 'setting' is null");
                return null;
            }
            
            if(m_CachedMeta.TryGetValue(setting.Key, out var metadata)) return metadata;
            
            if (!TryGetOrDefaultMetadata(setting, out var metaData)) return null;
            return m_CachedMeta[setting.Key] = metaData;
        }

        
        
        private static bool TryGetOrDefaultMetadata(ISetting setting, out Metadata metaData)
        {
            metaData = default;
            if (setting == null)
            {
                Debug.LogError("Failed to get metadata or default. argument 'setting' is null");
                return false;
            }
            
            try
            {
                var attribute = setting
                    .GetType()
                    .GetCustomAttributes(typeof(MetadataAttribute), true)
                    .FirstOrDefault() as MetadataAttribute;

                // fallback
                metaData = attribute?.Metadata ?? new Metadata(setting.Key);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[Settings] Failed to get metadata or default for setting {setting.Key}, error: {e}");
                return false;
            }
        }
    }
}