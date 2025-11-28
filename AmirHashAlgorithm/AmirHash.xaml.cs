using System.Threading.Tasks;
using System.Windows;

namespace AmirHashAlgorithm
{
    public partial class AmirHash : Window
    {
        public AmirHash(string hash)
        {
            InitializeComponent();
            Result.Text = hash;
            Result.Focus();
            Result.SelectAll();
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            var text = Result.Text.Trim();
            if (string.IsNullOrEmpty(text))
            {
                StatusText.Text = "Nothing to copy.";
                StatusText.Foreground = System.Windows.Media.Brushes.Firebrick;
                return;
            }

            Clipboard.SetText(text);
            btn.Content = "Copied!";
            StatusText.Text = "Hash copied to clipboard.";
            StatusText.Foreground = System.Windows.Media.Brushes.Green;
            await Task.Delay(600);
            Close();
        }
    }
}
