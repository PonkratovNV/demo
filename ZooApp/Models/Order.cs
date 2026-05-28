using Org.BouncyCastle.Bcpg.OpenPgp;
using System;
using System.Collections.Generic;
using System.Text;

namespace ZooApp.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? DeliveryDate { get; set; }

        public required int PickUpPointId { get; set; }
        public PickUpPoint? PickUpPoint { get; set; }

        public int? UserId { get; set; }
        public User? User { get; set; }

        public string? RecieveCode { get; set; }

        public int OrderStatusId { get; set; }
        public OrderStatus? OrderStatus { get; set; }
    }
}
