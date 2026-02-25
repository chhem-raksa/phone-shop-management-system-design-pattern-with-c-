using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using PhoneShopManagement.Models;

namespace PhoneShopManagement.Decorator
{
    public class StatisticsDecorator : ReportDecorator
    {
        private List<Sale> _sales;

        public StatisticsDecorator(IReport report, List<Sale> sales) : base(report)
        {
            _sales = sales;
        }

        public override string Generate()
        {
            StringBuilder stats = new StringBuilder();
            stats.AppendLine("\n*** STATISTICS ***");
            stats.AppendLine($"Total Sales: {_sales.Count}");

            if (_sales.Count > 0)
            {
                stats.AppendLine($"Average Sale: ${_sales.Average(s => s.TotalAmount):N2}");
                stats.AppendLine($"Highest Sale: ${_sales.Max(s => s.TotalAmount):N2}");
                stats.AppendLine($"Lowest Sale: ${_sales.Min(s => s.TotalAmount):N2}");
            }
            stats.AppendLine("******************\n");

            return _report.Generate() + stats.ToString();
        }
    }
}