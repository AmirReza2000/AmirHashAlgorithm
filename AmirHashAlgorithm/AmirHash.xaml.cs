using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace AmirHashAlgorithm
{
    /// <summary>
    /// Interaction logic for AmirHash.xaml
    /// </summary>
    public partial class AmirHash : Window
    {
        public AmirHash()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var text = Result.Text.Trim();
            if (!string.IsNullOrEmpty(text))
            {
                Clipboard.SetText(text);
                btn.Content = "Copyed";
                Thread.Sleep(1);
                Close();
            }
        }
    }
}
