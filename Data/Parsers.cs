csharp Data\Parsers.cs
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Linq;
using LOGIN.Models;

namespace LOGIN.Data
{
    public static class Parsers
    {
        public static List<Food> ReadMenuJson(string path)
        {
            if (!File.Exists(path)) return new List<Food>();
            try
            {
                using (var fs = File.OpenRead(path))
                {
                    var ser = new DataContractJsonSerializer(typeof(List<Food>));
                    var obj = ser.ReadObject(fs) as List<Food>;
                    return obj ?? new List<Food>();
                }
            }
            catch
            {
                return new List<Food>();
            }
        }

        public static List<SaleRecord> ReadSalesFile(string path)
        {
            var list = new List<SaleRecord>();
            if (!File.Exists(path)) return list;
            try
            {
                var lines = File.ReadAllLines(path);
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var rec = SaleRecord.FromPipeLine(line);
                    if (rec != null) { list.Add(rec); continue; }

                    // try CSV fallback: date,menu,category,qty,price
                    var parts = line.Split(new[] { ',' }, 5);
                    if (parts.Length < 5) continue;
                    if (!DateTime.TryParse(parts[0].Trim(), out DateTime dt)) continue;
                    var name = parts[1].Trim();
                    var cat = parts[2].Trim();
                    if (!int.TryParse(parts[3].Trim(), out int qty)) continue;
                    if (!decimal.TryParse(parts[4].Trim(), out decimal price)) continue;
                    list.Add(new SaleRecord { Date = dt, MenuName = name, Category = cat, Quantity = qty, Price = price });
                }
            }
            catch
            {
                return new List<SaleRecord>();
            }

            return list;
        }
    }
}