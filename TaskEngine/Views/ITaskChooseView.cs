using System;
using System.Collections.Generic;

namespace TaskEngine.Views
{
    public interface ITaskChooseView: IView
    {
        event Action<string> SelectedItemChanged;
        event Action<string, bool> ItemFlagChanged;
        event Action<string, string, int> ChoiceIndexChanged;
        event Action SelectAllClicked;
        event Action DeselectAllClicked;

        void SelectAll();
        void DeselectAll();
        void SetTaskRows(IEnumerable<TaskInlineRowModel> rows);

        void SetExampleText(string name, string example);
        void SelectTask(string id);
    }
}
