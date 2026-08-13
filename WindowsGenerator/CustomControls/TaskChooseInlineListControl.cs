using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;
using TaskEngine.Views;

namespace WindowsGenerator.CustomControls
{
    public class TaskChooseInlineListControl : UserControl
    {
        private const int RowHeight = 54;
        private const int RowGap = 6;
        private const int ChoiceBlockWidth = 94;
        private const int ChoiceBlockGap = 6;

        public event Action<string> TaskSelected = s => { };
        public event Action<string, bool> TaskCheckedChanged = (s, b) => { };
        public event Action<string, string, int> ChoiceIndexChanged = (s, v, i) => { };

        private readonly Panel _scrollHost;
        private readonly FlowLayoutPanel _flow;
        private readonly List<TaskInlineRow> _rows = new List<TaskInlineRow>();
        private string _selectedId;

        public TaskChooseInlineListControl()
        {
            Dock = DockStyle.Fill;
            BackColor = TaskChooseTheme.Surface;

            _scrollHost = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = TaskChooseTheme.Surface
            };

            _flow = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Dock = DockStyle.Top,
                Padding = new Padding(4, 2, 4, 4),
                BackColor = TaskChooseTheme.Surface
            };

            _scrollHost.Controls.Add(_flow);
            Controls.Add(_scrollHost);
            _scrollHost.Resize += (s, e) => UpdateFlowWidth();
        }

        public void SetRows(IEnumerable<TaskInlineRowModel> rows)
        {
            _flow.Controls.Clear();
            _rows.Clear();
            _selectedId = null;

            foreach (var model in rows)
            {
                var row = new TaskInlineRow(model, ChoiceBlockWidth, ChoiceBlockGap, RowHeight);
                row.TaskClicked += id => SelectTask(id);
                row.CheckedChanged += (id, isChecked) => TaskCheckedChanged(id, isChecked);
                row.ChoiceChanged += (id, valueId, index) => ChoiceIndexChanged(id, valueId, index);
                row.Margin = new Padding(0, 0, 0, RowGap);
                _rows.Add(row);
                _flow.Controls.Add(row);
            }

            UpdateFlowWidth();
        }

        private void UpdateFlowWidth()
        {
            int width = Math.Max(240, _scrollHost.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 8);
            _flow.Width = width;
            foreach (var row in _rows)
                row.Width = width - _flow.Padding.Horizontal;
        }

        public void SelectTask(string id)
        {
            if (_selectedId != null)
            {
                var prev = _rows.Find(r => r.TaskId == _selectedId);
                if (prev != null)
                    prev.IsSelected = false;
            }

            _selectedId = id;
            var row = _rows.Find(r => r.TaskId == id);
            if (row != null)
            {
                row.IsSelected = true;
                TaskSelected(id);
            }
        }

        public void SetTaskChecked(string id, bool isChecked)
        {
            var row = _rows.Find(r => r.TaskId == id);
            if (row != null)
                row.IsChecked = isChecked;
        }

        public IEnumerable<string> TaskIds
        {
            get
            {
                foreach (var row in _rows)
                    yield return row.TaskId;
            }
        }

        private static class TaskChooseTheme
        {
            public static bool IsDark =>
                MaterialSkinManager.Instance.Theme == MaterialSkinManager.Themes.DARK;

            public static Color Primary =>
                MaterialSkinManager.Instance.ColorScheme.PrimaryColor;

            public static Color Surface =>
                IsDark ? Color.FromArgb(48, 48, 52) : Color.White;

            public static Color RowNormal =>
                IsDark ? Color.FromArgb(58, 58, 64) : Color.FromArgb(249, 250, 252);

            public static Color RowHover =>
                IsDark ? Color.FromArgb(68, 68, 76) : Color.FromArgb(241, 243, 248);

            public static Color RowSelected =>
                IsDark ? Color.FromArgb(72, 72, 88) : Color.FromArgb(235, 238, 248);

            public static Color Border =>
                IsDark ? Color.FromArgb(88, 88, 96) : Color.FromArgb(216, 220, 228);

            public static Color InputBack =>
                IsDark ? Color.FromArgb(66, 66, 72) : Color.White;

            public static Color InputFore =>
                IsDark ? Color.FromArgb(230, 230, 235) : Color.FromArgb(33, 33, 33);

            public static Color CaptionFore =>
                IsDark ? Color.FromArgb(170, 170, 178) : Color.FromArgb(96, 100, 108);

            public static Color NameFore =>
                IsDark ? Color.FromArgb(230, 230, 235) : Color.FromArgb(33, 33, 33);
        }

        private sealed class TaskInlineRow : Panel
        {
            public event Action<string> TaskClicked = s => { };
            public event Action<string, bool> CheckedChanged = (s, b) => { };
            public event Action<string, string, int> ChoiceChanged = (s, v, i) => { };

            private readonly MaterialCheckbox _checkBox;
            private readonly Label _nameLabel;
            private readonly Panel _accentBar;
            private readonly Panel _checkHost;
            private readonly Panel _choicesHost;
            private readonly FlowLayoutPanel _choicesFlow;
            private readonly TableLayoutPanel _content;
            private readonly Font _nameFontNormal = new Font("Segoe UI", 9.5f);
            private readonly Font _nameFontSelected = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            private readonly string _id;
            private bool _isSelected;
            private bool _isHovered;

            public string TaskId => _id;

            public TaskInlineRow(TaskInlineRowModel model, int choiceBlockWidth, int choiceBlockGap, int rowHeight)
            {
                _id = model.Id;
                Height = rowHeight;
                Cursor = Cursors.Hand;
                Padding = new Padding(1);

                _accentBar = new Panel
                {
                    Width = 3,
                    Dock = DockStyle.Left,
                    Visible = false,
                    BackColor = TaskChooseTheme.Primary
                };

                _content = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 3,
                    RowCount = 1,
                    Padding = new Padding(4, 0, 4, 0),
                    BackColor = TaskChooseTheme.RowNormal
                };
                _content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 34));
                _content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36f));
                _content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64f));
                _content.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

                _checkHost = new Panel { Dock = DockStyle.Fill, BackColor = TaskChooseTheme.RowNormal };
                _checkBox = new MaterialCheckbox
                {
                    AutoSize = true,
                    Margin = new Padding(0),
                    BackColor = TaskChooseTheme.RowNormal
                };
                _checkBox.CheckedChanged += (s, e) => CheckedChanged(_id, _checkBox.Checked);
                _checkHost.Controls.Add(_checkBox);
                _checkHost.Resize += (s, e) => CenterInHost(_checkBox, _checkHost);

                _nameLabel = new Label
                {
                    Dock = DockStyle.Fill,
                    AutoEllipsis = true,
                    Text = model.Id,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = _nameFontNormal,
                    ForeColor = TaskChooseTheme.NameFore,
                    BackColor = TaskChooseTheme.RowNormal,
                    Margin = new Padding(0, 0, 6, 0)
                };
                _nameLabel.Click += (s, e) => TaskClicked(_id);

                _choicesHost = new Panel { Dock = DockStyle.Fill, BackColor = TaskChooseTheme.RowNormal };
                _choicesFlow = new FlowLayoutPanel
                {
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = false,
                    Margin = new Padding(0),
                    Padding = new Padding(0),
                    BackColor = TaskChooseTheme.RowNormal
                };
                foreach (var choice in model.Choices)
                    _choicesFlow.Controls.Add(CreateChoiceBlock(choice, choiceBlockWidth, choiceBlockGap));

                _choicesHost.Controls.Add(_choicesFlow);
                _choicesHost.Resize += (s, e) => CenterInHost(_choicesFlow, _choicesHost, left: true);

                _content.Controls.Add(_checkHost, 0, 0);
                _content.Controls.Add(_nameLabel, 1, 0);
                _content.Controls.Add(_choicesHost, 2, 0);

                Controls.Add(_accentBar);
                Controls.Add(_content);

                Click += (s, e) => TaskClicked(_id);
                _content.Click += (s, e) => TaskClicked(_id);
                MouseEnter += (s, e) => { _isHovered = true; ApplyVisualState(); };
                MouseLeave += (s, e) =>
                {
                    if (!ClientRectangle.Contains(PointToClient(Cursor.Position)))
                    {
                        _isHovered = false;
                        ApplyVisualState();
                    }
                };

                ApplyVisualState();
                CenterInHost(_checkBox, _checkHost);
                CenterInHost(_choicesFlow, _choicesHost, left: true);
            }

            private static void CenterInHost(Control child, Control host, bool left = false)
            {
                if (host.Width <= 0 || host.Height <= 0)
                    return;
                child.Left = left ? 0 : Math.Max(0, (host.Width - child.Width) / 2);
                child.Top = Math.Max(0, (host.Height - child.Height) / 2);
            }

            private Control CreateChoiceBlock(InlineChoiceModel choice, int blockWidth, int blockGap)
            {
                var block = new TableLayoutPanel
                {
                    Width = blockWidth,
                    Height = 44,
                    ColumnCount = 1,
                    RowCount = 2,
                    Margin = new Padding(0, 0, blockGap, 0),
                    BackColor = TaskChooseTheme.RowNormal
                };
                block.RowStyles.Add(new RowStyle(SizeType.Absolute, 23));
                block.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));

                var combo = new ComboBox
                {
                    Dock = DockStyle.Fill,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = TaskChooseTheme.InputBack,
                    ForeColor = TaskChooseTheme.InputFore,
                    Font = new Font("Segoe UI", 8.5f),
                    Margin = new Padding(0)
                };
                combo.Items.AddRange(choice.Options ?? Array.Empty<string>());
                if (combo.Items.Count > 0)
                    combo.SelectedIndex = Math.Max(0, Math.Min(choice.SelectedIndex, combo.Items.Count - 1));
                combo.SelectedIndexChanged += (s, e) =>
                {
                    if (combo.SelectedIndex >= 0)
                        ChoiceChanged(_id, choice.ValueId, combo.SelectedIndex);
                };

                var caption = new Label
                {
                    Dock = DockStyle.Fill,
                    Text = choice.Caption,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 7f),
                    ForeColor = TaskChooseTheme.CaptionFore,
                    BackColor = TaskChooseTheme.RowNormal,
                    Margin = new Padding(0)
                };

                block.Controls.Add(combo, 0, 0);
                block.Controls.Add(caption, 0, 1);
                return block;
            }

            private void ApplyVisualState()
            {
                Color bg;
                if (_isSelected)
                {
                    bg = TaskChooseTheme.RowSelected;
                    _accentBar.Visible = true;
                    _nameLabel.Font = _nameFontSelected;
                }
                else if (_isHovered)
                {
                    bg = TaskChooseTheme.RowHover;
                    _accentBar.Visible = false;
                    _nameLabel.Font = _nameFontNormal;
                }
                else
                {
                    bg = TaskChooseTheme.RowNormal;
                    _accentBar.Visible = false;
                    _nameLabel.Font = _nameFontNormal;
                }

                BackColor = TaskChooseTheme.Border;
                _content.BackColor = bg;
                _checkHost.BackColor = bg;
                _choicesHost.BackColor = bg;
                _nameLabel.BackColor = bg;
                _nameLabel.ForeColor = TaskChooseTheme.NameFore;
                _checkBox.BackColor = bg;
                _choicesFlow.BackColor = bg;

                foreach (Control block in _choicesFlow.Controls)
                {
                    block.BackColor = bg;
                    if (!(block is TableLayoutPanel table))
                        continue;
                    foreach (Control child in table.Controls)
                        child.BackColor = child is ComboBox ? TaskChooseTheme.InputBack : bg;
                }
            }

            public bool IsChecked
            {
                get => _checkBox.Checked;
                set => _checkBox.Checked = value;
            }

            public bool IsSelected
            {
                get => _isSelected;
                set
                {
                    _isSelected = value;
                    ApplyVisualState();
                }
            }
        }
    }
}
