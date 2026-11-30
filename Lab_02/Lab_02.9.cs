/*
 * Polecenie 9. Gra w życie (automat komórkowy Conwaya)
 *
 * Plansza 20 × 40 typu bool[,] reprezentuje komórki żywe i martwe. W każdym kroku: komórka żywa
 * z 2 lub 3 żywymi sąsiadami przeżywa, martwa z dokładnie 3 sąsiadami ożywa, pozostałe umierają.
 * Wylosuj stan początkowy, a następnie wyświetl 50 kolejnych pokoleń
 * (Console.SetCursorPosition(0, 0) i Thread.Sleep(100) dają efekt animacji).
 * Dlaczego nowy stan trzeba obliczać w drugiej tablicy, a nie bezpośrednio w pierwszej?
 */

using System;
using System.Text;
using System.Threading;

namespace Lab02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            /*
             * Dlaczego nowy stan trzeba obliczać w drugiej tablicy?
             * Wszystkie komórki w jednym pokoleniu ewoluują jednocześnie na podstawie stanu
             * z poprzedniego kroku. Modyfikacja w miejscu zmieniałaby wartości komórek jeszcze przed
             * obliczeniem nowych stanów dla ich sąsiadów, co zniekształciłoby reguły symulacji.
             */

            const int Wiersze = 20;
            const int Kolumny = 40;
            const int LiczbaPokolen = 50;

            bool[,] plansza = new bool[Wiersze, Kolumny];
            bool[,] nastepna = new bool[Wiersze, Kolumny];

            // Losowy stan początkowy (ok. 30% żywych komórek)
            for (int w = 0; w < Wiersze; w++)
            {
                for (int k = 0; k < Kolumny; k++)
                {
                    plansza[w, k] = Random.Shared.NextDouble() < 0.30;
                }
            }

            bool trybInteraktywny = !Console.IsOutputRedirected;
            if (trybInteraktywny)
            {
                Console.Clear();
            }

            for (int pokolenie = 1; pokolenie <= LiczbaPokolen; pokolenie++)
            {
                if (trybInteraktywny)
                {
                    Console.SetCursorPosition(0, 0);
                }

                int zywe = PoliczZywe(plansza);
                Console.Write(RysujPlansze(plansza, pokolenie, zywe));

                ObliczNastepnePokolenie(plansza, nastepna);
                (plansza, nastepna) = (nastepna, plansza);

                if (trybInteraktywny)
                {
                    Thread.Sleep(100);
                }
            }

            Console.WriteLine();
            Console.WriteLine("Zakończono symulację 50 pokoleń gry w życie.");
        }

        private static void ObliczNastepnePokolenie(bool[,] aktualna, bool[,] nastepna)
        {
            int wiersze = aktualna.GetLength(0);
            int kolumny = aktualna.GetLength(1);

            for (int w = 0; w < wiersze; w++)
            {
                for (int k = 0; k < kolumny; k++)
                {
                    int sasiedzi = PoliczZywychSasiadow(aktualna, w, k);
                    if (aktualna[w, k])
                    {
                        nastepna[w, k] = sasiedzi == 2 || sasiedzi == 3;
                    }
                    else
                    {
                        nastepna[w, k] = sasiedzi == 3;
                    }
                }
            }
        }

        private static int PoliczZywychSasiadow(bool[,] plansza, int w, int k)
        {
            int wiersze = plansza.GetLength(0);
            int kolumny = plansza.GetLength(1);
            int licznik = 0;

            for (int dw = -1; dw <= 1; dw++)
            {
                for (int dk = -1; dk <= 1; dk++)
                {
                    if (dw == 0 && dk == 0) continue;

                    int nw = w + dw;
                    int nk = k + dk;
                    if (nw >= 0 && nw < wiersze && nk >= 0 && nk < kolumny && plansza[nw, nk])
                    {
                        licznik++;
                    }
                }
            }

            return licznik;
        }

        private static int PoliczZywe(bool[,] plansza)
        {
            int licznik = 0;
            foreach (bool komorka in plansza)
            {
                if (komorka) licznik++;
            }
            return licznik;
        }

        private static string RysujPlansze(bool[,] plansza, int pokolenie, int zywe)
        {
            int wiersze = plansza.GetLength(0);
            int kolumny = plansza.GetLength(1);

            var sb = new StringBuilder();
            sb.AppendLine($"Gra w życie Conwaya | Pokolenie: {pokolenie,2}/50 | Żywe komórki: {zywe,3}   ");
            sb.Append('+').Append('-', kolumny).AppendLine("+");

            for (int w = 0; w < wiersze; w++)
            {
                sb.Append('|');
                for (int k = 0; k < kolumny; k++)
                {
                    sb.Append(plansza[w, k] ? '#' : ' ');
                }
                sb.AppendLine("|");
            }

            sb.Append('+').Append('-', kolumny).AppendLine("+");
            return sb.ToString();
        }
    }
}
