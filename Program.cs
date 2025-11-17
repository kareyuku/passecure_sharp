using Passecure.Pages;

namespace Passecure
{
    internal class Program
    {

        static void Main()
        {
            Pages.PageManager.Show(new InitPage());
        }
    }
}