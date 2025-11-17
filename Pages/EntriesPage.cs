using System;
using System.Collections.Generic;

namespace Passecure.Pages
{
    internal class EntriesPage : Page
    {
        private readonly UserData userData;
        private readonly string category;

        private List<Resource> entries;
        private int selectedIndex = 0;

        public EntriesPage(string category, UserData userData)
        {
            this.category = category;
            this.userData = userData;
            entries = userData.getEntiresByCategory(category);
        }

        public override void Show()
        {
            Draw();

            while (true)
            {
                var key = Console.ReadKey(true);
                HandleInput(key);
            }
        }

        private void Draw()
        {
            CategoriesView.DrawEntries(entries, selectedIndex, category);
        }

        private void HandleInput(ConsoleKeyInfo key)
        {
            int maxIndex = entries.Count + 1;

            if (key.Key == ConsoleKey.UpArrow)
            {
                selectedIndex = Math.Max(0, selectedIndex - 1);
                Draw();
            }
            else if (key.Key == ConsoleKey.DownArrow)
            {
                selectedIndex = Math.Min(maxIndex, selectedIndex + 1);
                Draw();
            }
            else if (key.Key == ConsoleKey.Enter)
            {
                if (selectedIndex == 0) { AddEntry(); return; }
                if (selectedIndex == 1) { DeleteCategory(); return; }

                int entryIndex = selectedIndex - 2;

                if (entryIndex >= 0 && entryIndex < entries.Count)
                {
                    var entry = entries[entryIndex];
                    PageManager.Show(new EntryDetailsPage(entry, userData, category));
                    entries = userData.getEntiresByCategory(category);
                    Draw();
                }
            }
            else if (key.Key == ConsoleKey.Delete && selectedIndex >= 2)
            {
                DeleteEntry();
            }
            else if (key.Key == ConsoleKey.Escape)
            {
                PageManager.Show(new CategoriesPage());
            }
        }

        private void AddEntry()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Nowy wpis w kategorii: {category}\n");
            Console.ResetColor();

            Console.Write("Nazwa: ");
            string name = Console.ReadLine();

            Console.Write("Login: ");
            string login = Console.ReadLine();

            Console.Write("Hasło: ");
            string password = Console.ReadLine();
            string final_password = string.IsNullOrWhiteSpace(password) 
                ? Crypto.GeneratePassword()
                : password;

            if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrEmpty(login))
                userData.AddEntry(category, name, login, final_password);

            entries = userData.getEntiresByCategory(category);
            selectedIndex = 0;
            Draw();
        }

        private void DeleteEntry()
        {
            int entryIndex = selectedIndex - 2;

            if (entryIndex >= 0 && entryIndex < entries.Count)
            {
                entries.RemoveAt(entryIndex);
                userData.Save();
            }

            selectedIndex = Math.Max(0, selectedIndex - 1);
            Draw();
        }

        private void DeleteCategory()
        {
            Console.Clear();
            Console.WriteLine($"Czy na pewno chcesz usunąć kategorię \"{category}\"? (t/n)");

            if (Console.ReadKey(true).Key == ConsoleKey.T)
            {
                userData.DeleteCategory(category);
                PageManager.Show(new CategoriesPage());
            }

            Draw();
        }
    }
}
