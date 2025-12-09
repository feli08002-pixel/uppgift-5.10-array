using System;

namespace uppgift_5._10_array
{
    class Program
    {
        static void Main()
        {
            int[] tal = { 1, 2, 2, 3, 3 };
            int maxAntal = 0;
            int[] antalFörVarje = new int[tal.Length];

            for (int i = 0; i < tal.Length; i++)
            {
                int antal = 0;
                for (int j = 0; j < tal.Length; j++)
                {
                    if (tal[i] == tal[j])
                        antal++;
                }
                antalFörVarje[i] = antal;

                if (antal > maxAntal)
                    maxAntal = antal;
            }

            Console.WriteLine("Följande tal är vanligast:");

            for (int i = 0; i < tal.Length; i++)
            {
                bool redanSkrivet = false;
                for (int j = 0; j < i; j++)
                {
                    if (tal[i] == tal[j])
                    {
                        redanSkrivet = true;
                        break;
                    }
                }

                if (!redanSkrivet && antalFörVarje[i] == maxAntal)
                    Console.WriteLine(tal[i]);
            }
        }
    }
}

