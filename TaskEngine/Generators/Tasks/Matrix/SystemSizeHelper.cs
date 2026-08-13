using System;
using TaskEngine.Models.Values;

namespace TaskEngine.Generators.Tasks.Matrix
{
    /// <summary>
    /// Détermine la taille n (3 ou 4) pour les systèmes carrés n×n selon le choix utilisateur.
    /// </summary>
    internal static class SystemSizeHelper
    {
        public static readonly string[] SizeOptions =
        {
            "3×3",
            "4×4",
            "Случайно (3 или 4)"
        };
        public static int Resolve(Random random, ChoiceValue sizeChoice)
        {
            if (sizeChoice == null)
                return random.Next(0, 2) == 0 ? 3 : 4;

            switch (sizeChoice.SelectedIndex)
            {
                case 0:
                    return 3;
                case 1:
                    return 4;
                default:
                    return random.Next(0, 2) == 0 ? 3 : 4;
            }
        }
    }
}
