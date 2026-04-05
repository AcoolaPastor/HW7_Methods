using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Создать метод для вычисления объема и площади поверхности куба по длине его ребра.
namespace Task2
{
    internal class Program
    {
        static void GetCoubParams(int a, out int V, out int S)
        {
            V = a * a * a;
            S = 6 * a * a;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Введите длину ребра");
            int a = Convert.ToInt32(Console.ReadLine());
            int v, s;
            GetCoubParams(a, out v, out s);
            Console.WriteLine($"Объем куба равен {v}\nПлощадь поверхности куба равна {s}");
            Console.ReadKey();
        }
    }
}
