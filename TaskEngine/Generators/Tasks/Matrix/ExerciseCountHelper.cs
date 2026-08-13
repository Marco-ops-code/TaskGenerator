using TaskEngine.Models.Values;

namespace TaskEngine.Generators.Tasks.Matrix
{
    public static class ExerciseCountHelper
    {
        public const int MaxCount = 100;

        public static readonly string[] Options = BuildOptions(MaxCount);

        private static string[] BuildOptions(int max)
        {
            var options = new string[max];
            for (int i = 0; i < max; i++)
                options[i] = (i + 1).ToString();
            return options;
        }

        public static int Resolve(ChoiceValue choice)
        {
            if (choice == null || choice.Options.Length == 0 || choice.SelectedIndex < 0)
                return 1;
            if (choice.SelectedIndex < choice.Options.Length &&
                int.TryParse(choice.Options[choice.SelectedIndex], out int value))
                return value;
            return choice.SelectedIndex + 1;
        }
    }
}
