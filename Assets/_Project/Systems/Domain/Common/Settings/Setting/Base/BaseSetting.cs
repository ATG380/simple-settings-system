using System;
using System.Collections.Generic;
using Eql.Common.Services.Settings;
using UnityEngine;
using UnityEngine.Events;

namespace Eql.Domain.Common.Settings
{
    /// <summary>
    /// Базовый класс для всех настроек
    /// </summary>
    public abstract class BaseSetting<T> : ISetting<T>
    {
        /// <summary>
        /// Уникальный ключ настройки
        /// </summary>
        public abstract string Key { get; }
        
        /// <summary>
        /// Значение по умолчанию
        /// </summary>
        public abstract T DefaultValue { get; }
        
        /// <summary>
        /// Тип значения
        /// </summary>
        public Type ValueType => typeof(T);
        
        /// <summary>
        /// Событие изменения значения
        /// </summary>
        public UnityEvent<T> Changed { get; } = new UnityEvent<T>();

        /// <summary>
        /// Метаданные настройки
        /// </summary>
        public Metadata Metadata
        {
            get
            {
                if (m_Metadata == null) 
                    m_Metadata = SettingMeta.GetMetadata(this);
                return m_Metadata;
            }
        }
        
        private T m_Value;
        private bool m_Initialized;
        private Metadata m_Metadata;
        private readonly object m_Lock = new object();

        /// <summary>
        /// Текущее значение настройки
        /// </summary>
        public virtual T Value
        {
            get
            {
                lock (m_Lock)
                {
                    if (!m_Initialized)
                    {
                        m_Value = DefaultValue;
                        m_Initialized = true;
                    }
                    return m_Value;
                }
            }
            set
            {
                lock (m_Lock)
                {
                    if (EqualityComparer<T>.Default.Equals(m_Value, value)) return;
                    
                    var oldValue = m_Value;
                    m_Value = value;
                    
                    try
                    {
                        Changed?.Invoke(value);
                        Debug.Log($"[Settings] {Metadata.DisplayName} changed from {oldValue} to {value}");
                    }
                    catch (Exception e)
                    {
                        Debug.LogError($"[Settings] Failed to save {Key}: {e.Message}");
                        m_Value = oldValue; // Rollback
                    }
                }
            }
        }
        

        /// <summary>
        /// Сбросить на значение по умолчанию
        /// </summary>
        public virtual void Reset()
        {
            Value = DefaultValue;
        }
    }
}