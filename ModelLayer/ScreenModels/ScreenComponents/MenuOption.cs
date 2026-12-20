namespace CLISheets.ModelLayer.ScreenModels.ScreenComponents
{
    public class MenuOption
    {
        public int OptionNumber;
        public string Label;
        public Action OnSelectAction;
        public MenuOption(int optionNumber, string label, Action onSelectAction)
        {
            OptionNumber = optionNumber;
            Label = label;
            OnSelectAction = onSelectAction;
        }
    }
}