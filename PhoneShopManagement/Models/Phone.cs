using System;
using System.Collections.Generic;
using System.Text;

namespace PhoneShopManagement.Models
{
    public class Phone
    {
        public int PhoneId { get; set; }
        public string Model { get; set; }
        public string Brand { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string Specifications { get; set; }
        public DateTime ImportDate { get; set; }
    }
}
