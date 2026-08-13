using System;

using TaskEngine.Models;

using TaskEngine.Models.Tasks;

using TaskEngine.Models.Values;

using TaskEngine.Writers;



namespace TaskEngine.Generators.Tasks.Matrix

{

    /// <summary>Génère une tâche : calculer le déterminant d'une matrice 3×3.</summary>

    public class MatrixDeterminantTaskGenerator : TaskGenerator

    {

        private readonly Random _random;



        public MatrixDeterminantTaskGenerator(Random random, string id, ISetWriter setWriter)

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

            Models.Matrix a;

            double det;

            int n = SystemSizeHelper.Resolve(_random, Get<ChoiceValue>(ValuesIds.MatrixOrder));

            bool use4x4 = n == 4;

            do

            {

                a = use4x4 ? Models.Matrix.CreateRandom4x4(_random, min, max) : Models.Matrix.CreateRandom3x3(_random, min, max);

                det = a.Determinant();

            } while (Math.Abs(det) < 0.001);



            string condition = a.FormatMatrixWithInstruction("Вычислить определитель матрицы A.");

            return new AnswerTask<double>(det, condition);

        }

    }

}


