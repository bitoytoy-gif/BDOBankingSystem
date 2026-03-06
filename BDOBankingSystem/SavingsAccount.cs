using System;

namespace BDOBankingSystem
{
    public class SavingsAccount : BankAccount
    {
        private const decimal DAILY_WITHDRAWAL_LIMIT = 10000;

        public SavingsAccount(string accountNumber, string accountHolderName, string pin, decimal initialDeposit)
            : base(accountNumber, accountHolderName, "Savings", pin, initialDeposit)
        {
        }

        public override bool Withdraw(decimal amount)
        {
            CheckAndResetDailyLimit();

            if (amount <= 0)
            {
                Console.WriteLine("Error: Withdrawal amount must be positive.");
                return false;
            }

            if (amount > Balance)
            {
                Console.WriteLine("Error: Insufficient balance.");
                return false;
            }

            decimal projectedDaily = DailyWithdrawnAmount + amount;
            if (projectedDaily > DAILY_WITHDRAWAL_LIMIT)
            {
                decimal remaining = DAILY_WITHDRAWAL_LIMIT - DailyWithdrawnAmount;
                Console.WriteLine($"Error: Daily withdrawal limit exceeded. Remaining limit for today: {remaining:C}");
                return false;
            }

            Balance -= amount;
            DailyWithdrawnAmount += amount;
            LastWithdrawalDate = DateTime.Now;

            TransactionHistory.Add(new Transaction(TransactionType.Withdraw, amount, Balance));
            Console.WriteLine($"Successfully withdrew {amount:C}. New balance: {Balance:C}");
            Console.WriteLine($"Daily withdrawal remaining: {DAILY_WITHDRAWAL_LIMIT - DailyWithdrawnAmount:C}");
            return true;
        }

        public decimal GetDailyLimit()
        {
            return DAILY_WITHDRAWAL_LIMIT;
        }

        public decimal GetRemainingDailyLimit()
        {
            CheckAndResetDailyLimit();
            return DAILY_WITHDRAWAL_LIMIT - DailyWithdrawnAmount;
        }
    }
}