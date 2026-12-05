// Zadanie 3. Odwracanie liczby
// Program pobiera liczbę całkowitą dodatnią i wyświetla jej cyfry w odwrotnej kolejności.
// Cyfry są pobierane od końca (reszta z dzielenia przez 10) i wypisywane po kolei,
// dzięki czemu np. 1200 daje poprawnie "0021".

using System.Text;

Console.OutputEncoding = Encoding.UTF8;

long liczba;
Console.Write("Podaj liczbę: ");
while (!long.TryParse(Console.ReadLine(), out liczba) || liczba <= 0)
{
    Console.Write("Podaj liczbę całkowitą dodatnią: ");
}
Console.WriteLine();

Console.Write("Liczba odwrotna: ");
long temp = liczba;
while (temp > 0)
{
    Console.Write(temp % 10); // wypisanie ostatniej cyfry
    temp /= 10;               // usunięcie ostatniej cyfry
}
Console.WriteLine();
