using System;
using System.Text;

class Program
{
    delegate double FuncDelegate(double x);

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("Програма обчислює функції:");
        Console.WriteLine("0 -> sqrt(abs(x)), 1 -> x^3, 2 -> x + 3.5");
        Console.WriteLine("Введіть рядки у форматі: <номер_функції> <число>");

        FuncDelegate[] funcs = new FuncDelegate[]
        {
            x => Math.Sqrt(Math.Abs(x)), 
            x => x * x * x,               
            x => x + 3.5                  
        };

        while (true)
        {
            try
            {
                Console.Write("Введіть команду: ");
                string input = Console.ReadLine();

                string[] parts = input.Split(' ');

                int index = int.Parse(parts[0]);
                double x = double.Parse(parts[1]);

                double result = funcs[index](x);

                Console.WriteLine($"Результат: {result}");
            }
            catch
            {
                Console.WriteLine("Вихід з програми. Бажаємо всього найкращого!");
                break;
            }
        }
    }
}