using CLISheets.Core;
using CLISheets.Core.SheetBufferTypes;

namespace CLISheets.TSVService
{
    public static class SheetReader
    {
        public static int MaxReadBufferSize = 1024;
        public static void SetMaxBufferSize(int newBufferSize)
        {
            MaxReadBufferSize = newBufferSize;
        }

        public static string[][] ReadBufferContentFromEntireFile(string filePath)
        {
            List<string[]> resultAsList = new();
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
                    var newRow = ParseStringSheetBufferRow(currLine);
                    resultAsList.Add(newRow);
                }
                catch (Exception ex)
                {
                    throw new Exception($"failed to parse line '{currLine}' - received below error.\n{ex}");
                }
            }
            return resultAsList.ToArray();
        }

        static string[] ParseStringSheetBufferRow(string sheetBufferRowString) 
        {
            List<string> resultAsList = new();
            int currIndex = 0;
            string currValueString = "";
            while (currIndex <= sheetBufferRowString.Length)
            {
                if (currIndex == sheetBufferRowString.Length || sheetBufferRowString[currIndex] == '\t')
                {
                    resultAsList.Add(currValueString);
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
    }
}