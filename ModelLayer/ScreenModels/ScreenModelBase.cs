using CLISheets.ModelCommands;

namespace CLISheets.ModelLayer.ScreenModels
{
    public abstract class ScreenModelBase
    {
        public string Title;
        public ScreenModelBase(string title)
        {
            Title = title;
        }

        public abstract void HandleCommand(object? sender, ModelCommandBase command);
    }
}