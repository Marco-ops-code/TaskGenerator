using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsGenerator.CustomControls;
using WindowsGenerator.Views;
using MaterialSkin;
using MaterialSkin.Controls;
using TaskEngine.Views;

namespace WindowsGenerator.Views.Tabs
{
    public class HomeTabPage: IdentifiedTabPage, IHomePageView
    {
        public HomeTabPage() : base(ViewIds.Main)
        {
            var pageTable = new PercentTableLayoutPanel();
            Controls.Add(pageTable);
            pageTable.AddColumn(100);
            pageTable.AddRow(15);
            pageTable.AddRow(80);

            var headerCard = pageTable.AddCard(0, 0);
            var headerLabel =  new MaterialLabel {FontType = MaterialSkinManager.fontType.H5, Text = "Главная", Dock = DockStyle.Fill, HighEmphasis = true, TextAlign = ContentAlignment.TopLeft};
            headerCard.Controls.Add(headerLabel);

            var mainTable = pageTable.AddTable(0, 1);
            mainTable.AddRow(100);
            mainTable.AddColumn(60);
            mainTable.AddColumn(40);
            
            var aboutProgramCard = mainTable.AddCard(0, 0);
            var aboutProgramTable = new PercentTableLayoutPanel();
            aboutProgramCard.Controls.Add(aboutProgramTable);
            
            aboutProgramTable.AddColumn(100);
            aboutProgramTable.AddRow(15);
            aboutProgramTable.AddRow(35);
            aboutProgramTable.AddRow(40);
            aboutProgramTable.AddRow(10);

            var aboutLabel = aboutProgramTable.AddLabel(0, 0, MaterialSkinManager.fontType.H6, "О программе");
            aboutLabel.HighEmphasis = true;
            aboutLabel.TextAlign = ContentAlignment.TopLeft;
            var infoLabel = aboutProgramTable.AddLabel(0, 1, MaterialSkinManager.fontType.Subtitle1, 
                "Добро пожаловать в генератор индивидуальных заданий по теории матриц и систем линейных уравнений!" +
                "\nЗдесь Вы можете выбрать любые интересующие Вас задания, и настроить их так, как этого хотите Вы!" +
                " Для этого у каждого задания есть гибкая настройка параметров." +
                "\nПрограмма создает файлы в формате docx, который тоже можно настраивать так, как Вам нужно." +
                "\nПриятного использования!");
            infoLabel.TextAlign = ContentAlignment.TopLeft;
            aboutProgramTable.AddControl(new Panel(), 0, 2);
            var byLabel = aboutProgramTable.AddLabel(0, 3, MaterialSkinManager.fontType.Caption, "VGSPU 2026");
            byLabel.TextAlign = ContentAlignment.BottomRight;
            
            var themeConfigCard = mainTable.AddCard(1, 0);
            var themeConfigTable = new PercentTableLayoutPanel();
            themeConfigCard.Controls.Add(themeConfigTable);
            themeConfigTable.AddColumn(100);
            themeConfigTable.AddRow(10);
            themeConfigTable.AddRow(17);
            themeConfigTable.AddRow(17);
            themeConfigTable.AddRow(8);
            themeConfigTable.AddRow(48);

            var changeThemeLabel = themeConfigTable.AddLabel(0, 0, MaterialSkinManager.fontType.H6, "Настройка темы приложения");
            changeThemeLabel.HighEmphasis = true;
            changeThemeLabel.TextAlign = ContentAlignment.TopLeft;
            
            var changeThemeButton = themeConfigTable.AddButton(0, 1, "Изменить тему");
            changeThemeButton.Click += (sender, args) => ChangeThemeButtonClicked();

            var changeColorsButton = themeConfigTable.AddButton(0, 2, "Следующий цвет (по кругу)");
            changeColorsButton.Click += (sender, args) => ChangeColorsButtonClicked();

            var presetsLabel = themeConfigTable.AddLabel(0, 3, MaterialSkinManager.fontType.Caption, "Быстрый выбор цвета");
            presetsLabel.HighEmphasis = true;
            presetsLabel.TextAlign = ContentAlignment.BottomLeft;

            var presetsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                Padding = new Padding(0, 4, 0, 0)
            };

            var presetToolTip = new ToolTip { ShowAlways = true };
            var presetLabels = new[]
            {
                "Индиго / бирюза",
                "Зелёный",
                "Сланец / сине-серый",
                "Фиолетовый",
                "Оранжевый",
                "Синий",
                "Красный",
                "Бирюзовый (cyan)"
            };
            var presetShort = new[] { "Индиго", "Зелёный", "Сланец", "Пурпур", "Оранж.", "Синий", "Красный", "Циан" };

            for (int i = 0; i < ThemesController.ColorSchemeCount; i++)
            {
                int idx = i;
                var btn = new MaterialButton
                {
                    Text = presetShort[i],
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    Margin = new Padding(4, 4, 4, 4)
                };
                presetToolTip.SetToolTip(btn, presetLabels[i]);
                btn.Click += (s, e) => ColorPresetSelected?.Invoke(idx);
                presetsPanel.Controls.Add(btn);
            }

            themeConfigTable.AddControl(presetsPanel, 0, 4);
        }

        public event Action ChangeThemeButtonClicked = () => { };
        public event Action ChangeColorsButtonClicked = () => { };
        public event Action<int> ColorPresetSelected;
    }
}