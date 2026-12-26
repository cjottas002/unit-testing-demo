using System;
using System.Globalization;
using UnitTestingDemo.Library.Clients;

namespace UnitTestingDemo.Library.Logging;

public class GeneralLogger : IGeneralLogger
{
    public int LoggerPriority { get; set; }
    public string LoggerType { get; set; } = string.Empty;

    public bool LogBalanceAfterWithdrawal(int balanceAfterWithdrawal)
    {
        Console.WriteLine(balanceAfterWithdrawal >= 0 ? "success" : "error");
        return true;
    }

    public bool LogDatabase(string message)
    {
        Console.WriteLine($"Database: {message}");
        return true;
    }

    public void Message(string message)
    {
        Console.WriteLine(message);
    }

    public bool MessageWithObjectReferenceReturnBoolean(ref Client client)
    {
        return client is not null;
    }

    public bool MessageWithOutParameterReturnBoolean(string str, out string outputStr)
    {
        outputStr = "Hello" + str;
        return true;
    }

    public string MessageWithReturnStr(string message)
    {
        Console.WriteLine(message);
        return message.ToLower(CultureInfo.CurrentCulture);
    }
}
