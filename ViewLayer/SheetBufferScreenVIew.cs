using CLISheets.Core;
using CLISheets.ModelLayer.ScreenModels;
using CLISheets.ViewCommands;

namespace CLISheets.ViewLayer.SheetBufferViews
{
    public class SheetBufferScreenView : IView
    {
        int MaxCellWidth;
        int MinCellWidth;
        string FormatString = "";
        SheetBufferScreenModel Model;
        public SheetBufferScreenView(SheetBufferScreenModel model)
        {
            Model = model;
        }
        public void HandleCommand(ViewCommandBase viewCommand)
        {
            Console.WriteLine("blah");
        }

        public void Render(int numRows, int numCols)
        {
            Console.Write(Model.Title);
            RenderAt(0, 0, numRows, numCols);
        }

        public void RenderAt(int startRow, int startCol, int numRows, int numCols)
        {
            (int Rows, int Cols) bufferSize = Model.Buffer.GetCurrentBufferSize();
            string[][] stringValues = new string[bufferSize.Rows][];
            for (int row = 0; row < bufferSize.Rows; row++)
            {
                for (int col = 0; col < bufferSize.Cols; col++)
                {
                    stringValues[row][col] = Model.Buffer.GetValueAt(row, col, FormatString);
                }
            }
            int cellWidth = GetUniformCellWidth(stringValues, bufferSize.Rows, bufferSize.Cols);
            
            for (int row = 0; row < bufferSize.Rows; row++)
            {
                if (row == numRows)
                {
                    Console.WriteLine(new string('v', numCols));
                    break;
                }
                Console.WriteLine(new string('-', numCols));
                string rowString = "|";
                for (int col = 0; col < bufferSize.Cols; col++)
                {
                    rowString += "|" + GetCellContentString(stringValues[row][col], cellWidth);
                    if (rowString.Length >= numCols - 1)
                    {
                        rowString = rowString[..(rowString.Length - 3)] + ">>";
                        break;
                    }
                }
                rowString += "|";
                Console.WriteLine(rowString);
            }
            Console.WriteLine(new string('-', numCols));
        }

        string GetCellContentString(string rawContent, int cellWidth)
        {
            if (rawContent.Length < cellWidth)
            {
                return rawContent[..(cellWidth - 2)] + ">>";
            }
            else
            {
                return new string(' ', cellWidth - rawContent.Length) + rawContent;
            }
        }

        int GetUniformCellWidth(string[][] stringValues, int stringValueRows, int stringValueCols)
        {
            int maxCellWidth = 0;
            for (int row = 0; row < stringValueRows; row++)
            {
                for (int col = 0; col < stringValueCols; col++)
                {
                    if (stringValues.Length > maxCellWidth)
                    {
                        maxCellWidth = stringValues.Length;
                    }
                }
            }
            return Math.Clamp(maxCellWidth, MinCellWidth, MaxCellWidth);
        }
    }
}