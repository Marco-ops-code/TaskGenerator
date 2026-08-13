using System.Collections.Generic;
using System.Linq;
using WindowsGenerator.Views.Tabs;
using MaterialSkin;
using TaskEngine.Contexts;
using TaskEngine.Views;

namespace WindowsGenerator.Views
{
    public class ViewContext: IViewContext
    {
        public IMainView MainView { get; }
        public ITaskChooseView TaskChooseView { get; }
        public ICreateDocumentView CreateDocumentView { get; }
        public IHomePageView HomePageView { get; }

        private readonly GeneratorViews _generatorViews = new GeneratorViews();
        private readonly List<IdentifiedTabPage> _tabs = new List<IdentifiedTabPage>();

        public IEnumerable<IdentifiedTabPage> TabPages => _tabs;

        public ViewContext(TaskGeneratorContext generatorContext, IMainView mainView, MaterialSkinManager skinManager)
        {
            MainView = mainView;
            var generatingViewFactory = new GeneratingViewFactory();

            foreach (var generator in generatorContext.TaskGenerators)
            {
                var rowCount = generator.Count() > 8 ? 2 : 1;
                AddTaskView(generatingViewFactory.Create(generator, rowCount));
            }

            TaskChooseView = new TaskChooseTabPage();

            var createViewDocument = new CreateDocumentTabPage();
            CreateDocumentView = createViewDocument;

            var homePage = new HomeTabPage();
            HomePageView = homePage;

            _tabs.Add(homePage);
            _tabs.Add((IdentifiedTabPage)TaskChooseView);
            _tabs.Add(createViewDocument);
        }

        private void AddTaskView<TView>(TView view)
            where TView : IView
        {
            _generatorViews.Add(view.Id, view);
        }
    }
}
