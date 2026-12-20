using CLISheets.ControlLayer;
using CLISheets.ModelLayer;
using CLISheets.ModelLayer.ScreenModels;
using CLISheets.ViewLayer;

namespace CLISheets
{
    public static class Program
    {
        static string TestFilePath = "./output/test.tsv";
        public static void Main()
        {
            Run();
        }

        public static void Run()
        {
            CLISheetsController controller = new();

            ModelManager modelManager = new();
            controller.UpdateModelEvent += modelManager.HandleCommand;

            ViewManager viewManager = new(new StartupMenuView((StartupMenuModel)modelManager.CurrentScreen));
            modelManager.UpdateViewEvent += viewManager.HandleCommand;
            viewManager.Render();
            while (controller.IsRunning)
            {
                controller.ReadNextCommand();
            }
        }
    }
}