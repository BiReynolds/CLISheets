using System.Globalization;
using CLISheets.Core.SheetBufferTypes;

namespace CLISheets.Core
{
    public static class SheetReader
    {
        public static int MaxReadBufferSize = 1024;
        public static void SetMaxBufferSize(int newBufferSize)
        {
            MaxReadBufferSize = newBufferSize;
        }

        #region IntSheetBuffer read methods
        public static IntSheetBuffer ReadIntSheetBufferFromEntireFile(string filePath, int maxBufferRows, int maxBufferColumns, int maxCellValue, bool valueParseFailureAsSuccessWithNullValue = false)
        {
            List<int?[]> resultAsList = new();
            using StreamReader reader = new(filePath);
            string? currLine;
            int numCharsRead = 0;
            while ((currLine = reader.ReadLine()) != null && currLine.Length > 0)
            {
                numCharsRead += currLine.Length;
                if (numCharsRead > MaxReadBufferSize)
                {
                    throw new Exception($"file exceeded MaxReadBufferSize of {MaxReadBufferSize}.  If this was intended, edit the MaxReadBufferSize using SetMaxBufferSize");
                }
                try
                {
                    var newRow = ParseAsIntSheetBufferRow(currLine, valueParseFailureAsSuccessWithNullValue);
                    resultAsList.Add(newRow);
                }
                catch (Exception ex)
                {
                    throw new Exception($"failed to parse line '{currLine}' - received below error.  \n- If you want to interpret invalid values as null, call this method with valueParseFailureAsSuccessWithNullValue = true\n{ex}");
                }
            }
            return new IntSheetBuffer(resultAsList.ToArray(), maxBufferRows, maxBufferColumns, maxCellValue);
        }

        static int?[] ParseAsIntSheetBufferRow(string sheetBufferRowString, bool valueParseFailureAsSuccessWithNullValue) 
        {
            List<int?> resultAsList = new();
            int currIndex = 0;
            string currValueString = "";
            while (currIndex <= sheetBufferRowString.Length)
            {
                if (currIndex == sheetBufferRowString.Length || sheetBufferRowString[currIndex] == '\t')
                {
                    if (TryParseNullableInt(currValueString, out int? newValue, valueParseFailureAsSuccessWithNullValue))
                    {
                        resultAsList.Add(newValue);
                    }
                    else
                    {
                        throw new Exception($"failed to parse value {currValueString} at index {resultAsList.Count} as nullable int.");
                    }
                    currValueString = "";
                }
                else
                {
                    currValueString += sheetBufferRowString[currIndex];
                }
                currIndex++;
            }
            return resultAsList.ToArray();
        }

        static bool TryParseNullableInt(string valueString, out int? value, bool parseFailureAsSuccessWithNullValue)
        {
            if (valueString.Length == 0)
            {
                value = null;
                return true;
            }
            else if (int.TryParse(valueString, null, out int intValue))
            {
                value = intValue;
                return true;
            }
            else
            {
                value = null;
                if (parseFailureAsSuccessWithNullValue)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        #endregion
    }
}