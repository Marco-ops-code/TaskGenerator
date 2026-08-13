using System;
using System.Collections.Generic;
using System.Linq;
using TaskEngine.Extensions;

namespace TaskEngine.Writers.TaskWriters
{
    public class DoubleTaskWriter : BaseTaskWriter<double>
    {
        public DoubleTaskWriter(Random random) : base(random) { }

        protected override string GetAnswer(IList<double> answers)
        {
            return answers.Count == 1 ? FormatDouble(answers[0]) : answers.Select(FormatDouble).GetStringRepresentation();
        }

        protected override IEnumerable<string> GetVariants(IEnumerable<double> variants)
        {
            return variants.Select(FormatDouble);
        }

        private static string FormatDouble(double value)
        {
            if (Math.Abs(value - (int)value) < 1e-9)
                return ((int)value).ToString();
            return value.ToString("F4").TrimEnd('0').TrimEnd('.');
        }
    }
}
