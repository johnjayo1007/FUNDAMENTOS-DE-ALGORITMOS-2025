using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ejer5();
            Console.ReadKey();
        }
            static void ejer1()
            {
            //declarando variables 
            string nombre, carrera; 

            Console.Write("Ingrese su nombre: ");
            nombre= Console.ReadLine();

            Console.Write("Ingrese su carrera: ");
            carrera = Console.ReadLine();

            Console.Write($"\n{nombre}, bienvenido al curso de FA de la carrera {carrera}");
            }
            static void ejer2()
            {
            Console.Write("\"JOHN\"");
            }
            static void ejer3()
            {
            Console.Write("Ingrese numero 1: ");
            int num1 =int.Parse(Console.ReadLine());

            Console.Write("Ingrese numero 2: ");
            int num2 = int.Parse(Console.ReadLine());

            double divi = (Double)num1 / (double)num2;

            Console.WriteLine("\nSuma: "+(num1+num2));
            Console.WriteLine("Resta: " + (num1 - num2));
            Console.WriteLine("Multiplicacion: " + (num1 * num2));
            Console.WriteLine("Division: " + divi);
            }
            static void ejer4()
            {
            Console.Write("Ingrese un numero decimal: ");
            double num = double.Parse(Console.ReadLine());

            double raiz2 = Math.Sqrt(num);
            double redo = Math.Round(num, 0);
            double cubo = Math.Pow(num, 3);
            double raiz3 = Math.Pow(num, 1 / 3d);

            Console.WriteLine("\nRaiz 2: "+raiz2);
            Console.WriteLine("Redondeado: "+ redo);
            Console.WriteLine("Al cubo: " + cubo);
            Console.WriteLine("Raiz cubica: " + raiz3);


        }
            static void ejer5()
            {
            Console.Write(" Ingrese un numero: ");
            string num = Console.ReadLine();
            int entero = int.Parse(num);
            double deci = double.Parse(num);
            Console.WriteLine("Resto: " + (entero % 2));
            Console.WriteLine("Decimal : " + (deci / 3));
            }
            static void ejer6()
            {
            }
        
        
    }
}
