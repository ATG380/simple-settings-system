namespace Eql.Domain.Common.Settings
{
    public sealed class VoidValue { }

    public abstract class VoidSetting : BaseSetting<VoidValue>
    {
        public override VoidValue DefaultValue => null;
    }
}