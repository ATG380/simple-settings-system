namespace Eql.Domain.Common.Settings
{
    public abstract class FloatSetting : BaseRangeSetting<float> 
    {
        public override float MinValue => float.MinValue;
        public override float MaxValue => float.MaxValue;
    }
}