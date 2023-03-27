namespace DemoLibrary.MSTest
{
    using System;
    using System.Collections.Generic;
    using DemoLibrary;

    [TestClass]
    public class OperationMSTest
    {

        [TestMethod]
        public void AddNumbers_InputTwoNumbers_GetCorrectValueTest()
        {
            // arrange
            var op = new Operation();
            int number1Test = 50;
            int number2Test = 69;

            // act
            int result = op.AddNumbers(number1Test, number2Test);

            // assert
            Assert.AreEqual(119, result);
        }

        [TestMethod]
        [DataRow(3)]
        [DataRow(5)]
        [DataRow(7)]
        public void IsEvenValue_InputOddNumber_ReturnFalse(int oddNumber)
        {
            var op = new Operation();

            bool result = op.IsEvenValue(oddNumber);

            Assert.IsFalse(result);
        }

        [TestMethod]
        [DataRow(4)]
        [DataRow(6)]
        [DataRow(20)]
        public void IsEvenValue_InputEvenNumber_ReturnTrue(int evenNumber)
        {
            var op = new Operation();

            bool isEven = op.IsEvenValue(evenNumber);

            Assert.IsTrue(isEven);
        }

        [TestMethod]
        [DataRow(2.2, 1.2)]
        [DataRow(2.23, 1.24)]
        public void AddDecimal_InputTwoNumbers_GetCorrectValueTest(double decimal1Test, double decimal2Test)
        {
            var op = new Operation();

            double result = op.AddDecimals(decimal1Test, decimal2Test);

            // Expected interval 3.3 - 3.5, tolerance of 0.1
            Assert.AreEqual(3.4, result, 0.1);
        }

        [TestMethod]
        public void GetOddNumbersList_InputMinMaxIntervals_ReturnsOddList()
        {
            var op = new Operation();

            List<int> expectedOddNumbers = new() { 5, 7, 9 };

            List<int> results = op.GetOddNumbersList(5, 10);

            CollectionAssert.AreEqual(expectedOddNumbers, results);
            CollectionAssert.Contains(results, 5);
            Assert.AreNotEqual(0, results.Count);
            Assert.AreEqual(3, results.Count);
            CollectionAssert.DoesNotContain(results, 100);
        }
    }
}
