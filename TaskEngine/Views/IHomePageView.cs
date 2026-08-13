using System;

namespace TaskEngine.Views
{
    public interface IHomePageView
    {
        event Action ChangeThemeButtonClicked;
        event Action ChangeColorsButtonClicked;
        /// <summary>Index du préréglage de couleur (aligné sur l’application Windows).</summary>
        event Action<int> ColorPresetSelected;
    }
}