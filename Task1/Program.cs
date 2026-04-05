using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Два треугольника заданы длинами своих сторон. Определить, площадь какого из них больше
//(создать метод для вычисления  площади  треугольника по длинам его сторон).  Для решения задачи можно использовать формулу Герона 
namespace HW7_Methods
{
    internal class Program
    {
        static double CalcPloschad(int a,  int b,  int c)
        {
            double p = (a + b + c) / 2.0;
            return Math.Sqrt(p*(p-a)*(p-b)*(p-c));
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Введите длины первого треугольника");
            int a = Convert.ToInt32(Console.ReadLine());
            int b = Convert.ToInt32(Console.ReadLine());
            int c = Convert.ToInt32(Console.ReadLine());
            double S1 = CalcPloschad(a, b, c);

            Console.WriteLine("Введите длины второго треугольника");
            int d = Convert.ToInt32(Console.ReadLine());
            int e = Convert.ToInt32(Console.ReadLine());
            int f = Convert.ToInt32(Console.ReadLine());
            double S2 = CalcPloschad(d, e, f);

            Console.WriteLine
                (
                S1 > S2 ? "Площадь первого треугольника больше": 
                S1 < S2 ? "Площадь второго треугольника больше" : 
                S1 == S2 ? "Площади одинаковы": "Ошибка, введите корректные данные"
                );
            Console.ReadKey();
        }
    }
}
