using System;
using System.Collections.Generic;
using System.Linq;

namespace BDOBankingSystem
{
    public class BankSystem
    {
        private List<BankAccount> accounts;
        private BankAccount currentUser;

        public BankSystem()
        {
            accounts = new List<BankAccount>();
            currentUser = null;
        }

        public void CreateAccount()
        {
            Console.Clear();
            Console.WriteLine("CREATE NEW ACCOUNT");
            Console.WriteLine("------------------");

            // Get first name and last name separately
            string firstName = InputValidator.GetValidFirstName();
            string lastName = InputValidator.GetValidLastName();
            string fullName = $"{firstName} {lastName}";

            Console.WriteLine($"\nFull Name: {fullName}");

            // Get 11-digit account number from user
            string accountNumber = InputValidator.GetValidAccountNumber(accounts);

            Console.WriteLine("\nSelect Account Type:");
            Console.WriteLine("1. Savings Account (Daily Limit: 10,000)");
            Console.WriteLine("2. Premium Account (Daily Limit: 50,000)");
            int typeChoice = InputValidator.GetMenuChoice("Choice: ", 1, 2);

            decimal initialDeposit;
            while (true)
            {
                initialDeposit = InputValidator.GetValidAmount("Enter Initial Deposit (Minimum 500): ");
                if (initialDeposit >= 500)
                    break;
                Console.WriteLine("Initial deposit must be at least 500. Please try again.");
            }

            string pin = InputValidator.GetValidPIN("Create 4-digit PIN: ");
            string confirmPin = InputValidator.GetValidPIN("Confirm 4-digit PIN: ");

            if (pin != confirmPin)
            {
                Console.WriteLine("PINs do not match! Account creation cancelled.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }

            BankAccount newAccount;
            if (typeChoice == 1)
            {
                newAccount = new SavingsAccount(accountNumber, fullName, pin, initialDeposit);
            }
            else
            {
                newAccount = new PremiumAccount(accountNumber, fullName, pin, initialDeposit);
            }

            accounts.Add(newAccount);

            Console.WriteLine("\nACCOUNT CREATED SUCCESSFULLY!");
            Console.WriteLine("-----------------------------");
            Console.WriteLine($"Account Number: {accountNumber}");
            Console.WriteLine($"First Name:     {firstName}");
            Console.WriteLine($"Last Name:      {lastName}");
            Console.WriteLine($"Full Name:      {fullName}");
            Console.WriteLine($"Type:           {(typeChoice == 1 ? "Savings" : "Premium")}");
            Console.WriteLine($"Balance:        {initialDeposit:C}");
            Console.WriteLine("-----------------------------");
            Console.WriteLine("Please remember your account number and PIN!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        public bool Login()
        {
            Console.Clear();
            Console.WriteLine("LOGIN");
            Console.WriteLine("-----");

            string accountNumber = InputValidator.GetValidAccountNumber("Enter Account Number (11 digits): ");

            BankAccount account = accounts.Find(a => a.AccountNumber == accountNumber);

            if (account == null)
            {
                Console.WriteLine("Account not found! Please try again.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return false;
            }

            if (account.IsLocked)
            {
                Console.WriteLine("This account is locked due to multiple failed login attempts.");
                Console.WriteLine("Please contact BDO support.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return false;
            }

            int attempts = 0;
            const int MAX_ATTEMPTS = 3;

            while (attempts < MAX_ATTEMPTS)
            {
                string pin = InputValidator.GetValidPIN("Enter 4-digit PIN: ");

                if (account.ValidatePIN(pin))
                {
                    currentUser = account;
                    Console.WriteLine($"\nWelcome, {account.AccountHolderName}!");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    return true;
                }
                else
                {
                    attempts++;
                    if (!account.IsLocked && attempts < MAX_ATTEMPTS)
                    {
                        Console.WriteLine($"Invalid PIN. {MAX_ATTEMPTS - attempts} attempts remaining.");
                    }
                }
            }

            Console.WriteLine("Login failed. Press any key to continue...");
            Console.ReadKey();
            return false;
        }

        public void Logout()
        {
            currentUser = null;
            Console.WriteLine("Logged out successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        public void Deposit()
        {
            Console.Clear();
            Console.WriteLine("DEPOSIT");
            Console.WriteLine("-------");

            decimal amount = InputValidator.GetValidAmount("Enter amount to deposit (Max 50,000): ");
            currentUser.Deposit(amount);

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        public void Withdraw()
        {
            Console.Clear();
            Console.WriteLine("WITHDRAW");
            Console.WriteLine("--------");

            decimal limit = 0;
            decimal remaining = 0;

            if (currentUser is SavingsAccount)
            {
                SavingsAccount sa = (SavingsAccount)currentUser;
                limit = sa.GetDailyLimit();
                remaining = sa.GetRemainingDailyLimit();
            }
            else if (currentUser is PremiumAccount)
            {
                PremiumAccount pa = (PremiumAccount)currentUser;
                limit = pa.GetDailyLimit();
                remaining = pa.GetRemainingDailyLimit();
            }

            Console.WriteLine($"Daily Withdrawal Limit: {limit:C}");
            Console.WriteLine($"Remaining Today: {remaining:C}\n");

            decimal amount = InputValidator.GetValidAmount("Enter amount to withdraw: ");
            currentUser.Withdraw(amount);

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        public void Transfer()
        {
            Console.Clear();
            Console.WriteLine("TRANSFER");
            Console.WriteLine("--------");

            Console.WriteLine($"Your Balance: {currentUser.Balance:C}\n");

            string recipientNumber = InputValidator.GetValidAccountNumber("Enter Recipient Account Number (11 digits): ");

            if (recipientNumber == currentUser.AccountNumber)
            {
                Console.WriteLine("Error: Cannot transfer to your own account!");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }

            BankAccount recipient = accounts.Find(a => a.AccountNumber == recipientNumber);

            if (recipient == null)
            {
                Console.WriteLine("Recipient account not found!");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nRecipient: {recipient.AccountHolderName}");
            if (!InputValidator.Confirm("Confirm transfer to this account?"))
            {
                Console.WriteLine("Transfer cancelled.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }

            decimal amount = InputValidator.GetValidAmount("Enter amount to transfer: ");
            currentUser.Transfer(recipient, amount);

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        public void CheckBalance()
        {
            Console.Clear();
            currentUser.ShowBalance();
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        public void TransactionHistory()
        {
            Console.Clear();
            currentUser.ShowTransactionHistory();
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        public bool IsLoggedIn()
        {
            return currentUser != null;
        }

        public string GetCurrentUserName()
        {
            return currentUser?.AccountHolderName ?? "Guest";
        }
    }
}