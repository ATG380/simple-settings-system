namespace Eql.Domain.Common.Settings
{
    public abstract class CommandSetting : VoidSetting
    {
        public abstract string DisplayText { get; }
        public abstract bool CanExecute { get; }
        public abstract void Execute();
    }
}