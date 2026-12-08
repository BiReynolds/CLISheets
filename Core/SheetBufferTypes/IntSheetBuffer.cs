using System.Globalization;
using CLISheets.Core.Helpers;

namespace CLISheets.Core.SheetBufferTypes
{
    public class IntSheetBuffer : ISheetBuffer
    {
        private int MaxBufferRows;
        private int MaxBufferColumns;
        private int CurrentBufferRows;
        private int CurrentBufferColumns;
        protected int?[][] BufferContent;
        public IntSheetBuffer(int maxBufferRows, int maxBufferColumns)
        {
            MaxBufferRows = maxBufferRows;
            MaxBufferColumns = maxBufferColumns;

            CurrentBufferRows = 0;
            CurrentBufferColumns = 0;
            BufferContent = [];
        }

        public IntSheetBuffer(int?[][] bufferContent, int maxBufferRows, int maxBufferColumns)
        {
            MaxBufferRows = maxBufferRows;
            MaxBufferColumns = maxBufferColumns;

            (int Rows, int Columns) currentBufferSize = BufferContentHelper<int?>.CalculateMinimumBufferSize(bufferContent);
            CurrentBufferRows = currentBufferSize.Rows;
            CurrentBufferColumns = currentBufferSize.Columns;
            BufferContent = bufferContent;
        }

        public static ISheetBuffer GetMinimalBlankBufferBySize(int numRows, int numCols)
        {
            int?[][] bufferContent = new int?[numRows][];
            for (int row = 0; row < numRows; row++)
            {
                int?[] rowContent = Enumerable.Repeat<int?>(null, numCols).ToArray();
                bufferContent[row] = rowContent;
            }
            IntSheetBuffer result = new(bufferContent, numRows, numCols);
            return result;
        }

        public static IntSheetBuffer GetMinimalFilledBufferBySize(int fillValue, int numRows, int numCols)
        {
            int?[][] bufferContent = new int?[numRows][];
            for (int row = 0; row < numRows; row++)
            {
                int?[] rowContent = Enumerable.Repeat<int?>(fillValue, numCols).ToArray();
                bufferContent[row] = rowContent;
            }
            IntSheetBuffer result = new(bufferContent, numRows, numCols);
            return result;
        }

        public void SetBufferContent(string[][] bufferContent)
        {
            if (BufferContentHelper<string>.IsDegenerate(bufferContent))
            {
                CurrentBufferRows = 0;
                CurrentBufferColumns = 0;
                BufferContent = [];
            }
            else if (bufferContent.Length > MaxBufferRows || bufferContent[0].Length > MaxBufferColumns)
            {
                throw new Exception($"Cannot set buffer content of size {BufferContentHelper<string>.GetBufferContentSizeString(bufferContent)} in buffer with max size {GetMaxBufferSize()}");
            }
            else
            {
                BufferContent = ParseNonEmptyStringBufferAsIntBuffer(bufferContent);
                CurrentBufferRows = bufferContent.Length;
                CurrentBufferColumns = bufferContent[0].Length;
            }
        }


        public void SetBufferContent(int?[][] bufferContent)
        {
            if (BufferContentHelper<int?>.IsDegenerate(bufferContent))
            {
                CurrentBufferRows = 0;
                CurrentBufferColumns = 0;
                BufferContent = [];
            }
            else if (bufferContent.Length > MaxBufferRows || bufferContent[0].Length > MaxBufferColumns)
            {
                throw new Exception($"Cannot set buffer content of size {BufferContentHelper<int?>.GetBufferContentSizeString(bufferContent)} in buffer with max size {GetMaxBufferSize()}");
            }
            else
            {
                CurrentBufferRows = bufferContent.Length;
                CurrentBufferColumns = bufferContent[0].Length;
                BufferContent = bufferContent;
            }

        }

        public string AsTSVString(string formatString = "")
        {
            string result = "";
            for (int row = 0; row < CurrentBufferRows; row++)
            {
                for (int col = 0; col < CurrentBufferColumns; col++)
                {
                    if (BufferContent[row][col] != null)
                    {
                        try
                        {
                            result += string.Format("{0:" + formatString + "}", BufferContent[row][col]);
                        }
                        catch (FormatException ex)
                        {
                            throw new Exception($"Received below exception while trying to format {BufferContent[row][col]} with formatString {formatString}\n{ex}");
                        }
                    }

                    if (col < CurrentBufferColumns - 1)
                    {
                        result += '\t';
                    }
                }

                if (row < CurrentBufferRows - 1)
                {
                    result += '\n';
                }
            }
            return result;
        }

        public void EditMaxBufferSize(int maxBufferRows, int maxBufferColumns)
        {
            MaxBufferRows = maxBufferRows;
            MaxBufferColumns = maxBufferColumns;
        }

        public string GetValueAt(int row, int col, string formatString = "")
        {
            if (row < 0 || col > 0)
            {
                throw new Exception($"row and col values should be positive: received (row: {row}, col: {col})");
            }
            else if (row >= MaxBufferRows || col >= MaxBufferColumns)
            {
                throw new Exception($"tried to access (row: {row}, col: {col}) in buffer whose current size is {GetCurrentBufferSize()}");
            }
            else
            {
                return string.Format("{0:" + formatString + "}", BufferContent[row][col]);
            }
        }

        public int? GetIntValueAt(int row, int col)
        {
            if (row < 0 || col > 0)
            {
                throw new Exception($"row and col values should be positive: received (row: {row}, col: {col})");
            }
            else if (row >= MaxBufferRows || col >= MaxBufferColumns)
            {
                throw new Exception($"tried to access (row: {row}, col: {col}) in buffer whose current size is {GetCurrentBufferSize()}");
            }
            else
            {
                return BufferContent[row][col];
            }

        }

        public void InsertBufferAt(ISheetBuffer buffer, int rowStart, int columnStart)
        {
            throw new NotImplementedException();
        }

        public (int Rows, int Columns) GetCurrentBufferSize()
        {
            return (CurrentBufferRows, CurrentBufferColumns);
        }

        public (int Rows, int Columns) GetMaxBufferSize()
        {
            return (MaxBufferRows, MaxBufferColumns);
        }

        #region private methods
        private int?[][] ParseNonEmptyStringBufferAsIntBuffer(string[][] stringBuffer)
        {
            (int Rows, int Columns) bufferSize = BufferContentHelper<string>.CalculateMinimumBufferSize(stringBuffer);
            int?[][] result = new int?[bufferSize.Rows][];

            try
            {
                for (int row = 0; row < bufferSize.Rows; row++)
                {
                    int?[] newRow = new int?[bufferSize.Columns];
                    for (int col = 0; col < bufferSize.Columns; col++)
                    {
                        newRow[col] = ParseStringBufferCellAsNullableInt(stringBuffer, row, col);
                    }
                    result[row] = newRow;
                }
            }
            catch (Exception e)
            {
                throw new Exception($"Could not parse string buffer due to below error\n{e}");
            }

            return result;
        }

        private int? ParseStringBufferCellAsNullableInt(string[][] stringBuffer, int row, int col)
        {
            if (col < stringBuffer[row].Length)
            {
                if (int.TryParse(stringBuffer[row][col], out int result))
                {
                    return result;
                }
                else
                {
                    throw new Exception($"Could not parse stringValue {stringBuffer[row][col]} at position (row: {row}, col: {col}) as int");
                }
            }
            else
            {
                return null;
            }
        }

        #endregion
    }
}