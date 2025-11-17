using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Passecure.Pages
{
    internal class RegisterPage : Page
    {

        private Boolean registerSuccesses = false;
        private static UserManager userManager = new UserManager(new Storage());

        public override void Show()
        {
            while (!registerSuccesses)
            {
                Console.Clear();
                Console.WriteLine("REJESTRACJA KONTA - PASSECURE\n");
                Console.Write("Podaj nazwę użytkownika: ");
                string username = Console.ReadLine();
                if (username == null || username.Length <= 0) { continue; }
                Console.Write("Podaj hasło:");
                string password = Console.ReadLine();
                if (password == null || password.Length <= 0) { continue; }

                Boolean added = userManager.AddUser(username, password);
                if(added)
                {
                    registerSuccesses = true;
                    Thread.Sleep(2000);
                    PageManager.Show(new InitPage());
                    break;
                }

            }
        }

    }
}
