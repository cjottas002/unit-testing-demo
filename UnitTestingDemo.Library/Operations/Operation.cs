using System.Collections.Generic;

namespace UnitTestingDemo.Library.Operations;

public static class Operation
{
    public static int AddNumbers(int number1, int number2)
    {
        return number1 + number2;
    }

    public static bool IsEvenValue(int num)
    {
        return num % 2 == 0;
    }

    public static double AddDecimals(double decimal1, double decimal2)
    {
        return decimal1 + decimal2;
    }

    public static List<int> GetOddNumbersList(int minInterval, int maxInterval)
    {
        List<int> oddNumbers = [];

        for (long candidate = minInterval; candidate <= maxInterval; candidate++)
        {
            var number = (int)candidate;
            if (IsEvenValue(number))
            {
                continue;
            }

            oddNumbers.Add(number);
        }

        return oddNumbers;
    }
}
