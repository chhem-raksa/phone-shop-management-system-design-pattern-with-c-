using System;
using System.Text;

namespace PhoneShopManagement.Decorator
{
    public class FooterDecorator : ReportDecorator
    {
        public FooterDecorator(IReport report) : base(report)
        {
        }

        public override string Generate()
        {
            StringBuilder footer = new StringBuilder();
            footer.AppendLine("\n");
            footer.AppendLine("════════════════════════════════════════════");
            footer.AppendLine("Thank you for your business!");
            footer.AppendLine($"Report printed on: {DateTime.Now:dddd, MMMM dd, yyyy}");
            footer.AppendLine("════════════════════════════════════════════");

            return _report.Generate() + footer.ToString();
        }
    }
}