using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Passecure
{
    public class UserManager
    {
        private readonly Storage storage;

        public UserManager(Storage storage)
        {
            this.storage = storage;
        }

        public record User(string Username, string PasswordHash, string Salt, string EncryptedKey);

        public List<User> LoadUsers()
        {
            var json = storage.LoadText(storage.UsersPath);
            return string.IsNullOrWhiteSpace(json)
                ? new List<User>()
                : JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }

        public void SaveUsers(List<User> users)
        {
            var json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
            storage.SaveText(storage.UsersPath, json);
        }

        public Boolean AddUser(string username, string password)
        {
            string safeUsername = username.Trim().ToLower().Replace(" ", "");
            var users = LoadUsers();
            if (users.Exists(u => u.Username.Equals(safeUsername, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Użytkownik już istnieje!");
                return false;
            }

            string salt = GenerateSalt();
            string hash = HashPassword(password, salt);

            string userKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
            string encryptedUserKey = Crypto.EncryptWithPassword(userKey, password);

            users.Add(new User(safeUsername, hash, salt, encryptedUserKey));
            SaveUsers(users);
            Console.WriteLine($"✅ Utworzono konto: {safeUsername}");
            return true;
        }

        public bool VerifyUser(string username, string password)
        {
            var users = LoadUsers();
            var user = users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
            if (user == null) return false;
            return VerifyPassword(password, user.Salt, user.PasswordHash);
        }

        private static string GenerateSalt()
        {
            byte[] salt = new byte[16];
            RandomNumberGenerator.Fill(salt);
            return Convert.ToBase64String(salt);
        }

        private static string HashPassword(string password, string salt)
        {
            var saltBytes = Convert.FromBase64String(salt);
            using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 100_000, HashAlgorithmName.SHA256);
            return Convert.ToBase64String(pbkdf2.GetBytes(32));
        }

        private static bool VerifyPassword(string password, string salt, string expected)
        {
            return HashPassword(password, salt) == expected;
        }
    }
}
