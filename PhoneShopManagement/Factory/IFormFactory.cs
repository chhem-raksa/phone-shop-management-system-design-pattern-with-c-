using System.Windows.Forms;

namespace PhoneShopManagement.Factory
{
    public interface IFormFactory
    {
        Form CreateForm(string formType);
    }
}   