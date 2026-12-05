namespace CLISheets.Core.SheetBufferTypes
{
    public class StringSheetBuffer : SheetBuffer<string>
    {
        public int MaxCellStringLength;
        public StringSheetBuffer(int maxBufferRows, int maxBufferColumns, int maxCellStringLength) : base(maxBufferRows, maxBufferColumns)
        {
            MaxCellStringLength = maxCellStringLength;
        }
        public static StringSheetBuffer GetMinimalBlankBufferBySize(int numRows, int numCols, int maxCellCharLength)
        {
            StringSheetBuffer result = new(numRows, numCols, maxCellCharLength);
            string[][] bufferContent = new string[numRows][];
            for (int row = 0; row < numRows; row++)
            {
                string[] rowContent = Enumerable.Repeat("", numCols).ToArray();
                bufferContent[row] = rowContent;
            }
            result.SetBufferContent(bufferContent);
            return result;
        }
    }
}