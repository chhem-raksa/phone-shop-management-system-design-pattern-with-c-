using System.Text;

namespace PhoneShopManagement.Decorator
{
    public class HeaderDecorator : ReportDecorator
    {
        private string _companyName;
        private string _address;

        public HeaderDecorator(IReport report, string companyName, string address)
            : base(report)
        {
            _companyName = companyName;
            _address = address;
        }

        public override string Generate()
        {
            StringBuilder header = new StringBuilder();
            header.AppendLine("╔════════════════════════════════════════════╗");
            header.AppendLine($"║  {_companyName.PadRight(40)}  ║");
            header.AppendLine($"║  {_address.PadRight(40)}  ║");
            header.AppendLine("╚════════════════════════════════════════════╝");
            header.AppendLine();

            return header.ToString() + _report.Generate();
        }
    }
}
