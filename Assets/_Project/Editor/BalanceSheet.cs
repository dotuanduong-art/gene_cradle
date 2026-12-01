using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Gene.Editor
{
    /// <summary>One CSV sheet exported by tools/xlsx_to_csv.py, indexed by its "Id" column. Pure C#.</summary>
    public sealed class BalanceSheet
    {
        private readonly string _name;
        private readonly Dictionary<string, int> _columns;
        private readonly Dictionary<string, string[]> _rows;
        private readonly HashSet<string> _read = new();

        private BalanceSheet(string name, Dictionary<string, int> columns, Dictionary<string, string[]> rows)
        {
            _name = name;
            _columns = columns;
            _rows = rows;
        }

        public IReadOnlyCollection<string> Ids => _rows.Keys;
        public IEnumerable<string> UnusedIds => _rows.Keys.Where(id => !_read.Contains(id));

        public static BalanceSheet Parse(string name, string csv)
        {
            var records = ParseRecords(csv);
            var columns = new Dictionary<string, int>();
            for (var i = 0; i < records[0].Length; i++) columns[records[0][i].Trim()] = i;
            if (!columns.TryGetValue("Id", out var idColumn))
                throw new InvalidDataException($"{name}.csv: no 'Id' column.");

            var rows = new Dictionary<string, string[]>();
            foreach (var record in records.Skip(1))
            {
                var id = idColumn < record.Length ? record[idColumn].Trim() : "";
                if (id.Length == 0) continue; // e.g. a totals row
                if (!rows.TryAdd(id, record)) throw new InvalidDataException($"{name}.csv: duplicate Id '{id}'.");
            }
            return new BalanceSheet(name, columns, rows);
        }

        public string GetText(string id, string column)
        {
            if (!_rows.TryGetValue(id, out var row)) throw new KeyNotFoundException($"{_name}.csv: Id '{id}' not found.");
            if (!_columns.TryGetValue(column, out var index)) throw new KeyNotFoundException($"{_name}.csv: column '{column}' not found.");
            _read.Add(id);
            return index < row.Length ? row[index] : "";
        }

        // Invariant culture: the CSV always uses '.' as decimal separator (D06), whatever the machine locale.
        public float GetFloat(string id, string column) =>
            float.Parse(GetText(id, column), NumberStyles.Float, CultureInfo.InvariantCulture);

        public int GetInt(string id, string column) =>
            int.Parse(GetText(id, column), NumberStyles.Integer, CultureInfo.InvariantCulture);

        // RFC 4180: quoted fields may contain commas, newlines and doubled quotes.
        private static List<string[]> ParseRecords(string csv)
        {
            var records = new List<string[]>();
            var fields = new List<string>();
            var field = new StringBuilder();
            var quoted = false;
            for (var i = 0; i < csv.Length; i++)
            {
                var c = csv[i];
                if (quoted)
                {
                    if (c != '"') field.Append(c);
                    else if (i + 1 < csv.Length && csv[i + 1] == '"') { field.Append('"'); i++; }
                    else quoted = false;
                }
                else if (c == '"') quoted = true;
                else if (c == ',') { fields.Add(field.ToString()); field.Clear(); }
                else if (c == '\n' || c == '\r')
                {
                    if (c == '\r' && i + 1 < csv.Length && csv[i + 1] == '\n') i++;
                    fields.Add(field.ToString()); field.Clear();
                    records.Add(fields.ToArray()); fields.Clear();
                }
                else field.Append(c);
            }
            if (field.Length > 0 || fields.Count > 0) { fields.Add(field.ToString()); records.Add(fields.ToArray()); }
            return records;
        }
    }
}
