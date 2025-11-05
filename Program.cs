using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a string to Sanitise:");
        string input = Console.ReadLine();
        string sanitised = SanitiseInput(input);
        Console.WriteLine("Sanitised string:");
        Console.WriteLine(sanitised);
    }

    static string SanitiseInput(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        input = Regex.Replace(input, "[\\p{P}-[']]+", "");

        input = input.Trim();

        input = input.ToLower();

        input = Regex.Replace(input, "\\s+", " ");

        return input;
 
    }
}