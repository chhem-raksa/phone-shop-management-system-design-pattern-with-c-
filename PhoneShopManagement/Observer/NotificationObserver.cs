using System;
using System.Windows.Forms;

namespace PhoneShopManagement.Observer
{
    public class NotificationObserver : IInventoryObserver
    {
        private string _observerName;

        public NotificationObserver(string name)
        {
            _observerName = name;
        }

        public void Update(string message, int phoneId, int currentStock)
        {
            string notification = $"[{_observerName}] {message}\n" +
                                 $"Phone ID: {phoneId}\n" +
                                 $"Current Stock: {currentStock}";

            MessageBox.Show(notification, "Inventory Alert",
                           MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}