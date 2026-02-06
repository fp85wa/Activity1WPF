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

namespace Activity1WPF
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
            double value1 = Convert.ToDouble(Value1.Text);
            double value2 = Convert.ToDouble(Value2.Text);
            double result = value1 * value2;
            Result.Text = result.ToString();
            
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            Value1.Clear();
            Value2.Clear();
            Result.Clear();
        }
    }
}