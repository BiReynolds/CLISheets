namespace CLISheets.Core
{
    public static class SheetReader
    {
        public static int MaxReadBufferSize = 1024;
        public static void ChangeMaxBufferSize(int newBufferSize)
        {
            MaxReadBufferSize = newBufferSize;
        }
    }
}