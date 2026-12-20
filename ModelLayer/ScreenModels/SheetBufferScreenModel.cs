using CLISheets.ControlLayer.Enums;
using CLISheets.Core;
using CLISheets.ModelCommands;

namespace CLISheets.ModelLayer.ScreenModels
{
    public class SheetBufferScreenModel : ScreenModelBase
    {
        public string FormatString = "";
        public ISheetBuffer Buffer;
        public SheetBufferScreenModel(string fileName, ISheetBuffer buffer) : base(fileName)
        {
            Buffer = buffer;
        }

        public override void HandleCommand(object? sender, ModelCommandBase command)
        {
            throw new NotImplementedException();
        }
    }
}