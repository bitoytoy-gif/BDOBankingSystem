using System;

namespace BDOBankingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            BankSystem bankSystem = new BankSystem();
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("BDO UNIBANK MOBILE BANKING");
                Console.WriteLine("CLI APPLICATION");
                Console.WriteLine();

                if (!bankSystem.IsLoggedIn())
                {
                    ShowMainMenu();
                    int choice = InputValidator.GetMenuChoice("Enter choice: ", 1, 3);

                    switch (choice)
                    {
                        case 1:
                            bankSystem.CreateAccount();
                            break;
                        case 2:
                            bankSystem.Login();
                            if (bankSystem.IsLoggedIn())
                            {
                                UserMenu(bankSystem);
                            }
                            break;
                        case 3:
                            running = false;
                            Console.WriteLine("\nThank you for using BDO Mobile Banking!");
                            break;
                    }
                }
            }
        }

        static void ShowMainMenu()
        {
            Console.WriteLine("MAIN MENU");
            Console.WriteLine("---------");
            Console.WriteLine("1. Create Account");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Exit");
            Console.WriteLine("---------");
        }

        static void UserMenu(BankSystem bankSystem)
        {
            bool userSession = true;

            while (userSession)
            {
                Console.Clear();
                Console.WriteLine($"Welcome, {bankSystem.GetCurrentUserName()}");
                Console.WriteLine("USER MENU");
                Console.WriteLine();

                Console.WriteLine("USER MENU");
                Console.WriteLine("---------");
                Console.WriteLine("1. Deposit");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. Transfer");
                Console.WriteLine("4. Check Balance");
                Console.WriteLine("5. Transaction History");
                Console.WriteLine("6. Logout");
                Console.WriteLine("---------");

                int choice = InputValidator.GetMenuChoice("Enter choice: ", 1, 6);

                switch (choice)
                {
                    case 1:
                        bankSystem.Deposit();
                        break;
                    case 2:
                        bankSystem.Withdraw();
                        break;
                    case 3:
                        bankSystem.Transfer();
                        break;
                    case 4:
                        bankSystem.CheckBalance();
                        break;
                    case 5:
                        bankSystem.TransactionHistory();
                        break;
                    case 6:
                        bankSystem.Logout();
                        userSession = false;
                        break;
                }
            }
        }
    }
}