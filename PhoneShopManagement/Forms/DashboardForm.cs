// Forms/DashboardForm.cs
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PhoneShopManagement.Forms
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            // Call the designer-generated initialization (keeps generated controls/setup).
            InitializeComponent();

            // Call our custom initialization to add/adjust UI elements without clashing.
            InitializeCustomComponents();
        }

        // Renamed from InitializeComponent() to InitializeCustomComponents() to avoid ambiguity
        // with the designer-generated InitializeComponent() in DashboardForm.Designer.cs.
        private void InitializeCustomComponents()
        {
            this.Text = "Dashboard";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label
            {
                Text = "Dashboard View",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);
        }
    }
}