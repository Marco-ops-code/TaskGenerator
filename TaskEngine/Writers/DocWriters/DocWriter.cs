using System;
using System.Collections.Generic;
using System.Linq;
using TaskEngine.Models.Tasks.Texts;

namespace TaskEngine.Writers.DocWriters
{
    public class DocWriter: IDocWriter
    {
        private readonly DocumentFactory _factory = new DocumentFactory();

        public FontSettings TitleFont { get; } = new FontSettings();
        public FontSettings TextFont { get; } = new FontSettings();
        
        public string TitleText { get; set; }

        public DocWriter()
        {
            TitleFont.Size = 16;
        }
        
        public void Write(string filename, IEnumerable<ITextTask> textTasks, int variantNumber, bool includeAnswersSection)
        {
            using var doc = _factory.Create(filename);
            doc.TextFont.Font = TextFont.Font;
            doc.TextFont.Size = TextFont.Size;

            doc.TitleFont.Font = TitleFont.Font;
            doc.TitleFont.Size = TitleFont.Size;
            
            doc.AddTitle(TitleText);
            doc.AddTitle($"Вариант №{variantNumber}");
            doc.AddSpace();

            var taskIndex = 1;
            var tasks = textTasks.ToList();
            foreach (var textTask in tasks)
            {
                switch (textTask)
                {
                    case IVariantsTextTask variantsTextTask: WriteVariantsTask(variantsTextTask, taskIndex, doc);
                        break;
                    case { }: WriteTask(textTask, taskIndex, doc);
                        break;
                }
                
                doc.AddSpace();
                taskIndex++;
            }
            
            if (includeAnswersSection)
            {
                doc.InsertPageBreak();
                WriteAnswers(tasks, doc);
            }
            
            doc.Save(filename);
        }

        public void WriteAnswersOnly(string filename, IEnumerable<ITextTask> textTasks, int variantNumber)
        {
            using var doc = _factory.Create(filename);
            doc.TextFont.Font = TextFont.Font;
            doc.TextFont.Size = TextFont.Size;

            doc.TitleFont.Font = TitleFont.Font;
            doc.TitleFont.Size = TitleFont.Size;

            doc.AddTitle(TitleText);
            doc.AddTitle($"Вариант №{variantNumber}");
            doc.AddSpace();

            var tasks = textTasks.ToList();
            WriteAnswers(tasks, doc);

            doc.Save(filename);
        }

        private void WriteVariantsTask(IVariantsTextTask textTask, int index, Document document)
        {
            WriteTask(textTask, index, document);
            int taskIndex = 1;
            
            foreach (var variant in textTask.Variants)
            {
                document.AddText($"{taskIndex}) {variant}");
                taskIndex++;
            }
        }
        
        private void WriteTask(ITextTask textTask, int index, Document document)
        {
            if (string.IsNullOrEmpty(textTask.Task))
            {
                document.AddText($"№ {index}.");
                return;
            }

            var lines = textTask.Task.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            document.AddText($"№ {index}. {lines[0]}");
            for (int i = 1; i < lines.Length; i++)
                document.AddText(lines[i]);
        }

        private void WriteAnswers(IEnumerable<ITextTask> textTasks, Document doc)
        {
            doc.AddTitle("Ответы");
            doc.AddSpace();

            int taskIndex = 1;
            foreach (var textTask in textTasks)
            {
                var answerLines = textTask.Answer.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
                doc.AddText($"{taskIndex}) {answerLines[0]}");
                for (int i = 1; i < answerLines.Length; i++)
                    doc.AddText(answerLines[i]);
                taskIndex++;
            }
        }
    }
}