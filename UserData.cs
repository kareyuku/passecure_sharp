using System.Text.Json;

namespace Passecure
{

    public class UserFile
    {
        public string Username { get; set; } = "";
        public Dictionary<string, List<Resource>> Categories { get; set; } = new();
    }

    internal class UserData
    {
        private readonly Storage storage = new Storage();
        private readonly string username;
        private readonly string filePath;

        private UserFile data = new();

        public UserData(string username)
        {
            this.username = username;
            this.filePath = storage.GetUserDataPath(username);

            if (!File.Exists(filePath))
            {
                data = new UserFile { Username = username };
                Save();
            }
            else Load();
        }

        public List<String> getCategories()
        {
            return data.Categories.Keys.ToList();
        }
        public void AddCategory(string category)
        {
            if (!data.Categories.ContainsKey(category))
                data.Categories.Add(category, new List<Resource>());

            Save();
        }

        public void DeleteCategory(string category)
        {
            if (data.Categories.ContainsKey(category))
                data.Categories.Remove(category);
                
            Save();
        }

        public void AddEntry(string category, string name, string login, string password)
        {
            if (!data.Categories.ContainsKey(category))
                data.Categories[category] = new List<Resource>();

            data.Categories[category].Add(new Resource
            {
                Name = name,
                Login = login,
                Password = password
            });

            Save();
        }

        public List<Resource> getEntiresByCategory(string category_name)
        {
            if (!data.Categories.ContainsKey(category_name))
                data.Categories[category_name] = new List<Resource>();

            return data.Categories[category_name];
        }

        public void Save()
        {
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            
            File.WriteAllText(
                filePath, Crypto.Encrypt(json, Session.GetUserKeyBytes())
                );
        }

        public void Load()
        {
            string json = File.ReadAllText(filePath);
            data = JsonSerializer.Deserialize<UserFile>(Crypto.Decrypt(json, Session.GetUserKeyBytes())) ?? new UserFile { Username = username };
        }
    }
}
