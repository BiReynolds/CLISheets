namespace CLISheets.Core
{
    public class SheetWriter
    {
        public static int MaxWriteBufferSize;
        public static void EditMaxBufferSize(int newbufferSize)
        {
            MaxWriteBufferSize = newbufferSize;
        }

        public static void WriteBuffer<T>(string filePath, SheetBuffer<T> buffer)
        {

        }


    }
}