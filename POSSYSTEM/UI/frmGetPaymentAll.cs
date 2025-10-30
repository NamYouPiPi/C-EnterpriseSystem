using POSSYSTEM.DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POSSYSTEM.UI
{
    public partial class frmGetPaymentAll : Form
    {
        private readonly PaymentDAL paymentDAL = new PaymentDAL();
        public frmGetPaymentAll()
        {
            InitializeComponent();
        }

        private void frmGetPaymentAll_Load(object sender, EventArgs e)
        {
            SetupPaymentDataGridView();
            this.loadPayment();
        }

        private void loadPayment()
        {
            this.dvgPayment.DataSource = null;
            this.dvgPayment.DataSource = this.paymentDAL.GetAllPayment();
            this.dvgPayment.Refresh();
        }

        private void SetupPaymentDataGridView()
        {
            // Clear existing columns
            dvgPayment.Columns.Clear();

            // Basic DataGridView settings
            dvgPayment.AutoGenerateColumns = false;
            dvgPayment.AllowUserToAddRows = false;
            dvgPayment.AllowUserToDeleteRows = false;
            dvgPayment.MultiSelect = false;
            dvgPayment.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dvgPayment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvgPayment.ReadOnly = true;

            // Add columns
            dvgPayment.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn
                {
                    Name = "PaymentId",
                    DataPropertyName = "PaymentId",
                    HeaderText = "Payment ID",
                    Width = 80
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "SaleId",
                    DataPropertyName = "SaleId",
                    HeaderText = "Sale ID",
                    Width = 80
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "PaymentDate",
                    DataPropertyName = "PaymentDate",
                    HeaderText = "Payment Date",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Format = "dd/MM/yyyy HH:mm"
                    }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "PaymentMethod",
                    DataPropertyName = "PaymentMethod",
                    HeaderText = "Payment Method",
                    Width = 100
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Amount",
                    DataPropertyName = "Amount",
                    HeaderText = "Amount",
                    Width = 100,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Format = "N2",
                        Alignment = DataGridViewContentAlignment.MiddleRight
                    }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "AmountPaid",
                    DataPropertyName = "AmountPaid",
                    HeaderText = "Paid",
                    Width = 100,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Format = "N2",
                        Alignment = DataGridViewContentAlignment.MiddleRight
                    }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "ReturnAmountPaid",
                    DataPropertyName = "ReturnAmountPaid",
                    HeaderText = "Return Amount",
                    Width = 100,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Format = "N2",
                        Alignment = DataGridViewContentAlignment.MiddleRight
                    }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Currency",
                    DataPropertyName = "Currency",
                    HeaderText = "Currency",
                    Width = 70
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Status",
                    DataPropertyName = "Status",
                    HeaderText = "Status",
                    Width = 80
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Notes",
                    DataPropertyName = "Notes",
                    HeaderText = "Notes",
                    Width = 150
                }
            });

            // Style the header
            dvgPayment.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9.5F, FontStyle.Bold);
            dvgPayment.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 51, 76);
            dvgPayment.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dvgPayment.EnableHeadersVisualStyles = false;
            dvgPayment.ColumnHeadersHeight = 40;

            // Style the cells
            dvgPayment.DefaultCellStyle.Font = new Font("Arial", 9F, FontStyle.Regular);
            dvgPayment.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(237, 237, 237);
            dvgPayment.RowTemplate.Height = 35;

            // Add row numbers
            dvgPayment.RowHeadersWidth = 50;
            dvgPayment.RowHeadersDefaultCellStyle.Padding = new Padding(5);
            dvgPayment.RowPostPaint += (sender, e) =>
            {
                var grid = sender as DataGridView;
                var rowIdx = (e.RowIndex + 1).ToString();
                var centerFormat = new StringFormat() { Alignment = StringAlignment.Center };
                var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
                e.Graphics.DrawString(rowIdx, grid.Font, SystemBrushes.ControlText, headerBounds, centerFormat);
            };

            // Add status color coding
            dvgPayment.CellFormatting += (sender, e) =>
            {
                if (e.ColumnIndex == dvgPayment.Columns["Status"].Index)
                {
                    string status = e.Value?.ToString();
                    if (status != null)
                    {
                        switch (status.ToLower())
                        {
                            case "completed":
                                e.CellStyle.ForeColor = Color.Green;
                                break;
                            case "pending":
                                e.CellStyle.ForeColor = Color.Orange;
                                break;
                            case "failed":
                                e.CellStyle.ForeColor = Color.Red;
                                break;
                        }
                        e.CellStyle.Font = new Font(dvgPayment.DefaultCellStyle.Font, FontStyle.Bold);
                    }
                }
            };
        }

        private void AddSearchFunctionality()
        {
            TextBox txtSearch = new TextBox
            {
                Location = new Point(10, 10),
                Size = new Size(200, 20),
                //PlaceholderText = "Search payments..."
            };

            txtSearch.TextChanged += (sender, e) =>
            {
                if (dvgPayment.DataSource is DataTable dataTable)
                {
                    dataTable.DefaultView.RowFilter = string.Format(
                        "Convert(PaymentId, 'System.String') LIKE '%{0}%' OR " +
                        "Convert(SaleId, 'System.String') LIKE '%{0}%' OR " +
                        "PaymentMethod LIKE '%{0}%' OR " +
                        "Status LIKE '%{0}%'",
                        txtSearch.Text.Replace("'", "''"));
                }
            };

            this.Controls.Add(txtSearch);
        }

        private void payment_Click(object sender, EventArgs e)
        {

        }

        private void saledetail_Click(object sender, EventArgs e)
        {

        }
    }
}
