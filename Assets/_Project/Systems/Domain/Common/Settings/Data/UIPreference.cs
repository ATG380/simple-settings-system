namespace Eql.Domain.Common.Settings
{
    /// <summary>
    /// Предпочитаемый тип UI элемента для настройки
    /// </summary>
    public enum UIPreference : byte
    {
        Auto, // Автоматический выбор
        SliderStepper, // Слайдер
        Dropdown, // Выпадающий список
        ToggleGroup, // 
        CheckboxGroup, // 
        InputField, // Поле ввода
        Button, // Кнопка 
    }
}