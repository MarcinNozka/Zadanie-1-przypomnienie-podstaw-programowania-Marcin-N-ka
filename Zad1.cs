using System;
class Program
{
    static void Main()
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine("-----------------");
            Console.WriteLine("1. Kalkulator");
            Console.WriteLine("2. Konwerter");
            Console.WriteLine("3. Średnia ocen");
            Console.WriteLine("0. Wyjście");
            Console.Write("Wybór: ");
            switch (Console.ReadLine())
            {
                case "1": Zadanie1(); break;
                case "2": Zadanie2(); break;
                case "3": Zadanie3(); break;
                case "0": running = false; break;
                default: Console.WriteLine("Nieprawidłowy wybór."); break;
            }
        }
    }

    static void Zadanie1()
    {
        Console.Write("Podaj pierwszą liczbę: ");
        double a = Convert.ToDouble(Console.ReadLine());
        Console.Write("Podaj drugą liczbę: ");
        double b = Convert.ToDouble(Console.ReadLine());
        Console.Write("Wybierz działanie (+, -, *, /): ");
        string op = Console.ReadLine();
        switch (op)
        {
            case "+": Console.WriteLine($"Wynik: {a + b}"); break;
            case "-": Console.WriteLine($"Wynik: {a - b}"); break;
            case "*": Console.WriteLine($"Wynik: {a * b}"); break;
            case "/":
                if (b != 0) Console.WriteLine($"Wynik: {a / b}");
                else Console.WriteLine("Błąd: Dzielenie przez zero!");
                break;
        }
    }

    static void Zadanie2()
    {
        Console.Write("Wybierz kierunek (C/F): ");
        char tryb = char.ToUpper(Console.ReadKey().KeyChar);
        Console.WriteLine();
        Console.Write("Podaj temperaturę: ");
        double temp = Convert.ToDouble(Console.ReadLine());
        if (tryb == 'C')
            Console.WriteLine($"{temp}°C = {temp * 1.8 + 32}°F");
        else if (tryb == 'F')
            Console.WriteLine($"{temp}°F = {(temp - 32) / 1.8}°C");
    }

    static void Zadanie3()
    {
        Console.Write("Ile ocen?: ");
        int n = int.Parse(Console.ReadLine());
        double suma = 0;
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Podaj ocenę {i + 1}: ");
            suma += Convert.ToDouble(Console.ReadLine());
        }
        double srednia = suma / n;
        Console.WriteLine($"Średnia: {srednia}");
        Console.WriteLine(srednia >= 3.0 ? "Uczeń zdał." : "Uczeń nie zdał.");
    }
}