// Zadanie 1. Liczby podzielne przez 3 i 5
// Program pobiera liczbę całkowitą N i sprawdza wszystkie liczby od 1 do N.
// Wyświetla liczby podzielne przez 3, przez 5 oraz jednocześnie przez 3 i 5.

using System.Text;

Console.OutputEncoding = Encoding.UTF8;

int n;
Console.Write("Podaj N: ");
while (!int.TryParse(Console.ReadLine(), out n))
{
    Console.Write("To nie jest liczba całkowita. Podaj N: ");
}
Console.WriteLine();

Console.Write("Podzielne przez 3:");
for (int i = 1; i <= n; i++)
{
    if (i % 3 == 0)
        Console.Write(" " + i);
}
Console.WriteLine();

Console.Write("Podzielne przez 5:");
for (int i = 1; i <= n; i++)
{
    if (i % 5 == 0)
        Console.Write(" " + i);
}
Console.WriteLine();

Console.Write("Podzielne przez 3 i 5:");
for (int i = 1; i <= n; i++)
{
    if (i % 3 == 0 && i % 5 == 0)
        Console.Write(" " + i);
}
Console.WriteLine();
