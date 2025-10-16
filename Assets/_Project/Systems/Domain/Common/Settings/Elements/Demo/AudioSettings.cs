namespace Eql.Domain.Common.Settings.Demo
{
    /// <summary>
    /// Настройка громкости музыки
    /// </summary>
    [Metadata("Music Volume", "Adjust the background music volume", SettingCategory.Audio, "Volume", UIPreference.SliderStepper)]
    public sealed class MusicVolumeSetting : IntSetting
    {
        public override string Key => "audio.music_volume";
        public override int DefaultValue => 50;
        public override int MinValue => 0;
        public override int MaxValue => 100;
    }
    
    
    /// <summary>
    /// Настройка громкости звуковых эффектов
    /// </summary>
    [Metadata( "SFX Volume", "Adjust the sound effects volume", SettingCategory.Audio, "Volume", UIPreference.SliderStepper, 1)]
    public sealed class SFXVolumeSetting : IntSetting
    {
        public override string Key => "audio.sfx_volume";
        public override int DefaultValue => 75;
        public override int MinValue => 0;
        public override int MaxValue => 100;
    }
    
    
    /// <summary>
    /// Настройка мастер-громкости
    /// </summary>
    [Metadata( "Master Volume", "Adjust the overall volume", SettingCategory.Audio, "Volume", UIPreference.SliderStepper, 2)]
    public sealed class MasterVolumeSetting : IntSetting
    {
        public override string Key => "audio.master_volume";
        public override int DefaultValue => 80;
        public override int MinValue => 0;
        public override int MaxValue => 100;
    }
}
