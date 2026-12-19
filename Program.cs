using CLISheets.ControlLayer;
using CLISheets.Core;
using CLISheets.Core.SheetBufferTypes;
using CLISheets.ModelLayer;
using CLISheets.TSVService;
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
            ViewManager viewManager = new();
            viewManager.Render();
            while (controller.IsRunning)
            {
                controller.ReadNextCommand();
            }
        }
    }
}