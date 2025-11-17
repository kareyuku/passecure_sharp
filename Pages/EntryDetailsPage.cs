using System;

namespace Passecure.Pages
{
    internal class EntryDetailsPage : Page
    {
        private readonly Resource entry;
        private readonly UserData userData;
        private readonly string category;

        private int selectedIndex = 0;
        private readonly string[] options = { "Wróć", "Wygeneruj nowe hasło", "Usuń wpis" };

        public EntryDetailsPage(Resource entry, UserData data, string category)
        {
            this.entry = entry;
            this.userData = data;
            this.category = category;
        }

        public override void Show()
        {
            Draw();

            while (true)
            {
                var key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.UpArrow)
                {
                    selectedIndex = Math.Max(0, selectedIndex - 1);
                    Draw();
                }
                else if (key.Key == ConsoleKey.DownArrow)
                {
                    selectedIndex = Math.Min(options.Length - 1, selectedIndex + 1);
                    Draw();
                }
                else if (key.Key == ConsoleKey.Enter)
                {
                    if (selectedIndex == 2)
                    {
                        ConfirmDelete();
                        return;
                    }
                    else if (selectedIndex == 1)
                    {
                        string newPassword = Crypto.GeneratePassword();
                        entry.Password = newPassword;
                        userData.Save();
                        Draw();
                    }
                    else
                    {
                        return;
                    }
                }
                else if (key.Key == ConsoleKey.Escape)
                    break;
            }
        }

        private void Draw()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════╗");
            Console.WriteLine($"║   Szczegóły wpisu:       ║");
            Console.WriteLine("╚══════════════════════════╝");
            Console.ResetColor();

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Nazwa:  ");
            Console.ResetColor();
            Console.WriteLine($"  {entry.Name}\n");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Login:  ");
            Console.ResetColor();
            Console.WriteLine($"  {entry.Login}\n");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Hasło:  ");
            Console.ResetColor();
            Console.WriteLine($"  {entry.Password}\n");

            Console.WriteLine("\nOpcje:\n");

            for (int i = 0; i < options.Length; i++)
            {
                if (i == selectedIndex)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("> ");
                }
                else
                {
                    Console.Write("  ");
                }

                Console.WriteLine(options[i]);
                Console.ResetColor();
            }
        }
    
        private void ConfirmDelete()
        {
            Console.Clear();
            Console.WriteLine($"Czy na pewno chcesz usunąć wpis \"{entry.Name}\"? (t/n)");
            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.T)
            {
                userData.getEntiresByCategory(category).Remove(entry);
                userData.Save();
                return;
            }
        }
    
    }
}