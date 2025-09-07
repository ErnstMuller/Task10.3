using System;


class Program
{
    static void Main()
    {
        Console.WriteLine("Наименьшее число в последовательности большее a");
        Console.Write("Введите число a (1 < a < 1.25): ");
        double a = double.Parse(Console.ReadLine());

        if (a <= 1 || a >= 1.25)
        {
            Console.WriteLine("Число должно быть в диапазоне 1 < a < 1.25");
            return;
        }

        double current = 1.0;
        int n = 1;

        while (current <= a)
        {
            double denominator = 5.0;
            double temp = 1.0;

            for (int i = 1; i <= n; i++)
            {
                temp += 1.0 / denominator;
                denominator *= 5;
            }

            current = temp;
            n++;
        }

        Console.WriteLine($"Наименьшее число большее {a}: {current:F6}");
        Console.WriteLine($"n = {n - 1}");
    }
}