using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace stackhashsort
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32 };
            int[] second = { 20, 654, 1, 89, 65, 47, 12, 32, 987, 1000, 43, 912 };
            LinearSearch(nums, 30);

            second = BubbleSort(second);
            foreach (int i in second)
                Console.Write($"{i}, ");
            Console.WriteLine();
            
            Console.Write("Search for a number: ");
            BinarySearch(second, int.Parse(Console.ReadLine()));

        }

        static void BinarySearch(int[] data, int toFind)
        {
            int low = 0;
            int high = data.Length - 1;
            int mid = 0;

            while (low <= high)
            {
                mid = low + (high - low) / 2;
                if (toFind == data[mid])
                {
                    Console.WriteLine($"{toFind} found at index {mid}");
                    return;
                }

                if (toFind > data[mid])
                {
                    low = mid + 1;
                }
                else if (data[mid] > toFind)
                {
                    high = mid - 1;
                }
            }
            // This will only happen if the number is not found
            Console.WriteLine($"{toFind} was not found");
            
        }

        static int[] BubbleSort(int[] data)
        {
            bool sorted = false;
            int temp = 0;
            
            while (!sorted)
            {
                sorted = true;
                for (int i = 0; i < data.Length - 1; i++)
                {
                    
                    if (data[i] > data[i + 1])
                    {
                        temp = data[i + 1];
                        data[i + 1] = data[i];
                        data[i] = temp;
                        sorted = false;
                    }
                }
            }
            return data;

        }

        static void LinearSearch(int[] data, int toFind)
        {
            bool found = false;
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] == toFind)
                {
                    Console.WriteLine($"{toFind} Found at index {i}");
                    found = true;
                    return;
                }
            }
            if (!found)
                Console.WriteLine($"{toFind} was not found");
        }
    }
}