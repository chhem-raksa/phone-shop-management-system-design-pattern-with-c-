using System;
using System.Collections.Generic;
using System.Text;

namespace PhoneShopManagement.Models
{
    public class Installment
    {
        public int InstallmentId { get; set; }
        public int SaleId { get; set; }
        public decimal TotalAmount { get; set; }
        public int MonthsDuration { get; set; }
        public decimal MonthlyPayment { get; set; }
        public decimal InterestRate { get; set; }
        public DateTime StartDate { get; set; }
        public string Status { get; set; }
    }
}
