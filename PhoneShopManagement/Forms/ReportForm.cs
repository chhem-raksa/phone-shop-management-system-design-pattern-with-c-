// Forms/ReportForm.cs
using System;
using System.Drawing;
using System.Windows.Forms;
using PhoneShopManagement.Facade;
using PhoneShopManagement.Decorator;

namespace PhoneShopManagement.Forms
{
    public partial class ReportForm : Form
    {
        private PhoneShopFacade _facade;
        private DateTimePicker dtpStartDate, dtpEndDate;
        private CheckBox chkHeader, chkFooter, chkStatistics;
        private TextBox txtReport;
        private Button btnGenerate;

        public ReportForm()
        {
            InitializeCustomComponent();
            _facade = new PhoneShopFacade();
        }

        private void InitializeCustomComponent()
        {
            this.Text = "Sales Reports";
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label
            {
                Text = "Generate Sales Report",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            // Date Range
            int yPos = 80;
            Label lblStartDate = new Label
            {
                Text = "Start Date:",
                Location = new Point(20, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lblStartDate);

            dtpStartDate = new DateTimePicker
            {
                Location = new Point(120, yPos - 5),
                Size = new Size(200, 25),
                Format = DateTimePickerFormat.Short
            };
            dtpStartDate.Value = DateTime.Now.AddMonths(-1);
            this.Controls.Add(dtpStartDate);

            yPos += 40;
            Label lblEndDate = new Label
            {
                Text = "End Date:",
                Location = new Point(20, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lblEndDate);

            dtpEndDate = new DateTimePicker
            {
                Location = new Point(120, yPos - 5),
                Size = new Size(200, 25),
                Format = DateTimePickerFormat.Short
            };
            this.Controls.Add(dtpEndDate);

            // Decorators
            yPos += 50;
            Label lblDecorators = new Label
            {
                Text = "Report Options (Decorators):",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, yPos),
                AutoSize = true
            };
            this.Controls.Add(lblDecorators);

            yPos += 35;
            chkHeader = new CheckBox
            {
                Text = "Add Company Header",
                Location = new Point(20, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10),
                Checked = true
            };
            this.Controls.Add(chkHeader);

            yPos += 30;
            chkFooter = new CheckBox
            {
                Text = "Add Footer",
                Location = new Point(20, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10),
                Checked = true
            };
            this.Controls.Add(chkFooter);

            yPos += 30;
            chkStatistics = new CheckBox
            {
                Text = "Include Statistics",
                Location = new Point(20, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10),
                Checked = true
            };
            this.Controls.Add(chkStatistics);

            yPos += 50;
            btnGenerate = new Button
            {
                Text = "Generate Report",
                Location = new Point(20, yPos),
                Size = new Size(200, 45),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.Click += BtnGenerate_Click;
            this.Controls.Add(btnGenerate);

            // Report TextBox
            txtReport = new TextBox
            {
                Location = new Point(350, 80),
                Size = new Size(520, 550),
                Multiline = true,
                Font = new Font("Courier New", 9),
                ScrollBars = ScrollBars.Both,
                ReadOnly = true,
                BackColor = Color.White
            };
            this.Controls.Add(txtReport);

            Button btnPrint = new Button
            {
                Text = "Print",
                Location = new Point(350, 640),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.Click += BtnPrint_Click;
            this.Controls.Add(btnPrint);

            Button btnExport = new Button
            {
                Text = "Export to File",
                Location = new Point(460, 640),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Click += BtnExport_Click;
            this.Controls.Add(btnExport);
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime startDate = dtpStartDate.Value.Date;
                DateTime endDate = dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1);

                var sales = _facade.GetSalesReport(startDate, endDate);

                // Create base report
                IReport report = new BaseReport(sales, "Sales Report");

                // Apply decorators based on user selection
                if (chkHeader.Checked)
                {
                    report = new HeaderDecorator(report, "Smart Phone Shop",
                        "123 Main Street, City Center");
                }

                if (chkStatistics.Checked)
                {
                    report = new StatisticsDecorator(report, sales);
                }

                if (chkFooter.Checked)
                {
                    report = new FooterDecorator(report);
                }

                // Generate and display report
                string reportContent = report.Generate();
                txtReport.Text = reportContent;

                MessageBox.Show("Report generated successfully!", "Success");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating report: " + ex.Message, "Error");
            }
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                PrintDialog printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("Print functionality would be implemented here",
                        "Print", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error printing: " + ex.Message, "Error");
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                    DefaultExt = "txt",
                    FileName = $"SalesReport_{DateTime.Now:yyyyMMdd}.txt"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    System.IO.File.WriteAllText(saveDialog.FileName, txtReport.Text);
                    MessageBox.Show("Report exported successfully!", "Success");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting report: " + ex.Message, "Error");
            }
        }
    }
}