using System;
namespace DemoLibrary
{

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

    public class GeneralLogger : IGeneralLogger
    {
        public int LoggerPriority { get; set; }
        public string LoggerType { get; set; }

        public bool LogBalanceAfterWithdrawal(int balanceAfterWithdrawal)
        {
            if (balanceAfterWithdrawal >= 0)
            {
                Console.WriteLine("success");
                return true;
            }

            Console.WriteLine("error");
            return true;
        }

        public bool LogDatabase(string message)
        {
            Console.WriteLine("Error");
            return true;
        }

        public void Message(string message)
        {
            Console.WriteLine(message);
        }

        public bool MessageWithObjectReferenceReturnBoolean(ref Client client)
        {
            return true;
        }

        public bool MessageWithOutParameterReturnBoolean(string str, out string outputStr)
        {
            outputStr = "Hello" + str;
            return true;
        }

        public string MessageWithReturnStr(string message)
        {
            Console.WriteLine(message);
            return message.ToLower();
        }
    }

    public class FakeLogger : IGeneralLogger
    {
        public int LoggerPriority { get; set; }
        public string LoggerType { get; set; }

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

        public bool MessageWithOutParameterReturnBoolean(string message, out string outputStr)
        {
            outputStr = string.Empty;

            return false;
        }

        public string MessageWithReturnStr(string message)
        {
            return string.Empty;
        }
    }
}
