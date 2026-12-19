using CLISheets.ViewCommands;

namespace CLISheets.ViewLayer
{
    public class ViewManager
    {
        public int TerminalRows = Console.BufferHeight;
        public int TerminalCols = Console.BufferWidth;
        public IView CurrentView;
        public ViewManager()
        {
            CurrentView = new StartupView();
        }
        public void HandleCommand(ViewCommandBase command)
        {
            CurrentView.HandleCommand(command);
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