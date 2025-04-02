using System.IO;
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
using System.Text.Json;

namespace RestaurantWPF
{
    /// <summary>
    /// Interaction logic for RendelesWindow.xaml
    /// </summary>
    public partial class RendelesWindow : Window
    {
        List<Food> foods = new();

        public RendelesWindow()
        {
            InitializeComponent();
            Feltoltes();
            Nyamnyam();
        }

        private void btn_rendelesKezdolap_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow != null)
            {
                mainWindow.Show();
            }

            this.Close();
        }

        private void btn_rendelesHelp_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("A csúszkával módosíthatja (0 - 8)\na rendelni kívánt ételek mennyiségét.","Használati útmutató", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Feltoltes()
        {
            foreach (var item in File.ReadAllLines("etelek.txt").Skip(1))
            {
                foods.Add(new Food(item));
            }
        }

        private void Nyamnyam()
        {
            var kenyerlangosok = foods.Where(x => x.Tipus == "Kenyérlángos").ToList();
            kenyerlangos1.Content = kenyerlangosok.ElementAtOrDefault(0)?.Nev;
            kenyerlangos2.Content = kenyerlangosok.ElementAtOrDefault(1)?.Nev;
            kenyerlangos3.Content = kenyerlangosok.ElementAtOrDefault(2)?.Nev;

            var eloetelek = foods.Where(x => x.Tipus == "Előétel").ToList();
            eloetel1.Content = eloetelek.ElementAtOrDefault(0)?.Nev;
            eloetel2.Content = eloetelek.ElementAtOrDefault(1)?.Nev;
            eloetel3.Content = eloetelek.ElementAtOrDefault(2)?.Nev;

            var levesek = foods.Where(x => x.Tipus == "Leves").ToList();
            leves1.Content = levesek.ElementAtOrDefault(0)?.Nev;
            leves2.Content = levesek.ElementAtOrDefault(1)?.Nev;
            leves3.Content = levesek.ElementAtOrDefault(2)?.Nev;

            // 
            var foetelek = foods.Where(x => x.Tipus == "Főétel").ToList();
            foetel1.Content = foetelek.ElementAtOrDefault(0)?.Nev;
            foetel2.Content = foetelek.ElementAtOrDefault(1)?.Nev;
            foetel3.Content = foetelek.ElementAtOrDefault(2)?.Nev;
            foetel4.Content = foetelek.ElementAtOrDefault(3)?.Nev;
            foetel5.Content = foetelek.ElementAtOrDefault(4)?.Nev;

            // 
            var desszertek = foods.Where(x => x.Tipus == "Desszert").ToList();
            desszert1.Content = desszertek.ElementAtOrDefault(0)?.Nev;
            desszert2.Content = desszertek.ElementAtOrDefault(1)?.Nev;
            desszert3.Content = desszertek.ElementAtOrDefault(2)?.Nev;
        }

        private void btn_rendeles_Click(object sender, RoutedEventArgs e)
        {
            string email = Microsoft.VisualBasic.Interaction.InputBox("Kérem, adja meg az email címet a foglalás ellenőrzéséhez.", "Email cím", "");

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Kérem, adjon meg egy email címet!", "Hiányzó email cím", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (File.Exists("reservation.json"))
            {
                string jsonContent = File.ReadAllText("reservation.json");

                if (!string.IsNullOrEmpty(jsonContent))
                {
                    try
                    {
                        List<Reservation> reservations = JsonSerializer.Deserialize<List<Reservation>>(jsonContent) ?? new List<Reservation>();
                        var reservation = reservations.FirstOrDefault(x => x.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

                        if (reservation != null)
                        {
                            var order = new Order { Email = email };

                            var kenyerlangosok = foods.Where(x => x.Tipus == "Kenyérlángos").ToList();
                            if (slider_kenyerlangos1.Value > 0)
                                order.Kenyerlangosok[kenyerlangosok.ElementAtOrDefault(0)?.Nev] = (int)slider_kenyerlangos1.Value;

                            if (slider_kenyerlangos2.Value > 0)
                                order.Kenyerlangosok[kenyerlangosok.ElementAtOrDefault(1)?.Nev] = (int)slider_kenyerlangos2.Value;

                            if (slider_kenyerlangos3.Value > 0)
                                order.Kenyerlangosok[kenyerlangosok.ElementAtOrDefault(2)?.Nev] = (int)slider_kenyerlangos3.Value;

                            var eloetelek = foods.Where(x => x.Tipus == "Előétel").ToList();
                            if (slider_eloetel1.Value > 0)
                                order.Eloetelek[eloetelek.ElementAtOrDefault(0)?.Nev] = (int)slider_eloetel1.Value;

                            if (slider_eloetel2.Value > 0)
                                order.Eloetelek[eloetelek.ElementAtOrDefault(1)?.Nev] = (int)slider_eloetel2.Value;

                            if (slider_eloetel3.Value > 0)
                                order.Eloetelek[eloetelek.ElementAtOrDefault(2)?.Nev] = (int)slider_eloetel3.Value;

                            var levesek = foods.Where(x => x.Tipus == "Leves").ToList();
                            if (slider_leves1.Value > 0)
                                order.Levesek[levesek.ElementAtOrDefault(0)?.Nev] = (int)slider_leves1.Value;

                            if (slider_leves2.Value > 0)
                                order.Levesek[levesek.ElementAtOrDefault(1)?.Nev] = (int)slider_leves2.Value;

                            if (slider_leves3.Value > 0)
                                order.Levesek[levesek.ElementAtOrDefault(2)?.Nev] = (int)slider_leves3.Value;

                            var foetelek = foods.Where(x => x.Tipus == "Főétel").ToList();
                            if (slider_foetel1.Value > 0)
                                order.Foetelek[foetelek.ElementAtOrDefault(0)?.Nev] = (int)slider_foetel1.Value;

                            if (slider_foetel2.Value > 0)
                                order.Foetelek[foetelek.ElementAtOrDefault(1)?.Nev] = (int)slider_foetel2.Value;

                            if (slider_foetel3.Value > 0)
                                order.Foetelek[foetelek.ElementAtOrDefault(2)?.Nev] = (int)slider_foetel3.Value;

                            if (slider_foetel4.Value > 0)
                                order.Foetelek[foetelek.ElementAtOrDefault(3)?.Nev] = (int)slider_foetel4.Value;

                            if (slider_foetel5.Value > 0)
                                order.Foetelek[foetelek.ElementAtOrDefault(4)?.Nev] = (int)slider_foetel5.Value;

                            var desszertek = foods.Where(x => x.Tipus == "Desszert").ToList();
                            if (slider_desszert1.Value > 0)
                                order.Desszertek[desszertek.ElementAtOrDefault(0)?.Nev] = (int)slider_desszert1.Value;

                            if (slider_desszert2.Value > 0)
                                order.Desszertek[desszertek.ElementAtOrDefault(1)?.Nev] = (int)slider_desszert2.Value;

                            if (slider_desszert3.Value > 0)
                                order.Desszertek[desszertek.ElementAtOrDefault(2)?.Nev] = (int)slider_desszert3.Value;

                            Order.SaveOrder(order);
                            MessageBox.Show($"A rendelés megtörtént a következő email címmel: {email}\nRendelését pincéreink hamarosan felszolgálják", "Rendelés megtörtént", MessageBoxButton.OK, MessageBoxImage.Information);

                            MainWindow mainWindow = Application.Current.MainWindow as MainWindow;
                            if (mainWindow != null)
                            {
                                mainWindow.Show();
                            }

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("A megadott email címmel nem történt foglalás.", "Nincs foglalás", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hiba történt a foglalások olvasásakor.", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Nincsenek elérhető foglalások.", "Üres fájl", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("A foglalásokat tartalmazó fájl nem található.", "Nem létező fájl", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
