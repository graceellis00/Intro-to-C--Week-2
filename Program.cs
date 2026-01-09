using System;
class Program
{
    static void Main()
    {
        // Week 2 - Exercises 1-5
        // Exercise 1: Basic Calculator
        // Develop a basic calculator that takes two numbers and a choice of operation from the user.
        // Based on the choice, perform the corresponding arithmetic operation (addition, subtraction, multiplication, division) and display the result.
        Console.WriteLine("Exercise 1: Basic Calculator");
        Console.WriteLine("Enter first number: ");
        double num1 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter second number: ");
        double num2 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Choose an operation (+, -, *, /): ");
        string? operation = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(operation))
        {
            throw new InvalidOperationException("Operation cannot be empty.");
        }
        double result = operation switch
        {
            "+" => num1 + num2,
            "-" => num1 - num2,
            "*" => num1 * num2,
            "/" => num2 != 0 ? num1 / num2 : throw new DivideByZeroException("Cannot divide by zero."),
            _ => throw new InvalidOperationException("Invalid operation.")
        };
        Console.WriteLine($"Result: {result}");
        while (true)
        {
            // Code block to be executed repeatedly
            Console.WriteLine("Press 'q' to quit or any other key to perform another calculation.");
            Console.WriteLine("Enter your choice: ");
            string? choice = Console.ReadLine();
            if (choice != null && choice.ToLower() == "q")
            {
                break; // Exit the loop if user chooses to quit
            }
            // Repeat the calculator functionality
            Console.WriteLine("Enter first number: ");
            num1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter second number: ");
            num2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Choose an operation (+, -, *, /): ");
            operation = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(operation))
            {
                throw new InvalidOperationException("Operation cannot be empty.");
            }
            result = operation switch
            {
                "+" => num1 + num2,
                "-" => num1 - num2,
                "*" => num1 * num2,
                "/" => num2 != 0 ? num1 / num2 : throw new DivideByZeroException("Cannot divide by zero."),
                _ => throw new InvalidOperationException("Invalid operation.")
            };
            Console.WriteLine($"Result: {result}");
        }
        Console.WriteLine("Exiting calculator. Goodbye!");

        // NEXT EXERCISES GO HERE
        // Exercise 2: Guess the Number Game
        // Create a "Guess the Number" game where the user has to guess a randomly generated number within a range.
        Console.WriteLine("Exercise 2: Guess the Number Game");
        Random random = new Random();
        int numberToGuess = random.Next(1, 101);
        int guess;
        int attempts = 0;
        do
        {
            Console.WriteLine("Guess a number between 1 and 100: ");
            guess = Convert.ToInt32(Console.ReadLine());
            attempts++;
            if (guess < numberToGuess)
            {
                Console.WriteLine("Too low! Try again.");
            }
            else if (guess > numberToGuess)
            {
                Console.WriteLine("Too high! Try again.");
            }
            else
            {
                Console.WriteLine($"Congratulations! You've guessed the number {numberToGuess} in {attempts} attempts.");
            }
        } while (guess != numberToGuess);
        Console.WriteLine("Game Over. Thanks for playing!");

        // NEXT EXERCISES GO HERE
        // Exercise 3: Temperature Converter
        // Write a program that allows the user to convert temperatures between Celcius, Fahrenheit, and Kelvin.
        Console.WriteLine("Exercise 3: Temperature Converter");
        bool keepConverting = true;

        while (keepConverting)
        {
            // 1. Ask for the temperature FIRST
            Console.WriteLine("\nEnter temperature value (or type 999 to go back to main menu): ");
            string? input = Console.ReadLine();

            // 2. CHECK for the exit code immediately
            if (input == "999")
            {
                keepConverting = false;
                continue; // This jumps back to the 'while' check, which is now false, and exits.
            }

            // 3. Convert the input to a number
            double temperature = Convert.ToDouble(input);

            // 4. Ask for the conversion type
            Console.WriteLine("Convert: a. C to F | b. F to C | c. C to K | d. K to C | e. F to K | f. K to F");
            Console.Write("Enter your choice: ");
            string? tempChoice = Console.ReadLine()?.ToLower(); // .ToLower() handles capital letters!

            double tempResult = 0;

            switch (tempChoice)
            {
                case "a":
                    tempResult = (temperature * 9 / 5) + 32;
                    Console.WriteLine($"{temperature}°C is {tempResult:F2}°F");
                    break;
                case "b":
                    tempResult = (temperature - 32) * 5 / 9;
                    Console.WriteLine($"{temperature}°F is {tempResult:F2}°C");
                    break;
                case "c":
                    tempResult = temperature + 273.15;
                    Console.WriteLine($"{temperature}°C is {tempResult:F2}K");
                    break;
                case "d":
                    tempResult = temperature - 273.15;
                    Console.WriteLine($"{temperature}K is {tempResult:F2}°C");
                    break;
                case "e":
                    tempResult = (temperature - 32) * 5 / 9 + 273.15;
                    Console.WriteLine($"{temperature}°F is {tempResult:F2}K");
                    break;
                case "f":
                    tempResult = (temperature - 273.15) * 9 / 5 + 32;
                    Console.WriteLine($"{temperature}K is {tempResult:F2}°F");
                    break;
                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }

            // 5. OPTIONAL: One more way to stop
            Console.WriteLine("\nWould you like to do another conversion? (y/n)");
            string? again = Console.ReadLine()?.ToLower();
            if (again != "y")
            {
                keepConverting = false;
            }
        }
        // NEW EXERCISES GO HERE
        // Exercise 4: Type Conversions
        // Write a program that demonstrates different type conversions. Try converting between various numeric types, strings, and objects.
        // Use both implicit and explicit conversions, and experiment with the Convert class and Parse methods.
        Console.WriteLine("Exercise 4: Type Conversions");
        int intValue = 42;
        double doubleValue = intValue; // Implicit conversion
        Console.WriteLine($"Implicit conversion from int to double: {doubleValue}");
        double anotherDoubleValue = 42.58;
        int anotherIntValue = (int)anotherDoubleValue; // Explicit conversion
        Console.WriteLine($"Explicit conversion from double to int: {anotherIntValue}");
        string strValue = "123";
        int parsedInt = int.Parse(strValue); // Parsing string to int   
        Console.WriteLine($"Parsed string to int: {parsedInt}");
        string anotherStrValue = "456.78";
        double parsedDouble = Convert.ToDouble(anotherStrValue); // Using Convert class
        Console.WriteLine($"Converted string to double: {parsedDouble}");
        object objValue = 100;
        int unboxedInt = (int)objValue; // Unboxing
        Console.WriteLine($"Unboxed object to int: {unboxedInt}");
        // END OF EXERCISES
    }
}