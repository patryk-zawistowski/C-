// Zadanie 2. Liczba cyfr i suma cyfr
// Program pobiera liczbę całkowitą dodatnią i oblicza liczbę jej cyfr oraz sumę cyfr.
// Obliczenia są wykonywane arytmetycznie (reszta z dzielenia i dzielenie przez 10),
// bez zamiany liczby na tekst.

using System.Text;

Console.OutputEncoding = Encoding.UTF8;

long liczba;
Console.Write("Podaj liczbę: ");
while (!long.TryParse(Console.ReadLine(), out liczba) || liczba <= 0)
{
    Console.Write("Podaj liczbę całkowitą dodatnią: ");
}
Console.WriteLine();

int liczbaCyfr = 0;
long sumaCyfr = 0;
long temp = liczba;

while (temp > 0)
{
    sumaCyfr += temp % 10; // ostatnia cyfra
    temp /= 10;            // usunięcie ostatniej cyfry
    liczbaCyfr++;
}

Console.WriteLine("Liczba cyfr: " + liczbaCyfr);
Console.WriteLine("Suma cyfr: " + sumaCyfr);
