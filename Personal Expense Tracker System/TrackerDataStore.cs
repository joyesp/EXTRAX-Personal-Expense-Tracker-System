
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Personal_Expense_Tracker_System
{
    public class TrackerUser
    {
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordSalt { get; set; } = "";
        public string PasswordHash { get; set; } = "";
    }

    public class ExpenseRecord
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Name { get; set; } = "";
        public decimal Amount { get; set; }
        public string Category { get; set; } = "";
        public DateTime Date { get; set; }
    }

    internal class TrackerData
    {
        public List<TrackerUser> Users { get; set; } = new();
        public List<ExpenseRecord> Expenses { get; set; } = new();
    }

    public static class TrackerDataStore
    {
        private static readonly string DataFolder = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "PersonalExpenseTracker");

        private static readonly string DataFile =
            Path.Combine(DataFolder, "tracker-data.json");

        private static readonly object FileLock = new object();

       
        private static TrackerData LoadData()
        {
            if (!File.Exists(DataFile))
                return new TrackerData();

            string json = File.ReadAllText(DataFile);

            return JsonSerializer.Deserialize<TrackerData>(json)
                ?? new TrackerData();
        }

        private static void SaveData(TrackerData data)
        {
            Directory.CreateDirectory(DataFolder);

            string temporaryFile = DataFile + ".tmp";

            string json = JsonSerializer.Serialize(data,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(temporaryFile, json);

            File.Move(temporaryFile, DataFile, true);
        }


        private static string CreatePasswordHash(
            string password, byte[] salt)
        {
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                100000,
                HashAlgorithmName.SHA256,
                32);

            return Convert.ToBase64String(hash);
        }

        
        public static bool Register(
            string username,
            string email,
            string password,
            out string message)
        {
            lock (FileLock)
            {
                TrackerData data = LoadData();

                string cleanUsername = username.Trim();
                string cleanEmail = email.Trim();

                if (data.Users.Any(user =>
                    user.Username.Equals(
                        cleanUsername,
                        StringComparison.OrdinalIgnoreCase)))
                {
                    message = "That username is already registered.";
                    return false;
                }

                if (data.Users.Any(user =>
                    user.Email.Equals(
                        cleanEmail,
                        StringComparison.OrdinalIgnoreCase)))
                {
                    message = "That email is already registered.";
                    return false;
                }

                byte[] salt = RandomNumberGenerator.GetBytes(16);

                data.Users.Add(new TrackerUser
                {
                    Username = cleanUsername,
                    Email = cleanEmail,
                    PasswordSalt = Convert.ToBase64String(salt),
                    PasswordHash = CreatePasswordHash(password, salt)
                });

                SaveData(data);

                message = "Registration successful! You can now log in.";

                return true;
            }
        }

       
        public static bool ValidateLogin(
            string email,
            string password,
            out string username)
        {
            lock (FileLock)
            {
                username = "";

                TrackerUser? user = LoadData().Users.FirstOrDefault(item =>
                    item.Email.Equals(
                        email.Trim(),
                        StringComparison.OrdinalIgnoreCase));

                if (user == null)
                    return false;

                byte[] salt =
                    Convert.FromBase64String(user.PasswordSalt);

                byte[] storedHash =
                    Convert.FromBase64String(user.PasswordHash);

                byte[] enteredHash =
                    Convert.FromBase64String(
                        CreatePasswordHash(password, salt));

                bool isValid = CryptographicOperations.FixedTimeEquals(
                    storedHash, enteredHash);

                if (isValid)
                    username = user.Username;

                return isValid;
            }
        }

       
        public static List<ExpenseRecord> GetExpenses(string username)
        {
            lock (FileLock)
            {
                return LoadData().Expenses
                    .Where(expense => expense.Username.Equals(
                        username,
                        StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(expense => expense.Date)
                    .ThenByDescending(expense => expense.Id)
                    .ToList();
            }
        }

       
        public static void AddExpense(ExpenseRecord expense)
        {
            lock (FileLock)
            {
                TrackerData data = LoadData();

                expense.Id = data.Expenses.Count == 0
                    ? 1
                    : data.Expenses.Max(item => item.Id) + 1;

                data.Expenses.Add(expense);

                SaveData(data);
            }
        }

       
        public static void UpdateExpense(
            ExpenseRecord updatedExpense)
        {
            lock (FileLock)
            {
                TrackerData data = LoadData();

                ExpenseRecord? existingExpense =
                    data.Expenses.FirstOrDefault(item =>
                        item.Id == updatedExpense.Id &&
                        item.Username.Equals(
                            updatedExpense.Username,
                            StringComparison.OrdinalIgnoreCase));

                if (existingExpense == null)
                    throw new Exception("Expense record not found.");

                existingExpense.Name = updatedExpense.Name;
                existingExpense.Amount = updatedExpense.Amount;
                existingExpense.Category = updatedExpense.Category;
                existingExpense.Date = updatedExpense.Date;

                SaveData(data);
            }
        }

       
        public static void DeleteExpense(
            int id,
            string username)
        {
            lock (FileLock)
            {
                TrackerData data = LoadData();

                ExpenseRecord? expense =
                    data.Expenses.FirstOrDefault(item =>
                        item.Id == id &&
                        item.Username.Equals(
                            username,
                            StringComparison.OrdinalIgnoreCase));

                if (expense == null)
                    throw new Exception("Expense record not found.");

                data.Expenses.Remove(expense);

                SaveData(data);
            }
        }

        // DELETE ALL EXPENSES FOR ONE USER
        public static void DeleteAllExpenses(string username)
        {
            lock (FileLock)
            {
                TrackerData data = LoadData();

                data.Expenses.RemoveAll(expense =>
                    expense.Username.Equals(
                        username,
                        StringComparison.OrdinalIgnoreCase));

                SaveData(data);
            }
        }
    }
}
