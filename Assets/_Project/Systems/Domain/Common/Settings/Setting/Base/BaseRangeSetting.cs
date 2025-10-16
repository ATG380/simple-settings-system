using System;
using Eql.Common.Services.Settings;

namespace Eql.Domain.Common.Settings
{
    /// <summary>
    /// Базовый класс для настроек с диапазоном значений
    /// </summary>
    public abstract class BaseRangeSetting<T> : BaseSetting<T>, IRangeSetting<T> where T : IComparable<T>
    {
        /// <summary>
        /// Минимальное значение
        /// </summary>
        public abstract T MinValue { get; }
        
        /// <summary>
        /// Максимальное значение
        /// </summary>
        public abstract T MaxValue { get; }
        
        public override T Value
        {
            get => base.Value;
            set
            {
                if (value.CompareTo(MinValue) < 0) value = MinValue;
                if (value.CompareTo(MaxValue) > 0) value = MaxValue;
                base.Value = value;
            }
        }
    }
}