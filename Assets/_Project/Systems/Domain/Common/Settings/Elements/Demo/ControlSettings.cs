namespace Eql.Domain.Common.Settings.Demo
{
    /// <summary>
    /// Настройка чувствительности мыши
    /// </summary>
    [Metadata( "Mouse Sensitivity", "Adjust mouse sensitivity", SettingCategory.Control, "Mouse", UIPreference.SliderStepper, 1 )]
    public sealed class MouseSensitivitySetting : FloatSetting
    {
        public override string Key => "controls.mouse_sensitivity";
        public override float DefaultValue => 1.0f;
        public override float MinValue => 0.1f;
        public override float MaxValue => 3.0f;
    }
    
    /// <summary>
    /// Настройка инверсии оси Y
    /// </summary>
    [Metadata( "Invert Y-Axis", "Invert vertical mouse movement", SettingCategory.Control, "Mouse", UIPreference.ToggleGroup, 2 )]
    public sealed class InvertYAxisSetting : BoolSetting
    {
        public override string Key => "controls.invert_y";
        public override bool DefaultValue => false;
    }
    
    /// <summary>
    /// Настройка чувствительности прицеливания
    /// </summary>
    [Metadata( "ADS Sensitivity", "Sensitivity when aiming down sights", SettingCategory.Control, "Mouse", UIPreference.SliderStepper, 3 )]
    public sealed class ADSSensitivitySetting : FloatSetting
    {
        public override string Key => "controls.ads_sensitivity";
        public override float DefaultValue => 0.5f;
        public override float MinValue => 0.1f;
        public override float MaxValue => 2.0f;
    }
    
    /// <summary>
    /// Настройка автобега
    /// </summary>
    [Metadata( "Auto Sprint", "Enable automatic sprinting", SettingCategory.Control, "Movement", UIPreference.ToggleGroup, 10 )]
    public sealed class AutoSprintSetting : BoolSetting
    {
        public override string Key => "controls.auto_sprint";
        public override bool DefaultValue => false;
    }
    
    /// <summary>
    /// Настройка удержания для присеста
    /// </summary>
    [Metadata("Hold to Crouch","Hold button to crouch instead of toggle",SettingCategory.Control,"Movement",UIPreference.ToggleGroup,11)]
    public sealed class HoldToCrouchSetting : BoolSetting
    {
        public override string Key => "controls.hold_crouch";
        public override bool DefaultValue => false;
    }
}