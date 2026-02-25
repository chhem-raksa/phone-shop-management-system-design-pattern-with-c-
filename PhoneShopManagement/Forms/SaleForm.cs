// Forms/SaleForm.cs
using System;
using System.Drawing;
using System.Windows.Forms;
using PhoneShopManagement.Models;
using PhoneShopManagement.Facade;
using PhoneShopManagement.Strategy;

namespace PhoneShopManagement.Forms
{
    public partial class SaleForm : Form
    {
        private PhoneShopFacade _facade;
        private ComboBox cmbPhone, cmbPaymentType;
        private TextBox txtQuantity, txtCustomerName, txtCustomerPhone;
        private TextBox txtUnitPrice, txtTotalAmount;
        private NumericUpDown numInstallmentMonths;
        private Label lblMonthlyPayment;
        private Button btnProcessSale;
        private DataGridView dgvSales;

        public SaleForm()
        {
            InitializeCustomComponent();
            _facade = new PhoneShopFacade();
            LoadPhones();
            LoadSales();
        }

        private void InitializeCustomComponent()
        {
            this.Text = "Sales Management";
            this.Size = new Size(1100, 650);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label
            {
                Text = "Process New Sale",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            int leftX = 20;
            int rightX = 200;
            int yPos = 70;

            // Phone Selection
            AddLabel("Select Phone:", leftX, yPos);
            cmbPhone = new ComboBox
            {
                Location = new Point(rightX, yPos),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbPhone.SelectedIndexChanged += CmbPhone_SelectedIndexChanged;
            this.Controls.Add(cmbPhone);

            yPos += 40;
            AddLabel("Quantity:", leftX, yPos);
            txtQuantity = AddTextBox(rightX, yPos, 100);
            txtQuantity.TextChanged += CalculateTotal;

            yPos += 40;
            AddLabel("Unit Price:", leftX, yPos);
            txtUnitPrice = AddTextBox(rightX, yPos, 150);
            txtUnitPrice.ReadOnly = true;

            yPos += 40;
            AddLabel("Payment Type:", leftX, yPos);
            cmbPaymentType = new ComboBox
            {
                Location = new Point(rightX, yPos),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbPaymentType.Items.AddRange(new object[] { "Cash", "Credit Card", "Installment" });
            cmbPaymentType.SelectedIndex = 0;
            cmbPaymentType.SelectedIndexChanged += PaymentType_Changed;
            this.Controls.Add(cmbPaymentType);

            yPos += 40;
            AddLabel("Installment Months:", leftX, yPos);
            numInstallmentMonths = new NumericUpDown
            {
                Location = new Point(rightX, yPos),
                Size = new Size(100, 25),
                Minimum = 3,
                Maximum = 36,
                Value = 12,
                Visible = false
            };
            numInstallmentMonths.ValueChanged += CalculateTotal;
            this.Controls.Add(numInstallmentMonths);

            yPos += 40;
            AddLabel("Customer Name:", leftX, yPos);
            txtCustomerName = AddTextBox(rightX, yPos, 250);

            yPos += 40;
            AddLabel("Customer Phone:", leftX, yPos);
            txtCustomerPhone = AddTextBox(rightX, yPos, 200);

            yPos += 50;
            Label lblTotal = new Label
            {
                Text = "Total Amount:",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(leftX, yPos),
                AutoSize = true
            };
            this.Controls.Add(lblTotal);

            txtTotalAmount = new TextBox
            {
                Location = new Point(rightX, yPos),
                Size = new Size(150, 30),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ReadOnly = true,
                BackColor = Color.LightYellow
            };
            this.Controls.Add(txtTotalAmount);

            yPos += 40;
            lblMonthlyPayment = new Label
            {
                Text = "Monthly Payment: $0.00",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Location = new Point(rightX, yPos),
                AutoSize = true,
                Visible = false
            };
            this.Controls.Add(lblMonthlyPayment);

            yPos += 40;
            btnProcessSale = new Button
            {
                Text = "Process Sale",
                Location = new Point(rightX, yPos),
                Size = new Size(150, 45),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnProcessSale.FlatAppearance.BorderSize = 0;
            btnProcessSale.Click += BtnProcessSale_Click;
            this.Controls.Add(btnProcessSale);

            // Sales History DataGridView
            Label lblHistory = new Label
            {
                Text = "Sales History",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(500, 70),
                AutoSize = true
            };
            this.Controls.Add(lblHistory);

            dgvSales = new DataGridView
            {
                Location = new Point(500, 100),
                Size = new Size(570, 480),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false
            };
            this.Controls.Add(dgvSales);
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

        private void LoadSales()
        {
            var sales = _facade.GetAllSales();
            dgvSales.DataSource = sales;
        }

        private void CmbPhone_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPhone.SelectedItem != null)
            {
                Phone phone = (Phone)cmbPhone.SelectedItem;
                txtUnitPrice.Text = phone.Price.ToString("F2");
                CalculateTotal(null, null);
            }
        }

        private void PaymentType_Changed(object sender, EventArgs e)
        {
            bool isInstallment = cmbPaymentType.SelectedItem.ToString() == "Installment";
            numInstallmentMonths.Visible = isInstallment;
            lblMonthlyPayment.Visible = isInstallment;
            CalculateTotal(null, null);
        }

        private void CalculateTotal(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtQuantity.Text) || string.IsNullOrEmpty(txtUnitPrice.Text))
                    return;

                decimal unitPrice = decimal.Parse(txtUnitPrice.Text);
                int quantity = int.Parse(txtQuantity.Text);
                decimal baseAmount = unitPrice * quantity;

                IPaymentStrategy strategy = null;
                string paymentType = cmbPaymentType.SelectedItem?.ToString() ?? "Cash";

                switch (paymentType)
                {
                    case "Cash":
                        strategy = new CashPaymentStrategy(5); // 5% discount
                        break;
                    //case "Credit Card":
                    //    strategy = new CreditCardPaymentStrategy(2.5m); // 2.5% fee
                    //    break;
                    case "Installment":
                        int months = (int)numInstallmentMonths.Value;
                        decimal interest = months <= 6 ? 5m : months <= 12 ? 10m : 15m;
                        strategy = new InstallmentPaymentStrategy(months, interest);

                        InstallmentPaymentStrategy installmentStrategy = (InstallmentPaymentStrategy)strategy;
                        decimal monthlyPayment = installmentStrategy.CalculateMonthlyPayment(baseAmount);
                        lblMonthlyPayment.Text = $"Monthly Payment: ${monthlyPayment:F2}";
                        break;
                }

                if (strategy != null)
                {
                    PaymentContext context = new PaymentContext();
                    context.SetStrategy(strategy);
                    decimal total = context.ExecuteStrategy(baseAmount);
                    txtTotalAmount.Text = total.ToString("F2");
                }
            }
            catch
            {
                txtTotalAmount.Text = "0.00";
            }
        }

