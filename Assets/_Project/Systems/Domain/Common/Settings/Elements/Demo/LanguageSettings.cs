namespace Eql.Domain.Common.Settings.Demo
{
    /// <summary>
    /// Доступные языки
    /// </summary>
    public enum Language : byte
    {
        English,
        Russian,
        German,
        French,
        Spanish,
        Italian,
        Portuguese,
        Turkish,
        Chinese,
        Japanese,
        Korean
    }
    
    /// <summary>
    /// Настройка языка интерфейса
    /// </summary>
    [Metadata("Interface Language","Select the language for UI",SettingCategory.Language,"",UIPreference.CheckboxGroup,1)]
    public sealed class InterfaceLanguageSetting : EnumSetting<Language>
    {
        public override string Key => "language.interface";
        public override Language DefaultValue => Language.English;
    }
    
    /// <summary>
    /// Настройка языка субтитров
    /// </summary>
    [Metadata( "Subtitle Language", "Select the language for subtitles", SettingCategory.Language, "", UIPreference.Dropdown, 2 )]
    public sealed class SubtitleLanguageSetting : EnumSetting<Language>
    {
        public override string Key => "language.subtitles";
        public override Language DefaultValue => Language.English;
    }
    
    /// <summary>
    /// Настройка включения субтитров
    /// </summary>
    [Metadata("Enable Subtitles","Show subtitles during gameplay",SettingCategory.Language,"",UIPreference.ToggleGroup,3)]
    public sealed class EnableSubtitlesSetting : BoolSetting
    {
        public override string Key => "language.subtitles_enabled";
        public override bool DefaultValue => true;
    }   
   
    
    /// <summary>
    /// Настройка языка озвучки
    /// </summary>
    [Metadata("Voice Language","Select the language for voice acting",SettingCategory.Language,"",UIPreference.Dropdown,4)]
    public sealed class VoiceLanguageSetting : EnumSetting<Language>
    {
        public override string Key => "language.voice";
        public override Language DefaultValue => Language.English;
    }
}
