using System.ComponentModel.Design;

namespace AnimalLenght
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //Koer, kass, jänes, sipelgasiil ja lendorav hakkasid vaidlema
            //kellel on kõige pikem nimetus.Koosta programm, kus on antud loomanimede järjend
            //Loo meetod, mis saab argumendina ette looma nime ja tagastab(MITTE EI TRÜKKI!)
            //Iga loomanimede järjendi elemendiga ja trükib ekraanile nime pikkuse.
            //Pärast pikkuste kontrollimist peab programm väljastama kõige pikema loomanime

            //1. masiivi tegemine
            string[] animalName = { "Koer", "Kass", "Sipelgasiil", "Lendorav" };

            //2. programm peab aru saama sõna pikkusest
            int longerName = animalName[0].Length;
            string longerNameString = animalName[0];

            //3. for loop tuleb teha, et saaks nimede pikkust omavahel võrrelda
            for (int i = 0; i < animalName.Length; i++)
            {
                if (longerName < animalName[i].Length)
                    longerName = animalName[i].Length;
                longerNameString = animalName[i];

                int animalLength = AnimalLength(animalName[i]);
                Console.WriteLine(animalName[i]);
                Console.WriteLine(animalLength);
                Console.WriteLine();

                }
            Console.WriteLine("Kõige pikem nimi oli {0} ja mille nime pikkus oli: {i}" + longerNameString, longerName);
            }

        //4. Teed meetodi

        static int AnimalLength(string animalName)
            {
                return animalName.Length;{
            }
        }
    }
}
