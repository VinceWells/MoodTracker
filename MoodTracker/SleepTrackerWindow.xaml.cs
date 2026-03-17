using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace MoodTracker
{
    public partial class SleepTrackerWindow : Window
    {
        private List<SleepEntry> _sleepEntries;
        private DateTime _currentMonth;
        private System.Windows.Threading.DispatcherTimer _statusTimer;

        public SleepTrackerWindow()
        {      // === Инициализация таймера для статус-сообщений ===
            _statusTimer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(3) // Показывать 3 секунды
            };
            _statusTimer.Tick += (s, e) =>
            {
                SleepStatus.Visibility = Visibility.Collapsed;
                _statusTimer.Stop();
            };

            _sleepEntries = DataManager.LoadSleepData();
            InitializeComponent();
            _sleepEntries = DataManager.LoadSleepData();
            _currentMonth = DateTime.Today;
            InitializeComboBoxes();
            RenderChart();
            UpdateStatistics();
            this.Owner = Application.Current.MainWindow;
        }

        private void InitializeComboBoxes()
        {
            for (int i = 0; i < 24; i++)
            {
                BedHour.Items.Add(i.ToString("D2"));
                WakeHour.Items.Add(i.ToString("D2"));
            }
            BedHour.SelectedIndex = 23;
            WakeHour.SelectedIndex = 7;

            for (int i = 0; i < 60; i += 5)
            {
                BedMinute.Items.Add(i.ToString("D2"));
                WakeMinute.Items.Add(i.ToString("D2"));
            }
            BedMinute.SelectedIndex = 0;
            WakeMinute.SelectedIndex = 0;
        }

        private void BtnAddSleep_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int bedHour = int.Parse(BedHour.SelectedItem.ToString());
                int bedMinute = int.Parse(BedMinute.SelectedItem.ToString());
                int wakeHour = int.Parse(WakeHour.SelectedItem.ToString());
                int wakeMinute = int.Parse(WakeMinute.SelectedItem.ToString());

                TimeSpan bedTime = new TimeSpan(bedHour, bedMinute, 0);
                TimeSpan wakeTime = new TimeSpan(wakeHour, wakeMinute, 0);

                double duration;
                if (wakeTime > bedTime)
                {
                    duration = (wakeTime - bedTime).TotalHours;
                }
                else
                {
                    duration = (TimeSpan.FromHours(24) - bedTime + wakeTime).TotalHours;
                }

                var newEntry = new SleepEntry
                {
                    Date = DateTime.Today,
                    BedTime = bedTime,
                    WakeTime = wakeTime,
                    SleepDuration = Math.Round(duration, 2)
                };

                var existingEntry = _sleepEntries.FirstOrDefault(x => x.Date.Date == DateTime.Today.Date);
                if (existingEntry != null)
                {
                    _sleepEntries.Remove(existingEntry);
                }

                _sleepEntries.Add(newEntry);
                DataManager.SaveSleepData(_sleepEntries);

                RenderChart();
                UpdateStatistics();

                ShowStatus($"✓ Сохранено: {duration:F1} ч сна");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RenderChart()
        {
            BarsCanvas.Children.Clear();
           
            YAxisCanvas.Children.Clear();

            int year = _currentMonth.Year;
            int month = _currentMonth.Month;
            DateTime firstDay = new DateTime(year, month, 1);
            DateTime lastDay = firstDay.AddMonths(1).AddDays(-1);
            int daysInMonth = lastDay.Day;

            double barWidth = 20;
            double barSpacing = 5;
            double maxHours = 12;
            double chartHeight = 220;  // Чуть выше для запаса

            // Рисуем ось Y (часы)
            for (int h = 0; h <= maxHours; h += 2)
            {
                double y = chartHeight - (h / maxHours * chartHeight);
                var line = new Line
                {
                    X1 = 0,
                    Y1 = y,
                    X2 = daysInMonth * (barWidth + barSpacing),
                    Y2 = y,
                    Stroke = new SolidColorBrush(Color.FromRgb(200, 200, 200)),
                    StrokeThickness = 1
                };
                BarsCanvas.Children.Add(line);

                var text = new TextBlock
                {
                    Text = $"{h}ч",
                    FontSize = 9,
                    Foreground = Brushes.Gray
                };
                Canvas.SetTop(text, y - 5);
                Canvas.SetLeft(text, -30);
                YAxisCanvas.Children.Add(text);
            }

            // Рисуем столбцы для каждого дня
            for (int day = 1; day <= daysInMonth; day++)
            {
                DateTime currentDate = new DateTime(year, month, day);
                var entry = _sleepEntries.FirstOrDefault(x => x.Date.Date == currentDate.Date);
                double duration = entry?.SleepDuration ?? 0;

                // Пропускаем дни без записей
                if (duration <= 0)
                {
                    continue;
                }

                Color barColor = GetSleepColor(duration);
                double barHeight = (duration / maxHours) * chartHeight;
                double x = (day - 1) * (barWidth + barSpacing);

                // === ВАЖНО: Столбец растёт снизу вверх ===
                double y = chartHeight - barHeight;  // Top = низ графика минус высота

                // === СТОЛБЕЦ ===
                var rect = new Rectangle
                {
                    Width = barWidth,
                    Height = barHeight,
                    Fill = new SolidColorBrush(barColor),
                    RadiusX = 3,
                    RadiusY = 3
                };
                Canvas.SetLeft(rect, x);
                Canvas.SetTop(rect, y);  // Позиция сверху
                rect.ToolTip = $"День {day}\n{duration:F1} ч";
                BarsCanvas.Children.Add(rect);

                // === ЦИФРА ЧАСОВ НАД СТОЛБЦОМ ===
                var hoursText = new TextBlock
                {
                    Text = $"{duration:F1}",
                    FontSize = 10,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.DarkSlateGray
                };
                Canvas.SetLeft(hoursText, x + barWidth / 2 - 12);
                Canvas.SetTop(hoursText, y - 18);
                BarsCanvas.Children.Add(hoursText);

                // === НОМЕР ДНЯ ВНУТРИ СТОЛБЦА (внизу) ===
                var dayText = new TextBlock
                {
                    Text = day.ToString(),
                    FontSize = 10,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.White
                };
                Canvas.SetLeft(dayText, x + barWidth / 2 - 8);
                Canvas.SetTop(dayText, y + barHeight - 15);  // Внизу столбца
                BarsCanvas.Children.Add(dayText);
            }

            // === ВАЖНО: Фиксируем высоту Canvas ===
            BarsCanvas.Height = chartHeight;
            BarsCanvas.Width = daysInMonth * (barWidth + barSpacing);
        }


        private Color GetSleepColor(double hours)
        {
            if (hours <= 4)
                return (Color)ColorConverter.ConvertFromString("#BBDEFB");
            if (hours <= 6)
                return (Color)ColorConverter.ConvertFromString("#64B5F6");
            if (hours <= 8)
                return (Color)ColorConverter.ConvertFromString("#1E88E5");
            if (hours <= 9)
                return (Color)ColorConverter.ConvertFromString("#1565C0");
            return (Color)ColorConverter.ConvertFromString("#0D47A1");
        }

        private void UpdateStatistics()
        {
            // Фильтруем записи за текущий месяц
            var monthEntries = _sleepEntries
                .Where(x => x.Date.Month == _currentMonth.Month && x.Date.Year == _currentMonth.Year)
                .ToList();

            // === ВАЖНО: Если записей нет — показываем прочерки, а не нули ===
            if (!monthEntries.Any())
            {
                LblAverage.Text = "—";
                LblMin.Text = "—";
                LblMax.Text = "—";
                LblQuality.Text = "—";
                LblTrend.Text = "—";
                return;
            }

            // Средняя продолжительность
            double avg = monthEntries.Average(x => x.SleepDuration);
            LblAverage.Text = $"{avg:F1} ч";

            // Мин/Макс — считаем ТОЛЬКО по реальным записям
            double min = monthEntries.Min(x => x.SleepDuration);
            double max = monthEntries.Max(x => x.SleepDuration);
            LblMin.Text = $"{min:F1} ч";
            LblMax.Text = $"{max:F1} ч";

            // Качество (7+ часов)
            int qualityNights = monthEntries.Count(x => x.SleepDuration >= 7);
            int qualityPercent = (int)Math.Round((double)qualityNights / monthEntries.Count * 100);
            LblQuality.Text = $"{qualityPercent}%";

            // Тренд
            var sortedEntries = monthEntries.OrderBy(x => x.Date).ToList();
            int midPoint = sortedEntries.Count / 2;

            if (midPoint > 0)
            {
                var firstHalf = sortedEntries.Take(midPoint);
                var secondHalf = sortedEntries.Skip(midPoint);

                if (firstHalf.Any() && secondHalf.Any())
                {
                    double firstAvg = firstHalf.Average(x => x.SleepDuration);
                    double secondAvg = secondHalf.Average(x => x.SleepDuration);
                    double diff = secondAvg - firstAvg;

                    if (diff > 0.5)
                    {
                        LblTrend.Text = "📈 Улучшение";
                        LblTrend.Foreground = Brushes.Green;
                    }
                    else if (diff < -0.5)
                    {
                        LblTrend.Text = "📉 Ухудшение";
                        LblTrend.Foreground = Brushes.Red;
                    }
                    else
                    {
                        LblTrend.Text = "➡️ Стабильно";
                        LblTrend.Foreground = Brushes.Gray;
                    }
                    return;
                }
            }

            LblTrend.Text = "—";
            LblTrend.Foreground = Brushes.Gray;
        }

        private void Window_DragMove(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }
        // Метод для кнопки закрытия
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // Показывает статус-сообщение и скрывает его через 3 секунды
        private void ShowStatus(string message, bool isSuccess = true)
        {
            SleepStatus.Text = message;
            SleepStatus.Foreground = isSuccess ? Brushes.Green : Brushes.Red;
            SleepStatus.Visibility = Visibility.Visible;

            // Перезапускаем таймер
            _statusTimer.Stop();
            _statusTimer.Start();
        }
    }
}