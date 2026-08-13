using System;
using System.Text;
using TaskEngine.Models;
using TaskEngine.Models.Tasks;
using TaskEngine.Models.Values;
using TaskEngine.Writers;

namespace TaskEngine.Generators.Tasks.Matrix
{
    /// <summary>Résolvez l'équation AX = B où A et B sont donnés (X = A^{-1} B).</summary>
    public class MatrixEquationAXBTaskGenerator : TaskGenerator
    {
        private readonly Random _random;

        public MatrixEquationAXBTaskGenerator(Random random, string id, ISetWriter setWriter)
            : base(id, setWriter)
        {
            _random = random;
            Add(new ChoiceValue(ValuesIds.ExercisesPerVariant, ExerciseCountHelper.Options) { SelectedIndex = 0 });
            Add(new ChoiceValue(ValuesIds.Difficulty, DifficultyHelper.Options) { SelectedIndex = 1 });
            Add(new ChoiceValue(ValuesIds.SystemSize, SystemSizeHelper.SizeOptions) { SelectedIndex = 0 });
        }

        public override ITask Generate()
        {
            var (min, max) = DifficultyHelper.ResolveCoefficientRange(Get<ChoiceValue>(ValuesIds.Difficulty));
            Models.Matrix a;
            double[] b;
            double[] x;

            int n = SystemSizeHelper.Resolve(_random, Get<ChoiceValue>(ValuesIds.SystemSize));
            string formHint = n == 3 ? "x = ..., y = ..., z = ..." : "x = ..., y = ..., z = ..., w = ...";

            do
            {
                a = n == 3 ? Models.Matrix.CreateRandom3x3(_random, min, max) : Models.Matrix.CreateRandom4x4(_random, min, max);
                if (Math.Abs(a.Determinant()) < 0.01) continue;

                b = new double[n];
                for (int i = 0; i < n; i++)
                    b[i] = _random.Next(min, max + 1);

                x = a.Solve(b);
                if (x == null) continue;
                break;
            } while (true);

            var cond = new StringBuilder();
            cond.AppendLine("Решите уравнение AX = B, где A и B заданы:");
            cond.Append(a.FormatMatrix("A"));
            cond.Append(Models.Matrix.FormatColumnVectorMatrix("B", b));
            cond.AppendLine();
            cond.AppendLine("Укажите X в виде: " + formHint);

            string answer = Models.Matrix.FormatSolution(x);
            return new AnswerTask<string>(answer, cond.ToString());
        }
    }
}
