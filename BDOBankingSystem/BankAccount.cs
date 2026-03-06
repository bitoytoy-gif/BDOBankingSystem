using System;
using System.Collections.Generic;

namespace BDOBankingSystem
{
    public abstract class BankAccount
    {
        private decimal balance;
        private string pin;
        private bool isLocked;
        private int failedLoginAttempts;
        private List<Transaction> transactionHistory;
        private DateTime lastWithdrawalDate;
        private decimal dailyWithdrawnAmount;

        public string AccountNumber { get; protected set; }
        public string AccountHolderName { get; protected set; }
        public string AccountType { get; protected set; }

        public decimal Balance
        {
            get { return balance; }
            protected set { balance = value; }
        }

        public bool IsLocked
        {
            get { return isLocked; }
        }

        public List<Transaction> TransactionHistory
        {
            get { return transactionHistory; }
        }

        public DateTime LastWithdrawalDate
        {
            get { return lastWithdrawalDate; }
            protected set { lastWithdrawalDate = value; }
        }

        public decimal DailyWithdrawnAmount
        {
            get { return dailyWithdrawnAmount; }
            protected set { dailyWithdrawnAmount = value; }
        }

        protected BankAccount(string accountNumber, string accountHolderName, string accountType, string pin, decimal initialDeposit)
        {
            AccountNumber = accountNumber;
            AccountHolderName = accountHolderName;
            AccountType = accountType;
            this.pin = pin;
            Balance = initialDeposit;
            isLocked = false;
            failedLoginAttempts = 0;
            transactionHistory = new List<Transaction>();
            lastWithdrawalDate = DateTime.MinValue;
            dailyWithdrawnAmount = 0;

            transactionHistory.Add(new Transaction(TransactionType.AccountCreation, initialDeposit, balance, "Initial Deposit"));
        }

        public bool ValidatePIN(string inputPin)
        {
            if (isLocked)
            {
                Console.WriteLine("Account is locked due to multiple failed login attempts. Contact BDO support.");
                return false;
            }

            if (pin == inputPin)
            {
                failedLoginAttempts = 0;
                return true;
            }
            else
            {
                failedLoginAttempts++;
                if (failedLoginAttempts >= 3)
                {
                    isLocked = true;
                    Console.WriteLine("Account locked due to 3 failed login attempts!");
                }
                return false;
            }
        }

        protected void CheckAndResetDailyLimit()
        {
            if (lastWithdrawalDate.Date != DateTime.Now.Date)
            {
                dailyWithdrawnAmount = 0;
                lastWithdrawalDate = DateTime.Now;
            }
        }

        public virtual bool Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Error: Deposit amount must be positive.");
                return false;
            }

            if (amount > 50000)
            {
                Console.WriteLine("Error: Maximum deposit per transaction is 50,000.");
                return false;
            }

            Balance += amount;
            transactionHistory.Add(new Transaction(TransactionType.Deposit, amount, Balance));
            Console.WriteLine($"Successfully deposited {amount:C}. New balance: {Balance:C}");
            return true;
        }

        public void ShowBalance()
        {
            Console.WriteLine("\nACCOUNT BALANCE");
            Console.WriteLine("----------------");
            Console.WriteLine($"Account: {AccountNumber}");
            Console.WriteLine($"Name:    {AccountHolderName}");
            Console.WriteLine($"Type:    {AccountType}");
            Console.WriteLine($"Balance: {Balance:C}");
            Console.WriteLine("----------------");
        }

        public void ShowTransactionHistory()
        {
            Console.WriteLine("\nTRANSACTION HISTORY");
            Console.WriteLine("-------------------");
            Console.WriteLine($"Account: {AccountNumber}");
            Console.WriteLine("-------------------");

            if (transactionHistory.Count == 0)
            {
                Console.WriteLine("No transactions found.");
            }
            else
            {
                foreach (var transaction in transactionHistory)
                {
                    Console.WriteLine(transaction.ToString());
                }
            }
            Console.WriteLine("-------------------");
        }

        public abstract bool Withdraw(decimal amount);

        public bool Transfer(BankAccount recipient, decimal amount)
        {
            if (recipient == null)
            {
                Console.WriteLine("Error: Recipient account not found.");
                return false;
            }

            if (recipient.AccountNumber == this.AccountNumber)
            {
                Console.WriteLine("Error: Cannot transfer to your own account.");
                return false;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Error: Transfer amount must be positive.");
                return false;
            }

            if (amount > Balance)
            {
                Console.WriteLine("Error: Insufficient balance for transfer.");
                return false;
            }

            Balance -= amount;
            recipient.Balance += amount;

            transactionHistory.Add(new Transaction(TransactionType.Transfer, amount, Balance, $"To: {recipient.AccountNumber}"));
            recipient.TransactionHistory.Add(new Transaction(TransactionType.Transfer, amount, recipient.Balance, $"From: {this.AccountNumber}"));

            Console.WriteLine($"Successfully transferred {amount:C} to {recipient.AccountHolderName} ({recipient.AccountNumber})");
            return true;
        }

        public void UnlockAccount()
        {
            isLocked = false;
            failedLoginAttempts = 0;
        }
    }
}