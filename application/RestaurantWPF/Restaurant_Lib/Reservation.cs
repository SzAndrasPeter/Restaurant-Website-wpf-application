namespace Restaurant_Lib
{
    using System.IO;
    using System.Text.Json;

    public class Reservation
    {
        public string Date { get; set; }
        public string Time { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string PeopleCount { get; set; }

        public static bool SaveReservation(DateTime date, string time, string email, string phone, string people)
        {
            List<Reservation> reservations = new List<Reservation>();

            if (File.Exists("reservation.json"))
            {
                string existingJson = File.ReadAllText("reservation.json");
                if (!string.IsNullOrWhiteSpace(existingJson))
                {
                    try
                    {
                        reservations = JsonSerializer.Deserialize<List<Reservation>>(existingJson) ?? new List<Reservation>();
                    }
                    catch
                    {
                        reservations = new List<Reservation>();
                    }
                }
            }

            var newReservation = new Reservation
            {
                Date = date.ToString("yyyy. MM. dd."),
                Time = time,
                Email = email,
                Phone = phone,
                PeopleCount = people
            };

            bool isDuplicate = reservations.Any(r =>
                r.Email == newReservation.Email ||
                r.Phone == newReservation.Phone
            );

            if (isDuplicate)
            {
                return false;
            }

            reservations.Add(newReservation);
            string newJson = JsonSerializer.Serialize(reservations, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("reservation.json", newJson);

            return true;
        }

        public static bool DeleteReservation(string email)
        {
            string emailToDelete = email.Trim();

            if (!File.Exists("reservation.json"))
            {
                return false;
            }

            string existingJson = File.ReadAllText("reservation.json");
            List<Reservation> reservations = JsonSerializer.Deserialize<List<Reservation>>(existingJson) ?? new List<Reservation>();

            int originalCount = reservations.Count;

            // Remove all matching reservations
            reservations.RemoveAll(r => r.Email.Equals(emailToDelete, StringComparison.OrdinalIgnoreCase));

            if (originalCount == reservations.Count)
            {
                return false;
            }

            string newJson = JsonSerializer.Serialize(reservations, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("reservation.json", newJson);

            return true;
        }
    }
}
