namespace ForCircle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ring");

            double radius;
            double thickness = 0.4;
            string symbol = "*";

            do
            {
                Console.WriteLine("Enter radius: ");
                if (!double.TryParse(Console.ReadLine(), out radius) || radius <= 0)
                {
                    Console.WriteLine("Radius must be positive number");
                }
            } while (radius <= 0);

            Console.WriteLine();
            double rIn = radius - thickness, r0ut = radius + thickness;

            for (double y = radius; y >= -radius; --y)
            {
                for (double x = -radius; x < r0ut; x += 0.5)
                {
                    double value = x * x + y * y;
                    if (value >= rIn * rIn && value <= r0ut * r0ut)
                    {
                        Console.Write(symbol);
                    }
                    else
                    {
                        Console.Write(" ");
                    }
                }
            Console.WriteLine();

            }

            double umbermõõt = 2 * Math.PI * radius;
            double pindala = Math.PI * radius * radius;
            Console.WriteLine("-------------------------------");
            Console.WriteLine($"Ümbermõõt: {Math.Round(umbermõõt, 2)}");
            Console.WriteLine($"Pindala: {Math.Round(pindala, 2)}");
        }
    }
}
