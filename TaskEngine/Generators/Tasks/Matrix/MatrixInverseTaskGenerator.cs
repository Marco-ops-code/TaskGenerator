using System;

using TaskEngine.Models;

using TaskEngine.Models.Tasks;

using TaskEngine.Models.Values;

using TaskEngine.Writers;



namespace TaskEngine.Generators.Tasks.Matrix

{

    /// <summary>Inversez la matrice A (trouvez A^{-1}).</summary>

    public class MatrixInverseTaskGenerator : TaskGenerator

    {

        private readonly Random _random;



        public MatrixInverseTaskGenerator(Random random, string id, ISetWriter setWriter)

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

            Models.Matrix inv;

            int n = SystemSizeHelper.Resolve(_random, Get<ChoiceValue>(ValuesIds.MatrixOrder));

            bool use4x4 = n == 4;

            do

            {

                a = use4x4 ? Models.Matrix.CreateRandom4x4(_random, min, max) : Models.Matrix.CreateRandom3x3(_random, min, max);

                inv = a.Inverse();

                if (inv == null) continue;

                break;

            } while (true);



            double det = a.Determinant();

            string condition = a.FormatMatrixWithInstruction("Найдите обратную матрицу A.");

            string answer = Models.Matrix.FormatInverseAnswer(inv, det);

            return new AnswerTask<string>(answer, condition);

        }

    }

}


