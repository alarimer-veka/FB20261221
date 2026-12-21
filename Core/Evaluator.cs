namespace FizzBuzz.Core;

public class Evaluator
{
    public static string Evaluate(int number)
    {
        if (number % 3 == 0)
        {
            return "Fizz";
        }
        
        return number.ToString();
    }
}
