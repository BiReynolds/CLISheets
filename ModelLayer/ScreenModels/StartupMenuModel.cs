using CLISheets.ControlLayer.Enums;
using CLISheets.ModelCommands;
using CLISheets.ModelLayer.ScreenModels.ScreenComponents;

namespace CLISheets.ModelLayer.ScreenModels
{
    public class StartupMenuModel : ScreenModelBase
    {
        ModelManager Manager;
        public List<MenuOption> Options = new();
        public StartupMenuModel(ModelManager manager) : base("CLISheetsHome")
        {
            Manager = manager;
            Options.Add(new MenuOption(1, "Test", TestOptionOnSelect));
        }

        public void TestOptionOnSelect()
        {
            Console.WriteLine("selected");
            Manager.LoadNewSheetBufferFromFile("output\\test.tsv", Enums.SheetBufferType.IntSheetBuffer);
        }

        public override void HandleCommand(object? sender, ModelCommandBase command)
        {
            if (command.CommandType == ModelCommandType.MENU_SELECTION)
            {
                var menuSelectionCommand = command as MenuSelectionCommand;
                if (menuSelectionCommand == null || menuSelectionCommand.SelectionNumber > Options.Count)
                {
                    return;
                }
                else
                {
                    MenuOption chosenOption = Options[menuSelectionCommand.SelectionNumber - 1];
                    chosenOption.OnSelectAction();
                }
            }
        }
    }
}