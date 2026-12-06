namespace CLISheets.Core.Helpers
{
    public static class BufferContentHelper<T>
    {
        public static string GetBufferContentSizeString(T?[][] bufferContent)
        {
            (int Rows, int Columns) sizeTuple = CalculateMinimumBufferSize(bufferContent);
            return $"(rows: {sizeTuple.Rows}, cols: {sizeTuple.Columns})";
        }
        public static (int Rows, int Columns) CalculateMinimumBufferSize(T?[][] bufferContent)
        {
            if (IsDegenerate(bufferContent))
            {
                return (0, 0);
            }
            else
            {
                int maxNumColumns = 0;
                for (int row = 0; row < bufferContent.Length; row++)
                {
                    if (bufferContent[row].Length > maxNumColumns)
                    {
                        maxNumColumns = bufferContent[row].Length;
                    }
                }
                return (bufferContent.Length, maxNumColumns);
            }
        }

        public static bool IsDegenerate(T?[][] bufferContent)
        {
            if (bufferContent.Length == 0 || bufferContent[0].Length == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}