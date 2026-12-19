using CLISheets.ViewCommands;

namespace CLISheets.ViewLayer
{
    public interface IView
    {
        public void HandleCommand(ViewCommandBase viewCommand);
        public void Render(int numRows, int numCols);
        public void RenderAt(int startRow, int startCol, int numRows, int numCols);
    }
}