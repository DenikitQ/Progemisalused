namespace MethodCallWithParameters
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //meil on vaja, et intro kutsutakse välja ja kuvab andmeid
            //name on Mari ja age on 18
            int age = 18;
            string name = ("Mari");
            Intro(name, age);

            //nüüd kutsume NameAge meetod välja
            //kui kasutad andmetüübi meetodit, siis tuleb class uuesti välja initsialiseerida
            Program pro = new();
            pro.NameAge(name, age);

            //-----------------------------------------
            //tuleb teha andmemeetod Adding, mille see on kaks muutujat nimega nr1 ja nr2
            Console.WriteLine("+------------------------------------------------");
            Console.WriteLine("Sisesta esimene number");
            int number1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Sisesta teine number");
            int number2 = int.Parse(Console.ReadLine());

            int sum = pro.Adding(number1, number2);
            Console.WriteLine("Kahe numbri liitmisel said: " + sum);

        }

        //tuleb kirjutada meetod nimega Intro, milles on parameetrid name ja age
        
        static void Intro(string name, int age)
        {
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine($"Minu nimi on {name} ja vanus on {age}");
        }

        public string NameAge(string name, int age)
        {
            Console.WriteLine("--------------------------------------------------------");
            return $"Minu nimi on {name} ja vanus on {age}";
            //kui tegemist on andmemeetogida ja antud juhul on see string,
            //siis ei saa tagastada age, mis on int andmetüüp
            //kui soovid age tagastada, siis meetod peab olema int
            //return age; <----- veateade

        }
        public int Adding(int nr1, int nr2);
    }
}



