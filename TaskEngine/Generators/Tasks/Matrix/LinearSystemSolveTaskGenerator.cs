using System;
using TaskEngine.Models;
using TaskEngine.Models.Tasks;
using TaskEngine.Models.Values;
using TaskEngine.Writers;

namespace TaskEngine.Generators.Tasks.Matrix
{
    /// <summary>
    /// Résoudre un système linéaire 3×3 ou 4×4.
    /// Réponses possibles : x=..., y=..., z=... / « Нет решений » / « Бесконечно много решений ».
    /// </summary>
    public class LinearSystemSolveTaskGenerator : TaskGenerator
    {
        private readonly Random _random;
        private const int UniqueSolution = 0;
        private const int NoSolution = 1;
        private const int InfinitelyMany = 2;

        public LinearSystemSolveTaskGenerator(Random random, string id, ISetWriter setWriter)
            : base(id, setWriter)
        {
            _random = random;
            Add(new ChoiceValue(ValuesIds.ExercisesPerVariant, ExerciseCountHelper.Options) { SelectedIndex = 0 });
            Add(new ChoiceValue(ValuesIds.Difficulty, DifficultyHelper.Options) { SelectedIndex = 1 });
            Add(new ChoiceValue(ValuesIds.SystemSize, SystemSizeHelper.SizeOptions) { SelectedIndex = 0 });
        }

        public override ITask Generate()
        {
            int solutionType = _random.Next(0, 3);
            int n = SystemSizeHelper.Resolve(_random, Get<ChoiceValue>(ValuesIds.SystemSize));

            if (solutionType == UniqueSolution)
                return GenerateUniqueSolution(n);
            if (solutionType == NoSolution)
                return GenerateNoSolution(n);
            return GenerateInfinitelyMany(n);
        }

        private ITask GenerateUniqueSolution(int n)
        {
            var (min, max) = DifficultyHelper.ResolveCoefficientRange(Get<ChoiceValue>(ValuesIds.Difficulty));
            Models.Matrix a;
            double[] b;
            double[] x;
            do
            {
                a = n == 3 ? Models.Matrix.CreateRandom3x3(_random, min, max) : Models.Matrix.CreateRandom4x4(_random, min, max);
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

            string condition = Models.Matrix.FormatSystem(a, b);
            return new AnswerTask<string>(Models.Matrix.FormatSolution(x), condition);
        }

        private ITask GenerateNoSolution(int n)
        {
            var (min, max) = DifficultyHelper.ResolveCoefficientRange(Get<ChoiceValue>(ValuesIds.Difficulty));
            var a = n == 3 ? Models.Matrix.CreateRandom3x3(_random, min, max) : Models.Matrix.CreateRandom4x4(_random, min, max);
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
            string condition = Models.Matrix.FormatSystem(a, b);
            return new AnswerTask<string>("Нет решений", condition);
        }

        private ITask GenerateInfinitelyMany(int n)
        {
            if (n == 4)
                return GenerateInfinitelyMany4x4();

            var (min, max) = DifficultyHelper.ResolveCoefficientRange(Get<ChoiceValue>(ValuesIds.Difficulty));
            var a = Models.Matrix.CreateRandom3x3(_random, min, max);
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
            string condition = Models.Matrix.FormatSystem(a, b);
            return new AnswerTask<string>("Бесконечно много решений", condition);
        }

        /// <summary>
        /// Système 4×4 à coefficients entiers dont la solution paramétrique est entière (w = t).
        /// </summary>
        private ITask GenerateInfinitelyMany4x4()
        {
            var (min, max) = DifficultyHelper.ResolveCoefficientRange(Get<ChoiceValue>(ValuesIds.Difficulty));
            var alpha = new int[3];
            var rhs = new int[3];
            for (int i = 0; i < 3; i++)
            {
                alpha[i] = _random.Next(min, max + 1);
                rhs[i] = _random.Next(min, max + 1);
            }

            var a = new Models.Matrix(4, 4);
            a[0, 0] = 1;
            a[0, 3] = alpha[0];
            a[1, 1] = 1;
            a[1, 3] = alpha[1];
            a[2, 2] = 1;
            a[2, 3] = alpha[2];
            for (int j = 0; j < 4; j++)
                a[3, j] = a[0, j] + a[1, j];

            var b = new double[4];
            b[0] = rhs[0];
            b[1] = rhs[1];
            b[2] = rhs[2];
            b[3] = b[0] + b[1];

            string condition = Models.Matrix.FormatSystem(a, b);
            string answer = Models.Matrix.FormatParametricSolution(a, b);
            return new AnswerTask<string>(answer, condition);
        }
    }
}
