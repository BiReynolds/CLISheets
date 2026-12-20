using CLISheets.Enums;

namespace CLISheets.ViewCommands
{
    public abstract class ViewCommandBase
    {
        public ViewCommandType CommandType;
        public ViewCommandBase(ViewCommandType commandType)
        {
            CommandType = commandType;
        }
    }
}