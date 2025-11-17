namespace Passecure.Pages
{
    internal class LoginPage : Page
    {

        private string ReadPassword()
        {
            string password = "";
            ConsoleKeyInfo keyInfo;

            do
            {
                keyInfo = Console.ReadKey(true);

                if (keyInfo.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password[..^1];
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(keyInfo.KeyChar))
                {
                    password += keyInfo.KeyChar;
                    Console.Write("*");
                }

            } while (keyInfo.Key != ConsoleKey.Enter);

            Console.WriteLine();
            return password;
        }

        public override void Show()
        {

            var storage = new Storage();
            var userManager = new UserManager(storage);

            do
            {
                Console.Clear();

                Console.WriteLine("Passecure - Logowanie\n");
                Console.Write("Wprowadź nazwę użytkownika: ");
                string username = Console.ReadLine() ?? "";
                Console.Write("Wprowadź hasło: ");
                string password = ReadPassword();

                if (userManager.VerifyUser(username, password))
                {
                    Session.Start(username, password);
                    PageManager.Show(new CategoriesPage());
                }
                else Console.WriteLine("Niepoprawna nazwa użytkownika bądź hasło.");

                Console.WriteLine("\nNaciśnij dowolny klawisz, aby spróbować ponownie lub ESC, aby wrócić do ekranu powitalnego.");

                ConsoleKey key = Console.ReadKey().Key;

                if (key == ConsoleKey.Escape)
                {
                    PageManager.Show(new InitPage());
                    break;
                }

            } while ((Session.username == null));

        }
    }
}
