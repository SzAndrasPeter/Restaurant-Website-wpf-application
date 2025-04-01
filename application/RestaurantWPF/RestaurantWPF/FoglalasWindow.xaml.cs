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
using Restaurant_Lib;

namespace RestaurantWPF
{
    public partial class FoglalasWindow : Window
    {
        public FoglalasWindow()
        {
            InitializeComponent();
            ReservationDatePicker.DisplayDateStart = DateTime.Today;
            ReservationDatePicker.DisplayDateEnd = DateTime.Today.AddDays(31);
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
            if (ReservationDatePicker.SelectedDate.HasValue &&
                !string.IsNullOrEmpty(TimeComboBox.Text) &&
                !string.IsNullOrEmpty(EmailCim.Text) &&
                !string.IsNullOrEmpty(Telefonszam.Text) &&
                !string.IsNullOrEmpty(PeopleComboBox.Text))
            {
                bool success = Reservation.SaveReservation(
                    ReservationDatePicker.SelectedDate.Value,
                    TimeComboBox.Text,
                    EmailCim.Text,
                    Telefonszam.Text,
                    PeopleComboBox.Text
                );

                if (success)
                {
                    MessageBox.Show($"Az Ön foglalása\n{ReservationDatePicker.SelectedDate.Value.ToString("yyyy. MM. dd.")} {TimeComboBox.Text}-kor\na(z) {EmailCim.Text} címre és\na(z) {Telefonszam.Text} telefonszámra\n{PeopleComboBox.Text} főre elkészült!");
                }
                else
                {
                    MessageBox.Show("Ez az email címmel vagy telefonszámmal már létezik foglalás!", "Létező foglalás", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("A foglalás hiányos, kérem töltse ki az adatokat!", "Hiányos foglalás", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btn_foglalas_torles_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(TorlesEmail.Text))
            {
                bool success = Reservation.DeleteReservation(TorlesEmail.Text);

                if (success)
                {
                    MessageBox.Show($"A foglalás törlésre került!");
                }
                else
                {
                    MessageBox.Show("Ez az email címmel még nem létezik foglalás!", "Nem létező foglalás", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("A törlés hiányos, kérem töltse ki az adatokat!", "Hiányos törlés", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}