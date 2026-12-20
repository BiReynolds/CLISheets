namespace CLISheets.Services
{
    public interface ITSVService
    {
        public void SetMaxReadBufferSize(int readBufferSize);
        public void SetMaxWriteBufferSize(int writeBufferSize);
        public bool ReadBufferContentFromEntireFile(string fileName, out string[][] buffer, out string failureInfo);
        public bool WriteBufferToFile(string targetFileName, string[][] buffer, out string failureInfo);
    }
}