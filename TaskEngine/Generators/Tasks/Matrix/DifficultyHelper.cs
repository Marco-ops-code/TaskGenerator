using TaskEngine.Models.Values;

namespace TaskEngine.Generators.Tasks.Matrix
{
    public static class DifficultyHelper
    {
        public static readonly string[] Options =
        {
            "Лёгкая",
            "Средняя",
            "Сложная"
        };

        public static (int min, int max) ResolveCoefficientRange(ChoiceValue choice)
        {
            if (choice == null)
                return (-4, 4);
            switch (choice.SelectedIndex)
            {
                case 0: return (-2, 2);
                case 2: return (-6, 6);
                default: return (-4, 4);
            }
        }
    }
}
