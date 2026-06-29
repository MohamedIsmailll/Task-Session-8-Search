using System;

class Program
{
    static void Main()
    {
        DuplicateChecker.Run();

        Console.WriteLine("\n------------------------------------------");

        VowelChecker.Run();

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}