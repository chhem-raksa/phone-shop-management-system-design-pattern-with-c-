using System;
using System.Windows.Forms;

namespace PhoneShopManagement.Factory
{
    public class FormFactory : IFormFactory
    {
        public Form CreateForm(string formType)
        {
            return formType.ToUpper() switch
            {
                "PHONE" => new Forms.PhoneManagementForm(),
                "SALE" => new Forms.SaleForm(),
                "IMPORT" => new Forms.ImportForm(),
                "INSTALLMENT" => new Forms.InstallmentForm(),
                "REPORT" => new Forms.ReportForm(),
                "DASHBOARD" => new Forms.DashboardForm(),
                _ => throw new ArgumentException($"Unknown form type: {formType}"),
            };
        }
    }
}