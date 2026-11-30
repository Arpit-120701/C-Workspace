
using System;

class Program
{
    // Method to find the largest number in a collection
    static int FindLargest(int[] numbers)
    {
        int largest = numbers[0];

        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] > largest)
            {
                largest = numbers[i];
            }
        }

        return largest;
    }

    static void Main()
    {
        // Creating different collections
        int[] collection1 = { 10, 25, 30, 15, 40 };
        int[] collection2 = { 5, 50, 20, 35, 45 };
        int[] collection3 = { 100, 200, 150, 50, 75 };

        // Finding largest number in each collection
        Console.WriteLine("Largest number in Collection 1: "
            + FindLargest(collection1));

        Console.WriteLine("Largest number in Collection 2: "
            + FindLargest(collection2));

        Console.WriteLine("Largest number in Collection 3: "
            + FindLargest(collection3));
    }
}
