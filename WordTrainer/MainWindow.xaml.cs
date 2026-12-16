using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WordTrainer
{
    public partial class MainWindow : Window
    {
        private readonly CWordDictionary dictionary = new CWordDictionary();
        private readonly CStatistics statistics = new CStatistics();
        private readonly CTrainer trainer;

        private readonly IDataStorage<List<CWord>> wordsStorage;
        private readonly IDataStorage<CStatisticsData> statisticsStorage;

        private bool updatingWordSelection;

        public MainWindow()
        {
            InitializeComponent();

            string dataDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WordTrainer");
            wordsStorage = new JsonStorage<List<CWord>>(Path.Combine(dataDir, "words.json"));
            statisticsStorage = new JsonStorage<CStatisticsData>(Path.Combine(dataDir, "statistics.json"));

            trainer = new CTrainer(dictionary, statistics);

            dictionary.WordAdded += Dictionary_WordAdded;
            dictionary.DictionaryLoaded += Dictionary_Loaded;
            statistics.Changed += Statistics_Changed;
            trainer.ExerciseStarted += Trainer_ExerciseStarted;
            trainer.AnswerChecked += Trainer_AnswerChecked;
            Closing += MainWindow_Closing;

            DirectionBox.SelectedIndex = 0;
            LoadAtStartup();
            ShowStatistics();
        }

        private void LoadAtStartup()
        {
            try
            {
                if (wordsStorage.Exists)
                {
                    dictionary.Load(wordsStorage);
                }
                else
                {
                    var defaultWords = new JsonStorage<List<CWord>>(Path.Combine(AppContext.BaseDirectory, "Data", "words.json"));
                    if (defaultWords.Exists)
                    {
                        dictionary.Load(defaultWords);
                        dictionary.Save(wordsStorage);
                    }
                }

                if (statisticsStorage.Exists)
                    statistics.Restore(statisticsStorage.Load());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить данные: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            if (dictionary.Count == 0)
                ShowEmptyState("Словарь пуст. Добавьте слова кнопкой \"Добавить слово...\".");
        }

        private void SaveAll()
        {
            try
            {
                dictionary.Save(wordsStorage);
                statisticsStorage.Save(statistics.ToData());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить данные: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void MainWindow_Closing(object? sender, CancelEventArgs e)
        {
            SaveAll();
        }

        private void SaveToFileButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Title = "Сохранить словарь",
                Filter = "JSON файлы (*.json)|*.json",
                DefaultExt = ".json",
                FileName = "words"
            };
            if (dialog.ShowDialog() != true)
                return;

            try
            {
                dictionary.Save(new JsonStorage<List<CWord>>(dialog.FileName));
                StatusText.Text = "Словарь сохранён: " + dialog.FileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void LoadFromFileButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Загрузить словарь",
                Filter = "JSON файлы (*.json)|*.json"
            };
            if (dialog.ShowDialog() != true)
                return;

            try
            {
                dictionary.Load(new JsonStorage<List<CWord>>(dialog.FileName));
                dictionary.Save(wordsStorage);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void Dictionary_Loaded(object? sender, EventArgs e)
        {
            RefreshCategories(null);
        }

        private void Dictionary_WordAdded(object? sender, WordEventArgs e)
        {
            RefreshCategories(e.Word.Category);
            SaveAll();
            StatusText.Text = $"Добавлено слово: {e.Word.Foreign} - {e.Word.Translation} ({e.Word.Category})";
        }

        private void Statistics_Changed(object? sender, EventArgs e)
        {
            ShowStatistics();
        }

        private void Trainer_ExerciseStarted(object? sender, ExerciseEventArgs e)
        {
            CExercise exercise = e.Exercise;
            InstructionText.Text = exercise.Instruction;
            QuestionText.Text = exercise.Question;
            ResultText.Text = "";

            OptionsPanel.Children.Clear();
            foreach (string option in exercise.Options)
            {
                var button = new Button
                {
                    Content = option,
                    Tag = option,
                    Width = 220,
                    Height = 50,
                    FontSize = 18,
                    Margin = new Thickness(6)
                };
                button.Click += OptionButton_Click;
                OptionsPanel.Children.Add(button);
            }

            updatingWordSelection = true;
            WordsListBox.SelectedItem = exercise.Word;
            updatingWordSelection = false;
        }

        private void Trainer_AnswerChecked(object? sender, AnswerEventArgs e)
        {
            foreach (object child in OptionsPanel.Children)
            {
                if (child is Button button && button.Tag is string option)
                {
                    if (e.Exercise.IsCorrect(option))
                        button.Background = Brushes.LightGreen;
                    else if (option == e.SelectedAnswer)
                        button.Background = Brushes.LightCoral;
                }
            }

            if (e.IsCorrect)
            {
                ResultText.Text = "Верно!";
                ResultText.Foreground = Brushes.ForestGreen;
            }
            else
            {
                ResultText.Text = "Неверно. Правильный ответ: " + e.Exercise.CorrectAnswer;
                ResultText.Foreground = Brushes.Crimson;
            }
        }

        private void OptionButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string answer)
                trainer.Answer(answer);
        }

        private void CategoryBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshWords();
            StartRandomInCurrentCategory();
        }

        private void DirectionBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (trainer == null)
                return;

            trainer.Direction = DirectionBox.SelectedIndex == 1
                ? TrainingDirection.NativeToForeign
                : TrainingDirection.ForeignToNative;

            RefreshWords();
            if (trainer.CurrentExercise != null && trainer.CanTrain)
                trainer.StartExercise(trainer.CurrentExercise.Word);
        }

        private void WordsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (updatingWordSelection)
                return;

            if (WordsListBox.SelectedItem is CWord word && trainer.CanTrain)
                trainer.StartExercise(word);
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            StartRandomInCurrentCategory();
        }

        private void AddWordButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddWordWindow(dictionary.GetCategories(), CategoryBox.SelectedItem as string)
            {
                Owner = this
            };

            if (dialog.ShowDialog() != true || dialog.CreatedWord == null)
                return;

            try
            {
                dictionary.AddWord(dialog.CreatedWord);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Слово не добавлено", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ResetStatisticsButton_Click(object sender, RoutedEventArgs e)
        {
            var answer = MessageBox.Show("Сбросить статистику ответов?", "Статистика",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (answer == MessageBoxResult.Yes)
            {
                statistics.Reset();
                SaveAll();
            }
        }

        private void RefreshCategories(string? categoryToSelect)
        {
            List<string> categories = dictionary.GetCategories();
            CategoryBox.ItemsSource = categories;

            if (categories.Count == 0)
            {
                WordsListBox.ItemsSource = null;
                ShowEmptyState("Словарь пуст. Добавьте слова кнопкой \"Добавить слово...\".");
                return;
            }

            string? match = categoryToSelect == null
                ? null
                : categories.Find(c => string.Equals(c, categoryToSelect, StringComparison.OrdinalIgnoreCase));
            CategoryBox.SelectedItem = match ?? categories[0];
            StatusText.Text = $"Слов в словаре: {dictionary.Count}, категорий: {categories.Count}";
        }

        private void RefreshWords()
        {
            if (CategoryBox.SelectedItem is not string category)
            {
                WordsListBox.ItemsSource = null;
                return;
            }

            WordsListBox.DisplayMemberPath = trainer.Direction == TrainingDirection.ForeignToNative
                ? nameof(CWord.Foreign)
                : nameof(CWord.Translation);
            WordsListBox.ItemsSource = dictionary.GetWords(category);
        }

        private void StartRandomInCurrentCategory()
        {
            if (CategoryBox.SelectedItem is not string category)
                return;

            if (!trainer.CanTrain)
            {
                ShowEmptyState($"Для тренировки нужно хотя бы {CTrainer.MinWordsForExercise} слова в словаре.");
                return;
            }

            trainer.StartRandomExercise(category);
        }

        private void ShowEmptyState(string message)
        {
            InstructionText.Text = "";
            QuestionText.Text = "";
            OptionsPanel.Children.Clear();
            ResultText.Text = message;
            ResultText.Foreground = Brushes.DimGray;
        }

        private void ShowStatistics()
        {
            CorrectText.Text = "Правильно: " + statistics.Correct;
            WrongText.Text = "Неправильно: " + statistics.Wrong;
            TotalText.Text = "Всего ответов: " + statistics.Total;
            AccuracyText.Text = $"Точность: {statistics.Accuracy:F0}%";
            AccuracyBar.Value = statistics.Accuracy;
        }
    }
}
