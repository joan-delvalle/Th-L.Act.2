using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Th_L.Act._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] fruits = new string[5];
                int appleCount = 0;

                Console.WriteLine("=== Favorite Fruit Survey ===");

                for (int i = 0; i < fruits.Length; i++)
                {
                    Console.Write($"Enter favorite fruit #{i + 1}: ");
                    string input = Console.ReadLine();
                    fruits[i] = input.ToLower(); 

                    if (fruits[i] == "apple")
                    {
                        appleCount++;
                    }
                }

                Console.WriteLine("\n✅ List of Entered Fruits:");
                foreach (string fruit in fruits)
                {
                    Console.WriteLine($"- {fruit}");
                }

                Console.WriteLine($"\n🍎 The word \"apple\" was entered {appleCount} time(s).");
            
        }

    }
}

