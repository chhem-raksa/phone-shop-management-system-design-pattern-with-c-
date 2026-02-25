// Program.cs
using System;
using System.Windows.Forms;
using PhoneShopManagement.Forms;
using PhoneShopManagement.Database;

namespace PhoneShopManagement
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // Test database connection
                DatabaseManager.Instance.TestConnection();

                // Run main form
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Application Error: " + ex.Message +
                    "\n\nPlease ensure SQL Server is running and database is created.",
                    "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}