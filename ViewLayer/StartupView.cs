using CLISheets.ViewCommands;

namespace CLISheets.ViewLayer
{
    public class StartupView : IView
    {
        public void HandleCommand(ViewCommandBase viewCommand)
        {
            
        }

        public void Render(int numRows, int numCols)
        {
            Console.WriteLine("startup screen");
            for (int i = 0; i < numRows - 1; i++)
            {
                Console.WriteLine();
            }
        }

        public void RenderAt(int startRow, int startCol, int numRows, int numCols)
        {
            throw new NotImplementedException();
        }
    }
}