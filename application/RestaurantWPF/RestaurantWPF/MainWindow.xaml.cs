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

namespace RestaurantWPF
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

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void MainMenuFoglalas_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
            FoglalasWindow foglalasWindow = new FoglalasWindow();
            foglalasWindow.ShowDialog();
            this.Show();
        }

        private void MainMenuRendeles_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
            RendelesWindow rendelesWindow = new RendelesWindow();
            rendelesWindow.ShowDialog();
            this.Show();
        }

        private void MainMenuSzamla_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
            SzamlaWindow szamlaWindow = new SzamlaWindow();
            szamlaWindow.ShowDialog();
            this.Show();
        }
    }
}