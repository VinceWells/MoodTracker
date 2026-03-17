using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Input;

namespace MoodTracker
{
    public partial class StatisticsWindow : Window
    {
        private DateTime _currentMonth;
        private List<MoodEntry> _allEntries;

        public StatisticsWindow(List<MoodEntry> entries)
        {
            InitializeComponent();
            _allEntries = entries;
            _currentMonth = DateTime.Today;
            RenderCalendar();
            this.Owner = Application.Current.MainWindow;
        }

        private void RenderCalendar()
        {
            // Обновляем заголовок
            MonthLabel.Text = _currentMonth.ToString("MMMM yyyy").ToUpper();

            // Очищаем сетку дней
            DaysGrid.Children.Clear();

            // Получаем первый и последний день месяца
            int year = _currentMonth.Year;
            int month = _currentMonth.Month;
            DateTime firstDay = new DateTime(year, month, 1);
            DateTime lastDay = firstDay.AddMonths(1).AddDays(-1);

            // Определяем день недели для первого дня (0=Воскресенье, 1=Понедельник...)
            int startDayOfWeek = (int)firstDay.DayOfWeek;
            if (startDayOfWeek == 0) startDayOfWeek = 7; // Делаем Воскресенье = 7
            startDayOfWeek -= 1; // Сдвиг: Понедельник = 0

            // Добавляем пустые ячейки до первого дня месяца
            for (int i = 0; i < startDayOfWeek; i++)
            {
                var emptyCell = new Border
                {
                    Background = Brushes.Transparent,
                    Margin = new Thickness(2)
                };
                DaysGrid.Children.Add(emptyCell);
            }

            // Заполняем дни месяца
            for (int day = 1; day <= lastDay.Day; day++)
            {
                DateTime currentDate = new DateTime(year, month, day);
                string color = GetPredominantMoodColor(currentDate);

                var cell = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color)),
                    CornerRadius = new CornerRadius(4),
                    Margin = new Thickness(2),
                    ToolTip = $"{currentDate:dd.MM.yyyy}\n{GetDayStats(currentDate)}"
                };

                // Добавляем номер дня
                var dayNumber = new TextBlock
                {
                    Text = day.ToString(),
                    FontSize = 10,
                    FontWeight = FontWeight.FromOpenTypeWeight(600),
                    Foreground = Brushes.Gray,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Top,
                    Margin = new Thickness(4, 2, 4, 0),
                    Opacity = 0.7
                };

                // Размещаем текст внутри ячейки
                cell.Child = dayNumber;

                // Добавляем эффект при наведении
                cell.MouseEnter += (s, e) =>
                {
                    cell.RenderTransform = new ScaleTransform(1.1, 1.1);
                    cell.RenderTransformOrigin = new Point(0.5, 0.5);
                    Panel.SetZIndex(cell, 1);
                };
                cell.MouseLeave += (s, e) =>
                {
                    cell.RenderTransform = new ScaleTransform(1.0, 1.0);
                    Panel.SetZIndex(cell, 0);
                };

                DaysGrid.Children.Add(cell);
            }
        }

        private string GetPredominantMoodColor(DateTime date)
        {
            // Получаем все записи за этот день
            var dayEntries = _allEntries
                .Where(e => e.Timestamp.Date == date.Date)
                .ToList();

            if (!dayEntries.Any())
                return "#E0E0E0"; // Нет данных - серый

            // Находим преобладающее настроение (по количеству записей)
            var predominantMood = dayEntries
                .GroupBy(e => e.Level)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault();

            if (predominantMood == null)
                return "#E0E0E0";

            // Возвращаем цвет по уровню
            switch (predominantMood.Key)
            {
                case 1: return "#FF6B6B"; // Красный
                case 2: return "#FFA500"; // Оранжевый
                case 3: return "#FFD700"; // Жёлтый
                case 4: return "#90EE90"; // Светло-зелёный
                case 5: return "#32CD32"; // Ярко-зелёный
                default: return "#E0E0E0";
            }
        }

        private string GetDayStats(DateTime date)
        {
            var dayEntries = _allEntries
                .Where(e => e.Timestamp.Date == date.Date)
                .ToList();

            if (!dayEntries.Any())
                return "Нет записей";

            int avgMood = (int)Math.Round(dayEntries.Average(e => e.Level));
            string moodText = avgMood switch
            {
                1 => "Очень плохое",
                2 => "Плохое",
                3 => "Нормальное",
                4 => "Хорошее",
                5 => "Отличное",
                _ => "Неизвестно"
            };

            return $"Записей: {dayEntries.Count}\nСреднее: {moodText}";
        }

        private void BtnPrevMonth_Click(object sender, RoutedEventArgs e)
        {
            _currentMonth = _currentMonth.AddMonths(-1);
            RenderCalendar();
        }

        private void BtnNextMonth_Click(object sender, RoutedEventArgs e)
        {
            // Не позволяем уйти в будущее
            if (_currentMonth < DateTime.Today)
            {
                _currentMonth = _currentMonth.AddMonths(1);
                RenderCalendar();
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        // Метод для таскания окна
        private void Window_DragMove(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }
    }
}