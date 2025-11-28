using System;
using System.Windows;
using System.Windows.Media;
using AmirHashAlgorithm.Services;

namespace AmirHashAlgorithm
{
    public partial class MainWindow : Window
    {
        private readonly HashingService _hashingService = new();

        public MainWindow()
        {
            InitializeComponent();
            UpdateValidationState();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var input = MyTextBox.Text.Trim();
            var salt = string.IsNullOrWhiteSpace(SaltTextBox.Text) ? null : SaltTextBox.Text.Trim();

            try
            {
                var result = _hashingService.ComputeSha256(input, salt);
                var yourSha = new AmirHash(result)
                {
                    Owner = this
                };
                yourSha.Show();
                DisplayStatus("Hash generated successfully.", Brushes.Green);
            }
            catch (Exception ex)
            {
                DisplayStatus(ex.Message, Brushes.Firebrick);
            }
        }

        private void Input_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdateValidationState();
        }

        private void UpdateValidationState()
        {
            var hasInput = !string.IsNullOrWhiteSpace(MyTextBox.Text);
            HashButton.IsEnabled = hasInput;
            if (!hasInput)
            {
                DisplayStatus("Please enter text to hash.", Brushes.Firebrick);
            }
            else
            {
                DisplayStatus(string.Empty, Brushes.Black);
            }
        }

        private void DisplayStatus(string message, Brush color)
        {
            MyLabel.Content = message;
            MyLabel.Foreground = color;
        }
    }
}
