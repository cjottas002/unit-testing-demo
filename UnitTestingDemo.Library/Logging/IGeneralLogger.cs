using UnitTestingDemo.Library.Clients;

namespace UnitTestingDemo.Library.Logging;

public interface IGeneralLogger
{
    public int LoggerPriority { get; set; }
    public string LoggerType { get; set; }

    void Message(string message);
    bool LogDatabase(string message);
    bool LogBalanceAfterWithdrawal(int balanceAfterWithdrawal);
    string MessageWithReturnStr(string message);
    bool MessageWithOutParameterReturnBoolean(string str, out string outputStr);
    bool MessageWithObjectReferenceReturnBoolean(ref Client client);
}
