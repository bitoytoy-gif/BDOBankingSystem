using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace BDOBankingSystem
{
    public static class InputValidator
    {
        public static bool IsValidName(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            return Regex.IsMatch(input, @"^[a-zA-Z\s]+$");
        }

        public static bool IsValidPIN(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            return Regex.IsMatch(input, @"^\d{4}$");
        }

        public static bool IsValidAccountNumber(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            return Regex.IsMatch(input, @"^\d{11}$");
        }

        public static bool IsValidAmount(string input, out decimal amount)
        {
            amount = 0;
            if (string.IsNullOrWhiteSpace(input))
                return false;

            return decimal.TryParse(input, out amount) && amount >= 0;
        }

        public static bool IsAccountNumberTaken(string input, List<BankAccount> accounts)
        {
            return accounts.Exists(a => a.AccountNumber == input);
        }

        public static string GetValidFirstName()
        {
            while (true)
            {
                Console.Write("Enter First Name: ");
                string input = Console.ReadLine();

                if (IsValidName(input))
                {
                    return input.Trim();
                }

                Console.WriteLine("Invalid input! First name must contain only letters. Please try again.");
            }
        }

        public static string GetValidLastName()
        {
            while (true)
            {
                Console.Write("Enter Last Name: ");
                string input = Console.ReadLine();

                if (IsValidName(input))
                {
                    return input.Trim();
                }

                Console.WriteLine("Invalid input! Last name must contain only letters. Please try again.");
            }
        }

        public static string GetValidAccountNumber(List<BankAccount> existingAccounts)
        {
            while (true)
            {
                Console.Write("Enter 11-digit Account Number: ");
                string input = Console.ReadLine();

                if (!IsValidAccountNumber(input))
                {
                    Console.WriteLine("Invalid account number! Account number must be exactly 11 digits. Please try again.");
                    continue;
                }

                if (IsAccountNumberTaken(input, existingAccounts))
                {
                    Console.WriteLine("This account number is already taken. Please choose a different 11-digit number.");
                    continue;
                }

                return input;
            }
        }

        public static string GetPINInput(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine();
        }

        public static string GetValidPIN(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (IsValidPIN(input))
                {
                    return input;
                }

                Console.WriteLine("Invalid PIN! PIN must be exactly 4 digits (e.g., 1234). Please try again.");
            }
        }

        public static string GetValidAccountNumber(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (IsValidAccountNumber(input))
                {
                    return input;
                }

                Console.WriteLine("Invalid account number! Account number must be exactly 11 digits. Please try again.");
            }
        }

        public static decimal GetValidAmount(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (IsValidAmount(input, out decimal amount))
                {
                    return amount;
                }

                Console.WriteLine("Invalid amount! Please enter a valid positive number. Please try again.");
            }
        }

        public static int GetMenuChoice(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (int.TryParse(input, out int choice) && choice >= min && choice <= max)
                {
                    return choice;
                }

                Console.WriteLine($"Invalid choice! Please enter a number between {min} and {max}. Please try again.");
            }
        }

        public static bool Confirm(string message)
        {
            Console.Write($"{message} (Y/N): ");
            string input = Console.ReadLine()?.ToUpper();
            return input == "Y" || input == "YES";
        }
    }
}