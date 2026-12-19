using CLISheets.ControlLayer;
using CLISheets.ViewCommands;

namespace CLISheets.ModelLayer
{
    public class ModelManager
    {
        public event EventHandler<ViewCommandBase>? UpdateViewEvent;
        (int Row, int Column) ActiveCell;
        public void HandleCommand(ModelCommandBase command)
        {
            
        }
    }
}