namespace Eql.Domain.Common.Settings
{
    /// <summary>
    /// Специализированные классы для разных типов
    /// </summary>
    public abstract class IntSetting : BaseRangeSetting<int> 
    {
        public override int MinValue => int.MinValue;
        public override int MaxValue => int.MaxValue;
    }
}