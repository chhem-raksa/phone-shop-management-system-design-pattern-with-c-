
using System;
using System.Drawing;
using System.Windows.Forms;
using PhoneShopManagement.Models;
using PhoneShopManagement.Facade;

namespace PhoneShopManagement.Forms
{
    public partial class ImportForm : Form
    {
        private PhoneShopFacade _facade;
        private ComboBox cmbPhone;
        private TextBox txtQuantity, txtUnitCost, txtSupplier, txtTotalCost;
        private DataGridView dgvImports;

        public ImportForm()
        {
            InitializeCustomComponent();
            _facade = new PhoneShopFacade();
            LoadPhones();
            LoadImports();
        }

        private void InitializeCustomComponent()
        {
            this.Text = "Import Phone Stock";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label
            {
                Text = "Import Phone Stock",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            int yPos = 80;
            AddLabel("Select Phone:", 20, yPos);
            cmbPhone = new ComboBox
            {
                Location = new Point(150, yPos),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            this.Controls.Add(cmbPhone);

            yPos += 40;
            AddLabel("Quantity:", 20, yPos);
            txtQuantity = AddTextBox(150, yPos, 150);
            txtQuantity.TextChanged += CalculateImportCost;

            yPos += 40;
            AddLabel("Unit Cost:", 20, yPos);
            txtUnitCost = AddTextBox(150, yPos, 150);
            txtUnitCost.TextChanged += CalculateImportCost;

            yPos += 40;
            AddLabel("Supplier:", 20, yPos);
            txtSupplier = AddTextBox(150, yPos, 250);

            yPos += 50;
            Label lblTotal = new Label
            {
                Text = "Total Cost:",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, yPos),
                AutoSize = true
            };
            this.Controls.Add(lblTotal);

            txtTotalCost = new TextBox
            {
                Location = new Point(150, yPos),
                Size = new Size(150, 30),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ReadOnly = true,
                BackColor = Color.LightYellow
            };
            this.Controls.Add(txtTotalCost);

            yPos += 50;
            Button btnImport = new Button
            {
                Text = "Import Stock",
                Location = new Point(150, yPos),
                Size = new Size(150, 45),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnImport.FlatAppearance.BorderSize = 0;
            btnImport.Click += BtnImport_Click;
            this.Controls.Add(btnImport);

            // Import History
            Label lblHistory = new Label
            {
                Text = "Import History",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(450, 80),
                AutoSize = true
            };
            this.Controls.Add(lblHistory);

            dgvImports = new DataGridView
            {
                Location = new Point(450, 110),
                Size = new Size(520, 430),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false
            };
            this.Controls.Add(dgvImports);
        }

        private void AddLabel(string text, int x, int y)
        {
            Label lbl = new Label
            {
                Text = text,
                Location = new Point(x, y + 5),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                AutoSize = true
            };
            this.Controls.Add(lbl);
        }

        private TextBox AddTextBox(int x, int y, int width)
        {
            TextBox txt = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 25)
            };
            this.Controls.Add(txt);
            return txt;
        }

        private void LoadPhones()
        {
            var phones = _facade.GetAllPhones();
            cmbPhone.DisplayMember = "Model";
            cmbPhone.ValueMember = "PhoneId";
            cmbPhone.DataSource = phones;
        }

        private void LoadImports()
        {
            var imports = _facade.GetAllImports();
            dgvImports.DataSource = imports;
        }

        private void CalculateImportCost(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtQuantity.Text) && !string.IsNullOrEmpty(txtUnitCost.Text))
                {
                    int quantity = int.Parse(txtQuantity.Text);
                    decimal unitCost = decimal.Parse(txtUnitCost.Text);
                    decimal total = quantity * unitCost;
                    txtTotalCost.Text = total.ToString("F2");
                }
            }
            catch
            {
                txtTotalCost.Text = "0.00";
            }
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbPhone.SelectedItem == null || string.IsNullOrEmpty(txtQuantity.Text) ||
                    string.IsNullOrEmpty(txtUnitCost.Text) || string.IsNullOrEmpty(txtSupplier.Text))
                {
                    MessageBox.Show("Please fill in all fields", "Validation Error");
                    return;
                }

                Phone phone = (Phone)cmbPhone.SelectedItem;

                ImportRecord import = new ImportRecord
                {
                    PhoneId = phone.PhoneId,
                    Quantity = int.Parse(txtQuantity.Text),
                    UnitCost = decimal.Parse(txtUnitCost.Text),
                    Supplier = txtSupplier.Text
                };

                if (_facade.ProcessImport(import))
                {
                    MessageBox.Show("Stock imported successfully!", "Success");
                    LoadImports();
                    LoadPhones();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error");
            }
        }

        private void ClearFields()
        {
            txtQuantity.Clear();
            txtUnitCost.Clear();
            txtSupplier.Clear();
            txtTotalCost.Clear();
        }
    }
}