using System;
using System.Collections.Generic;
using System.Text;

namespace ZooApp.Models
{
    public class PickUpPoint
    {
        public int Id { get; set; }
        public required string Index { get; set; }
        public required string City { get; set; }
        public required string Street { get; set; }
        public int? BuildingNumber { get; set; }

    }
}
