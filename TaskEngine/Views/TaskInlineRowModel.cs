using System.Collections.Generic;

namespace TaskEngine.Views
{
    public class TaskInlineRowModel
    {
        public string Id { get; set; }
        public IReadOnlyList<InlineChoiceModel> Choices { get; set; }
    }

    public class InlineChoiceModel
    {
        public string ValueId { get; set; }
        public string Caption { get; set; }
        public string[] Options { get; set; }
        public int SelectedIndex { get; set; }
    }
}
