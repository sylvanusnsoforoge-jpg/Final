using System;

namespace ScientificCalculator
{
    class Program
    {
        public class Calculator
        {
            protected double[] previousResults = new double[10];
            protected int resultIndex = 0;

            public virtual void Run()
            {
                double currentResult = 0;
                bool usePreviousResult = false;

                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("Scientific Calculator");
                    Console.WriteLine("---------------------");
                    Console.WriteLine("Operator choices are as follows:");
                    Console.WriteLine("+: Addition");
                    Console.WriteLine("-: Subtraction");
                    Console.WriteLine("*: Multiplication");
                    Console.WriteLine("/: Division");
                    Console.WriteLine("^: Power x^y");
                    Console.WriteLine("%: Modulus x%y");
                    Console.WriteLine("s: Sine (sin(x))");
                    Console.WriteLine("c: Cosine (cos(x))");
                    Console.WriteLine("t: Tangent (tan(x))");
                    Console.WriteLine("q: Exit the program");
                    Console.WriteLine("p: Continue the program");
                    Console.WriteLine("SA: Start afresh");
                    Console.WriteLine("r: View previous results");
                    Console.Write("Enter your option: ");
                    string operation = Console.ReadLine().ToLower();

                    if (operation == "q")
                    {
                        break;
                    }
                    else if (operation == "p")
                    {
                        continue;
                    }
                    else if (operation == "SA")
                    {
                        previousResults = new double[10];
                        resultIndex = 0;
                        currentResult = 0;
                        usePreviousResult = false;
                        continue;
                    }
                    else if (operation == "r")
                    {
                        Console.WriteLine("Previous Results:");
                        for (int i = 0; i < resultIndex; i++)
                        {
                            Console.WriteLine($"Result {i + 1}: {previousResults[i]}");
                        }
                        Console.Write("Do you want to use the last result? (yes/no): ");
                        string response = Console.ReadLine().ToLower();
                        if (response == "yes")
                        {
                            if (resultIndex > 0)
                            {
                                currentResult = previousResults[resultIndex - 1];
                                usePreviousResult = true;
                                Console.WriteLine($"Using previous result: {currentResult}");
                                Console.WriteLine("Press any key to continue...");
                                Console.ReadKey();
                            }
                            else
                            {
                                Console.WriteLine("No previous results found.");
                                Console.WriteLine("Press any key to continue...");
                                Console.ReadKey();
                            }
                        }
                        continue;
                    }

                    if (usePreviousResult)
                    {
                        PerformOperationWithPreviousResult(operation, currentResult, previousResults, ref resultIndex);
                        usePreviousResult = false;
                    }
                    else
                    {
                        PerformOperation(operation, previousResults, ref resultIndex);
                    }
                }
            }

            void PerformOperationWithPreviousResult(string operation, double previousResult, double[] previousResults, ref int resultIndex)
            {
                double num2 = 0;
                double result = 0;

                if (operation == "s" || operation == "c" || operation == "t")
                {
                    result = CalculateTrigonometric(operation, previousResult);
                    Console.WriteLine($"Result: {GetOperationName(operation)}({previousResult}) = {result}");
                }
                else
                {
                    Console.Write("Enter your second number: ");
                    while (!double.TryParse(Console.ReadLine(), out num2))
                    {
                        Console.Write("Invalid input. Please enter a valid number: ");
                    }

                    try
                    {
                        result = CalculateOperation(operation, previousResult, num2);
                        Console.WriteLine($"Result: {previousResult} {GetOperationSymbol(operation)} {num2} = {result}");
                    }
                    catch (DivideByZeroException)
                    {
                        Console.WriteLine("Error: Cannot divide by zero.");
                    }
                }

                if (resultIndex < 10)
                {
                    previousResults[resultIndex] = result;
                    resultIndex++;
                }
                else
                {
                    for (int i = 0; i < 9; i++)
                    {
                        previousResults[i] = previousResults[i + 1];
                    }
                    previousResults[9] = result;
                }

                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }

            void PerformOperation(string operation, double[] previousResults, ref int resultIndex)
            {
                double num1 = 0;
                double num2 = 0;
                double result = 0;

                if (operation == "s" || operation == "c" || operation == "t")
                {
                    Console.Write("Enter a single number (in degrees): ");
                    try
                    {
                        num1 = Convert.ToDouble(Console.ReadLine());
                        result = CalculateTrigonometric(operation, num1);
                        Console.WriteLine($"Result: {GetOperationName(operation)}({num1}) = {result}");
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Invalid input. Please enter a valid number.");
                    }
                }
                else
                {
                    Console.Write("Enter your first number: ");
                    while (!double.TryParse(Console.ReadLine(), out num1))
                    {
                        Console.Write("Invalid input. Please enter a valid number: ");
                    }

                    Console.Write("Enter your second number: ");
                    while (!double.TryParse(Console.ReadLine(), out num2))
                    {
                        Console.Write("Invalid input. Please enter a valid number: ");
                    }

                    try
                    {
                        result = CalculateOperation(operation, num1, num2);
                        Console.WriteLine($"Result: {num1} {GetOperationSymbol(operation)} {num2} = {result}");
                    }
                    catch (DivideByZeroException)
                    {
                        Console.WriteLine("Error: Cannot divide by zero.");
                    }
                }

                if (resultIndex < 10)
                {
                    previousResults[resultIndex] = result;
                    resultIndex++;
                }
                else
                {
                    for (int i = 0; i < 9; i++)
                    {
                        previousResults[i] = previousResults[i + 1];
                    }
                    previousResults[9] = result;
                }

                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }

            double CalculateTrigonometric(string operation, double num)
            {
                double radians = num * Math.PI / 180.0;
                switch (operation)
                {
                    case "s":
                        return Math.Sin(radians);
                    case "c":
                        return Math.Cos(radians);
                    case "t":
                        return Math.Tan(radians);
                    default:
                        throw new ArgumentException("Invalid operation");
                }
            }

            double CalculateOperation(string operation, double num1, double num2)
            {
                switch (operation)
                {
                    case "+":
                        return num1 + num2;
                    case "-":
                        return num1 - num2;
                    case "*":
                        return num1 * num2;
                    case "/":
                        if (num2 == 0)
                        {
                            throw new DivideByZeroException();
                        }
                        return num1 / num2;
                    case "%":
                        return num1 % num2;
                    case "^":
                        return Math.Pow(num1, num2);
                    default:
                        throw new ArgumentException("Invalid operation");
                }
            }

            string GetOperationName(string operation)
            {
                switch (operation)
                {
                    case "s":
                        return "sin";
                    case "c":
                        return "cos";
                    case "t":
                        return "tan";
                    default:
                        return "";
                }
            }

            string GetOperationSymbol(string operation)
            {
                switch (operation)
                {
                    case "+":
                        return "+";
                    case "-":
                        return "-";
                    case "*":
                        return "*";
                    case "/":
                        return "/";
                    case "%":
                        return "%";
                    case "^":
                        return "^";
                    default:
                        return "";
                }
            }
        }

        static void Main(string[] args)
        {
            Calculator calculator = new Calculator();
            calculator.Run();
        }
    }
}
