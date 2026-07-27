using System;
using System.Collections.Generic;

class FibonacciExample
{
    static void Main()
    {

        /* List<int> fibonacciNumbers = new List<int>();


         fibonacciNumbers.Add(1); // F(0)
         fibonacciNumbers.Add(1); // F(1)


         for (int i = 2; i < 20; i++)
         {

             int nextFibonacci = fibonacciNumbers[i - 1] + fibonacciNumbers[i - 2];
             fibonacciNumbers.Add(nextFibonacci);
         }
         Console.WriteLine("The first 20 Fibonacci numbers are:");
         for (int i = 0; i < fibonacciNumbers.Count; i++)
         {
             Console.WriteLine($"F({i}) = {fibonacciNumbers[i]}");
         }*/

        //int can =int.Parse(Console.ReadLine());
        string can =Console.ReadLine();
        Console.WriteLine("The value of can : "+( Convert.ToInt32(can)+4));

    }
}
