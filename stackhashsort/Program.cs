using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace stackhashsort
{

    internal class Program
    {
        static void Main(string[] args)
        {
            string[] text = new string[2];
            string input;
            int result = 0;

            Hash.Table table = new Hash.Table(1000);

            do
            {
                input = Console.ReadLine();
                text = input.Split(' ');

                switch (text[0])
                {
                    case "I":
                    case "INSERT":
                        table.Insert(text[1]);
                        Console.WriteLine($"{text[1]} inserted");
                        break;
                    case "F":
                    case "FIND":
                        result = table.Search(text[1]);
                        if (result > 0)
                            Console.WriteLine($"{text[1]} found at {result}");
                        else
                            Console.WriteLine($"{text[1]} not found");
                        break;
                }
            } while (text[0] != "DONE");

        }


        /*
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
        */
    }
}