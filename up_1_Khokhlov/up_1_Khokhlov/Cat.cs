using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace up_1_Khokhlov
{
    internal class Cat
    {
        private string name;
        private double ves;
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                bool OnlyLetters = true;
                foreach (char ch in value)
                {
                    if (!char.IsLetter(ch))
                    {
                        OnlyLetters = false;
                        break;
                    }
                }
                if (OnlyLetters)
                {
                    name = value;
                }
                else
                {
                    Console.WriteLine($"{value} - непрвильное имя!!");
                }
            }
        }
        public double Ves
        {
            get
            {
                return ves;
            }
            set
            {
                if (value > 0)
                    ves = value;
                else
                    Console.WriteLine($"{value} - неверный вес! Вес должен быть положительным числом.");
            }
        }
        public Cat(string CatName, double CatVes)
        {
            Name = CatName;
            Ves = CatVes;
        }
        public void Meow()
        {
            Console.WriteLine($"{name}: meow!!");
        }
        public void Info()
        {
            Console.WriteLine($"Кот: {name}, Вес: {ves} кг");
        }
    }
}
