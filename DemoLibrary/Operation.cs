using System.Collections.Generic;

namespace DemoLibrary;
public class Operation
{

    public List<int> OddNumbers = new();

    public int AddNumbers(int number1, int number2)
    {
        return number1 + number2;
    }

    public bool IsEvenValue(int num)
    {
        return num % 2 == 0;
    }

    public double AddDecimals(double decimal1, double decimal2)
    {
        return decimal1 + decimal2;
    }

    public List<int> GetOddNumbersList(int minInterval, int maxInterval)
    {
        this.OddNumbers.Clear();

        for (int i = minInterval; i <= maxInterval; i++)
        {
            if (i % 2 != 0)
            {
                this.OddNumbers.Add(i);
            }

        }

        return this.OddNumbers;
    }
}
