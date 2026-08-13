using System;
using System.Collections.Generic;
using System.Windows.Forms;
using WindowsGenerator.CustomControls;
using MaterialSkin;
using MaterialSkin.Controls;
using TaskEngine.Views;

namespace WindowsGenerator.Views.Tabs
{
    public class TaskChooseTabPage: IdentifiedTabPage, ITaskChooseView
    {
        private readonly TaskChooseInlineListControl _taskList;
        private readonly Label _exampleTextLabel;
        private readonly Label _exampleTitleTextLabel;

        private readonly PercentTableLayoutPanel _table = new PercentTableLayoutPanel();

        public event Action<string> SelectedItemChanged = s => { };
        public event Action<string, bool> ItemFlagChanged = (s, b) => { };
        public event Action<string, string, int> ChoiceIndexChanged = (s, v, i) => { };
        public event Action SelectAllClicked = () => { };
        public event Action DeselectAllClicked = () => { };

        private const string _exampleText = "Пример задания";

        public TaskChooseTabPage() : base(ViewIds.TaskChoose)
        {
            _table.AddRow(50);
            _table.AddRow(50);
            _table.AddColumn(100);

            var topTable = _table.AddTable(0, 0);
            topTable.AddColumn(60);
            topTable.AddColumn(40);
            topTable.AddRow(100);

            var chooseCard = topTable.AddCard(0, 0);
            var chooseInner = new PercentTableLayoutPanel { Dock = DockStyle.Fill };
            chooseCard.Controls.Add(chooseInner);
            chooseInner.AddRow(8);
            chooseInner.AddRow(92);
            chooseInner.AddColumn(100);
            chooseInner.AddLabel(0, 0, MaterialSkinManager.fontType.H6, "Выбор задания", true);
            _taskList = new TaskChooseInlineListControl();
            chooseInner.AddControl(_taskList, 0, 1);

            var managementCard = topTable.AddCard(1, 0);
            var managementTable = new PercentTableLayoutPanel { Dock = DockStyle.Fill };
            managementCard.Controls.Add(managementTable);
            managementTable.AddRow(10);
            managementTable.AddRow(45);
            managementTable.AddRow(45);
            managementTable.AddColumn(100);
            managementTable.AddLabel(0, 0, MaterialSkinManager.fontType.H6, @"Управление", true);

            var selectAllButton = managementTable.AddButton(0, 1, "Выбрать все");
            selectAllButton.Click += (sender, args) => SelectAllClicked();

            var deselectAllButton = managementTable.AddButton(0, 2, "Снять все");
            deselectAllButton.Click += (sender, args) => DeselectAllClicked();

            var exampleTaskCard = _table.AddCard(0, 1);
            var exampleTable = new PercentTableLayoutPanel { Dock = DockStyle.Fill };
            exampleTaskCard.Controls.Add(exampleTable);
            exampleTable.AddRow(15);
            exampleTable.AddRow(85);
            exampleTable.AddColumn(100);
            _exampleTitleTextLabel = exampleTable.AddLabel(0, 0, MaterialSkinManager.fontType.H6, _exampleText, true);
            _exampleTextLabel = exampleTable.AddLabel(0, 1, MaterialSkinManager.fontType.Body1);

            Controls.Add(_table);

            _taskList.TaskSelected += id => SelectedItemChanged(id);
            _taskList.TaskCheckedChanged += (id, isChecked) => ItemFlagChanged(id, isChecked);
            _taskList.ChoiceIndexChanged += (id, valueId, index) => ChoiceIndexChanged(id, valueId, index);
        }

        public void SetTaskRows(IEnumerable<TaskInlineRowModel> rows)
        {
            _taskList.SetRows(rows);
        }

        public void SelectTask(string id)
        {
            _taskList.SelectTask(id);
        }

        public void SelectAll()
        {
            foreach (var id in _taskList.TaskIds)
                _taskList.SetTaskChecked(id, true);
        }

        public void DeselectAll()
        {
            foreach (var id in _taskList.TaskIds)
                _taskList.SetTaskChecked(id, false);
        }

        public void SetExampleText(string name, string example)
        {
            _exampleTitleTextLabel.Text = $@"{_exampleText} - «{name}»";
            _exampleTextLabel.Text = example;
        }
    }
}
