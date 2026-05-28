using System;
using System.Collections.Generic;
using System.Text;
using ZstdSharp.Unsafe;

namespace ZooApp.Models
{
    public class Product
    {
        public int Id { get; set; }
        public required string Article { get; set; }
        public required string Title { get; set; }

        public required int UnitId { get; set; }
        public Unit? Unit { get; set; }

        public required float Price { get; set; }
        public required float MaxDiscount { get; set; }

        public required int ManufactureId { get; set; }
        public Manufacture? Manufacture { get; set; }

        public required int SupplierId { get; set; }
        public Supplier? Supplier { get; set; }

        public required int CategoryId { get; set; }
        public Category? Category { get; set; }

        public float? CurrentDiscount { get; set; }
        public int Amount { get; set; }
        public string? Description { get; set; }
        public string? ImagePath { get; set; }
    }
}
