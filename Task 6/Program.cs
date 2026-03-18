using System;
using System.Diagnostics;
using System.Text;

class Program
{
    delegate void SortMethod(int[] arr);

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        int[][] tests = new int[][]
        {
            GenerateRandomArray(100),
            GenerateRandomArray(1000),
            GenerateRandomArray(5000),
            GenerateSortedArray(1000),
            GenerateReverseArray(1000)
        };

        Console.WriteLine("Перевірка сортування вибором\n");

        foreach (int[] arr in tests)
        {
            CheckSort(SelectionSort_Reference, SelectionSort_Student, arr);
        }

        Console.WriteLine("\nПеревірка шейкерного сортування\n");

        foreach (int[] arr in tests)
        {
            CheckSort(ShakerSort_Reference, ShakerSort_Student, arr);
        }
    }

    static void CheckSort(SortMethod reference, SortMethod student, int[] array)
    {
        int[] arrRef = (int[])array.Clone();
        int[] arrStud = (int[])array.Clone();

        Stopwatch sw = new Stopwatch();

        // еталон
        sw.Start();
        reference(arrRef);
        sw.Stop();
        long tRef = sw.ElapsedMilliseconds;

        sw.Reset();

        // студент
        try
        {
            sw.Start();
            student(arrStud);
            sw.Stop();
        }
        catch
        {
            Console.WriteLine("Студентський алгоритм викликав помилку");
            return;
        }

        long tStud = sw.ElapsedMilliseconds;

        // перевірка масиву
        bool correct = true;

        for (int i = 0; i < arrRef.Length; i++)
        {
            if (arrRef[i] != arrStud[i])
            {
                correct = false;
                break;
            }
        }

        // перевірка часу
        bool timeOK = Math.Max(0, tRef / 5 - 200) <= tStud && tStud <= 5 * tRef + 200;

        Console.WriteLine("Розмір масиву: " + array.Length);

        if (correct && timeOK)
            Console.WriteLine("Сортування ПРАВИЛЬНЕ");
        else
            Console.WriteLine("Сортування НЕПРАВИЛЬНЕ");

        Console.WriteLine("Час еталону: " + tRef + " ms");
        Console.WriteLine("Час студента: " + tStud + " ms\n");
    }

    static void SelectionSort_Reference(int[] arr)
    {
        int n = arr.Length;

        for (int i = 0; i < n - 1; i++)
        {
            int min = i;

            for (int j = i + 1; j < n; j++)
            {
                if (arr[j] < arr[min])
                    min = j;
            }

            int temp = arr[i];
            arr[i] = arr[min];
            arr[min] = temp;
        }
    }

    // студентська версія (спеціально з помилкою)

    static void SelectionSort_Student(int[] arr)
    {
        int n = arr.Length;

        for (int i = 0; i < n - 1; i++)
        {
            int min = i;

            for (int j = i + 1; j < n; j++)
            {
                if (arr[j] > arr[min]) // ПОМИЛКА
                    min = j;
            }

            int temp = arr[i];
            arr[i] = arr[min];
            arr[min] = temp;
        }
    }

    static void ShakerSort_Reference(int[] arr)
    {
        int left = 0;
        int right = arr.Length - 1;

        while (left < right)
        {
            for (int i = left; i < right; i++)
            {
                if (arr[i] > arr[i + 1])
                {
                    int t = arr[i];
                    arr[i] = arr[i + 1];
                    arr[i + 1] = t;
                }
            }

            right--;

            for (int i = right; i > left; i--)
            {
                if (arr[i] < arr[i - 1])
                {
                    int t = arr[i];
                    arr[i] = arr[i - 1];
                    arr[i - 1] = t;
                }
            }

            left++;
        }
    }

    // студентська версія (спеціально з помилкою)

    static void ShakerSort_Student(int[] arr)
    {
        int left = 0;
        int right = arr.Length - 1;

        while (left < right)
        {
            for (int i = left; i < right; i++)
            {
                if (arr[i] < arr[i + 1]) // ПОМИЛКА
                {
                    int t = arr[i];
                    arr[i] = arr[i + 1];
                    arr[i + 1] = t;
                }
            }

            right--;

            for (int i = right; i > left; i--)
            {
                if (arr[i] < arr[i - 1])
                {
                    int t = arr[i];
                    arr[i] = arr[i - 1];
                    arr[i - 1] = t;
                }
            }

            left++;
        }
    }

    static int[] GenerateRandomArray(int size)
    {
        Random rnd = new Random();
        int[] arr = new int[size];

        for (int i = 0; i < size; i++)
            arr[i] = rnd.Next(10000);

        return arr;
    }

    static int[] GenerateSortedArray(int size)
    {
        int[] arr = new int[size];

        for (int i = 0; i < size; i++)
            arr[i] = i;

        return arr;
    }

    static int[] GenerateReverseArray(int size)
    {
        int[] arr = new int[size];

        for (int i = 0; i < size; i++)
            arr[i] = size - i;

        return arr;
    }
}