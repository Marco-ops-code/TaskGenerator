using System;
using TaskEngine.Models;
using TaskEngine.Models.Tasks;
using TaskEngine.Models.Values;
using TaskEngine.Writers;

namespace TaskEngine.Generators.Tasks.Matrix
{
    /// <summary>Решить систему уравнений методом Крамера (только единственное решение).</summary>
    public class LinearSystemCramerTaskGenerator : TaskGenerator
    {
        private readonly Random _random;

        public LinearSystemCramerTaskGenerator(Random random, string id, ISetWriter setWriter)
            : base(id, setWriter)
        {
            _random = random;
            Add(new IntValue(ValuesIds.ExercisesPerVariant) { Value = 1, MinValue = 1, MaxValue = 10 });
            Add(new ChoiceValue(ValuesIds.SystemSize, SystemSizeHelper.SizeOptions) { SelectedIndex = 0 });
            Add(new ChoiceValue(ValuesIds.SolutionType, new[] { "Единственное решение" }) { SelectedIndex = 0 });
        }

        public override ITask Generate()
        {
            Models.Matrix a;
            double[] b;
            double[] x;
            int n = SystemSizeHelper.Resolve(_random, Get<ChoiceValue>(ValuesIds.SystemSize));
            do
            {
                a = n == 3 ? Models.Matrix.CreateRandom3x3(_random, -4, 4) : Models.Matrix.CreateRandom4x4(_random, -4, 4);
                if (Math.Abs(a.Determinant()) < 0.01) continue;
                x = new double[n];
                for (int i = 0; i < n; i++)
                    x[i] = _random.Next(-3, 4);
                b = new double[n];
                for (int i = 0; i < n; i++)
                {
                    b[i] = 0;
                    for (int j = 0; j < n; j++)
                        b[i] += a[i, j] * x[j];
                }
                break;
            } while (true);

            string condition = Models.Matrix.FormatSystem(a, b) + "\nРешить систему уравнений методом Крамера.";
            string answer = Models.Matrix.FormatSolution(x);
            return new AnswerTask<string>(answer, condition);
        }
    }
}
