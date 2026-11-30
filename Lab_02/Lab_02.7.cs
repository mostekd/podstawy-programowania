/*
 * Polecenie 7. Transpozycja i mnożenie macierzy
 *
 * Napisz kod, który dla macierzy A o wymiarach 3 × 4 tworzy macierz transponowaną Aᵀ (4 × 3).
 * Następnie oblicz iloczyn macierzy A · Aᵀ (wymiar 3 × 3), korzystając ze wzoru
 * C[i, j] = Σ A[i, k] · B[k, j]. Ile mnożeń wykonuje program dla macierzy n × n?
 */

using System;
using System.Text;

namespace Lab02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            const int WierszeA = 3;
            const int KolumnyA = 4;

            int[,] a = new int[WierszeA, KolumnyA];
            for (int i = 0; i < WierszeA; i++)
            {
                for (int j = 0; j < KolumnyA; j++)
                {
                    a[i, j] = Random.Shared.Next(1, 10);
                }
            }

            // Transpozycja Aᵀ o wymiarach 4 x 3
            int[,] aT = new int[KolumnyA, WierszeA];
            for (int i = 0; i < WierszeA; i++)
            {
                for (int j = 0; j < KolumnyA; j++)
                {
                    aT[j, i] = a[i, j];
                }
            }

            // Mnożenie C = A · Aᵀ (wymiar 3 x 3)
            int[,] c = new int[WierszeA, WierszeA];
            int liczbaMnozen = 0;

            for (int i = 0; i < WierszeA; i++)
            {
                for (int j = 0; j < WierszeA; j++)
                {
                    int suma = 0;
                    for (int k = 0; k < KolumnyA; k++)
                    {
                        suma += a[i, k] * aT[k, j];
                        liczbaMnozen++;
                    }
                    c[i, j] = suma;
                }
            }

            DrukujMacierz("Macierz A (3 x 4):", a);
            DrukujMacierz("Macierz transponowana Aᵀ (4 x 3):", aT);
            DrukujMacierz("Iloczyn C = A · Aᵀ (3 x 3):", c);

            Console.WriteLine($"Wykonano mnożeń dla A (3 x 4) i Aᵀ (4 x 3): {liczbaMnozen} (3 * 3 * 4).");
            Console.WriteLine("Odpowiedź: Dla dwóch macierzy kwadratowych o wymiarach n × n klasyczny algorytm");
            Console.WriteLine("wykonuje dokładnie n³ mnożeń (złożoność obliczeniowa O(n³)).");
        }

        private static void DrukujMacierz(string naglowek, int[,] m)
        {
            Console.WriteLine(naglowek);
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    Console.Write($"{m[i, j],6}");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }
}
