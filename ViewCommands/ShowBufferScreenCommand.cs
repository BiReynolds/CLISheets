using CLISheets.Core;
using CLISheets.Enums;
using CLISheets.ModelLayer.ScreenModels;

namespace CLISheets.ViewCommands
{
    public class ShowBufferScreenCommand : ViewCommandBase
    {
        public SheetBufferScreenModel Model;
        public ShowBufferScreenCommand(SheetBufferScreenModel model) : base(ViewCommandType.SHOW_SHEET_BUFFER)
        {
            Model = model;
        }
    }
}