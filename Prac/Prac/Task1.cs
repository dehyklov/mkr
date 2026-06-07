using System;
using System.IO;
using System.Linq;

delegate string TextOperation(string input);

class Task1
{
    static string ToUpperCase(string text)
    {
        return text.ToUpper();
    }

    static string CountChars(string text)
    {
        return $"Chars: {text.Length}";
    }

    static string CountWords(string text)
    {
        return $"Words: {text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length}";
    }

    static void ProcessFile(string inputPath, string outputPath, TextOperation operation)
    {
        var lines = File.ReadAllLines(inputPath);

        foreach (var line in lines)
        {
            string result = operation(line);
            File.AppendAllText(outputPath, result + Environment.NewLine);
        }

        File.AppendAllText(outputPath, "---------------------\n");
    }

    static void Main()
    {
        string input = "textPD24.txt";
        string output = "resultPD24.txt";

        File.WriteAllText(output, "");

        ProcessFile(input, output, ToUpperCase);
        ProcessFile(input, output, CountChars);
        ProcessFile(input, output, CountWords);
    }
}