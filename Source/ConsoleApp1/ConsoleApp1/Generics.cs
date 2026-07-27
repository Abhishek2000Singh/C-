using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    using System;
    using System.Collections.Generic;

   internal class Generics
    {
        static void Main()
        {
            // List
            List<int> list = new List<int> { 1, 2, 3, 4, 5 };
            foreach (var item in list)
            {
                Console.WriteLine(item);
            }

            // Dictionary
            Dictionary<string, int> dictionary = new Dictionary<string, int>();
            dictionary["apple"] = 1;
            dictionary["banana"] = 2;
            foreach (var kvp in dictionary)
            {
                Console.WriteLine($"{kvp.Key}: {kvp.Value}");
            }

            // HashSet
            HashSet<int> hashSet = new HashSet<int> { 1, 2, 3, 4, 5 };
            foreach (var item in hashSet)
            {
                Console.WriteLine(item);
            }

            Program program = new Program();
            program.Display();
        }
    }

}
