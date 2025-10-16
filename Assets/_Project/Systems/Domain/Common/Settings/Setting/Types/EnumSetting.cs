using System;

namespace Eql.Domain.Common.Settings
{
    public abstract class EnumSetting<TEnum> : BaseSetting<TEnum> where TEnum : Enum { }
}