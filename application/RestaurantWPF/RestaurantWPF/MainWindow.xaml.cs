using Restaurant_Lib;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using System.Text.RegularExpressions;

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
            try
            {
                string email = Microsoft.VisualBasic.Interaction.InputBox("Kérem, adja meg az email címet a számla megtekintéséhez.", "Email cím", "");
                if (string.IsNullOrEmpty(email))
                {
                    MessageBox.Show("Kérem, adjon meg egy email címet!", "Hiányzó email cím", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!File.Exists("Order.json"))
                {
                    MessageBox.Show("Nem található rendelési adat.", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                string jsonContent = File.ReadAllText("Order.json");
                List<Order> orders = JsonSerializer.Deserialize<List<Order>>(jsonContent) ?? new List<Order>();

                var userOrders = orders.Where(x => x.Email.Equals(email, StringComparison.OrdinalIgnoreCase)).ToList();

                if (userOrders.Count == 0)
                {
                    MessageBox.Show("A megadott email címmel nem történt rendelés.", "Nincs rendelés", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Dictionary<string, (int mennyiseg, int ar)> aggregatedOrders = new Dictionary<string, (int, int)>();

                foreach (var order in userOrders)
                {
                    OsszegezRendeleseket(order.Kenyerlangosok, aggregatedOrders);
                    OsszegezRendeleseket(order.Eloetelek, aggregatedOrders);
                    OsszegezRendeleseket(order.Levesek, aggregatedOrders);
                    OsszegezRendeleseket(order.Foetelek, aggregatedOrders);
                    OsszegezRendeleseket(order.Desszertek, aggregatedOrders);
                }

                if (aggregatedOrders.Count == 0)
                {
                    MessageBox.Show("A felhasználó nem rendelt ételt.", "Üres számla", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                StringBuilder receiptBuilder = new StringBuilder();
                receiptBuilder.AppendLine($"{email} számlája\n");

                int totalAmount = 0;

                foreach (var item in aggregatedOrders)
                {
                    int totalItemPrice = item.Value.mennyiseg * item.Value.ar;
                    totalAmount += totalItemPrice;
                    receiptBuilder.AppendLine($"- {item.Key} - {item.Value.mennyiseg} x {item.Value.ar} Ft");
                }

                receiptBuilder.AppendLine($"\nVégösszeg: {totalAmount} Ft");

                MessageBox.Show(receiptBuilder.ToString(), "Számla", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Hiba történt a számla generálásakor: {ex.Message}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private static void OsszegezRendeleseket(Dictionary<string, int> forras, Dictionary<string, (int mennyiseg, int ar)> cel)
        {
            foreach (var item in forras)
            {
                int ar = GetPriceForItem(item.Key);

                if (cel.ContainsKey(item.Key))
                {
                    var current = cel[item.Key];
                    cel[item.Key] = (current.mennyiseg + item.Value, ar);
                }
                else
                {
                    cel[item.Key] = (item.Value, ar);
                }
            }
        }

        public static string DecodeUnicodeEscape(string input)
        {
            return Regex.Replace(input, @"\\u([0-9A-Fa-f]{4})", m =>
            {
                return char.ConvertFromUtf32(Convert.ToInt32(m.Groups[1].Value, 16));
            });
        }

        private static int GetPriceForItem(string itemName)
        {
            itemName = DecodeUnicodeEscape(itemName);

            var prices = new Dictionary<string, int>
            {
                { "Sonkás", 600 },
                { "Juhtúrós", 800 },
                { "Szalonnás", 750 },
                { "Hortobágyi palacsinta", 950 },
                { "Velős pirítós", 750 },
                { "Hideg libamáj zsírjában", 900 },
                { "Fokhagymakrém leves", 1000 },
                { "Csirke húsleves", 750 },
                { "Káposztaleves", 800 },
                { "Paprikás csirke vajas nokedlivel", 3100 },
                { "Mátrai Borzaska rizibizivel", 2800 },
                { "Marhasült lecsóval és steak burgonyával", 3450 },
                { "Marhapörkölt tarhonyával", 2900 },
                { "Sült szarvasmarhaszelet galuskával", 4000 },
                { "Rákóczi-túrós", 1200 },
                { "Somlói galuska", 1100 },
                { "Szilvásgombóc porcukorral (3 db)", 950 }
            };

            return prices.TryGetValue(itemName, out int price) ? price : 0;
        }
    }
}