using System;

public class FizzBuzz
{
    // Method to apply FizzBuzz rules
    public string GetResult(int number)
    {
        if (number % 3 == 0 && number % 5 == 0)
        {
            return "FizzBuzz";
        }
        else if (number % 3 == 0)
        {
            return "Fizz";
        }
        else if (number % 5 == 0)
        {
            return "Buzz";
        }
        else
        {
            return number.ToString();
        }
    }
}

public class Program
{
    public static void Main()
    {
        FizzBuzz fizzBuzz = new FizzBuzz();

        Console.WriteLine(fizzBuzz.GetResult(15)); // FizzBuzz
        Console.WriteLine(fizzBuzz.GetResult(9));  // Fizz
        Console.WriteLine(fizzBuzz.GetResult(10)); // Buzz
        Console.WriteLine(fizzBuzz.GetResult(7));  // 7
        Console.WriteLine(fizzBuzz.GetResult(2));  // 2
    }
}
