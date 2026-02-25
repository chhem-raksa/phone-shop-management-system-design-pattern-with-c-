using System;
using System.Collections.Generic;
using System.Text;
using PhoneShopManagement.Models;

namespace PhoneShopManagement.Decorator
{
    public class BaseReport : IReport
    {
        protected List<Sale> _sales;
        protected string _title;

        public BaseReport(List<Sale> sales, string title)
        {
            _sales = sales;
            _title = title;
        }

        public virtual string Generate()
        {
            StringBuilder report = new StringBuilder();
            report.AppendLine($"=== {_title} ===");
            report.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            report.AppendLine();

            decimal totalRevenue = 0;
            foreach (var sale in _sales)
            {
                report.AppendLine($"Sale ID: {sale.SaleId}");
                report.AppendLine($"Customer: {sale.CustomerName}");
                report.AppendLine($"Amount: ${sale.TotalAmount:N2}");
                report.AppendLine($"Date: {sale.SaleDate:yyyy-MM-dd}");
                report.AppendLine("---");
                totalRevenue += sale.TotalAmount;
            }

            report.AppendLine($"\nTotal Revenue: ${totalRevenue:N2}");
            return report.ToString();
        }
    }
}
