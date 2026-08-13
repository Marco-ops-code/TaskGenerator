using System;
using TaskEngine.Models;
using TaskEngine.Models.Tasks;
using TaskEngine.Models.Values;
using TaskEngine.Writers;

namespace TaskEngine.Generators.Tasks.Matrix
{
    /// <summary>Déterminez la valeur de a si le déterminant est égal à n (matrice avec un paramètre).</summary>
    public class ParameterDeterminantTaskGenerator : TaskGenerator
    {
        private readonly Random _random;

        public ParameterDeterminantTaskGenerator(Random random, string id, ISetWriter setWriter)
            : base(id, setWriter)
        {
            _random = random;
            Add(new ChoiceValue(ValuesIds.ExercisesPerVariant, ExerciseCountHelper.Options) { SelectedIndex = 0 });
            Add(new ChoiceValue(ValuesIds.Difficulty, DifficultyHelper.Options) { SelectedIndex = 1 });
            Add(new ChoiceValue(ValuesIds.MatrixOrder, SystemSizeHelper.SizeOptions) { SelectedIndex = 0 });
        }

        public override ITask Generate()
        {
            var (min, max) = DifficultyHelper.ResolveCoefficientRange(Get<ChoiceValue>(ValuesIds.Difficulty));
            int size = SystemSizeHelper.Resolve(_random, Get<ChoiceValue>(ValuesIds.MatrixOrder));
            int paramRow = _random.Next(0, size);
            int paramCol = _random.Next(0, size);
            Models.Matrix m;
            double coef, constant;
            double aValue;
            do
            {
                m = new Models.Matrix(size, size);
                for (int i = 0; i < size; i++)
                    for (int j = 0; j < size; j++)
                        m[i, j] = (i == paramRow && j == paramCol) ? 0 : _random.Next(min, max + 1);
                Models.Matrix.DeterminantParameterForm(m, paramRow, paramCol, out coef, out constant);
                if (Math.Abs(coef) < 0.01) continue;
                aValue = _random.Next(min, max + 1);
                break;
            } while (true);

            double n = coef * aValue + constant;
            m[paramRow, paramCol] = aValue;

            string condition = m.FormatMatrixWithParameterAndInstruction(
                $"Найдите значение a, если определитель матрицы A равен {FormatNum(n)}.",
                "A",
                paramRow,
                paramCol);
            return new AnswerTask<double>(aValue, condition);
        }

        private static string FormatNum(double value)
        {
            if (Math.Abs(value - (int)value) < 1e-9)
                return ((int)value).ToString();
            return value.ToString("F2").TrimEnd('0').TrimEnd('.');
        }
    }
}

