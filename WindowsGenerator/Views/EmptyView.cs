namespace WindowsGenerator.Views
{
    public class EmptyView : View
    {
        public EmptyView(string generatorId)
        {
            Id = generatorId;
        }

        public override string Id { get; }
    }
}