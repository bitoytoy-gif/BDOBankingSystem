using System;

namespace BDOBankingSystem
{
    public enum TransactionType
    {
        Deposit,
        Withdraw,
        Transfer,
        AccountCreation
    }

    public class Transaction
    {
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public decimal BalanceAfterTransaction { get; set; }
        public string Description { get; set; }

        public Transaction(TransactionType type, decimal amount, decimal balanceAfter, string description = "")
        {
            Type = type;
            Amount = amount;
            Date = DateTime.Now;
            BalanceAfterTransaction = balanceAfter;
            Description = description;
        }

        public override string ToString()
        {
            return $"[{Date:yyyy-MM-dd HH:mm}] {Type,-12} | Amount: {Amount,10:C} | Balance: {BalanceAfterTransaction,10:C} | {Description}";
        }
    }
}