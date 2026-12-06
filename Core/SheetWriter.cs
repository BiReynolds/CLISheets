using CLISheets.Core.SheetBufferTypes;

namespace CLISheets.Core
{
    public static class SheetWriter
    {
        static int MaxWriteBufferSize = 1024;
        public static void SetMaxBufferSize(int newbufferSize)
        {
            MaxWriteBufferSize = newbufferSize;
        }

        public static void WriteBufferToNewFile<T>(string filePath, SheetBuffer<T> buffer, string formatString = "")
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