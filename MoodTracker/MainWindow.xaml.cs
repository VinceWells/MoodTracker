using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MoodTracker
{
    public partial class MainWindow : Window
    {

        private List<MoodEntry> _allEntries;


        private int _selectedLevel = 0;
        private string _selectedColor = "";

        public MainWindow()
        {
            InitializeComponent();


            _allEntries = DataManager.LoadData();

            RefreshHistoryList();
        }


        private void MoodButton_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;

            _selectedLevel = int.Parse(btn.Tag.ToString());

            switch (_selectedLevel)
            {
                case 1: _selectedColor = "#FF6B6B"; break;
                case 2: _selectedColor = "#FFA500"; break;
                case 3: _selectedColor = "#FFD700"; break;
                case 4: _selectedColor = "#90EE90"; break;
                case 5: _selectedColor = "#32CD32"; break;
            }

            var allButtons = FindVisualChildren<Button>(this);

            int tagValue;

            foreach (var otherBtn in allButtons)
            {

                if (otherBtn.Tag != null && int.TryParse(otherBtn.Tag.ToString(), out tagValue))
                {
                    if (tagValue == _selectedLevel)
                    {

                        otherBtn.Opacity = 1.0;
                        otherBtn.RenderTransform = new ScaleTransform(1.15, 1.15);
                    }
                    else
                    {

                        otherBtn.Opacity = 0.3;
                        otherBtn.RenderTransform = new ScaleTransform(1.0, 1.0);
                    }
                }
            }



            StatusMessage.Text = "Настроение выбрано || Добавьте комментарий и нажмите Сохранить";
            StatusMessage.Visibility = Visibility.Visible;
            StatusMessage.Foreground = Brushes.Gray;
            StatusMessage.FontSize = 10;
        }

        private void ResetMoodButtons()
        {
            // Проходимся по всем детям панели кнопок
            foreach (var child in MoodButtonsPanel.Children)
            {
                if (child is Button btn)
                {
                    btn.Opacity = 1.0; // Делаем кнопку полностью видимой
                    btn.RenderTransform = new ScaleTransform(1.0, 1.0); // вернуть размер к нормальному
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {

            if (_selectedLevel == 0)
            {
                MessageBox.Show("Пожалуйста, сначала выберите настроение (нажмите на смайлик)!");
                return;
            }

            var newEntry = new MoodEntry
            {
                Timestamp = DateTime.Now,
                Level = _selectedLevel,
                Comment = CommentBox.Text,
                ColorName = _selectedColor
            };


            _allEntries.Add(newEntry);
            DataManager.SaveData(_allEntries);


            RefreshHistoryList();

            CommentBox.Clear();
            _selectedLevel = 0;

            ResetMoodButtons();

            StatusMessage.Text = "Запись успешно сохранена!";
            StatusMessage.Foreground = Brushes.Green;
        }

        public static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj == null) yield break;
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                if (child is T t) yield return t;
                foreach (T childOfChild in FindVisualChildren<T>(child)) yield return childOfChild;
            }
        }


        private void RefreshHistoryList()
        {

            var sortedEntries = _allEntries.OrderByDescending(x => x.Timestamp).ToList();


            var displayList = new List<object>();

            DateTime? lastDate = null;

            foreach (var entry in sortedEntries)
            {

                DateTime currentDate = entry.Timestamp.Date;


                if (lastDate != currentDate)
                {
                    string headerText = currentDate == DateTime.Today ? "Сегодня" :
                                        currentDate == DateTime.Today.AddDays(-1) ? "Вчера" :
                                        currentDate.ToString("dd MMMM yyyy");


                    displayList.Add(new DayHeader { Text = headerText });

                    lastDate = currentDate;
                }


                displayList.Add(entry);
            }

            HistoryList.ItemsSource = displayList;
        }

        private void BtnStatistics_Click(object sender, RoutedEventArgs e)
        {
            var statsWindow = new StatisticsWindow(_allEntries);
            statsWindow.ShowDialog();
        }

        private void BtnSleepTracker_Click(object sender, RoutedEventArgs e)
        {
            var sleepWindow = new SleepTrackerWindow();
            sleepWindow.ShowDialog();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button deleteButton)
            {
                if (deleteButton.DataContext is MoodEntry entryToDelete)
                {
                    // Создаём наше кастомное окно
                    string question = $"Удалить запись за {entryToDelete.Timestamp:HH:mm}?\n\n«{entryToDelete.Comment}»";
                    var dialog = new CustomDialog(question);

                    // Показываем окно
                    dialog.ShowDialog();

                    // Проверяем результат
                    if (dialog.Result == true)
                    {
                        _allEntries.Remove(entryToDelete);
                        DataManager.SaveData(_allEntries);
                        RefreshHistoryList();

                        StatusMessage.Text = "Запись удалена";
                        StatusMessage.Foreground = Brushes.Red;
                        StatusMessage.Visibility = Visibility.Visible;
                    }
                }
            }
        }


        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button editButton)
            {
                if (editButton.DataContext is MoodEntry entryToEdit)
                {
                    // Создаём окно редактирования с текущими данными
                    var dialog = new EditDialog(
                        entryToEdit.Level,
                        entryToEdit.ColorName,
                        entryToEdit.Comment
                    );

                    // Показываем окно
                    dialog.ShowDialog();

                    // Если пользователь нажал "Сохранить"
                    if (dialog.Saved == true)
                    {
                        // Обновляем запись новыми данными
                        entryToEdit.Level = dialog.SelectedLevel;
                        entryToEdit.ColorName = dialog.SelectedColor;
                        entryToEdit.Comment = dialog.Comment;
                        // Timestamp НЕ меняем!

                        // Сохраняем и обновляем список
                        DataManager.SaveData(_allEntries);
                        RefreshHistoryList();

                        StatusMessage.Text = "Запись обновлена";
                        StatusMessage.Foreground = Brushes.Green;
                        StatusMessage.Visibility = Visibility.Visible;
                    }
                }
            }
        }

    }
}