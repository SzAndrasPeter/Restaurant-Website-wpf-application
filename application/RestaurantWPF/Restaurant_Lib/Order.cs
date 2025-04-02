using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Restaurant_Lib
{
    public class Order
    {
        public string Email { get; set; }

        public Dictionary<string, int> Kenyerlangosok { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> Eloetelek { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> Levesek { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> Foetelek { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> Desszertek { get; set; } = new Dictionary<string, int>();

        public static void SaveOrder(Order order)
        {
            List<Order> orders = new List<Order>();

            if (File.Exists("Order.json"))
            {
                string existingJson = File.ReadAllText("Order.json");
                if (!string.IsNullOrEmpty(existingJson))
                {
                    try
                    {
                        orders = JsonSerializer.Deserialize<List<Order>>(existingJson) ?? new List<Order>();
                    }
                    catch (Exception)
                    {
                        orders = new List<Order>();
                    }
                }
            }

            var existingOrder = orders.Find(o => o.Email.Equals(order.Email, StringComparison.OrdinalIgnoreCase));

            if (existingOrder == null)
            {
                orders.Add(order);
            }
            else
            {
                orders.Add(order);
            }

            string newJson = JsonSerializer.Serialize(orders, new JsonSerializerOptions { WriteIndented = true });

            using (StreamWriter writer = new StreamWriter("Order.json", false, Encoding.UTF8))
            {
                writer.Write(newJson);
            }
        }
    }
}
