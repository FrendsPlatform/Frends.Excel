using System;
using System.Globalization;
using System.IO;
using CsvHelper;
using Frends.Excel.CreateFromCsv.Definitions;

namespace Frends.Excel.CreateFromCsv.Helpers;

internal static class FileHandler
{
    internal static string Rename(string path)
    {
        var result = path;
        var parent = Path.GetDirectoryName(path);
        var orgName = Path.GetFileNameWithoutExtension(path);
        int counter = 1;

        while (File.Exists(result))
        {
            var newName = $"{orgName} ({counter}){Path.GetExtension(path)}";
            result = Path.Combine(parent ?? string.Empty, newName);
            counter++;
        }

        return result;
    }

    internal static CsvReader CreateCsvReader(SheetData sheetData, Options options)
    {
        // The header is read as a regular record so that it is written to the sheet like any other row.
        var csvOptions = new CsvReaderOptions
        {
            HasHeader = false,
            TrimWhitespace = options.TrimValues,
            SkipEmptyLines = options.SkipEmptyRows,
            SkipLines = options.SkipRowsFromTop,
            Mode = options.IgnoreQuotes ? CsvMode.NoEscape : CsvMode.Rfc4180,
        };

        var stream = File.OpenRead(sheetData.SourcePath);
        try
        {
            if (sheetData.Delimiter.Length == 1 && sheetData.Delimiter[0] < 128)
            {
                csvOptions = csvOptions with { Separator = sheetData.Delimiter[0] };
                return CsvReader.Create(stream, csvOptions);
            }

            // CsvHelper separators are single ASCII characters, so longer ones are mapped by a wrapper stream.
            return CsvReader.Create(new CsvSeparatorStream(stream, sheetData.Delimiter), csvOptions);
        }
        catch
        {
            stream.Dispose();
            throw;
        }
    }

    internal static object ParseValue(string value, CultureInfo culture)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;
        if (double.TryParse(value, NumberStyles.Any, culture, out double number)) return number;
        if (DateTime.TryParse(value, culture, DateTimeStyles.None, out DateTime date)) return date;

        return value;
    }
}
