using CLISheets.ControlLayer.Enums;

namespace CLISheets.ModelCommands
{
    public abstract class ModelCommandBase
    {
        public ModelCommandType CommandType;
        public ModelCommandBase(ModelCommandType commandType)
        {
            CommandType = commandType;
        }
    }
}