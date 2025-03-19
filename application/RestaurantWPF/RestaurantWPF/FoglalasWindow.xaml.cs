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

namespace RestaurantWPF
{
    public partial class FoglalasWindow : Window
    {
        public FoglalasWindow()
        {
            InitializeComponent();
            ReservationDatePicker.DisplayDateStart = DateTime.Today;
        }

        private void btn_foglalasKezdolap_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow != null)
            {
                mainWindow.Show();
            }

            this.Close();
        }

        private void btn_foglalas_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
