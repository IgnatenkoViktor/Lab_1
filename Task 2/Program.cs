using System;
using System.Linq;

public delegate bool FilterDelegate(int value);

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Write("Введіть k: ");
        int k = int.Parse(Console.ReadLine());

        int[] source = { 1, 2, 3, 4, 5, 6, 9, 12, 15, 18 };

        FilterDelegate isMultiple = x => x % k == 0;

        int[] resultWhere = FilterWithWhere(source, isMultiple);

        int[] resultManual = FilterManual(source, isMultiple);

        Console.WriteLine("\nРезультат (Where):");
        PrintArray(resultWhere);

        Console.WriteLine("\nРезультат (Manual):");
        PrintArray(resultManual);
    }

    static int[] FilterWithWhere(int[] array, FilterDelegate filter)
    {
        return array.Where(x => filter(x)).ToArray();
    }

    static int[] FilterManual(int[] array, FilterDelegate filter)
    {
        int count = 0;

        for (int i = 0; i < array.Length; i++)
        {
            if (filter(array[i]))
            {
                count++;
            }
        }

        int[] result = new int[count];

        int index = 0;

        for (int i = 0; i < array.Length; i++)
        {
            if (filter(array[i]))
            {
                result[index] = array[i];
                index++;
            }
        }

        return result;
    }

    static void PrintArray(int[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            Console.Write(array[i] + " ");
        }
        Console.WriteLine();
    }
}