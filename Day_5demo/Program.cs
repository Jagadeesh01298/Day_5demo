using System;

class Program
{
    static void Main()
    {
        // 1. Tuples
        var result = Calculate(5, 3);
        Console.WriteLine($"Sum: {result.sum}, Product: {result.product}");

        // 2. Pattern Matching
        object obj = 10;
        if (obj is int number)
        {
            Console.WriteLine($"Pattern matched number: {number}");
        }

        // 3. Out Variables
        if (int.TryParse("123", out int parsed))
        {
            Console.WriteLine($"Parsed value: {parsed}");
        }

        // 4. Local Function
        void Greet()
        {
            Console.WriteLine("Hello from local function!");
        }
        Greet();

        // 5. Expression-bodied member
        Console.WriteLine($"Square: {Square(4)}");

        // 6. Ref locals and returns
        int[] arr = { 1, 2, 3 };
        ref int reference = ref GetFirstElement(arr);
        reference = 100;
        Console.WriteLine($"Modified first element: {arr[0]}");

        // 7. Throw expressions
        try
        {
            string name = null;
            string validName = name ?? throw new ArgumentNullException(nameof(name));
        }
        catch (Exception e)
        {
            Console.WriteLine($"Exception caught: {e.Message}");
        }

        // 8. Binary literals and digit separators
        int binary = 0b1010;
        int bigNumber = 1_000_000;
        Console.WriteLine($"Binary: {binary}, Big Number: {bigNumber}");
    }

    // Tuple return
    static (int sum, int product) Calculate(int a, int b)
    {
        return (a + b, a * b);
    }

    // Expression-bodied method
    static int Square(int x) => x * x;

    // Ref return
    static ref int GetFirstElement(int[] array)
    {
        return ref array[0];
    }
}

using System;

namespace ConsoleApp1
{
    class sleep : Exception
    {
        public sleep(string message) : base(message)
        {

        }
    }

    class Program
    {
        static void Main(string[] args)
        {

            try
            {
                Console.WriteLine("Enter the hour");
                int time = Convert.ToInt32(Console.ReadLine());

                if (time > 6)
                {
                    Console.WriteLine("You Sleep well");
                }
                else
                {
                    throw new sleep("Sleeping less than 6 hour is not god");
                }
            }
            catch (sleep e)
            {
                Console.WriteLine("Custome Exception:" + e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("Global Exception:" + e.Message);
            }
            finally
            {
                Console.WriteLine("Hii i am done with it");
            }

        }
    }
}