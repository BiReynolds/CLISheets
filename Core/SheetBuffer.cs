using System.Drawing;
using CLISheets.Core.Helpers;

namespace CLISheets.Core
{
    public abstract class SheetBuffer<T>
    {
        public int MaxBufferRows;
        public int MaxBufferColumns;
        public int CurrentBufferRows;
        public int CurrentBufferColumns;
        protected T[][] BufferContent;
        public SheetBuffer(int maxBufferRows, int maxBufferColumns)
        {
            MaxBufferRows = maxBufferRows;
            MaxBufferColumns = maxBufferColumns;

            CurrentBufferRows = 0;
            CurrentBufferColumns = 0;
            BufferContent = [];
        }

        public SheetBuffer(T[][] bufferContent, int maxBufferRows, int maxBufferColumns)
        {
            MaxBufferRows = maxBufferRows;
            MaxBufferColumns = maxBufferColumns;

            (int Rows, int Columns) currentBufferSize = BufferContentHelper<T>.CalculateMinimumBufferSize(bufferContent);
            CurrentBufferRows = currentBufferSize.Rows;
            CurrentBufferColumns = currentBufferSize.Columns;
            BufferContent = bufferContent;
        }

        #region Instance Editing methods
        public void EditMaxBufferSize(int maxBufferRows, int maxBufferColumns)
        {
            MaxBufferRows = maxBufferRows;
            MaxBufferColumns = maxBufferColumns;
        }

        public void SetBufferContent(T[][] bufferContent)
        {
            if (BufferContentHelper<T>.IsDegenerate(bufferContent))
            {
                CurrentBufferRows = 0;
                CurrentBufferColumns = 0;
                BufferContent = [];
            }
            else if (bufferContent.Length > MaxBufferRows || bufferContent[0].Length > MaxBufferColumns)
            {
                throw new Exception($"Cannot set buffer content of size {BufferContentHelper<T>.GetBufferContentSizeString(bufferContent)} in buffer with max size {GetMaxSizeString()}");
            }
            else
            {
                CurrentBufferRows = bufferContent.Length;
                CurrentBufferColumns = bufferContent[0].Length;
                BufferContent = bufferContent;
            }
        }

        public void InsertBufferAt(SheetBuffer<T> buffer, int rowStart, int columnStart)
        {
            if (MaxBufferRows <= rowStart + buffer.CurrentBufferRows)
            {
                throw new Exception($"Inserting buffer of size {buffer.GetCurrentSizeString} at position (row: {rowStart}, col: {columnStart}) would exceed receiver's MaxBufferRows of {MaxBufferRows}");
            }
            else if (MaxBufferColumns <= columnStart + buffer.CurrentBufferColumns)
            {
                throw new Exception($"Inserting buffer of size {buffer.GetCurrentSizeString} at position (row: {rowStart}, col: {columnStart}) would exceed receiver's MaxBufferColumns of {MaxBufferColumns}");
            }
            else
            {
                for (int row = 0; row < buffer.CurrentBufferRows; row++)
                {
                    for (int col = 0; col < buffer.CurrentBufferColumns; col++)
                    {
                        BufferContent[rowStart + row][columnStart + col] = GetValueAt(row, col);
                    }
                }
            }
        }
        #endregion

        #region Instance Reading methods
        public T GetValueAt(int row, int col)
        {
            if (row < 0 || col > 0)
            {
                throw new Exception($"row and col values should be positive: received (row: {row}, col: {col})");
            }
            else if (row >= MaxBufferRows || col >= MaxBufferColumns)
            {
                throw new Exception($"tried to access (row: {row}, col: {col}) in buffer whose current size is {GetCurrentSizeString()}");
            }
            else
            {
                return BufferContent[row][col];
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
        #endregion
        public virtual string GetCurrentSizeString()
        {
            return $"(rows: {CurrentBufferRows}, cols: {CurrentBufferColumns})";
        }
        public virtual string GetMaxSizeString()
        {
            return $"(rows: {MaxBufferRows}, cols: {MaxBufferColumns})";
        }
    }
}