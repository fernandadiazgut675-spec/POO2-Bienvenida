using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace POO2_Bienvenida
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1)dos numeros ");
            Console.WriteLine("2)Tabla ");
            Console.WriteLine("3)numero del 1 al 50");
            Console.WriteLine("4)impares del 50 a 1 ");
            Console.WriteLine("5 )fizzbuzz ");

            int opc = Convert.ToInt32(Console.ReadLine());
            switch (opc)
            {
                case 1:
                    Console.Write("Ingrese el primer número: ");
                    int num1 = int.Parse(Console.ReadLine());


                    Console.Write("Ingrese el segundo número: ");
                    int num2 = int.Parse(Console.ReadLine());


                    if (num1 > num2)
                    {
                        Console.WriteLine($"{num1} es mayor que {num2}");

                    }
                    else if (num2 > num1)
                    {
                        Console.WriteLine($"{num2} es mayor que {num1}");
                        ;
                    }
                    else
                    {
                        Console.WriteLine("Ambos números son iguales.");
                    }

                    break;
                case 2:
                    Console.Write("Ingrese un número para ver su tabla de multiplicar: ");
                    int tabla = int.Parse(Console.ReadLine());
                    



                    for (int i = 1; i <= 11; i++)
                    {
                        Console.WriteLine($"{tabla}x {i}={tabla * i}");
                    }
                    Console.ReadKey();
                    break;
                case 3:
                    int x = 1;
                    while (x < 51)
                    {
                        Console.WriteLine(x);
                        x++;
                    }
                    break;
                case 4:
                    int i = 50;
                    do
                    {
                        if (i % 2 == 1)
                        {
                            Console.WriteLine(i);
                        }
                        i--;
                    } while (i > 1);
                    break;
                case 5:

                    for (int i = 1; i < 31; i++)
                    {
                        if (i % 3 == 0 && i % 5 == 0)
                        {
                            Console.WriteLine("fizz buzz");
                        }
                        else if (i % 3 == 0)
                        {
                            Console.WriteLine("fizz");
                        }
                        else if (i % 5 == 0)
                        {
                            Console.WriteLine("buzz");
                        }
                        else
                        {
                            Console.WriteLine(i);
                        }
                    }
                    break;
                default:
                    break;
            }
                   
            

        }

     }
 }
    