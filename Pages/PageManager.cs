using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Passecure.Pages
{
    internal static class PageManager
    {
        private static Page? currentPage;

        public static void Show(Page page)
        {
            Console.Title = "Passecure - " + page.GetType().Name.Replace("Page", "");
            currentPage = page;
            Console.Clear();
            page.Show();
        }

        public static void Refresh()
        {
            if (currentPage != null)
            {
                Console.Clear();
                currentPage.Show();
            }
        }
    }
}
