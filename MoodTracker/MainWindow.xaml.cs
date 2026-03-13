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

             
             
            StatusMessage.Text = "Настроение выбрано! Добавьте комментарий и нажмите Сохранить.";
            StatusMessage.Visibility = Visibility.Visible;
            StatusMessage.Foreground = Brushes.Blue;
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

            StatusMessage.Text = "Запись успешно сохранена!";
            StatusMessage.Foreground = Brushes.Green;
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

                    
                    displayList.Add(new { IsHeader = true, Text = headerText });

                    lastDate = currentDate;
                }

                
                displayList.Add(entry);
            }

 
            HistoryList.ItemsSource = displayList;
        }
    }
}