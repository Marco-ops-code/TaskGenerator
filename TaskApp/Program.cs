using System;
using TaskEngine;
using TaskEngine.Contexts;
using TaskEngine.Models.Tasks;
using TaskEngine.Writers;

namespace TaskApp
{
    class Program
    {
        static void Main()
        {
            var random = new Random();
            var setWriter = new SetWriter(new ExpressionWriter(), maxCountElementOfExpressionSet: 10);
            var context = new TaskGeneratorContext(random, setWriter);
            var generator = context.Get(TaskIds.MatrixDeterminantTask);
            var task = generator.Generate();

            Console.WriteLine(task.Condition);
            Console.WriteLine();
            Console.WriteLine("Ответ:");
            Console.WriteLine(FormatAnswer(task));
        }

        static string FormatAnswer(ITask task)
        {
            if (task is IAnswerTask<int> atInt)
                return string.Join(", ", atInt.Answers);
            if (task is IAnswerTask<double> atDouble)
                return string.Join(", ", atDouble.Answers);
            if (task is IAnswerTask<string> atStr)
                return string.Join(", ", atStr.Answers);
            return "(см. задание)";
        }
    }
}
