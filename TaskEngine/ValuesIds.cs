namespace TaskEngine
{
    public static class ValuesIds
    {
        public const string BorderDelta = "Дельта границ";
        public const string MinBorder = "Нижняя граница";
        public const string MaxBorder = "Верхняя граница";

        public const string VariantsCount = "Количество вариантов";
        public const string AnswersCount = "Количество ответов";
        
        public const string ElementMaxCount = "Максимальное число элементов";
        public const string ElementMinCount = "Минимальное число элементов";
        public const string ElementMinValue = "Минимальное значение элемента";
        public const string ElementMaxValue = "Максимальное значение элемента";

        public const string IsZeroNecessary = "Ноль обязателен";
        public const string MinPositiveCount = "Минимальное количество положительных чисел";
        public const string MinNegativeCount = "Минимальное количество отрицательных чисел";

        public const string ElementsCount = "Количество элементов";
        public const string MinCountElementsInVariant = "Минимальное количество элементов в варианте";
        public const string CountSameElementsInVariant = "Минимальное количество элементов из ответа в варианте";

        public const string MinCoefficientValue = "Минимальное значение коэффициента при x";
        public const string MaxCoefficientValue = "Максимальное значение коэффициента при x";
        public const string MaxFreeCoefficientValue = "Максимальное значение свободного коэффициента";
        public const string MinFreeCoefficientValue = "Минимальное значение свободного коэффициента";
        public const string IsFreeCoefficientNecessary = "Свободный коэффициент обязателен?";

        public const string MinCountInSubSet = "Минимальное количество элементов в подмножестве";
        public const string AddElementsInSet = "Добавить элементов во множество";

        public const string SolutionType = "Тип решения";

        /// <summary>Для СЛАУ: 3×3, 4×4 или случайно.</summary>
        public const string SystemSize = "Размер системы";

        /// <summary>Для определителя, обратной матрицы, параметра: 3×3, 4×4 или случайно.</summary>
        public const string MatrixOrder = "Порядок матрицы";

        /// <summary>Количество заданий этого типа в одном варианте (для матриц и СЛАУ).</summary>
        public const string ExercisesPerVariant = "Количество заданий в варианте";

        /// <summary>Уровень сложности коэффициентов (лёгкая / средняя / сложная).</summary>
        public const string Difficulty = "Сложность";
    }
}