        private void BtnProcessSale_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbPhone.SelectedItem == null || string.IsNullOrEmpty(txtQuantity.Text) ||
                    string.IsNullOrEmpty(txtCustomerName.Text))
                {
                    MessageBox.Show("Please fill in all required fields", "Validation Error");
                    return;
                }

                Phone phone = (Phone)cmbPhone.SelectedItem;
                int quantity = int.Parse(txtQuantity.Text);

                if (phone.StockQuantity < quantity)
                {
                    MessageBox.Show($"Insufficient stock! Available: {phone.StockQuantity}", "Stock Error");
                    return;
                }

                IPaymentStrategy strategy = null;
                string paymentType = cmbPaymentType.SelectedItem.ToString();

                switch (paymentType)
                {
                    case "Cash":
                        strategy = new CashPaymentStrategy(5);
                        break;
                    //case "Credit Card":
                    //    strategy = new CreditCardPaymentStrategy(2.5m);
                    //    break;
                    case "Installment":
                        int months = (int)numInstallmentMonths.Value;
                        decimal interest = months <= 6 ? 5m : months <= 12 ? 10m : 15m;
                        strategy = new InstallmentPaymentStrategy(months, interest);
                        break;
                }

                Sale sale = new Sale
                {
                    PhoneId = phone.PhoneId,
                    Quantity = quantity,
                    CustomerName = txtCustomerName.Text,
                    CustomerPhone = txtCustomerPhone.Text
                };

                if (_facade.ProcessSale(sale, strategy))
                {
                    MessageBox.Show("Sale processed successfully!", "Success");
                    LoadSales();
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
            txtCustomerName.Clear();
            txtCustomerPhone.Clear();
            txtTotalAmount.Clear();
            cmbPaymentType.SelectedIndex = 0;
        }
    }
}