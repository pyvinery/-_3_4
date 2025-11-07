using System;

class Program
{
    static int[] Sort_V(int[] arr)
    {
        Array.Sort(arr);
        return arr;
    }

    // сортировка по убыванию
    static int[] Sort_N(int[] arr)
    {
        Array.Sort(arr);
        Array.Reverse(arr);
        return arr;
    }

    // объединение массивов
    static int[] CombineArrays(int[] arr1, int[] arr2)
    {
        int[] result = new int[arr1.Length + arr2.Length];
        arr1.CopyTo(result, 0);
        arr2.CopyTo(result, arr1.Length);
        return result;
    }

    // абсолютная разность
    static int Minus(int n)
    {
        int diff = Math.Abs(n - 123);
        if (n > 123)
            return diff * 3;
        else
            return diff;
    }

    static void Main()
    {
        int[] array1 = { 5, 1, 9, 3 };
        int[] array2 = { 8, 2, 7 };

        Console.WriteLine("Исходный массив 1: " + string.Join(", ", array1));
        Console.WriteLine("Исходный массив 2: " + string.Join(", ", array2));

        Console.WriteLine("\n");

        int[] asc = Sort_V((int[])array1.Clone());
        Console.WriteLine("По возрастанию: " + string.Join(", ", asc));

        int[] desc = Sort_N((int[])array1.Clone());
        Console.WriteLine("По убыванию: " + string.Join(", ", desc));

        int[] combined = CombineArrays(array1, array2);
        Console.WriteLine("Объединённый массив: " + string.Join(", ", combined));

        // абсолютная разность
        Console.Write("\nВведите число n: ");
        int n = int.Parse(Console.ReadLine());
        int result = Minus(n);
        Console.WriteLine("Результат: " + result);
    }
}