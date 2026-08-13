using System.Collections.Generic;
using System.Linq;
using TaskEngine;
using TaskEngine.Contexts;
using TaskEngine.Extensions;
using TaskEngine.Generators.Tasks;
using TaskEngine.Models;
using TaskEngine.Models.Values;
using TaskEngine.Views;
using TaskEngine.Writers.TaskWriters;

namespace TaskEngine.Presenters
{
    public class TaskChoosePresenter: IPresenter
    {
        private readonly TasksModel _tasksModel;
        private readonly ITaskChooseView _view;
        private readonly TaskGeneratorContext _generatorContext;
        private readonly TaskWriter _taskWriter;
        private readonly System.Random _random;
        private readonly IList<string> _taskIds;

        public TaskChoosePresenter(
            TasksModel tasksModel,
            ITaskChooseView view,
            TaskGeneratorContext generatorContext,
            TaskWriter taskWriter,
            System.Random random,
            IList<string> taskIds)
        {
            _tasksModel = tasksModel;
            _view = view;
            _generatorContext = generatorContext;
            _taskWriter = taskWriter;
            _random = random;
            _taskIds = taskIds;

            _view.SetTaskRows(_taskIds.Select(BuildRowModel));

            _view.SelectedItemChanged += OnSelectedItemChanged;
            _view.ItemFlagChanged += ViewOnItemFlagChanged;
            _view.ChoiceIndexChanged += OnChoiceIndexChanged;
            _view.SelectAllClicked += OnSelectAllClicked;
            _view.DeselectAllClicked += OnDeselectAllClicked;
        }

        private TaskInlineRowModel BuildRowModel(string id)
        {
            var generator = _generatorContext.Get(id);
            return new TaskInlineRowModel
            {
                Id = id,
                Choices = ExtractChoices(generator).ToList()
            };
        }

        private static IEnumerable<InlineChoiceModel> ExtractChoices(ITaskGenerator generator)
        {
            var ordered = new List<InlineChoiceModel>();
            TryAddChoice(generator, ValuesIds.ExercisesPerVariant, "количество заданий", ordered);
            TryAddChoice(generator, ValuesIds.MatrixOrder, "порядок матрицы", ordered);
            TryAddChoice(generator, ValuesIds.SystemSize, "размер системы", ordered);
            TryAddChoice(generator, ValuesIds.Difficulty, "сложность", ordered);
            TryAddChoice(generator, ValuesIds.SolutionType, "тип решения", ordered);

            foreach (var value in generator)
            {
                if (value is ChoiceValue cv && !ordered.Any(c => c.ValueId == cv.Id))
                {
                    ordered.Add(new InlineChoiceModel
                    {
                        ValueId = cv.Id,
                        Caption = cv.Id,
                        Options = cv.Options,
                        SelectedIndex = cv.SelectedIndex
                    });
                }
            }

            return ordered;
        }

        private static void TryAddChoice(ITaskGenerator generator, string id, string caption, List<InlineChoiceModel> target)
        {
            if (!generator.TryGetChoice(id, out var choice))
                return;
            target.Add(new InlineChoiceModel
            {
                ValueId = id,
                Caption = caption,
                Options = choice.Options,
                SelectedIndex = choice.SelectedIndex
            });
        }

        private void OnChoiceIndexChanged(string id, string valueId, int index)
        {
            var generator = _generatorContext.Get(id);
            if (generator.TryGetChoice(valueId, out var choice))
                choice.SelectedIndex = index;
            RegenerateExample(id);
        }

        private void OnSelectAllClicked()
        {
            foreach (var id in _taskIds)
            {
                if (!_tasksModel.Contains(id))
                    _tasksModel.Add(id);
            }

            _view.SelectAll();
        }

        private void OnDeselectAllClicked()
        {
            _tasksModel.Clear();
            _view.DeselectAll();
        }

        private void ViewOnItemFlagChanged(string id, bool isChecked)
        {
            if (isChecked && !_tasksModel.Contains(id))
                _tasksModel.Add(id);
            else if (!isChecked)
                _tasksModel.Remove(id);
        }

        private void OnSelectedItemChanged(string id)
        {
            RegenerateExample(id);
        }

        private void RegenerateExample(string id)
        {
            var generator = _generatorContext.Get(id);
            var task = generator.Generate();
            _random.ClearSymbols();
            _random.ClearNames();
            _view.SetExampleText(id, _taskWriter.WriteAll(task));
        }
    }

    internal static class TaskGeneratorChoiceExtensions
    {
        public static bool TryGetChoice(this ITaskGenerator generator, string id, out ChoiceValue choice)
        {
            foreach (var value in generator)
            {
                if (value.Id == id && value is ChoiceValue cv)
                {
                    choice = cv;
                    return true;
                }
            }
            choice = null;
            return false;
        }
    }
}
