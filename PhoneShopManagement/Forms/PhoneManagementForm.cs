// Forms/PhoneManagementForm.cs
using System;
using System.Drawing;
using System.Windows.Forms;
using PhoneShopManagement.Models;
using PhoneShopManagement.Facade;

namespace PhoneShopManagement.Forms
{
    public partial class PhoneManagementForm : Form
    {
        private PhoneShopFacade _facade;
        private DataGridView dgvPhones;
        private TextBox txtModel, txtBrand, txtPrice, txtStock, txtSpecs;
        private Button btnAdd, btnUpdate, btnDelete, btnClear;
        private int selectedPhoneId = 0;

        public PhoneManagementForm()
        {
            InitializeComponent();
            InitializeCustomComponent();
            _facade = new PhoneShopFacade();
            LoadPhones();

        }

        private void InitializeCustomComponent()
        {
            this.Text = "Phone Management";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Title
            Label lblTitle = new Label
            {
                Text = "Phone Inventory Management",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            // Input Fields
            int leftX = 20;
            int rightX = 150;
            int yPos = 70;

            AddLabel("Model:", leftX, yPos);
            txtModel = AddTextBox(rightX, yPos, 200);

            yPos += 40;
            AddLabel("Brand:", leftX, yPos);
            txtBrand = AddTextBox(rightX, yPos, 200);

            yPos += 40;
            AddLabel("Price:", leftX, yPos);
            txtPrice = AddTextBox(rightX, yPos, 200);

            yPos += 40;
            AddLabel("Stock Quantity:", leftX, yPos);
            txtStock = AddTextBox(rightX, yPos, 200);

            yPos += 40;
            AddLabel("Specifications:", leftX, yPos);
            txtSpecs = new TextBox
            {
                Location = new Point(rightX, yPos),
                Size = new Size(200, 80),
                Multiline = true
            };
            this.Controls.Add(txtSpecs);

            // Buttons
            yPos += 100;
            btnAdd = AddButton("Add Phone", rightX, yPos, Color.FromArgb(46, 204, 113), btnAdd_Click);
            btnUpdate = AddButton("Update", rightX + 110, yPos, Color.FromArgb(52, 152, 219), btnUpdate_Click);
            btnDelete = AddButton("Delete", rightX + 220, yPos, Color.FromArgb(231, 76, 60), btnDelete_Click);

            yPos += 50;
            btnClear = AddButton("Clear Fields", rightX, yPos, Color.Gray, btnClear_Click);

            // DataGridView
            dgvPhones = new DataGridView
            {
                Location = new Point(470, 70),
                Size = new Size(470, 480),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false
            };
            dgvPhones.CellClick += DgvPhones_CellClick;
            this.Controls.Add(dgvPhones);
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

        private Button AddButton(string text, int x, int y, Color color, EventHandler handler)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(100, 35),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += handler;
            this.Controls.Add(btn);
            return btn;
        }

        private void LoadPhones()
        {
            try
            {
                var phones = _facade.GetAllPhones();
                dgvPhones.DataSource = phones;

                if (dgvPhones.Columns.Count > 0)
                {
                    dgvPhones.Columns["PhoneId"].HeaderText = "ID";
                    dgvPhones.Columns["Model"].HeaderText = "Model";
                    dgvPhones.Columns["Brand"].HeaderText = "Brand";
                    dgvPhones.Columns["Price"].HeaderText = "Price";
                    dgvPhones.Columns["Price"].DefaultCellStyle.Format = "C2";
                    dgvPhones.Columns["StockQuantity"].HeaderText = "Stock";
                    dgvPhones.Columns["Specifications"].HeaderText = "Specs";
                    dgvPhones.Columns["ImportDate"].HeaderText = "Import Date";
                    dgvPhones.Columns["ImportDate"].DefaultCellStyle.Format = "yyyy-MM-dd";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading phones: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtModel.Text) ||
                    string.IsNullOrWhiteSpace(txtBrand.Text))
                {
                    MessageBox.Show("Please fill in all required fields", "Validation Error");
                    return;
                }

                Phone phone = new Phone
                {
                    Model = txtModel.Text,
                    Brand = txtBrand.Text,
                    Price = decimal.Parse(txtPrice.Text),
                    StockQuantity = int.Parse(txtStock.Text),
                    Specifications = txtSpecs.Text
                };

                if (_facade.AddPhone(phone))
                {
                    MessageBox.Show("Phone added successfully!", "Success");
                    LoadPhones();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Failed to add phone", "Error");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedPhoneId == 0)
                {
                    MessageBox.Show("Please select a phone to update", "Validation Error");
                    return;
                }

                Phone phone = new Phone
                {
                    PhoneId = selectedPhoneId,
                    Model = txtModel.Text,
                    Brand = txtBrand.Text,
                    Price = decimal.Parse(txtPrice.Text),
                    StockQuantity = int.Parse(txtStock.Text),
                    Specifications = txtSpecs.Text,
                    ImportDate = DateTime.Now
                };

                if (_facade.UpdatePhone(phone))
                {
                    MessageBox.Show("Phone updated successfully!", "Success");
                    LoadPhones();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Failed to update phone", "Error");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedPhoneId == 0)
                {
                    MessageBox.Show("Please select a phone to delete", "Validation Error");
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to delete this phone?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (_facade.DeletePhone(selectedPhoneId))
                    {
                        MessageBox.Show("Phone deleted successfully!", "Success");
                        LoadPhones();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete phone", "Error");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void DgvPhones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPhones.Rows[e.RowIndex];
                selectedPhoneId = Convert.ToInt32(row.Cells["PhoneId"].Value);
                txtModel.Text = row.Cells["Model"].Value.ToString();
                txtBrand.Text = row.Cells["Brand"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
                txtStock.Text = row.Cells["StockQuantity"].Value.ToString();
                txtSpecs.Text = row.Cells["Specifications"].Value.ToString();
            }
        }

        private void ClearFields()
        {
            selectedPhoneId = 0;
            txtModel.Clear();
            txtBrand.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            txtSpecs.Clear();
        }
    }
}