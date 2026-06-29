using System;
using System.Collections.Generic;

public class DuplicateChecker
{
    public static void Run()
    {
        List<int> numbers = new List<int>();

        Console.WriteLine("=== Task 1: Duplicate Number Checker ===\n");
        Console.WriteLine("Enter how many numbers you want to enter:");
        int count = int.Parse(Console.ReadLine());

        for (int i = 0; i < count; i++)
        {
            Console.Write($"Enter number {i + 1}: ");
            int num = int.Parse(Console.ReadLine());

            try
            {
                CheckDuplicate(numbers, num);
                numbers.Add(num);
                Console.WriteLine($"{num} added successfully.");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
        }

        Console.WriteLine("\nFinal list of numbers:");
        for (int i = 0; i < numbers.Count; i++)
            Console.WriteLine(numbers[i]);
    }

    static void CheckDuplicate(List<int> numbers, int num)
    {
        for (int i = 0; i < numbers.Count; i++)
        {
            if (numbers[i] == num)
                throw new Exception($"Duplicate found! {num} already exists in the list.");
        }
    }
}