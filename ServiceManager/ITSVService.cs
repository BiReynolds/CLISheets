using CLISheets.Core;
using CLISheets.Enums;

namespace CLISheets.ServiceManager
{
    public interface ITSVService
    {
        public string[][] ReadBufferContentFromEntireFile(string fileName);
        public bool WriteBufferToFile(string targetFileName, ISheetBuffer buffer);
    }
}