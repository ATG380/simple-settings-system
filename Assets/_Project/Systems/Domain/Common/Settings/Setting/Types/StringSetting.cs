namespace Eql.Domain.Common.Settings
{
    public abstract class StringSetting : BaseSetting<string> 
    {
        public override string DefaultValue => string.Empty;
    }
}