// Zadanie 4. Kalkulator z menu
// Program pobiera dwie liczby, wyświetla menu operacji, wykonuje wybraną
// operację i wyświetla wynik. Obsługuje dzielenie przez zero
// oraz nieprawidłowy wybór operacji.

using System.Text;

Console.OutputEncoding = Encoding.UTF8;

double a = WczytajLiczbe("Podaj pierwszą liczbę: ");
double b = WczytajLiczbe("Podaj drugą liczbę: ");

Console.WriteLine();
Console.WriteLine("1 - Dodawanie");
Console.WriteLine("2 - Odejmowanie");
Console.WriteLine("3 - Mnożenie");
Console.WriteLine("4 - Dzielenie");
Console.WriteLine();
Console.Write("Wybierz operację: ");
string? wybor = Console.ReadLine()?.Trim();
Console.WriteLine();

switch (wybor)
{
    case "1":
        Console.WriteLine($"Wynik: {a} + {b} = {a + b}");
        break;
    case "2":
        Console.WriteLine($"Wynik: {a} - {b} = {a - b}");
        break;
    case "3":
        Console.WriteLine($"Wynik: {a} * {b} = {a * b}");
        break;
    case "4":
        if (b == 0)
            Console.WriteLine("Nie można dzielić przez zero!");
        else
            Console.WriteLine($"Wynik: {a} / {b} = {a / b}");
        break;
    default:
        Console.WriteLine("Nieprawidłowy wybór operacji.");
        break;
}

static double WczytajLiczbe(string komunikat)
{
    double liczba;
    Console.Write(komunikat);
    // akceptuje zarówno przecinek, jak i kropkę jako separator dziesiętny
    while (!double.TryParse(Console.ReadLine()?.Replace(',', '.'),
               System.Globalization.NumberStyles.Float,
               System.Globalization.CultureInfo.InvariantCulture,
               out liczba))
    {
        Console.Write("To nie jest liczba. " + komunikat);
    }
    return liczba;
}
