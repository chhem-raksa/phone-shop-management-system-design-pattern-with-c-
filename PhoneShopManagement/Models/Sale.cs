using System;
using System.Collections.Generic;
using System.Text;

namespace PhoneShopManagement.Models
{
    public class Sale
    {
        public int SaleId { get; set; }
        public int PhoneId { get; set; }
        public int Quantity { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime SaleDate { get; set; }
        public string PaymentType { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
    }
}
