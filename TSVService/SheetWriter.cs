using CLISheets.Core;

namespace CLISheets.TSVService
{
    public static class SheetWriter
    {
        static int MaxWriteBufferSize = 1024;
        public static void SetMaxBufferSize(int newbufferSize)
        {
            MaxWriteBufferSize = newbufferSize;
        }

        public static void WriteBufferToNewFile(string filePath, ISheetBuffer buffer, string formatString = "")
        {
            string rawContent = buffer.AsTSVString(formatString);
            if (rawContent.Length > MaxWriteBufferSize)
            {
                throw new Exception($"Buffer content produced a string of length {rawContent.Length}, but MaxWriteBufferSize = {MaxWriteBufferSize}");
            }
            using StreamWriter writer = new StreamWriter(filePath);
            writer.Write(rawContent);
        }
    }
}