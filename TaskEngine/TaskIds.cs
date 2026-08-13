namespace TaskEngine
{
    public static class TaskIds
    {
       //public const string NumbersBelongSetTask = "Принадлежность элементов множеству (числа)";
        //public const string NumbersBelongBorderedSetTask = "Принадлежность элементов множеству (интервал)";
        //public const string SymbolsBelongSetTask = "Принадлежность элементов множеству (буквы)";
        //public const string SetContainsElements = "Множество, содержащее элементы (числа)";

        //public const string CharacteristicPropertyTask = "Указать характеристическое свойство";
        //public const string VariantsCharacteristicPropertyTask = "Выбрать характеристическое свойство";
        //public const string CharacteristicPropertyElementsTask = "Указать элементы множества по характеристическому свойству";
        //public const string VariantsCharacteristicPropertyElementsTask = "Выбрать элементы множества по характеристическому свойству";

        //public const string SelectSeveralNumbersSubSet = "Выбрать подмножества (числа)";
        //public const string SelectSeveralSymbolsSubSet = "Выбрать подмножества (буквы)";
        //public const string SelectSeveralNumberSetBySubset = "Выбрать множества по подмножеству (числа)";
        //public const string SelectSeveralSymbolSetBySubset = "Выбрать множества по подмножеству (буквы)";
        //public const string VariantsSelectSubsetByCharacterTask = "Выбрать подмножество по свойству";
        //public const string SelectSubsetByCharacterTask = "Указать подмножество по свойству";

        //public const string NumberSetsEquals = "Равенство множеств (числа)";
        //public const string SymbolSetsEquals = "Равенство множеств (буквы)";
        
        //public const string VariantsBorderSetExceptOperationTask = "Выбрать разность множеств (интервал)";
        //public const string VariantsBorderSetIntersectOperationTask = "Выбрать пересечение множеств (интервал)";
        //public const string VariantsBorderSetUnionOperationTask = "Выбрать объединение множеств (интервал)";
        //public const string VariantsNumbersSetExceptOperationTask = "Выбрать разность множеств (числа)";
        //public const string VariantsNumbersSetIntersectOperationTask = "Выбрать пересечение множеств (числа)";
        //public const string VariantsNumbersSetUnionOperationTask = "Выбрать объединение множеств (числа)";
        //public const string VariantsSymbolsSetExceptOperationTask = "Выбрать разность множеств (буквы)";
        //public const string VariantsSymbolsSetIntersectOperationTask = "Выбрать пересечение множеств (буквы)";
        //public const string VariantsSymbolsSetUnionOperationTask = "Выбрать объединение множеств (буквы)";
        
        //public const string BorderSetExceptOperationTask = "Указать разность множеств (интервал)";
        //public const string BorderSetIntersectOperationTask = "Указать пересечение множеств (интервал)";
        //public const string BorderSetUnionOperationTask = "Указать объединение множеств (интервал)";
        //public const string NumbersSetExceptOperationTask = "Указать разность множеств (числа)";
        //public const string NumbersSetIntersectOperationTask = "Указать пересечение множеств (числа)";
        //public const string NumbersSetUnionOperationTask = "Указать объединение множеств (числа)";
        //public const string SymbolsSetExceptOperationTask = "Указать разность множеств (буквы)";
        //public const string SymbolsSetIntersectOperationTask = "Указать пересечение множеств (буквы)";
        //public const string SymbolsSetUnionOperationTask = "Указать объединение множеств (буквы)";

        //public const string IntCartesianProductElementsTask = "Указать декартово произведение множеств (числа)";
        //public const string SymbolCartesianProductElementsTask = "Указать декартово произведение множеств (буквы)";
        
        //public const string SelectSeveralNumbersReflectionFromAccordance = "Выбрать соответствия, являющиеся отображением (числа)";
        //public const string SelectSeveralSymbolsReflectionFromAccordance = "Выбрать соответствия, являющиеся отображением (буквы)";
        //public const string SelectReflectionInjectionNumToSymbol = "Выбрать инъекцию (числа -> буквы)";
        //public const string SelectReflectionInjectionSymbolToNum = "Выбрать инъекцию (буквы -> числа)";
        //public const string SelectReflectionSurjectiveNumToSymbol = "Выбрать сюръекцию (числа -> буквы)";
        //public const string SelectReflectionSurjectiveSymbolToNum = "Выбрать сюръекцию (буквы -> числа)";
        //public const string SelectReflectionBijectiveNumToSymbol = "Выбрать биекцию (числа -> буквы)";
        //public const string SelectReflectionBijectiveSymbolsToNum = "Выбрать биекцию (буквы -> числа)";
        //public const string SelectReflectionTypeNumToSym = "Выбрать отображение по типу (числа -> буквы)";
        //public const string SelectReflectionTypeSymToNum = "Выбрать отображение по типу (буквы -> числа)";
        
        //public const string SelectFuncReflection = "Указать отображение";
        //public const string VariantSelectFuncReflection = "Выбрать отображение";
        //public const string SelectReversedReflection = "Указать обратное отображение";
        //public const string VariantSelectReversedFuncReflection = "Выбрать обратное отображение";

        //public const string WriteReflectionComposition = "Указать композицию двух отображений";
        //public const string SelectReflectionComposition = "Выбрать композицию двух отображений";

        //public const string WriteReflectionForm = "Указать образ множества при отображении";
        //public const string SelectReflectionForm = "Выбрать образ множества при отображении";

        //public const string WritePrototypeFormByReflection = "Указать прообраз множества";
        //public const string SelectPrototypeFormByReflection = "Выбрать прообраз множества";

        // ===============================
        // МАТРИЦЫ И СЛАУ
        // ===============================

        public const string MatrixDeterminantTask = "Вычислить определитель матрицы";
        public const string MatrixRankTask = "Найти ранг матрицы";
        public const string MatrixInverseTask = "Найти обратную матрицу";       

        public const string LinearSystemSolveTask = "Решить систему линейных уравнений";
        //public const string LinearSystemGaussTask = "Решить СЛАУ методом Гаусса";
        //public const string LinearSystemCramerTask = "Решить СЛАУ методом Крамера";

        //public const string VariantLinearSystemSolveTask = "Выбрать решение системы линейных уравнений";//
        //public const string VariantMatrixDeterminantTask = "Выбрать определитель матрицы";

        public const string MatrixEquationAXBTask = "Решить уравнение AX = B, где A и B заданы";
        public const string MatrixEquationXABTask = "Решить уравнение XA = B, где A и B заданы";
        //public const string LinearSystemCramerTaskFR = "Решить систему уравнений методом Крамера";
        public const string MatrixMultiplicationTask = "Перемножить матрицы";
        public const string MatrixInverseTaskFR = "Найти обратную матрицу";
        public const string ParameterDeterminantTask = "Найти значение a, если определитель равен n";
    }
}