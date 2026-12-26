using System;
using UnitTestingDemo.Library.Logging;

namespace UnitTestingDemo.Library.Accounts;

public class BankAccount(IGeneralLogger logger)
{
    public int Balance { get; set; }

    public bool Deposit(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);

        LogDeposit(amount);
        Balance += amount;
        return true;
    }

    public bool Withdraw(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);

        if (amount > Balance)
        {
            logger.LogBalanceAfterWithdrawal(Balance - amount);
            return false;
        }

        logger.LogDatabase($"Withdrawal amount: {amount}");
        Balance -= amount;
        logger.LogBalanceAfterWithdrawal(Balance);
        return true;
    }

    public int GetBalance()
    {
        return Balance;
    }

    private void LogDeposit(int amount)
    {
        logger.Message("Depositing the amount of: " + amount);
        logger.Message("This is another text");
        logger.Message("localhost.com");
        logger.LoggerPriority = 100;

        // La lectura permite demostrar VerifyGet junto con VerifySet en las pruebas.
        _ = logger.LoggerPriority;
    }
}
