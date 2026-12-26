using UnitTestingDemo.Library.Clients;

namespace UnitTestingDemo.Library.Logging;

public class FakeLogger : IGeneralLogger
{
    public int LoggerPriority { get; set; }
    public string LoggerType { get; set; } = string.Empty;

    public bool LogBalanceAfterWithdrawal(int balanceAfterWithdrawal)
    {
        return false;
    }

    public bool LogDatabase(string message)
    {
        return false;
    }

    public void Message(string message)
    {
    }

    public bool MessageWithObjectReferenceReturnBoolean(ref Client client)
    {
        return true;
    }

    public bool MessageWithOutParameterReturnBoolean(string str, out string outputStr)
    {
        outputStr = string.Empty;

        return false;
    }

    public string MessageWithReturnStr(string message)
    {
        return string.Empty;
    }
}
