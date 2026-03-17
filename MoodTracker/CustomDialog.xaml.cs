using System.Windows;

namespace MoodTracker
{
    public partial class CustomDialog : Window
    {
        public bool Result { get; private set; } = false;

        public CustomDialog(string message)
        {
            InitializeComponent();
            MessageText.Text = message;
            this.Owner = Application.Current.MainWindow;
        }

        private void BtnYes_Click(object sender, RoutedEventArgs e)
        {
            Result = true;
            this.Close();
        }

        private void BtnNo_Click(object sender, RoutedEventArgs e)
        {
            Result = false;
            this.Close();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}