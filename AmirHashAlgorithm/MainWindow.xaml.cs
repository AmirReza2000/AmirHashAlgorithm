using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AmirHashAlgorithm
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			//موقت1
			//موقت2
			//موقت3	
			//موقت4
			var Input = MyTextBox.Text;
			Input = Input.Trim();
			if (!string.IsNullOrEmpty(Input))
			{
				var result = GetSha256(Input);
				var yourSha = new AmirHash();
				yourSha.Result.Text = result;
				yourSha.Show();
			}
			//tasti2

		}
		private static string GetSha256(string value)
		{
			//tasti5
			//tasti5
			//tasti5
			//tasti5
			var stringBuilder =
				new System.Text.StringBuilder();
			value = value.Insert(2, "E$p%+E+A=dg$");
			try
			{
				using (var mySHA256 = System.Security.Cryptography.SHA256.Create())
				{

					var valueBytes =
						System.Text.Encoding.UTF8.GetBytes(s: value);

					// Compute the hash of the fileStream.
					byte[] hashBytes =
						mySHA256.ComputeHash(buffer: valueBytes);
					var result =
					System.Convert
					.ToBase64String(inArray: hashBytes);
					return result;

				}
			}
			catch
			{
				return string.Empty;
			}
		}
	}
}
