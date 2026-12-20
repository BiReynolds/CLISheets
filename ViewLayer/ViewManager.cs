using CLISheets.ViewCommands;
using CLISheets.ViewLayer.SheetBufferViews;

namespace CLISheets.ViewLayer
{
    public class ViewManager
    {
        public int TerminalRows = Console.BufferHeight;
        public int TerminalCols = Console.BufferWidth;
        public IView CurrentView;
        public ViewManager(IView startupView)
        {
            CurrentView = startupView;
        }
        public void HandleCommand(object? sender, ViewCommandBase command)
        {
            if (command.CommandType == Enums.ViewCommandType.SHOW_SHEET_BUFFER)
            {
                var showSheetBufferCommand = (ShowBufferScreenCommand)command;
                CurrentView = new SheetBufferScreenView(showSheetBufferCommand.Model);
                Render();
            }
            else
            {
                CurrentView.HandleCommand(command);
            }
        }

        public void Render()
        {
            Console.Clear();
            TerminalRows = Console.BufferHeight;
            TerminalCols = Console.BufferWidth;
            CurrentView.Render(TerminalRows - 1, TerminalCols);
        }
    }
}