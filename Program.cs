using CLISheets.Core;
using CLISheets.Core.SheetBufferTypes;
using CLISheets.TSVService;

namespace CLISheets
{
    public static class Program
    {
        static string TestFilePath = "./output/test.tsv";
        public static void Main()
        {
            IntSheetBuffer bufferToWrite = IntSheetBuffer.GetMinimalFilledBufferBySize(2, 10, 10);
            SheetWriter.WriteBufferToNewFile(TestFilePath, bufferToWrite, "D2");
            Console.WriteLine($"test buffer written successfully");
            string[][] readBufferContent = SheetReader.ReadBufferContentFromEntireFile(TestFilePath);
            IntSheetBuffer readResult = new IntSheetBuffer(10, 10);
            readResult.SetBufferContent(readBufferContent);
            Console.WriteLine($"test buffer read successfully: contents printed below");
            Console.WriteLine(readResult.AsTSVString());
            Console.WriteLine(readResult.GetCurrentBufferSize().ToString());
        }
    }
}