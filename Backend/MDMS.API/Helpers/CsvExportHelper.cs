
using System.Globalization;
using System.Text;

namespace MDMS.API.Helpers;

public static class CsvExportHelper
{
    public static byte[] Generate(
        IEnumerable<string> headers,
        IEnumerable<object?[]> rows)
    {
        var builder = new StringBuilder();

        builder.AppendLine(
            string.Join(
                ",",
                headers.Select(h => Escape(h))));

        foreach (var row in rows)
        {
            builder.AppendLine(
                string.Join(
                    ",",
                    row.Select(Escape)));
        }

        // UTF-8 BOM helps Excel recognize Unicode.
        var encoding = new UTF8Encoding(true);

        return encoding.GetPreamble()
            .Concat(
                encoding.GetBytes(
                    builder.ToString()))
            .ToArray();
    }

    private static string Escape(object? value)
    {
        string text = value switch
        {
            null => string.Empty,

            DateTime date => date.ToString(
                "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture),

            IFormattable formattable =>
                formattable.ToString(
                    null,
                    CultureInfo.InvariantCulture),

            _ => value.ToString() ?? string.Empty
        };

        // Protect text fields against common
        // spreadsheet formula injection.
        if (value is string)
        {
            var trimmed = text.TrimStart();

            if (trimmed.Length > 0 &&
                "=+-@".Contains(trimmed[0]))
            {
                text = "'" + text;
            }
            else if (text.StartsWith('\t') ||
                     text.StartsWith('\r') ||
                     text.StartsWith('\n'))
            {
                text = "'" + text;
            }
        }

        // Escape double quotes.
        text = text.Replace("\"", "\"\"");

        return $"\"{text}\"";
    }
}
