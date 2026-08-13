using System;
using System.Text;
using TaskEngine.Models;
using TaskEngine.Models.Tasks;
using TaskEngine.Models.Values;
using TaskEngine.Writers;

namespace TaskEngine.Generators.Tasks.Matrix
{
    /// <summary>Multipliez les matrices A et B (produit C = AB).</summary>
    public class MatrixMultiplicationTaskGenerator : TaskGenerator
    {
        private readonly Random _random;

        public MatrixMultiplicationTaskGenerator(Random random, string id, ISetWriter setWriter)
            : base(id, setWriter)
        {
            _random = random;
            Add(new ChoiceValue(ValuesIds.ExercisesPerVariant, ExerciseCountHelper.Options) { SelectedIndex = 0 });
            Add(new ChoiceValue(ValuesIds.Difficulty, DifficultyHelper.Options) { SelectedIndex = 1 });
        }

        public override ITask Generate()
        {
            var (min, max) = DifficultyHelper.ResolveCoefficientRange(Get<ChoiceValue>(ValuesIds.Difficulty));
            int choice = _random.Next(0, 5);
            Models.Matrix a, b;
            if (choice == 0)
            {
                a = Models.Matrix.CreateRandom3x3(_random, min, max);
                b = Models.Matrix.CreateRandom3x3(_random, min, max);
            }
            else if (choice == 1)
            {
                a = Models.Matrix.CreateRandom3x3(_random, min, max);
                b = Models.Matrix.CreateRandom3x4(_random, min, max);
            }
            else if (choice == 2)
            {
                a = Models.Matrix.CreateRandom3x4(_random, min, max);
                b = Models.Matrix.CreateRandom4x3(_random, min, max);
            }
            else if (choice == 3)
            {
                a = Models.Matrix.CreateRandom4x3(_random, min, max);
                b = Models.Matrix.CreateRandom3x4(_random, min, max);
            }
            else
            {
                a = Models.Matrix.CreateRandom3x4(_random, min, max);
                b = Models.Matrix.CreateRandom4x4(_random, min, max);
            }
            var c = a.Multiply(b);

            var cond = new StringBuilder();
            cond.AppendLine("Перемножьте матрицы A и B. Укажите матрицу произведения C = AB.");
            cond.Append(a.FormatMatrix("A"));
            cond.Append(b.FormatMatrix("B"));
            string answer = c.FormatMatrix("C").TrimEnd();
            return new AnswerTask<string>(answer, cond.ToString());
        }
    }
}
