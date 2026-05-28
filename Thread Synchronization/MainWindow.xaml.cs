using Microsoft.Win32;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;

namespace Thread_Synchronization
{
    public partial class MainWindow : Window
    {
        private static readonly char[] PunctuationMarks =
        [
            '.', ',', ';', ':', '\u2013', '\u2014', '\u2012', '\u2026',
            '!', '?', '"', '\'', '\u00AB', '\u00BB', '(', ')', '{', '}',
            '[', ']', '<', '>', '/'
        ];

        public MainWindow()
        {
            InitializeComponent();
        }

        private void SelectDirectoryButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFolderDialog dialog = new()
            {
                Title = "Оберіть директорію з текстовими файлами"
            };

            if (dialog.ShowDialog() == true)
            {
                DirectoryTextBox.Text = dialog.FolderName;
            }
        }

        private async void AnalyzeButton_Click(object sender, RoutedEventArgs e)
        {
            string directory = DirectoryTextBox.Text;

            if (!Directory.Exists(directory))
            {
                MessageBox.Show("Оберіть існуючу директорію.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            StatusTextBlock.Text = "Виконується аналіз...";
            FilesDataGrid.ItemsSource = null;
            UpdateTotals(new TextAnalysisResult());

            AnalysisData analysisData = await Task.Run(() => AnalyzeDirectory(directory));

            FilesDataGrid.ItemsSource = analysisData.Files;
            UpdateTotals(analysisData.Total);
            StatusTextBlock.Text = $"Опрацьовано файлів: {analysisData.Files.Count}";
        }

        private static AnalysisData AnalyzeDirectory(string directory)
        {
            string[] files = Directory.GetFiles(directory, "*.txt");
            TextAnalysisResult total = new();
            List<FileAnalysisItem> fileResults = [];
            object fileResultsSyncRoot = new();
            List<Thread> threads = [];

            foreach (string file in files)
            {
                Thread thread = new(() =>
                {
                    FileAnalysisItem item = AnalyzeFile(file);
                    total.Add(item.Words, item.Lines, item.Punctuation);

                    Monitor.Enter(fileResultsSyncRoot);
                    try
                    {
                        fileResults.Add(item);
                    }
                    finally
                    {
                        Monitor.Exit(fileResultsSyncRoot);
                    }
                });

                threads.Add(thread);
                thread.Start();
            }

            foreach (Thread thread in threads)
            {
                thread.Join();
            }

            return new AnalysisData(fileResults.OrderBy(result => result.FileName).ToList(), total);
        }

        private static FileAnalysisItem AnalyzeFile(string file)
        {
            string text = File.ReadAllText(file);

            return new FileAnalysisItem
            {
                FileName = Path.GetFileName(file),
                Words = Regex.Matches(text, @"\b[\p{L}\p{N}]+\b").Count,
                Lines = File.ReadLines(file).Count(),
                Punctuation = text.Count(PunctuationMarks.Contains)
            };
        }

        private void UpdateTotals(TextAnalysisResult total)
        {
            TotalWordsTextBlock.Text = $"слів {total.Words}";
            TotalLinesTextBlock.Text = $"рядків {total.Lines}";
            TotalPunctuationTextBlock.Text = $"розділових знаків {total.Punctuation}";
        }

        private sealed record AnalysisData(List<FileAnalysisItem> Files, TextAnalysisResult Total);
    }
}
