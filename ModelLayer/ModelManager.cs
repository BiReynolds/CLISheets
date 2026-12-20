using CLISheets.ControlLayer;
using CLISheets.ViewCommands;
using CLISheets.Services;
using CLISheets.Core;
using CLISheets.Enums;
using CLISheets.Core.SheetBufferTypes;
using CLISheets.ModelLayer.ScreenModels;
using CLISheets.ModelCommands;
using CLISheets.ControlLayer.Enums;

namespace CLISheets.ModelLayer
{
    public class ModelManager
    {
        readonly int MaxBufferRows = 20; // will later read this from a config
        readonly int MaxBufferColumns = 20; // will later read this from a config
        readonly ServiceManager ServiceManager = new();
        public event EventHandler<ViewCommandBase>? UpdateViewEvent;
        public ScreenModelBase CurrentScreen;
        List<ISheetBuffer> LoadedSheetBuffers = new();
        public ModelManager()
        {
            CurrentScreen = new StartupMenuModel(this);
        }

        public void HandleCommand(object? sender, ModelCommandBase command)
        {
            if (command.CommandType == ModelCommandType.USER_INPUT)
            {
                Console.WriteLine(command);
            }
            else
            {
                CurrentScreen.HandleCommand(sender, command);
            }
        }

        public void LoadNewSheetBufferFromFile(string fileName, SheetBufferType sheetBufferType)
        {
            ITSVService tsvService = ServiceManager.GetTSVService();
            if (tsvService.ReadBufferContentFromEntireFile(fileName, out string[][] rawContent, out string failureInfo))
            {
                ISheetBuffer sheetBuffer = GetSheetBuffer(rawContent, sheetBufferType);
                LoadedSheetBuffers.Add(sheetBuffer);
                SheetBufferScreenModel model = new(fileName, sheetBuffer);
                ShowBufferScreenCommand showBufferCommand = new(model);
                UpdateViewEvent?.Invoke(this, showBufferCommand);
            }
            else
            {
                // TODO: Send failureInfo to ViewManager to be rendered
            }
        }

        ISheetBuffer GetSheetBuffer(string[][] rawContent, SheetBufferType sheetBufferType)
        {
            ISheetBuffer result;
            switch (sheetBufferType)
            {
                case SheetBufferType.StringSheetBuffer:
                    result = new StringSheetBuffer(MaxBufferRows, MaxBufferColumns);
                    break;
                case SheetBufferType.IntSheetBuffer:
                    result = new IntSheetBuffer(MaxBufferRows, MaxBufferColumns);
                    break;
                default:
                    throw new Exception($"SheetBufferType of {sheetBufferType} is not yet supported by GetEmptySheetBuffer");
            }
            result.SetBufferContent(rawContent);
            return result;
        }
    }
}