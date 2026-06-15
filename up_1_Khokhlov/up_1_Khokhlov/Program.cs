using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace up_1_Khokhlov
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите количество котов: ");
            int catCount;
            while (!int.TryParse(Console.ReadLine(), out catCount) || catCount <= 0)
            {
                Console.Write("Пожалуйста, введите положительное целое число: ");
            }
            Cat[] cats = new Cat[catCount];
            for (int i = 0; i < catCount; i++)
            {
                Console.WriteLine($"\n--- Кот №{i + 1} ---");
                Console.Write("Введите имя кота: ");
                string name = Console.ReadLine();
                Console.Write("Введите вес кота (в кг): ");
                double weight;
                while (!double.TryParse(Console.ReadLine(), out weight) || weight <= 0)
                {
                    Console.Write("Пожалуйста, введите корректный положительный вес: ");
                }
                cats[i] = new Cat(name, weight);
            }
            Console.WriteLine("\n=== Информация о котах ===");
            foreach (Cat cat in cats)
            {
                cat.Info();
                cat.Meow();
                Console.WriteLine();
            }
        }
    }
}
