namespace CLISheets.Core.SheetBufferTypes
{
    public class IntSheetBuffer : SheetBuffer<int?>
    {
        public int MaxCellValue;

        public IntSheetBuffer(int maxBufferRows, int maxBufferColumns, int maxCellValue) : base(maxBufferRows, maxBufferColumns)
        {
            MaxCellValue = maxCellValue;
        }

        public IntSheetBuffer(int?[][] bufferContent, int maxBufferRows, int maxBufferColumns, int maxCellValue) : base(bufferContent, maxBufferRows, maxBufferColumns)
        {
            MaxCellValue = maxCellValue;
        }

        public static IntSheetBuffer GetMinimalBlankBufferBySize(int numRows, int numCols, int maxCellValue)
        {
            int?[][] bufferContent = new int?[numRows][];
            for (int row = 0; row < numRows; row++)
            {
                int?[] rowContent = Enumerable.Repeat<int?>(null, numCols).ToArray();
                bufferContent[row] = rowContent;
            }
            IntSheetBuffer result = new(bufferContent, numRows, numCols, maxCellValue);
            return result;
        }

        public static IntSheetBuffer GetMinimalFilledBufferBySize(int fillValue, int numRows, int numCols, int maxCellValue)
        {
            IntSheetBuffer result = new(numRows, numCols, maxCellValue);
            int?[][] bufferContent = new int?[numRows][];
            for (int row = 0; row < numRows; row++)
            {
                int?[] rowContent = Enumerable.Repeat<int?>(fillValue, numCols).ToArray();
                bufferContent[row] = rowContent;
            }
            result.SetBufferContent(bufferContent);
            return result;
        }
    }
}