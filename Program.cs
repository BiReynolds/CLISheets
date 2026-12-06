using CLISheets.Core;
using CLISheets.Core.SheetBufferTypes;

namespace CLISheets
{
    public static class Program
    {
        static string TestFilePath = "./output/test.tsv";
        public static void Main()
        {
            IntSheetBuffer bufferToWrite = IntSheetBuffer.GetMinimalFilledBufferBySize(1, 10, 10, 100);
            SheetWriter.WriteBufferToNewFile(TestFilePath, bufferToWrite, "D2");
            Console.WriteLine($"test buffer written successfully");
            IntSheetBuffer readBuffer = SheetReader.ReadIntSheetBufferFromEntireFile(TestFilePath, 10, 10, 100);
            Console.WriteLine($"test buffer read successfully: contents printed below");
            Console.WriteLine(readBuffer.AsTSVString());
            Console.WriteLine(readBuffer.GetCurrentSizeString());
        }
    }
}