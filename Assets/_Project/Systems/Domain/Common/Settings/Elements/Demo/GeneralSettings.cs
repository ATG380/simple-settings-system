namespace Eql.Domain.Common.Settings.Demo
{
    /// <summary>
    /// Уровень сложности
    /// </summary>
    public enum DifficultyLevel : byte
    {
        Easy,
        Normal,
        Hard,
        Extreme
    }
    
    /// <summary>
    /// Настройка имени игрока
    /// </summary>
    [Metadata("Player Name", "Your in-game name", 
        SettingCategory.General, "Profile", UIPreference.InputField, 1)]
    public sealed class PlayerNameSetting : StringSetting
    {
        public override string Key => "general.player_name";
        private readonly string m_DefaultValue = $"Player_{UnityEngine.Random.Range(1, 10000)}";
        public override string DefaultValue => m_DefaultValue;
    }
    
    /// <summary>
    /// Настройка сложности игры
    /// </summary>
    [Metadata( "Difficulty", "Select game difficulty", SettingCategory.Gameplay, "", UIPreference.ToggleGroup, 1 )]
    public sealed class DifficultySetting : EnumSetting<DifficultyLevel>
    {
        public override string Key => "gameplay.difficulty";
        public override DifficultyLevel DefaultValue => DifficultyLevel.Normal;
    }
    
    /// <summary>
    /// Настройка автосохранения
    /// </summary>
    [Metadata("Auto-Save","Enable automatic saving",SettingCategory.Gameplay,"Saving",UIPreference.ToggleGroup,10)]
    public sealed class AutoSaveSetting : BoolSetting
    {
        public override string Key => "gameplay.autosave";
        public override bool DefaultValue => true;
    }
    
    /// <summary>
    /// Интервал автосохранения (в минутах)
    /// </summary>
    [Metadata( "Auto-Save Interval", "Time between auto-saves (minutes)", SettingCategory.Gameplay, "Saving", UIPreference.SliderStepper, 11 )]
    public sealed class AutoSaveIntervalSetting : IntSetting
    {
        public override string Key => "gameplay.autosave_interval";
        public override int DefaultValue => 5;
        public override int MinValue => 1;
        public override int MaxValue => 30;
    }
    
    /// <summary>
    /// Настройка показа FPS
    /// </summary>
    [Metadata( "Show FPS", "Display frames per second", SettingCategory.General, "Debug", UIPreference.ToggleGroup, 100 )]
    public sealed class ShowFPSSetting : BoolSetting
    {
        public override string Key => "general.show_fps";
        public override bool DefaultValue => false;
    }
    
    /// <summary>
    /// Настройка показа подсказок
    /// </summary>
    [Metadata( "Show Hints", "Display helpful hints during gameplay", SettingCategory.Gameplay, "", UIPreference.ToggleGroup, 20 )]
    public sealed class ShowHintsSetting : BoolSetting
    {
        public override string Key => "gameplay.show_hints";
        public override bool DefaultValue => true;
    }
}
