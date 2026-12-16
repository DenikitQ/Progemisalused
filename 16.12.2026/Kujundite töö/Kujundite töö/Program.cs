using System.ComponentModel.Design;

namespace Kujundite_töö
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Vali kujund (1-4)");
            Console.WriteLine("Ruut - 1");
            Console.WriteLine("Ristkülik - 2");
            Console.WriteLine("Trapets - 3");
            Console.WriteLine("Püramiid - 4");
            int valik = int.Parse(Console.ReadLine());

            if (valik == 1)
            {
                Ruut();
            }
            else if (valik == 2)
            {
                Ristkülik();
            }
            else if (valik == 3)
            {
                Trapets();
            }
            else if (valik == 4)
            {
                Pyramiid();
            }
            else
            {
                Console.WriteLine("Sellist valikut ei ole olemas"); ;
        }
        static void Ruut()
        {
                Console.Write("Sisesta ruudu külje pikkus: ");
                double a = double.Parse(Console.ReadLine());

                double pindala = a * a;
                double ymbermoot = 4 * a;

                Console.Write("*");
                Console.Write(" ");

                Console.WriteLine($"Ruudu pindala: {pindala:F2}");
                Console.WriteLine($"Ruudu ümbermõõt: {ymbermoot:F2}");
        }
        static void Ristkülik()
        {
                Console.Write("Sisesta ristküliku pikkus: ");
                double a = double.Parse(Console.ReadLine());
                Console.Write("Sisesta ristküliku laius: ");
                double b = double.Parse(Console.ReadLine());

                double pindala = a * b;
                double ymbermoot = 2 * (a + b);

                Console.WriteLine($"Ristküliku pindala: {pindala:F2}");
                Console.WriteLine($"Ristküliku ümbermõõt: {ymbermoot:F2}");
            
        }
        static void Trapets()
        {
                Console.WriteLine("Kirjuta esimene alus");
                float a = float.Parse(Console.ReadLine());
                Console.WriteLine("Kirjuta teine alus");
                float b = float.Parse(Console.ReadLine());
                Console.WriteLine("Kirjuta kõrgus");
                float c = float.Parse(Console.ReadLine());
                Console.WriteLine("Kirjuta diagonaal");
                float d = float.Parse(Console.ReadLine());

                Console.WriteLine("-----------------------");
                Console.WriteLine("Pindala " + (a + b) * c / 2);
                Console.WriteLine("Ümbermõõt " + (a + b + c + d));
                

        }
        static void Pyramiid()
        {
                Console.WriteLine("Kirjuta kõrgus");
                int num, i, j, k;
                num = Convert.ToInt32(Console.ReadLine());

                for (i = 1; i <= num; i++)
                {
                    for (j = 1; j < num - i + 1; j++)
                    {
                        Console.Write(" ");
                    }
                    for (k = 1; k <= i; k++)
                    {
                        Console.Write("*");
                        Console.Write(" ");
                    }
                    Console.WriteLine();
                }
             } 
          }
       }
    }
