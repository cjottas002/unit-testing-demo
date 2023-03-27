using System;
namespace DemoLibrary
{
    public class BankAccount
    {
        public int Balance { get; set; }
        private readonly IGeneralLogger logger;

        public BankAccount(IGeneralLogger logger)
        {
            Balance = 0;
            this.logger = logger;
        }

        public bool Deposit(int amount)
        {
            this.logger.Message("Depositing the amount of: " + amount);
            this.logger.Message("This is another text");
            this.logger.Message("localhost.com");
            this.logger.LoggerPriority = 100;
            var priority = this.logger.LoggerPriority;

            Balance += amount;
            return true;
        }

        public bool Withdraw(int amount)
        {
            if (amount <= Balance)
            {
                logger.LogDatabase($"Withdrawal amount: {amount}");
                Balance -= amount;
                return logger.LogBalanceAfterWithdrawal(Balance);
            }

            return logger.LogBalanceAfterWithdrawal(Balance - amount);
        }

        public int GetBalance()
        {
            return Balance;
        }

    }
}
