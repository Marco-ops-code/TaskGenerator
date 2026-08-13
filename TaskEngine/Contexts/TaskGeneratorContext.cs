using System;
using System.Collections.Generic;
using TaskEngine.Generators.Tasks;
using TaskEngine.Generators.Tasks.Matrix;
using TaskEngine.Writers;


namespace TaskEngine.Contexts
{
    public class TaskGeneratorContext
    {
        private readonly Dictionary<string, ITaskGenerator> _idsAndGenerators = new Dictionary<string, ITaskGenerator>();
        
        public TaskGeneratorContext(Random random, ISetWriter setWriter)
        {
            Add(new MatrixDeterminantTaskGenerator(random, TaskIds.MatrixDeterminantTask, setWriter));
            Add(new MatrixRankTaskGenerator(random, TaskIds.MatrixRankTask, setWriter));
            Add(new LinearSystemSolveTaskGenerator(random, TaskIds.LinearSystemSolveTask, setWriter));
            Add(new MatrixEquationAXBTaskGenerator(random, TaskIds.MatrixEquationAXBTask, setWriter));
            Add(new MatrixEquationXABTaskGenerator(random, TaskIds.MatrixEquationXABTask, setWriter));
            Add(new MatrixMultiplicationTaskGenerator(random, TaskIds.MatrixMultiplicationTask, setWriter));
            Add(new MatrixInverseTaskGenerator(random, TaskIds.MatrixInverseTaskFR, setWriter));
            Add(new ParameterDeterminantTaskGenerator(random, TaskIds.ParameterDeterminantTask, setWriter));
        }

        public IEnumerable<ITaskGenerator> TaskGenerators => _idsAndGenerators.Values;
        public ITaskGenerator Get(string id) => _idsAndGenerators[id];
        

        private void Add(ITaskGenerator generator)
        { 
            _idsAndGenerators.Add(generator.Id, generator);
        }
    }
}
