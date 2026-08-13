using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;
using WindowsGenerator.CustomControls;
using TaskEngine.Generators.Tasks;
using TaskEngine.Models.Values;
using TaskEngine.Views;

namespace WindowsGenerator.Views
{
    public class GeneratingViewFactory
    {
        public IView Create(ITaskGenerator generator, int columnCount = 1)
        {
            var values = generator.ToList();
            if (values.Count == 0)
                return new EmptyView(generator.Id);
            
            var rowCount = Math.Max((int) Math.Ceiling((float) values.Count / columnCount), 8);
            var columnScale = 100 / columnCount;
            var rowScale = 100 / rowCount;

            var controls = new List<Control>();
            foreach (var value in values.Where(v => v is IntValue))
            {
                if (TryGetControl(value, out var control))
                    controls.Add(control);
            }
            
            foreach (var value in values.Where(v => v is BoolValue))
            {
                if (TryGetControl(value, out var control))
                    controls.Add(control);
            }

            foreach (var value in values.Where(v => v is ChoiceValue))
            {
                if (TryGetControl(value, out var control))
                    controls.Add(control);
            }
            
            var view = new GeneratingView(generator.Id);
            int controlIndex = 0;
            int totalCells = columnCount * rowCount;
            for (int column = 0; column < columnCount; column++)
            {
                view.AddColumn(columnScale);
                for (int row = 0; row < rowCount; row++)
                {
                    view.AddRow(rowScale);
                    view.AddControl(controlIndex < controls.Count ? controls[controlIndex++] : new Panel(), column, row);
                }
            }

            return view;
        }

        private bool TryGetControl(IValue value, out Control control)
        {
            var table = new PercentTableLayoutPanel();
            switch (value)
            {
                case IntValue intValue:
                    var numericControl = table.CreateLabeledNumericControl(intValue.Id);
                    numericControl.ValueChanged += v => intValue.Value = v;
                    numericControl.Value = intValue.Value;
                    numericControl.Numeric.Minimum = intValue.MinValue;
                    numericControl.Numeric.Maximum = intValue.MaxValue;
                    control = numericControl;
                    return true;
                case BoolValue boolValue:
                    var checkBox = table.CreateCheckBox(boolValue.Id);
                    checkBox.Checked = boolValue.Value;
                    checkBox.CheckedChanged += (sender, args) => boolValue.Value = checkBox.Checked;
                    control = checkBox;
                    return true;
                case ChoiceValue choiceValue:
                    var choicePanel = new PercentTableLayoutPanel();
                    choicePanel.AddColumn(100);
                    choicePanel.AddRow(40);
                    choicePanel.AddRow(60);
                    choicePanel.AddLabel(0, 0, MaterialSkinManager.fontType.Caption, choiceValue.Id);
                    var combo = new MaterialComboBox
                    {
                        Dock = DockStyle.Fill,
                        DropDownStyle = ComboBoxStyle.DropDownList
                    };
                    combo.Items.AddRange(choiceValue.Options);
                    combo.SelectedIndex = choiceValue.Options.Length > 0 ? Math.Min(choiceValue.SelectedIndex, choiceValue.Options.Length - 1) : 0;
                    combo.SelectedIndexChanged += (s, e) =>
                    {
                        if (combo.SelectedIndex >= 0)
                            choiceValue.SelectedIndex = combo.SelectedIndex;
                    };
                    choicePanel.AddControl(combo, 0, 1);
                    control = choicePanel;
                    return true;
            }

            control = null;
            return false;
        }
    }
}