using System.Collections.Generic;
using System.Text;

namespace Gene.UI
{
    /// <summary>Minimal CSV reader for Docs/Localization/UI.csv: commas, quoted fields (with commas, newlines, doubled quotes), CRLF or LF, optional BOM. Blank lines are skipped.</summary>
    public static class CsvTable
    {
        public static List<string[]> Parse(string text)
        {
            var rows = new List<string[]>();
            var row = new List<string>();
            var field = new StringBuilder();
            var quoted = false;
            var any = false; // the current row has content (a blank line is not a row)
            if (text.Length > 0 && text[0] == '﻿') text = text.Substring(1);

            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];
                if (quoted)
                {
                    if (c == '"' && i + 1 < text.Length && text[i + 1] == '"') { field.Append('"'); i++; }
                    else if (c == '"') quoted = false;
                    else field.Append(c);
                    continue;
                }
                switch (c)
                {
                    case '"': quoted = true; any = true; break;
                    case ',': row.Add(field.ToString()); field.Clear(); any = true; break;
                    case '\r': break;
                    case '\n': EndRow(); break;
                    default: field.Append(c); any = true; break;
                }
            }
            EndRow();
            return rows;

            void EndRow()
            {
                if (any) { row.Add(field.ToString()); rows.Add(row.ToArray()); }
                row.Clear();
                field.Clear();
                any = false;
            }
        }
    }
}
