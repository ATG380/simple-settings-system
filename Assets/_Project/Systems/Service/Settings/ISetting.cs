using System;
using UnityEngine.Events;

namespace Eql.Common.Services.Settings
{
    /// <summary>
    /// Базовый интерфейс для всех настроек
    /// </summary>
    public interface ISetting
    {
        /// <summary>
        /// Уникальный ключ настройки
        /// </summary>
        string Key { get; }
        
        /// <summary>
        /// Тип значения настройки
        /// </summary>
        Type ValueType { get; }
    }
    
    
    /// <summary>
    /// Generic интерфейс для типизированных настроек
    /// </summary>
    public interface ISetting<T> : ISetting
    {
        /// <summary>
        /// Текущее значение настройки
        /// </summary>
        T Value { get; set; }
        
        /// <summary>
        /// Значение по умолчанию
        /// </summary>
        T DefaultValue { get; }
        
        /// <summary>
        /// Событие изменения значения
        /// </summary>
        UnityEvent<T> Changed { get; }
    }
    
    
    /// <summary>
    /// Интерфейс для настроек с диапазоном значений
    /// </summary>
    public interface IRangeSetting<T> : ISetting<T> where T : IComparable<T>
    {
        /// <summary>
        /// Минимальное значение
        /// </summary>
        T MinValue { get; }
        
        /// <summary>
        /// Максимальное значение
        /// </summary>
        T MaxValue { get; }
    }

}
