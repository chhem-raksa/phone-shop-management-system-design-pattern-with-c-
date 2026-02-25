using System;
using System.Collections.Generic;
using System.Text;

namespace PhoneShopManagement.Models
{
    public class ImportRecord
    {
        public int ImportId { get; set; }
        public int PhoneId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalCost { get; set; }
        public DateTime ImportDate { get; set; }
        public string Supplier { get; set; }
    }
}
