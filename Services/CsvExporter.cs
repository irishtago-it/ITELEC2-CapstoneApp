using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace CapstoneApp
{
    // Writes a DataTable to CSV: header row, quoted text, "" for quote marks inside text.
    public static class CsvExporter
    {
        public static void Export(DataTable table, string path)
        {
            var sb = new StringBuilder();

            sb.AppendLine(string.Join(",",
                table.Columns.Cast<DataColumn>().Select(c => Quote(c.ColumnName))));

            foreach (DataRow row in table.Rows)
            {
                sb.AppendLine(string.Join(",", row.ItemArray.Select(v => Format(v))));
            }

            // UTF-8 with BOM so Excel reads accents (ñ, é) correctly
            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
        }

        static string Format(object value)
        {
            if (value == null || value is DBNull) return "";
            if (value is DateTime)
                return Quote(((DateTime)value).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
            if (value is string) return Quote(NeutralizeFormula((string)value));
            return Convert.ToString(value, CultureInfo.InvariantCulture);   // numbers
        }

        // Excel runs text that starts with = + - @ as a formula. Put a ' in front so it stays text.
        static string NeutralizeFormula(string s)
        {
            if (s.Length > 0 && "=+-@".IndexOf(s[0]) >= 0) return "'" + s;
            return s;
        }

        // wrap in quotes and double any quote marks inside the text
        public static string Quote(string s)
        {
            return "\"" + (s ?? "").Replace("\"", "\"\"") + "\"";
        }
    }
}
