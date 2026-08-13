using System;

using TaskEngine.Models;

using TaskEngine.Models.Tasks;

using TaskEngine.Models.Values;

using TaskEngine.Writers;



namespace TaskEngine.Generators.Tasks.Matrix

{

    /// <summary>Génère une tâche : trouver le rang d'une matrice.</summary>

    public class MatrixRankTaskGenerator : TaskGenerator

    {

        private readonly Random _random;



        public MatrixRankTaskGenerator(Random random, string id, ISetWriter setWriter)

            : base(id, setWriter)

        {

            _random = random;

            Add(new ChoiceValue(ValuesIds.ExercisesPerVariant, ExerciseCountHelper.Options) { SelectedIndex = 0 });

            Add(new ChoiceValue(ValuesIds.Difficulty, DifficultyHelper.Options) { SelectedIndex = 1 });

        }



        public override ITask Generate()

        {

            var (min, max) = DifficultyHelper.ResolveCoefficientRange(Get<ChoiceValue>(ValuesIds.Difficulty));

            int rows = _random.Next(0, 2) == 0 ? 3 : 4;

            int cols = _random.Next(0, 2) == 0 ? 3 : 4;

            var a = new Models.Matrix(rows, cols);

            for (int i = 0; i < rows; i++)

                for (int j = 0; j < cols; j++)

                    a[i, j] = _random.Next(min, max + 1);



            int rank = a.Rank();

            string condition = a.FormatMatrixWithInstruction("Найти ранг матрицы A.");

            return new AnswerTask<int>(rank, condition);

        }

    }

}


