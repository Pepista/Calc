using System;

class Kalkulacka
{
    static void Main()
    {
        bool pokracovat = true;

        while (pokracovat)
        {
            try
            {
                // Zadání prvního čísla
                Console.Write("Zadej první číslo: ");
                double cislo1 = double.Parse(Console.ReadLine());

                // Zadání druhého čísla
                Console.Write("Zadej druhé číslo: ");
                double cislo2 = double.Parse(Console.ReadLine());

                // Zadání operace
                Console.Write("Zvol operaci (+, -, *, /): ");
                string operace = Console.ReadLine();

                double vysledek = 0;
                bool validniOperace = true;

                switch (operace)
                {
                    case "+":
                        vysledek = cislo1 + cislo2;
                        break;
                    case "-":
                        vysledek = cislo1 - cislo2;
                        break;
                    case "*":
                        vysledek = cislo1 * cislo2;
                        break;
                    case "/":
                        if (cislo2 == 0)
                        {
                            Console.WriteLine("Chyba: Nelze dělit nulou!");
                            validniOperace = false;
                        }
                        else
                        {
                            vysledek = cislo1 / cislo2;
                        }
                        break;
                    default:
                        Console.WriteLine("Neznámá operace.");
                        validniOperace = false;
                        break;
                }

                if (validniOperace)
                {
                    Console.WriteLine($"Výsledek: {vysledek}");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Chyba: Zadej platné číslo!");
            }

            Console.Write("Chceš pokračovat? (y/n): ");
            string odpoved = Console.ReadLine();
            if (odpoved.ToLower() != "y")
            {
                pokracovat = false;
            }

            Console.WriteLine();
        }

        Console.WriteLine("Děkujeme za použití našich služeb.");
    }
}
