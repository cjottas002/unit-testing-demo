namespace DemoLibrary.xUnit
{
    using System;
    using System.Collections.Generic;
    using DemoLibrary;
    using Xunit;

    public class OperationXUnitTest
    {
        [Fact]
        public void AddNumbers_InputTwoNumbers_GetCorrectValueTest()
        {
            // arrange
            var op = new Operation();
            int number1Test = 50;
            int number2Test = 69;

            // act
            int result = op.AddNumbers(number1Test, number2Test);

            // assert
            Assert.Equal(119, result);
        }

        [Theory]
        [InlineData(3, false)]
        [InlineData(5, false)]
        [InlineData(7, false)]
        public void IsEvenValue_InputOddNumber_ReturnFalse(int oddNumber, bool expectedResult)
        {
            var op = new Operation();

            var result = op.IsEvenValue(oddNumber);

            Assert.Equal(expectedResult, result);
        }

        [Theory]
        [InlineData(4)]
        [InlineData(6)]
        [InlineData(20)]
        public void IsEvenValue_InputEvenNumber_ReturnTrue(int evenNumber)
        {
            var op = new Operation();

            bool isEven = op.IsEvenValue(evenNumber);

            Assert.True(isEven);
        }

        [Theory]
        [InlineData(2.2, 1.2)]
        [InlineData(2.23, 1.24)]
        public void AddDecimal_InputTwoNumbers_GetCorrectValueTest(double decimal1Test, double decimal2Test)
        {
            // arrange
            var op = new Operation();

            // act
            double result = op.AddDecimals(decimal1Test, decimal2Test);

            // assert
            // Expected interval 3.3 - 3.5
            Assert.Equal(3.4, result, 0);
        }

        [Fact]
        public void GetOddNumbersList_InputMinMaxIntervals_ReturnsOddList()
        {
            var op = new Operation();

            List<int> expectedOddNumbers = new()
            {
                5,
                7,
                9
            };

            List<int> results = op.GetOddNumbersList(5, 10);

            Assert.Equal(expectedOddNumbers, results);
            Assert.Contains(5, results);
            Assert.Contains(5, results);
            Assert.NotEmpty(results);
            Assert.Equal(3, results.Count);
            Assert.DoesNotContain(100, results);
            Assert.Equal(results.OrderBy(u => u), results);
        }
    }
}
