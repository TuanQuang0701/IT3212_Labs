using System;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Globalization;

namespace Labs.BUS
{
    public static class ExcelService
    {
        static readonly XNamespace s = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        static string Col(int n)
        {
            string a = "";
            for (n++; n > 0; n = (n - 1) / 26)
                a = (char)('A' + (n - 1) % 26) + a;
            return a;
        }

        public static void Export(DataTable data, string file)
        {
            using (var stream = File.Create(file))
            using (var z = new ZipArchive(stream, ZipArchiveMode.Create))
            {
                Action<string, string> put = (name, text) =>
                {
                    using (var w = new StreamWriter(z.CreateEntry(name).Open()))
                        w.Write(text);
                };
                put("[Content_Types].xml", "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/><Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/><Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/><Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/></Types>");
                put("_rels/.rels", "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/></Relationships>");
                put("xl/workbook.xml", "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><sheets><sheet name=\"DuLieu\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");
                put("xl/_rels/workbook.xml.rels", "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/><Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/></Relationships>");
                put("xl/styles.xml", "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><fonts count=\"2\"><font><sz val=\"11\"/><name val=\"Calibri\"/></font><font><b/><sz val=\"11\"/><name val=\"Calibri\"/></font></fonts><fills count=\"2\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill></fills><borders count=\"1\"><border/></borders><cellStyleXfs count=\"1\"><xf/></cellStyleXfs><cellXfs count=\"4\"><xf xfId=\"0\"/><xf fontId=\"1\" xfId=\"0\" applyFont=\"1\"/><xf numFmtId=\"14\" xfId=\"0\" applyNumberFormat=\"1\"/><xf numFmtId=\"2\" xfId=\"0\" applyNumberFormat=\"1\"/></cellXfs></styleSheet>");
                var rows = new XElement(s + "sheetData");
                var header = new XElement(s + "row", new XAttribute("r", 1));
                for (int i = 0; i < data.Columns.Count; i++)
                    header.Add(TextCell(Col(i) + "1", data.Columns[i].ColumnName, 1));
                rows.Add(header);
                int row = 2;
                foreach (DataRow r in data.Rows)
                {
                    var x = new XElement(s + "row", new XAttribute("r", row));
                    for (int c = 0; c < data.Columns.Count; c++)
                    {
                        var value = r[c];
                        string address = Col(c) + row;
                        if (value == DBNull.Value)
                            x.Add(TextCell(address, "", 0));
                        else if (value is DateTime)
                            x.Add(new XElement(s + "c", new XAttribute("r", address), new XAttribute("s", 2), new XElement(s + "v", ((DateTime)value).ToOADate().ToString(CultureInfo.InvariantCulture))));
                        else if (value is decimal || value is double || value is int || value is long)
                            x.Add(new XElement(s + "c", new XAttribute("r", address), new XAttribute("s", 3), new XElement(s + "v", Convert.ToString(value, CultureInfo.InvariantCulture))));
                        else
                            x.Add(TextCell(address, Convert.ToString(value), 0));
                    }

                    rows.Add(x);
                    row++;
                }

                var doc = new XDocument(new XElement(s + "worksheet", rows));
                put("xl/worksheets/sheet1.xml", doc.ToString());
            }
        }

        static XElement TextCell(string address, string text, int style)
        {
            return new XElement(s + "c", new XAttribute("r", address), new XAttribute("t", "inlineStr"), new XAttribute("s", style), new XElement(s + "is", new XElement(s + "t", new XAttribute(XNamespace.Xml + "space", "preserve"), text)));
        }

        public static DataTable Import(string file)
        {
            using (var z = ZipFile.OpenRead(file))
            {
                var shared = new List<string>();
                var e = z.GetEntry("xl/sharedStrings.xml");
                if (e != null)
                    using (var r = e.Open())
                        shared = XDocument.Load(r).Descendants(s + "si").Select(x => string.Concat(x.Descendants(s + "t").Select(v => v.Value))).ToList();
                var workbook = z.GetEntry("xl/worksheets/sheet1.xml");
                if (workbook == null)
                    throw new ArgumentException("File Excel không có sheet1.");
                XDocument doc;
                using (var r = workbook.Open())
                    doc = XDocument.Load(r);
                var table = new DataTable();
                bool header = true;
                foreach (var row in doc.Descendants(s + "row"))
                {
                    var cells = new SortedDictionary<int, string>();
                    foreach (var c in row.Elements(s + "c"))
                    {
                        string address = (string)c.Attribute("r") ?? "A1";
                        int col = 0;
                        foreach (char ch in address.TakeWhile(char.IsLetter))
                            col = col * 26 + (char.ToUpperInvariant(ch) - 'A' + 1);
                        string type = (string)c.Attribute("t");
                        string val = type == "inlineStr" ? string.Concat(c.Descendants(s + "t").Select(v => v.Value)) : (string)c.Element(s + "v") ?? "";
                        if (type == "s")
                            val = shared[int.Parse(val)];
                        cells[col - 1] = val;
                    }

                    if (cells.Count == 0)
                        continue;
                    if (header)
                    {
                        for (int i = 0; i <= cells.Keys.Max(); i++)
                        {
                            string name = cells.ContainsKey(i) ? cells[i] : "Cot" + i;
                            if (string.IsNullOrWhiteSpace(name) || table.Columns.Contains(name))
                                throw new ArgumentException("Tiêu đề cột Excel rỗng hoặc trùng.");
                            table.Columns.Add(name);
                        }

                        header = false;
                    }
                    else
                    {
                        var r = table.NewRow();
                        foreach (var c in cells)
                        {
                            if (c.Key >= table.Columns.Count)
                                throw new ArgumentException("Dòng Excel có số cột vượt tiêu đề.");
                            r[c.Key] = c.Value;
                        }

                        table.Rows.Add(r);
                    }
                }

                return table;
            }
        }
    }
}
