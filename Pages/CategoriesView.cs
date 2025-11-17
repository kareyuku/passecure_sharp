namespace Passecure.Pages
{
    internal static class CategoriesView
    {
        public static void DrawCategories(List<string> categories, int selectedIndex)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nESC — wyloguj\n");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════╗");
            Console.WriteLine("║        Kategorie         ║");
            Console.WriteLine("╚══════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            WriteSelectable(0, selectedIndex, "+ Dodaj kategorię");

            Console.WriteLine("\n────────────────────────────\n");

            for (int i = 0; i < categories.Count; i++)
            {
                WriteSelectable(i + 1, selectedIndex, categories[i]);
            }


        }

        public static void DrawEntries(List<Resource> entries, int selectedIndex, string categoryName)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nESC — wróć");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════╗");
            Console.WriteLine($"║   {categoryName}   ");
            Console.WriteLine("╚══════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            WriteSelectable(0, selectedIndex, "+ Dodaj hasło");
            WriteSelectable(1, selectedIndex, "x Usuń Kategorie");

            Console.WriteLine("\n────────────────────────────\n");

            for (int i = 0; i < entries.Count; i++)
            {
                WriteSelectable(i + 2, selectedIndex, entries[i].Name);
            }

        }

        private static void WriteSelectable(int index, int selected, string text)
        {
            if (index == selected)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"> {text}");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($"  {text}");
            }
        }
    }
}
