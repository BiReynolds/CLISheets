namespace CLISheets.Core
{
    public interface ISheetBuffer
    {
        public void EditMaxBufferSize(int maxBufferRows, int maxBufferColumns);
        public abstract static ISheetBuffer GetMinimalBlankBufferBySize(int numRows, int numCols);
        public void SetBufferContent(string[][] bufferContent);
        public void InsertBufferAt(ISheetBuffer buffer, int rowStart, int columnStart);
        public string GetValueAt(int row, int col, string formatString = "");
        public (int Rows, int Columns) GetCurrentBufferSize();
        public (int Rows, int Columns) GetMaxBufferSize();
        public string AsTSVString(string formatString = "");
    }
}