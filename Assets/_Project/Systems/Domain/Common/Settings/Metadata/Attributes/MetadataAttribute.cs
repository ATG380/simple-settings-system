using System;

namespace Eql.Domain.Common.Settings
{
    /// <summary>
    /// Атрибут с метаданными настроек
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public class MetadataAttribute : Attribute
    {
        public readonly Metadata Metadata;

        /// <summary>
        /// Метаданные насткройки
        /// </summary>
        /// <param name="displayName">Название для отображения пользователю</param>
        /// <param name="displayDescription">Описание для отображения пользователю (опционально)</param>
        /// <param name="category">Категория в которую входит настройка</param>
        /// <param name="subCategory">Подкатегория в которую входит настройка (опционально)</param>
        /// <param name="uiPreference">Предпочтение отображения (опционально)</param>
        /// <param name="order">Порядок отображения (опционально)</param>
        /// <param name="isVisible">Видима ли настройка пользователю (опционально)</param>
        /// <param name="isSavable">Является ли настройка сохраняемой между сессиями (опционально)</param>
        public MetadataAttribute(string displayName, string displayDescription = "",
            SettingCategory category = SettingCategory.General, string subCategory = "",
            UIPreference uiPreference = UIPreference.Auto,
            int order = 0, bool isVisible = true, bool isSavable = true)
        {
            Metadata = new Metadata(displayName, displayDescription, category, subCategory, uiPreference, order, isVisible, isSavable);
        }
        public MetadataAttribute(Metadata metadata) => Metadata = metadata;

    }
}