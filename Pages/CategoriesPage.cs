using System;
using System.Collections.Generic;

namespace Passecure.Pages
{
    internal class CategoriesPage : Page
    {
        private readonly UserData userData = new UserData(Session.username);

        private List<string> categories;
        private int selectedIndex = 0;

        public override void Show()
        {
            LoadCategories();
            Draw();

            while (true)
            {
                var key = Console.ReadKey(true);
                HandleInput(key);
            }
        }

        private void LoadCategories()
        {
            categories = userData.getCategories();
        }

        private void Draw()
        {
            CategoriesView.DrawCategories(categories, selectedIndex);
        }

        private void HandleInput(ConsoleKeyInfo key)
        {
            int maxIndex = categories.Count;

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
                if (selectedIndex == 0)
                {
                    AddCategory();
                    return;
                }

                string category = categories[selectedIndex - 1];
                var entries = userData.getEntiresByCategory(category);

                PageManager.Show(new EntriesPage(category, userData));
            }
            else if (key.Key == ConsoleKey.Escape)
            {
                PageManager.Show(new InitPage());
                Session.End();
                return;
            }
        }

        private void AddCategory()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Nowa kategoria:");
            Console.ResetColor();

            Console.Write("> ");
            string name = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(name))
                userData.AddCategory(name);

            LoadCategories();
            selectedIndex = 0;
            Draw();
        }
    }
}
