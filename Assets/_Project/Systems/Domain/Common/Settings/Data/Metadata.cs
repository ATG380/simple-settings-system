namespace Eql.Domain.Common.Settings
{
    public class Metadata
    {
        /// <summary>
        /// Отображаемое имя настройки (поддерживает локализацию через ключ)
        /// </summary>
        public string DisplayName { get; }

        /// <summary>
        /// Описание настройки (поддерживает локализацию через ключ)
        /// </summary>
        public string DisplayDescription { get; }

        /// <summary>
        /// Категория настройки
        /// </summary>
        public SettingCategory Category { get; }

        /// <summary>
        /// Подкатегория (для группировки внутри категории)
        /// </summary>
        public string SubCategory { get; } = string.Empty;

        /// <summary>
        /// Предпочитаемый тип UI элемента
        /// </summary>
        public UIPreference UIPreference { get; }

        /// <summary>
        /// Порядок отображения (меньше = выше)
        /// </summary>
        public int Order { get; }

        /// <summary>
        /// Видимость в UI
        /// </summary>
        public bool IsVisible { get; }
        
        /// <summary>
        /// Сохраняемая ли настройка между сессиями
        /// </summary>
        public bool IsSavable { get; }
        
        public Metadata(string displayName, string displayDescription = "", 
            SettingCategory category = SettingCategory.General, string subCategory = "",
            UIPreference uiPreference = UIPreference.Auto,
            int order = 0, bool isVisible = true, bool isSavable = true)
        {
            DisplayName = displayName;
            DisplayDescription = displayDescription;
            Category = category;
            SubCategory = subCategory;
            UIPreference = uiPreference;
            Order = order;
            IsVisible = isVisible;
            IsSavable = isSavable;
        }
    }
}