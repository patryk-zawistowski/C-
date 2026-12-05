// Zadanie 5. Sekwencja liczb
// Program pobiera liczbę całkowitą N i wyświetla liczby od 1 do N wraz z ich kwadratami.

using System.Text;

Console.OutputEncoding = Encoding.UTF8;

int n;
Console.Write("Podaj N: ");
while (!int.TryParse(Console.ReadLine(), out n))
{
    Console.Write("To nie jest liczba całkowita. Podaj N: ");
}
Console.WriteLine();

for (int i = 1; i <= n; i++)
{
    long kwadrat = (long)i * i;
    Console.WriteLine($"{i} - kwadrat: {kwadrat}");
}
