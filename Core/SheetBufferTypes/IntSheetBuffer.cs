namespace CLISheets.Core.SheetBufferTypes
{
    public class IntSheetBuffer : SheetBuffer<int?>
    {
        public int MaxCellValue;

        public IntSheetBuffer(int maxBufferRows, int maxBufferColumns, int maxCellValue) : base(maxBufferRows, maxBufferColumns)
        {
            MaxCellValue = maxCellValue;
        }

        public static IntSheetBuffer GetMinimalBlankBufferBySize(int numRows, int numCols, int maxCellValue)
        {
            IntSheetBuffer result = new(numRows, numCols, maxCellValue);
            int?[][] bufferContent = new int?[numRows][];
            for (int row = 0; row < numRows; row++)
            {
                int?[] rowContent = Enumerable.Repeat<int?>(null, numCols).ToArray();
                bufferContent[row] = rowContent;
            }
            result.SetBufferContent(bufferContent);
            return result;
        }

        public static IntSheetBuffer GetMinimalFilledBufferBySize(int value, int numRows, int numCols, int maxCellValue)
        {
            IntSheetBuffer result = new(numRows, numCols, maxCellValue);
            int?[][] bufferContent = new int?[numRows][];
            for (int row = 0; row < numRows; row++)
            {
                int?[] rowContent = Enumerable.Repeat<int?>(value, numCols).ToArray();
                bufferContent[row] = rowContent;
            }
            result.SetBufferContent(bufferContent);
            return result;
        }
    }
}