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
}
