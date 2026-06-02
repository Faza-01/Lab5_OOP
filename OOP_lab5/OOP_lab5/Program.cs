using System;
using System.Text;

// Клас, що інкапсулює логіку роботи з числом (в стилі ООП)
public class NumberDigitExtractor
{
    private int _k;

    public NumberDigitExtractor(int k)
    {
        // Беремо число по модулю (Math.Abs), щоб якщо введуть від'ємне (наприклад -456), 
        // мінус не вважався символом і програма працювала коректно
        _k = Math.Abs(k);
    }

    // Метод, який повертає три символи через параметри "out"
    public void GetCharDigits(out char c2, out char c1, out char c0)
    {
        // Перетворюємо число на рядок (string)
        string numberString = _k.ToString();

        // Перевіряємо, чи число дійсно трьохзначне
        if (numberString.Length != 3)
        {
            throw new ArgumentException("Помилка: Число k має бути трьохзначним!");
        }

        // Оскільки рядок це набір символів (char), просто беремо їх за індексами
        c2 = numberString[0]; // Ліва цифра (сотні)
        c1 = numberString[1]; // Середня цифра (десятки)
        c0 = numberString[2]; // Права цифра (одиниці)
    }
}

class Program
{
    static void Main()
    {

        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("=== Завдання: Розбиття трьохзначного числа k ===");

 
        int k = 789;

        Console.WriteLine($"Початкове трьохзначне число k: {k}\n");

        try
        {

            NumberDigitExtractor extractor = new NumberDigitExtractor(k);


            char C2, C1, C0;


            extractor.GetCharDigits(out C2, out C1, out C0);


            Console.WriteLine($"Змінна C2 (ліва цифра):    '{C2}'");
            Console.WriteLine($"Змінна C1 (середня цифра): '{C1}'");
            Console.WriteLine($"Змінна C0 (права цифра):   '{C0}'");
        }
        catch (Exception ex)
        {
          
            Console.WriteLine(ex.Message);
        }

        Console.ReadLine();
    }
}