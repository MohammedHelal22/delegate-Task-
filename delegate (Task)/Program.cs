using System;

namespace CalculatorTask
{
    // 1. Define the delegate for a mathematical operation
    // It takes two integers and returns an integer result.
    public delegate int MathOperation(int a, int b);

    class Program
    {
        #region Calculator Functions
        // 2. Create the 4 required methods (functions)
        public static int Add(int x, int y)
        {
            return x + y;
        }

        public static int Subtract(int x, int y)
        {
            return x - y;
        }

        public static int Multiply(int x, int y)
        {
            return x * y;
        }

        public static int Divide(int x, int y)
        {
            // a little check to avoid crashing the program
            if (y == 0)
            {
                Console.WriteLine("Error: Cannot divide by zero!");
                return 0;
            }
            return x / y;
        }
        #endregion

        static void Main(string[] args)
        {
            // 3. Use the delegate to test the appropriate operation based on user input.

            Console.WriteLine("Welcome to the Simple Calculator!");

            Console.Write("Enter the first number: ");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter the second number: ");
            int num2 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Choose an operation (+, -, *, /): ");
            string operation = Console.ReadLine();

            // Declare a delegate variable. it's null for now
            MathOperation opDelegate = null;

            // Assign the correct function to the delegate based on user's choice
            switch (operation)
            {
                case "+":
                    opDelegate = Add;
                    break;
                case "-":
                    opDelegate = Subtract;
                    break;
                case "*":
                    opDelegate = Multiply;
                    break;
                case "/":
                    opDelegate = Divide;
                    break;
                default:
                    Console.WriteLine("Invalid operation selected.");
                    break;
            }

            // If a valid operation was chosen, opDelegate will not be null
            if (opDelegate != null)
            {
                // Call the function through the delegate and get the result
                int result = opDelegate(num1, num2);
                Console.WriteLine($"The result is: {result}");
            }

            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }
    }
}

