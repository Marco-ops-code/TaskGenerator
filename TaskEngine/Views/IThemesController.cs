namespace TaskEngine.Views
{
    public interface IThemesController
    {
        void ChangeTheme();
        void ChangeColors();
        /// <summary>Applique un préréglage de couleur par index (voir l’implémentation pour la plage).</summary>
        void SetColorScheme(int schemeIndex);
    }
}