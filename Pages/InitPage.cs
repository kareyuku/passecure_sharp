namespace Passecure.Pages
{
    internal class InitPage : Page
    {

        private readonly string[] tabs =
        {
            "Zaloguj się", "Utwórz konto"
        };
        private int selectedIndex = 0;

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
                        selectedIndex = Math.Min(tabs.Length - 1, selectedIndex + 1);
                        Draw();
                    }
                    else if (key.Key == ConsoleKey.Enter)
                    {
                        if (tabs[selectedIndex] == "Zaloguj się") PageManager.Show(new LoginPage());
                        else PageManager.Show(new RegisterPage());
                        return;

                    }
                    else if (key.Key == ConsoleKey.Escape)
                    {
                        PageManager.Show(new InitPage());
                        return;
                    }
                }
            }


        private void Draw()
        {
            Console.Clear();
            for (int i = 0; i < tabs.Length; i++)
            {
                if (i == selectedIndex)
                    Console.WriteLine($"> {tabs[i]}");
                else
                    Console.WriteLine($"  {tabs[i]}");
            }
        }
    }
}
