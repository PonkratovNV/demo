using System;
using System.Collections.Generic;
using System.Text;

namespace ZooApp.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public required int ProductId { get; set; }
        public Product? Product { get; set; }
        public required int Quantity { get; set; } = 1;
        public int OrderId { get; set; }
        public Order? Order { get; set; }
    }
}
