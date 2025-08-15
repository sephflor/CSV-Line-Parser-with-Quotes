using System;
using System.Collections.Generic;
using System.Linq;

public class CsvRecord
{
    public List<object> Parse(string line, char delimiter)
    {
        List<object> fields = new List<object>();
        bool inQuotes = false;
        string currentField = "";

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (c == '"')
            {
                if (inQuotes)
                {
                    // Check for escaped quote
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        currentField += '"'; // Add escaped quote
                        i++; // Skip the next quote
                    }
                    else
                    {
                        inQuotes = false; // Closing quote
                    }
                }
                else
                {
                    inQuotes = true; // Opening quote
                }
            }
            else if (c == delimiter && !inQuotes)
            {
                // End of field
                fields.Add(ConvertField(currentField));
                currentField = "";
            }
            else
            {
                currentField += c;
            }
        }

        // Add the last field
        fields.Add(ConvertField(currentField));

        return fields;
    }

    private object ConvertField(string field)
    {
        field = field.Trim();

        if (int.TryParse(field, out int intValue))
        {
            return intValue;
        }
        if (double.TryParse(field, out double doubleValue))
        {
            return doubleValue;
        }

        return field; // Return as string if not numeric
    }
}

public class CsvParser
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter the CSV line:");
        string line = Console.ReadLine();

        Console.Write("Enter the delimiter: ");
        char delimiter = Console.ReadLine()[0];

        CsvRecord csvRecord = new CsvRecord();
        List<object> fields = csvRecord.Parse(line, delimiter);

        Console.WriteLine("\n--- Parsed Fields ---");
        for (int i = 0; i < fields.Count; i++)
        {
            Console.WriteLine($"Field {i + 1}: {fields[i]} (Type: {fields[i].GetType().Name})");
        }

        Console.WriteLine($"\nTotal Field Count: {fields.Count}");
    }
}
