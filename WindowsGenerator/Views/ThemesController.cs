using System;
using System.Windows.Forms;
using MaterialSkin;
using TaskEngine.Views;

namespace WindowsGenerator.Views
{
    public class ThemesController: IThemesController
    {
        public const int ColorSchemeCount = 8;

        public event Action UpdatedColors = () => { };
        private readonly MaterialSkinManager _materialSkinManager;
        private readonly Control _control;

        private int _colorSchemeIndex;

        public void ChangeTheme()
        {
            _materialSkinManager.Theme = _materialSkinManager.Theme == MaterialSkinManager.Themes.DARK ? MaterialSkinManager.Themes.LIGHT : MaterialSkinManager.Themes.DARK;
            UpdateColor();
        }

        public void ChangeColors()
        {
            _colorSchemeIndex = (_colorSchemeIndex + 1) % ColorSchemeCount;
            UpdateColor();
        }

        public void SetColorScheme(int schemeIndex)
        {
            if (schemeIndex < 0 || schemeIndex >= ColorSchemeCount)
                return;
            _colorSchemeIndex = schemeIndex;
            UpdateColor();
        }

        public ThemesController(MaterialSkinManager materialSkinManager, Control control)
        {
            _materialSkinManager = materialSkinManager;
            _control = control;
        }

        private void UpdateColor()
        {
            bool dark = _materialSkinManager.Theme == MaterialSkinManager.Themes.DARK;

            switch (_colorSchemeIndex)
            {
                case 0:
                    _materialSkinManager.ColorScheme = new ColorScheme(
                        dark ? Primary.Teal500 : Primary.Indigo500,
                        dark ? Primary.Teal700 : Primary.Indigo700,
                        dark ? Primary.Teal200 : Primary.Indigo100,
                        Accent.Pink200,
                        TextShade.WHITE);
                    break;

                case 1:
                    _materialSkinManager.ColorScheme = new ColorScheme(
                        Primary.Green600,
                        Primary.Green700,
                        Primary.Green200,
                        Accent.Red100,
                        TextShade.WHITE);
                    break;

                case 2:
                    _materialSkinManager.ColorScheme = new ColorScheme(
                        dark ? Primary.Brown400 : Primary.BlueGrey800,
                        dark ? Primary.Brown500 : Primary.BlueGrey900,
                        dark ? Primary.Brown100 : Primary.BlueGrey500,
                        Accent.LightBlue200,
                        TextShade.WHITE);
                    break;

                case 3:
                    _materialSkinManager.ColorScheme = new ColorScheme(
                        dark ? Primary.Purple300 : Primary.Purple600,
                        dark ? Primary.Purple500 : Primary.Purple800,
                        dark ? Primary.Purple100 : Primary.Purple200,
                        Accent.Lime200,
                        TextShade.WHITE);
                    break;

                case 4:
                    _materialSkinManager.ColorScheme = new ColorScheme(
                        dark ? Primary.DeepOrange300 : Primary.DeepOrange600,
                        dark ? Primary.DeepOrange500 : Primary.DeepOrange800,
                        dark ? Primary.DeepOrange100 : Primary.DeepOrange200,
                        Accent.Yellow200,
                        TextShade.WHITE);
                    break;

                case 5:
                    _materialSkinManager.ColorScheme = new ColorScheme(
                        dark ? Primary.LightBlue400 : Primary.Blue600,
                        dark ? Primary.LightBlue600 : Primary.Blue800,
                        dark ? Primary.LightBlue100 : Primary.Blue200,
                        Accent.Cyan200,
                        TextShade.WHITE);
                    break;

                case 6:
                    _materialSkinManager.ColorScheme = new ColorScheme(
                        dark ? Primary.Red300 : Primary.Red600,
                        dark ? Primary.Red500 : Primary.Red800,
                        dark ? Primary.Red100 : Primary.Red200,
                        Accent.Pink100,
                        TextShade.WHITE);
                    break;

                case 7:
                    _materialSkinManager.ColorScheme = new ColorScheme(
                        dark ? Primary.Cyan300 : Primary.Cyan700,
                        dark ? Primary.Cyan500 : Primary.Cyan900,
                        dark ? Primary.Cyan100 : Primary.Cyan200,
                        Accent.Teal200,
                        TextShade.WHITE);
                    break;
            }

            _control.Invalidate();
            UpdatedColors();
        }
    }
}
