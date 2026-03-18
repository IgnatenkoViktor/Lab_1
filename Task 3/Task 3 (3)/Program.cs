using System;

public delegate double TermDelegate(int n);

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Write("Введіть точність ε (наприклад 0,0001): ");
        double epsilon = double.Parse(Console.ReadLine());

        double sum1 = CalculateSeries(GeometricSeries, epsilon);
        double sum2 = CalculateSeries(FactorialSeries, epsilon);
        double sum3 = CalculateSeries(AlternatingSeries, epsilon);

        Console.WriteLine("\n1) 1 + 1/2 + 1/4 + ... = " + sum1);
        Console.WriteLine("   (прямує до 2)");

        Console.WriteLine("\n2) 1 + 1/2! + 1/3! + ... = " + sum2);
        Console.WriteLine("   (прямує до e - 1 ≈ 1.7182818...)");

        Console.WriteLine("\n3) -1 + 1/2 - 1/4 + ... = " + sum3);
        Console.WriteLine("   (прямує до -2/3 ≈ -0.666666...)");
    }
    static double CalculateSeries(TermDelegate term, double epsilon)
    {
        double sum = 0;
        int n = 0;
        double current;

        do
        {
            current = term(n);
            sum += current;
            n++;
        }
        while (Math.Abs(current) >= epsilon);

        return sum;
    }

    static double GeometricSeries(int n)
    {
        return 1.0 / Math.Pow(2, n);
    }

    static double FactorialSeries(int n)
    {
        if (n == 0)
            return 1;

        double factorial = 1;
        for (int i = 1; i <= n + 1; i++)
        {
            factorial *= i;
        }

        return 1.0 / factorial;
    }

    static double AlternatingSeries(int n)
    {
        double sign = (n % 2 == 0) ? -1 : 1;
        return sign * (1.0 / Math.Pow(2, n));
    }
}