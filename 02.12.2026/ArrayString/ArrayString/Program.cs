using System.Security.Cryptography;

namespace ArrayString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Tuple!");

            //näide 1
            var cities = Tuple.Create("Tallinn", "Pariis", "Londoń", "Rooma", "Helsingi");
            //massiiv e array on muutuja, kus on mitu väärtust sees

            //Tuple all on viis erinevat väärtust ja sellepärast saab antud
            //juhul 5 item´it sisestada
            Console.WriteLine("Euroopa linn " + cities.Item4);
            Console.WriteLine("-----------------------------");

            //Näide 2
            string[] city = { "Tallinn", "Pariis", "Rooma", "London", "Helsingi" };
            //Panna see muutuja city for loopi sisse
            //ja peab kuvama kõiki väärtusi massiivis

            for (int i = 0; i < city.Length; i++)
                Console.WriteLine("Euroopa Linn: " + city[i]);

            //for loopi abil kuvatakse kõik city muutuja all olevad
            //väärtused konsooli. Kui lisan [], siis see tähendab, et
            //muutuja on massiiv e array
            Console.WriteLine("-----------------------------");

            //Näide 3
            Console.WriteLine("Euroopa linn: " + city[4]);
            Console.WriteLine("-----------------------------");

            //Näide 4
            //kasutada randomit ja kuvada konsooli linna nimi
            Random random = new Random();
            int randomnumber = random.Next(0,4);
            Console.WriteLine("Euroopa linn: " + city[randomnumber]);
        }
    }
}
