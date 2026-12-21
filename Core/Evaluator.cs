namespace FizzBuzz.Core;

public class Evaluator
{
    public static string Evaluate(int number)
    {
        string result = string.Empty;
        
        if (number % 3 == 0)
        {
            result += "Fizz";
        }

        if (number % 5 == 0)
        {
            result += "Buzz";
        }
        
        return result == string.Empty ? number.ToString() : result;
    }
}
