csharp Models\SaleRecord.cs
using System;

namespace LOGIN.Models
{
    public class SaleRecord
    {
        public DateTime Date { get; set; }
        public string MenuName { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public decimal Total => Price * Quantity;

        public static SaleRecord FromPipeLine(string line)
        {
            // expected format: date|name|category|qty|price
            var parts = line.Split(new[] { '|' }, 5);
            if (parts.Length < 5) return null;
            if (!DateTime.TryParse(parts[0].Trim(), out DateTime dt)) return null;
            var name = parts[1].Trim();
            var cat = parts[2].Trim();
            if (!int.TryParse(parts[3].Trim(), out int qty)) return null;
            if (!decimal.TryParse(parts[4].Trim(), out decimal price)) return null;
            return new SaleRecord { Date = dt, MenuName = name, Category = cat, Quantity = qty, Price = price };
        }
    }
}