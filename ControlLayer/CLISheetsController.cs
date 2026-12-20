using CLISheets.ControlLayer.Enums;
using CLISheets.ModelCommands;

namespace CLISheets.ControlLayer
{
    public class CLISheetsController
    {
        public event EventHandler<ModelCommandBase>? UpdateModelEvent;
        public bool IsRunning = true;
        public bool IsInMenu = true;
        ControlMode CurrentControlMode;
        string CurrentInputBuffer = "";
        public CLISheetsController()
        {
            CurrentControlMode = ControlMode.MENU;
        }

        public void ReadNextCommand()
        {
            ConsoleKeyInfo lastKey = Console.ReadKey(true);
            ModelCommandBase? readCommand = null;
            switch (CurrentControlMode)
            {
                case ControlMode.MENU:
                    readCommand = GetMenuModeCommand(lastKey);
                    break;
                case ControlMode.EDIT:
                    readCommand = GetEditModeCommand(lastKey);
                    break;
                case ControlMode.INSERT:
                    readCommand = GetInsertModeCommand(lastKey);
                    break;
                case ControlMode.VISUAL:
                    readCommand = GetVisualModeCommand(lastKey);
                    break;
                case ControlMode.COMMAND:
                    readCommand = GetCommandModeCommand(lastKey);
                    break;
            }
            if (readCommand != null)
            {
                UpdateModelEvent?.Invoke(this, readCommand);
            }
        }

        ModelCommandBase? GetMenuModeCommand(ConsoleKeyInfo lastKey)
        {
            if (lastKey.Key == ConsoleKey.Enter)
            {
                ModelCommandBase command = new MenuSelectionCommand(int.Parse(CurrentInputBuffer));
                ClearCurrentInputBuffer();
                return command;
            }
            else if (lastKey.KeyChar == ':')
            {
                UpdateCurrentInputBuffer(lastKey);
                CurrentControlMode = ControlMode.COMMAND;
                return null;
            }
            else if (char.IsNumber(lastKey.KeyChar))
            {
                UpdateCurrentInputBuffer(lastKey);
                return null;
            }
            else
            {
                // TODO: Make user aware that only numeric inputs can be provided, unless they press ':' to enter command mode
                return null;
            }
        }

        ModelCommandBase? GetEditModeCommand(ConsoleKeyInfo lastKey)
        {
            throw new NotFiniteNumberException();
        }

        ModelCommandBase? GetInsertModeCommand(ConsoleKeyInfo lastKey)
        {
            throw new NotImplementedException();
        }

        ModelCommandBase? GetVisualModeCommand(ConsoleKeyInfo lastKey)
        {
            throw new NotImplementedException();
        }

        ModelCommandBase? GetCommandModeCommand(ConsoleKeyInfo lastKey)
        {
            switch (lastKey.Key)
            {
                case ConsoleKey.Enter:
                    ClearCurrentInputBuffer();
                    EscapeCurrentMode();
                    return null;
                case ConsoleKey.Escape:
                    ClearCurrentInputBuffer();
                    EscapeCurrentMode();
                    return null;
                default:
                    UpdateCurrentInputBuffer(lastKey);
                    if (CurrentInputBuffer.Length == 0)
                    {
                        EscapeCurrentMode();
                    }
                    return null;
            }
        }

        void UpdateCurrentInputBuffer(ConsoleKeyInfo lastKeyInfo)
        {
            if (lastKeyInfo.Key == ConsoleKey.Backspace)
            {
                if (CurrentInputBuffer.Length > 0)
                {
                    CurrentInputBuffer = CurrentInputBuffer[..^1];
                    Console.Write("\b \b");
                }
            }
            else
            {
                CurrentInputBuffer += lastKeyInfo.KeyChar;
                Console.Write(lastKeyInfo.KeyChar);
            }
        }

        void ClearCurrentInputBuffer()
        {
            string backspaceString = new('\b', CurrentInputBuffer.Length);
            string spaceString = new(' ', CurrentInputBuffer.Length);
            Console.Write(backspaceString + spaceString + backspaceString);
            CurrentInputBuffer = "";
        }

        void EscapeCurrentMode()
        {
            if (IsInMenu)
            {
                CurrentControlMode = ControlMode.MENU;
            }
            else
            {
                CurrentControlMode = ControlMode.EDIT;
            }
        }
    }
}