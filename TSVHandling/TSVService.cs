using CLISheets.Services;

namespace CLISheets.TSVHandling
{
    public class TSVService : ITSVService
    {
        int MaxWriteBufferSize;
        int MaxReadBufferSize;
        SheetReader Reader = new();
        SheetWriter Writer = new();
        public void SetMaxReadBufferSize(int readBufferSize)
        {
            Reader.SetMaxBufferSize(readBufferSize);
        }

        public void SetMaxWriteBufferSize(int writeBufferSize)
        {
            Writer.SetMaxBufferSize(writeBufferSize);
        }

        public bool ReadBufferContentFromEntireFile(string fileName, out string[][] buffer, out string failureInfo)
        {
            if (!File.Exists(fileName))
            {
                buffer = [];
                failureInfo = $"No file exists at path {fileName}";
                return false;
            }
            try
            {
                buffer = Reader.ReadBufferContentFromEntireFile(fileName);
                failureInfo = "";
                return true;
            }
            catch (Exception ex)
            {
                buffer = [];
                failureInfo = $"Failed to read file at {fileName} due to exception: {ex.Message}";
                return false;
            }
        }

        public bool WriteBufferToFile(string targetFileName, string[][] buffer, out string failureInfo)
        {
            if (!File.Exists(targetFileName))
            {
                failureInfo = $"No file exists at path {targetFileName}";
                return false;
            }
            try
            {
                Writer.WriteBufferToNewFile(targetFileName, buffer);
                failureInfo = "";
                return true;
            }
            catch (Exception ex)
            {
                failureInfo = $"Failed to load file at {targetFileName} due to exception: {ex.Message}";
                return false;
            }
        }
    }
}