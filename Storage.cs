using System.Text;

namespace Passecure
{
    public class Storage
    {
        public string BasePath { get; }
        public string UsersPath => Path.Combine(BasePath, "users.json");
        public string UsersFolder => Path.Combine(BasePath, "users");

        public Storage()
        {
            BasePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Passecure"
            );
            EnsureFolders();
        }

        private void EnsureFolders()
        {
            Directory.CreateDirectory(BasePath);
            Directory.CreateDirectory(UsersFolder);
            if (!File.Exists(UsersPath))
                File.WriteAllText(UsersPath, "[]", Encoding.UTF8);
        }

        public string GetUserDataPath(string username)
        {
            string safe = username.Replace(" ", "_");
            return Path.Combine(UsersFolder, $"{safe}.data");
        }

        public void SaveText(string path, string text)
        {
            File.WriteAllText(path, text, Encoding.UTF8);
        }

        public string LoadText(string path)
        {
            return File.Exists(path) ? File.ReadAllText(path, Encoding.UTF8) : "";
        }
    }
}
