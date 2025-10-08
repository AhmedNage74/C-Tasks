using System;
using System.Collections.Generic;
using System.Text;

namespace linq
{
    public class Order
    {
        public string CustomerID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal Freight { get; set; }
        public string ShipRegion { get; set; }
    }
}
