namespace DemoLibrary.NUnit
{
    using System;
    using System.Collections.Generic;
    using DemoLibrary;

    [TestFixture]
    public class OperationNUnitTest
    {
        [Test]
        public void AddNumbers_InputTwoNumbers_GetCorrectValueTest()
        {
            // arrange
            var op = new Operation();
            int number1Test = 50;
            int number2Test = 69;

            // act
            int result = op.AddNumbers(number1Test, number2Test);

            // assert
            Assert.That(result, Is.EqualTo(119));
        }

        [Test]
        [TestCase(3, ExpectedResult = false)]
        [TestCase(5, ExpectedResult = false)]
        [TestCase(7, ExpectedResult = false)]
        public bool IsEvenValue_InputOddNumber_ReturnFalse(int oddNumber)
        {
            var op = new Operation();

            return op.IsEvenValue(oddNumber);
        }

        [Test]
        [TestCase(4)]
        [TestCase(6)]
        [TestCase(20)]
        public void IsEvenValue_InputEvenNumber_ReturnTrue(int evenNumber)
        {
            var op = new Operation();

            bool isEven = op.IsEvenValue(evenNumber);

            Assert.That(isEven, Is.True);
            Assert.That(isEven, Is.EqualTo(true));
        }

        [Test]
        [TestCase(2.2, 1.2)]
        [TestCase(2.23, 1.24)]
        public void AddDecimal_InputTwoNumbers_GetCorrectValueTest(double decimal1Test, double decimal2Test)
        {
            // arrange
            var op = new Operation();

            // act
            double result = op.AddDecimals(decimal1Test, decimal2Test);

            // assert
            // Expected interval 3.3 - 3.5, tolerance is 0.1
            Assert.That(result, Is.EqualTo(3.4).Within(0.1));
        }

        [Test]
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

            Assert.That(results, Is.EquivalentTo(expectedOddNumbers));
            Assert.That(results, Is.EqualTo(expectedOddNumbers));
            Assert.That(results, Does.Contain(5));
            Assert.That(results, Does.Contain(5));
            Assert.That(results, Is.Not.Empty);
            Assert.That(results.Count, Is.EqualTo(3));
            Assert.That(results, Has.No.Member(100));
            Assert.That(results, Is.Ordered.Ascending);
        }
    }
}
