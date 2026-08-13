using System;

namespace TaskEngine.Views
{
    public interface ICreateDocumentView: IView
    {
        event Action GenerateButtonClicked;
        event Action GenerateAnswersOnlyButtonClicked;
        event Action FileDialogButtonClicked;

        string FileName { get; set; }
        string TitleText { get; set; }
        int FileCount { get; set; }
        string Path { get; set; }
        void ShowMessage(string message);
        bool TryGetFolderPath(out string path);
        
        string TitleFont { get; set; }
        string TextFont { get; set; }
        int TitleFontSize { get; set; }
        int TextFontSize { get; set; }
        bool IsCreateDirectory { get; set; }
        /// <summary>В конце документа: раздел с ответами (как раньше).</summary>
        bool IncludeAnswersInDocument { get; set; }
        /// <summary>Дополнительно создать файл «…_Ответы.docx» с теми же ответами.</summary>
        bool SaveAnswersToSeparateFile { get; set; }
    }
}