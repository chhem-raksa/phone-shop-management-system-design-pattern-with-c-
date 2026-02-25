using PhoneShopManagement.Facade;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

// Forms/InstallmentForm.cs
namespace PhoneShopManagement.Forms
{
    public partial class InstallmentForm : Form
    {
        private PhoneShopFacade _facade;
        private DataGridView dgvInstallments;

        public InstallmentForm()
        {
            InitializeCustomComponent();
            _facade = new PhoneShopFacade();
            LoadInstallments();
        }

        private void InitializeCustomComponent()
        {
            this.Text = "Installment Plans";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label
            {
                Text = "Active Installment Plans",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            dgvInstallments = new DataGridView
            {
                Location = new Point(20, 70),
                Size = new Size(840, 480),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false
            };
            this.Controls.Add(dgvInstallments);
        }

        private void LoadInstallments()
        {
            var installments = _facade.GetAllInstallments();
            dgvInstallments.DataSource = installments;

            if (dgvInstallments.Columns.Count > 0)
            {
                dgvInstallments.Columns["TotalAmount"].DefaultCellStyle.Format = "C2";
                dgvInstallments.Columns["MonthlyPayment"].DefaultCellStyle.Format = "C2";
                dgvInstallments.Columns["InterestRate"].DefaultCellStyle.Format = "N2";
            }
        }
    }
}
