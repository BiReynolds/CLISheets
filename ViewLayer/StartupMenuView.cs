using CLISheets.ModelLayer.ScreenModels;
using CLISheets.ViewCommands;

namespace CLISheets.ViewLayer
{
    public class StartupMenuView : IView
    {
        StartupMenuModel Model;
        public StartupMenuView(StartupMenuModel model)
        {
            Model = model;
        }
        public void HandleCommand(ViewCommandBase viewCommand)
        {
            
        }

        public void Render(int numRows, int numCols)
        {
            Console.WriteLine(Model.Title);
            Console.WriteLine();
            foreach (var option in Model.Options)
            {
                Console.WriteLine($"{option.OptionNumber}. {option.Label}");
            }
            for (int i = 0; i < numRows - 3; i++)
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