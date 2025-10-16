namespace Eql.Domain.Common.Settings.Demo
{
    /// <summary>
    /// Качество графики
    /// </summary>
    public enum GraphicsQuality : byte
    {
        Low,
        Medium,
        High,
        Ultra,
        Custom
    }
    
    /// <summary>
    /// Настройка качества графики
    /// </summary>
    [Metadata( "Graphics Quality", "Select the overall graphics quality preset", SettingCategory.Graphics, "Quality", UIPreference.Dropdown, 1 )]
    public sealed class GraphicsQualitySetting : EnumSetting<GraphicsQuality>
    {
        public override string Key => "graphics.quality";
        public override GraphicsQuality DefaultValue => GraphicsQuality.High;
    }
    
    /// <summary>
    /// Настройка полноэкранного режима
    /// </summary>
    [Metadata( "Fullscreen Mode", "Enable fullscreen mode", SettingCategory.Graphics, "Display", UIPreference.ToggleGroup, 2)]
    public sealed class FullscreenSetting : BoolSetting
    {
        public override string Key => "graphics.fullscreen";
        public override bool DefaultValue => true;
    }
    
    /// <summary>
    /// Настройка вертикальной синхронизации
    /// </summary>
    [Metadata( "V-Sync", "Enable vertical synchronization", SettingCategory.Graphics, "Display", UIPreference.ToggleGroup, 3 )]
    public sealed class VSyncSetting : BoolSetting
    {
        public override string Key => "graphics.vsync";
        public override bool DefaultValue => true;
    }
    
    /// <summary>
    /// Настройка разрешения экрана (индекс в списке доступных разрешений)
    /// </summary>
    [Metadata( "Resolution", "Select screen resolution", SettingCategory.Graphics, "Display", UIPreference.Dropdown, 1)]
    public sealed class ResolutionSetting : IntSetting
    {
        public override string Key => "graphics.resolution_index";
        public override int DefaultValue => 0; // Индекс в списке разрешений
        public override int MinValue => 0;
        public override int MaxValue => 20; // Примерное количество разрешений
    }
    
    /// <summary>
    /// Настройка сглаживания
    /// </summary>
    [Metadata( "Anti-Aliasing", "Set anti-aliasing quality", SettingCategory.Graphics, "Quality", UIPreference.Dropdown, 10 )]
    public sealed class AntiAliasingSetting : IntSetting
    {
        public override string Key => "graphics.antialiasing";
        public override int DefaultValue => 2;
        public override int MinValue => 0;
        public override int MaxValue => 4;
    }
}
