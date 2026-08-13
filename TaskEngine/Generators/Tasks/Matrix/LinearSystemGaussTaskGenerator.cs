using System;
using TaskEngine.Models;
using TaskEngine.Models.Tasks;
using TaskEngine.Models.Values;
using TaskEngine.Writers;

namespace TaskEngine.Generators.Tasks.Matrix
{
    /// <summary>Система линейных уравнений методом Гаусса. Тип решения: единственное / нет решений / бесконечно много.</summary>
    public class LinearSystemGaussTaskGenerator : TaskGenerator
    {
        private readonly Random _random;
        private const int UniqueSolution = 0;
        private const int NoSolution = 1;
        private const int InfinitelyMany = 2;

        public LinearSystemGaussTaskGenerator(Random random, string id, ISetWriter setWriter)
            : base(id, setWriter)
        {
            _random = random;
            Add(new IntValue(ValuesIds.ExercisesPerVariant) { Value = 1, MinValue = 1, MaxValue = 10 });
            Add(new ChoiceValue(ValuesIds.SystemSize, SystemSizeHelper.SizeOptions) { SelectedIndex = 0 });
            Add(new ChoiceValue(ValuesIds.SolutionType, new[]
            {
                "Единственное решение",
                "Нет решений",
                "Бесконечно решений"
            }) { SelectedIndex = 0 });
        }

        public override ITask Generate()
        {
            int solutionType = Get<ChoiceValue>(ValuesIds.SolutionType).SelectedIndex;
            int n = SystemSizeHelper.Resolve(_random, Get<ChoiceValue>(ValuesIds.SystemSize));

            if (solutionType == UniqueSolution)
                return GenerateUniqueSolution(n);
            if (solutionType == NoSolution)
                return GenerateNoSolution(n);
            return GenerateInfinitelyMany(n);
        }

        private ITask GenerateUniqueSolution(int n)
        {
            Models.Matrix a;
            double[] b;
            double[] x;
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

            string condition = Models.Matrix.FormatSystem(a, b) + "\nРешить систему уравнений методом Гаусса.";
            return new AnswerTask<string>(Models.Matrix.FormatSolution(x), condition);
        }

        private ITask GenerateNoSolution(int n)
        {
            var a = n == 3 ? Models.Matrix.CreateRandom3x3(_random, -3, 3) : Models.Matrix.CreateRandom4x4(_random, -3, 3);
            int last = n - 1;
            for (int j = 0; j < n; j++)
                a[last, j] = a[0, j] + a[1, j];
            double[] x = new double[n];
            for (int i = 0; i < n; i++)
                x[i] = _random.Next(-2, 3);
            double[] b = new double[n];
            for (int i = 0; i < n; i++)
            {
                b[i] = 0;
                for (int j = 0; j < n; j++)
                    b[i] += a[i, j] * x[j];
            }
            b[last] += 1 + _random.Next(1, 4);
            string condition = Models.Matrix.FormatSystem(a, b) + "\nРешить систему уравнений методом Гаусса.";
            return new AnswerTask<string>("Нет решений", condition);
        }

        private ITask GenerateInfinitelyMany(int n)
        {
            var a = n == 3 ? Models.Matrix.CreateRandom3x3(_random, -3, 3) : Models.Matrix.CreateRandom4x4(_random, -3, 3);
            int last = n - 1;
            for (int j = 0; j < n; j++)
                a[last, j] = a[0, j] + a[1, j];
            double[] x = new double[n];
            for (int i = 0; i < n; i++)
                x[i] = _random.Next(-2, 3);
            double[] b = new double[n];
            for (int i = 0; i < n; i++)
            {
                b[i] = 0;
                for (int j = 0; j < n; j++)
                    b[i] += a[i, j] * x[j];
            }
            string condition = Models.Matrix.FormatSystem(a, b) + "\nРешить систему уравнений методом Гаусса.";
            return new AnswerTask<string>("Бесконечно много решений", condition);
        }
    }
}
