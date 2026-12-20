namespace CLISheets.TSVHandling
{
    public class SheetWriter
    {
        int MaxWriteBufferSize = 1024;
        public void SetMaxBufferSize(int newbufferSize)
        {
            MaxWriteBufferSize = newbufferSize;
        }

        public void WriteBufferToNewFile(string filePath, string[][] buffer, string formatString = "")
        {
            if (buffer.Length > MaxWriteBufferSize)
            {
                throw new Exception($"Buffer content produced a string of length {buffer.Length}, but MaxWriteBufferSize = {MaxWriteBufferSize}");
            }
            using StreamWriter writer = new StreamWriter(filePath);
            writer.Write(buffer);
        }
    }
}