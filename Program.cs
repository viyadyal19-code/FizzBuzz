using System;

public class FizzBuzz
{
    // Method to apply FizzBuzz rules
    public string GetResult(int number)
    {
        var result = "";

        if (number % 3 == 0) result += "Fizz";
        if (number % 5 == 0) result += "Buzz";

        return result == "" ? number.ToString() : result; //if not divisible by 3 or 5 print number itself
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
