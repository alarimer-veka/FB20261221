namespace FizzBuzz.Core;

public class Evaluator
{
    public static string Evaluate(int number)
    {
        if (number % 3 == 0)
        {
            return "Fizz";
        }

        if (number % 5 == 0)
        {
            return "Buzz";
        }
        
        return number.ToString();
    }
}
