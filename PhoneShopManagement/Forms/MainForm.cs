// Forms/MainForm.cs
using System;
using System.Drawing;
using System.Windows.Forms;
using PhoneShopManagement.Factory;
using PhoneShopManagement.Facade;

namespace PhoneShopManagement.Forms
{
    public partial class MainForm : Form
    {
        private IFormFactory _formFactory;
        private PhoneShopFacade _facade;
        private Panel menuPanel;
        private Panel contentPanel;
        private Label lblWelcome;
        private Label lblRevenue;
        private Label lblSales;
        private Label lblLowStock;

        public MainForm()
        {
            InitializeCustomComponents();
            _formFactory = new FormFactory();
            _facade = new PhoneShopFacade();
            LoadDashboard();
        }

        // RENAMED from InitializeComponent() -> InitializeCustomComponents()
        // This prevents ambiguity with the designer-generated InitializeComponent() method.
        private void InitializeCustomComponents()
        {
            this.Text = "Phone Shop Management System";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            // Menu Panel
            menuPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Color.FromArgb(52, 73, 94)
            };

            Label lblTitle = new Label
            {
                Text = "Phone Shop",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 20),
                AutoSize = true
            };
            menuPanel.Controls.Add(lblTitle);

            int yPos = 80;
            AddMenuButton("Dashboard", yPos, Dashboard_Click);
            AddMenuButton("Phone Management", yPos += 50, PhoneManagement_Click);
            AddMenuButton("Sales", yPos += 50, Sales_Click);
            AddMenuButton("Import Phones", yPos += 50, Import_Click);
            AddMenuButton("Installments", yPos += 50, Installment_Click);
            AddMenuButton("Reports", yPos += 50, Reports_Click);

            // Content Panel
            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            this.Controls.Add(contentPanel);
            this.Controls.Add(menuPanel);
        }

        private void AddMenuButton(string text, int yPos, EventHandler handler)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(180, 40),
                Location = new Point(20, yPos),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += handler;
            menuPanel.Controls.Add(btn);
        }

        private void LoadDashboard()
        {
            contentPanel.Controls.Clear();

            lblWelcome = new Label
            {
                Text = "Dashboard",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            contentPanel.Controls.Add(lblWelcome);

            // Statistics Cards
            int cardWidth = 250;
            int cardHeight = 120;
            int spacing = 20;

            // Revenue Card
            Panel revenueCard = CreateStatCard("Total Revenue",
                _facade.GetTotalRevenue().ToString("C"),
                Color.FromArgb(46, 204, 113),
                20, 80, cardWidth, cardHeight);
            contentPanel.Controls.Add(revenueCard);

            // Sales Card
            Panel salesCard = CreateStatCard("Total Sales",
                _facade.GetTotalSalesCount().ToString(),
                Color.FromArgb(52, 152, 219),
                20 + cardWidth + spacing, 80, cardWidth, cardHeight);
            contentPanel.Controls.Add(salesCard);

            // Low Stock Card
            Panel stockCard = CreateStatCard("Low Stock Items",
                _facade.GetLowStockCount().ToString(),
                Color.FromArgb(231, 76, 60),
                20 + (cardWidth + spacing) * 2, 80, cardWidth, cardHeight);
            contentPanel.Controls.Add(stockCard);

            // Quick Actions
            Label lblQuickActions = new Label
            {
                Text = "Quick Actions",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 230),
                AutoSize = true
            };
            contentPanel.Controls.Add(lblQuickActions);

            Button btnNewSale = new Button
            {
                Text = "New Sale",
                Size = new Size(150, 50),
                Location = new Point(20, 280),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnNewSale.FlatAppearance.BorderSize = 0;
            btnNewSale.Click += Sales_Click;
            contentPanel.Controls.Add(btnNewSale);

            Button btnImport = new Button
            {
                Text = "Import Stock",
                Size = new Size(150, 50),
                Location = new Point(190, 280),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnImport.FlatAppearance.BorderSize = 0;
            btnImport.Click += Import_Click;
            contentPanel.Controls.Add(btnImport);
        }

        private Panel CreateStatCard(string title, string value, Color color, int x, int y, int w, int h)
        {
            Panel card = new Panel
            {
                Size = new Size(w, h),
                Location = new Point(x, y),
                BackColor = color
            };

            Label lblTitle = new Label
            {
                Text = title,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                Location = new Point(15, 15),
                AutoSize = true
            };

            Label lblValue = new Label
            {
                Text = value,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                Location = new Point(15, 45),
                AutoSize = true
            };

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);

            return card;
        }

        private void Dashboard_Click(object sender, EventArgs e)
        {
            LoadDashboard();
        }

        private void PhoneManagement_Click(object sender, EventArgs e)
        {
            OpenChildForm("PHONE");
        }

        private void Sales_Click(object sender, EventArgs e)
        {
            OpenChildForm("SALE");
        }

        private void Import_Click(object sender, EventArgs e)
        {
            OpenChildForm("IMPORT");
        }

        private void Installment_Click(object sender, EventArgs e)
        {
            OpenChildForm("INSTALLMENT");
        }

        private void Reports_Click(object sender, EventArgs e)
        {
            OpenChildForm("REPORT");
        }

        private void OpenChildForm(string formType)
        {
            try
            {
                Form childForm = _formFactory.CreateForm(formType);
                childForm.ShowDialog();
                LoadDashboard(); // Refresh dashboard after closing child form
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening form: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}