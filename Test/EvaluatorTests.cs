namespace FizzBuzz.Test;

[TestClass]
public sealed class EvaluatorTests
{
    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    public void NeitherDivisibleByThreeNorFive_ReturnsNumber(int number)
    {
        // arrange

        // act
        var result = FizzBuzz.Core.Evaluator.Evaluate(number);

        //assert
        Assert.AreEqual(number.ToString(), result);
    }

    [TestMethod]
    [DataRow(3)]
    [DataRow(6)]
    public void DivisibleByThree_ReturnsFizz(int number)
    {
        // arrange

        // act
        var result = FizzBuzz.Core.Evaluator.Evaluate(number);

        // assert
        Assert.AreEqual("Fizz", result);
    }

    [TestMethod]
    [DataRow(5)]
    [DataRow(10)]
    public void DivisibleByFive_ReturnsBuzz(int number)
    {
        // arrange

        // act
        var result = FizzBuzz.Core.Evaluator.Evaluate(number);

        // assert
        Assert.AreEqual("Buzz", result);
    }

    [TestMethod]
    [DataRow(15)]
    [DataRow(30)]
    public void DivisibleByBothThreeAndFive_ReturnsFizzBuzz(int number)
    {
        // arrange

        // act
        var result = FizzBuzz.Core.Evaluator.Evaluate(number);

        // assert
        Assert.AreEqual("FizzBuzz", result);
    }
}
