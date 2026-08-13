using System;

namespace TaskEngine.Models.Values
{
    public class ChoiceValue : IValue
    {
        public ChoiceValue(string id, string[] options)
        {
            Id = id;
            Options = options ?? new string[0];
            if (Options.Length > 0)
                _selectedIndex = 0;
        }

        public string Id { get; }
        public string[] Options { get; }

        private int _selectedIndex;
        public int SelectedIndex
        {
            get => _selectedIndex;
            set
            {
                if (value >= 0 && value < Options.Length && _selectedIndex != value)
                {
                    _selectedIndex = value;
                    SelectedIndexChanged?.Invoke(_selectedIndex);
                }
            }
        }

        public event Action<int> SelectedIndexChanged = i => { };
    }
}
