using System.ComponentModel.Design;
using System.Reflection.Metadata;

namespace MeetodiKutsumine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Meetodi kutsumine");

            //kasutaja saab valida if ja else kahe meetodi vahel

            Console.WriteLine("Vali meetod (1 või 2):");
            int valik = int.Parse(Console.ReadLine());

            if (valik == 1)
            {
                ForLoop();
            }
            else
            {
                WhileLoop();
            }

        }
        static void ForLoop()
        {
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Tere tulemast for Loop");
            }
        }

        //meetod nimega WhileLoop ja kolm korda ütleb,
        //et Tere tulemast while loop

        static void WhileLoop()
        {
            int i = 0;

            do
            {
                Console.WriteLine("Tere tulemast while Loop");
                i++;
            } while (i < 3);
        }
    }
}
