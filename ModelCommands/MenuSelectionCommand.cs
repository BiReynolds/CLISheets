using CLISheets.ControlLayer.Enums;

namespace CLISheets.ModelCommands
{
    public class MenuSelectionCommand : ModelCommandBase
    {
        public int SelectionNumber;
        public MenuSelectionCommand(int selectionNumber) : base(ModelCommandType.MENU_SELECTION)
        {
            SelectionNumber = selectionNumber;
        }
    }
}