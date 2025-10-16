namespace Eql.Common.Services.Settings.UI.Binders
{
    /// <summary>
    /// Интерфейс для биндера UI элемента с настройкой
    /// </summary>
    public interface ISettingBinder
    {
        /// <summary>
        /// Приоритет биндера (больше = выше приоритет)
        /// </summary>
        int Priority { get; }
        
        /// <summary>
        /// Может ли этот биндер работать с данной настройкой и UI элементом
        /// </summary>
        bool CanBind(ISetting setting, ISettingUIElement uiElement);
        
        /// <summary>
        /// Связать настройку с UI элементом
        /// </summary>
        void Bind(ISetting setting, ISettingUIElement uiElement);
        
        /// <summary>
        /// Отвязать настройку от UI элемента
        /// </summary>
        void Unbind();
    }
}
