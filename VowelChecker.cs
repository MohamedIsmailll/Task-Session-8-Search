using System;

public class VowelChecker
{
    public static void Run()
    {
        Console.WriteLine("\n=== Task 2: Vowel Checker ===\n");
        Console.WriteLine("Enter a string:");
        string input = Console.ReadLine();

        try
        {
            CheckVowels(input);
            Console.WriteLine($"Valid string! \"{input}\" contains vowels.");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
    }

    static void CheckVowels(string text)
    {
        string vowels = "aeiouAEIOU";
        bool hasVowel = false;

        for (int i = 0; i < text.Length; i++)
        {
            for (int j = 0; j < vowels.Length; j++)
            {
                if (text[i] == vowels[j])
                {
                    hasVowel = true;
                    break;
                }
            }
            if (hasVowel) break;
        }

        if (!hasVowel)
            throw new Exception($"Invalid string! \"{text}\" contains no vowels.");
    }
}