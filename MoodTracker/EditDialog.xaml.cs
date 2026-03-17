using System.Windows;
using System.Windows.Controls;

namespace MoodTracker
{
    public partial class EditDialog : Window
    {
        
        public int SelectedLevel { get; private set; }
        public string SelectedColor { get; private set; }
        public string Comment { get; private set; }
        public bool Saved { get; private set; } = false;

        public EditDialog(int currentLevel, string currentColor, string currentComment)
        {
            InitializeComponent();
 
            SelectedLevel = currentLevel;
            SelectedColor = currentColor;
            CommentBox.Text = currentComment;
 
            HighlightCurrentMood(currentLevel);

            this.Owner = Application.Current.MainWindow;
        }

        private void HighlightCurrentMood(int level)
        {
            foreach (var child in MoodButtonsPanel.Children)
            {
                if (child is Button btn)
                {
                    int tagValue = int.Parse(btn.Tag.ToString());
                    if (tagValue == level)
                    {
                        btn.Opacity = 1.0;
                        btn.RenderTransform = new System.Windows.Media.ScaleTransform(1.15, 1.15);
                    }
                    else
                    {
                        btn.Opacity = 0.5;
                        btn.RenderTransform = new System.Windows.Media.ScaleTransform(1.0, 1.0);
                    }
                }
            }
        }

        private void MoodButton_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            SelectedLevel = int.Parse(btn.Tag.ToString());

            switch (SelectedLevel)
            {
                case 1: SelectedColor = "#FF6B6B"; break;
                case 2: SelectedColor = "#FFA500"; break;
                case 3: SelectedColor = "#FFD700"; break;
                case 4: SelectedColor = "#90EE90"; break;
                case 5: SelectedColor = "#32CD32"; break;
            }

 
            foreach (var child in MoodButtonsPanel.Children)
            {
                if (child is Button otherBtn)
                {
                    int tagValue = int.Parse(otherBtn.Tag.ToString());
                    if (tagValue == SelectedLevel)
                    {
                        otherBtn.Opacity = 1.0;
                        otherBtn.RenderTransform = new System.Windows.Media.ScaleTransform(1.15, 1.15);
                    }
                    else
                    {
                        otherBtn.Opacity = 0.5;
                        otherBtn.RenderTransform = new System.Windows.Media.ScaleTransform(1.0, 1.0);
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedLevel == 0)
            {
                MessageBox.Show("Выберите настроение!");
                return;
            }

            Comment = CommentBox.Text;
            Saved = true;
            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Saved = false;
            this.Close();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}