using CLISheets.Core.SheetBufferTypes;

namespace CLISheets
{
    public static class Program
    {
        public static void Main()
        {
            IntSheetBuffer sheetBuffer = IntSheetBuffer.GetMinimalFilledBufferBySize(0, 10, 10, 100);
            Console.WriteLine(sheetBuffer.AsCSVString());
        }
    }
}