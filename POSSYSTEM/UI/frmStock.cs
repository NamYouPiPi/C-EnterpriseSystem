using POSSYSTEM.DAL;
using POSSYSTEM.Data;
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
    public partial class frmStock : Form
    {
        private readonly StockDAL stockDAL = new StockDAL();    
        private readonly ProductDAL ProDAL = new ProductDAL();
        private readonly SupplierDAL supplierDAL = new SupplierDAL();
        public frmStock()
        {
            InitializeComponent();
        }
        private void frmStock_Load(object sender, EventArgs e)
        {
            this.loadStock();
            DataTable dt = ProDAL.GetAllProducts();
            this.cmbProducts.DataSource = dt;
            this.cmbProducts.DisplayMember = "P_Name";
            this.cmbProducts.ValueMember = "Pro_Id";


            DataTable dtsup = supplierDAL.GetAllSuppliers();
            this.cmbSuppliers.DataSource = dtsup;
            this.cmbSuppliers.DisplayMember = "S_Name";
            this.cmbSuppliers.ValueMember = "S_Id";
            SetupDataGridView();
        }

        //private void SetupDataGridView()
        //{
        //    // Clear existing columns
        //    dvgStock.Columns.Clear();

        //    // Basic DataGridView settings
        //    dvgStock.AutoGenerateColumns = false;
        //    dvgStock.AllowUserToAddRows = false;
        //    dvgStock.AllowUserToDeleteRows = false;
        //    dvgStock.MultiSelect = false;
        //    dvgStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        //    dvgStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        //    dvgStock.ReadOnly = true;

        //    // Add columns
        //    dvgStock.Columns.AddRange(new DataGridViewColumn[]
        //    {
        //new DataGridViewTextBoxColumn
        //{
        //    Name = "StockId",
        //    DataPropertyName = "StockId",
        //    HeaderText = "Stock ID",
        //    Width = 80
        //},
        //new DataGridViewTextBoxColumn
        //{
        //    Name = "P_Name",
        //    DataPropertyName = "P_Name",
        //    HeaderText = "Product Name",
        //    Width = 150
        //},
        //new DataGridViewTextBoxColumn
        //{
        //    Name = "Quantity",
        //    DataPropertyName = "Quantity",
        //    HeaderText = "Quantity",
        //    Width = 100
        //},
        //new DataGridViewTextBoxColumn
        //{
        //    Name = "ReorderLevel",
        //    DataPropertyName = "ReorderLevel",
        //    HeaderText = "Reorder Level",
        //    Width = 100
        //},
        //new DataGridViewTextBoxColumn
        //{
        //    Name = "S_Name",
        //    DataPropertyName = "S_Name",
        //    HeaderText = "Supplier Name",
        //    Width = 150
        //},
        //new DataGridViewTextBoxColumn
        //{
        //    Name = "LastUpdated",
        //    DataPropertyName = "LastUpdated",
        //    HeaderText = "Last Updated",
        //    Width = 120,
        //    DefaultCellStyle = new DataGridViewCellStyle
        //    {
        //        Format = "dd/MM/yyyy HH:mm"
        //    }
        //}
        //    });

        //    // Style the header
        //    dvgStock.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9.5F, FontStyle.Bold);
        //    dvgStock.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 51, 76);
        //    dvgStock.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        //    dvgStock.EnableHeadersVisualStyles = false;

        //    // Style the cells
        //    dvgStock.DefaultCellStyle.Font = new Font("Arial", 9F, FontStyle.Regular);
        //    dvgStock.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(237, 237, 237);

        //    // Row number styling
        //    dvgStock.RowHeadersWidth = 50;
        //    dvgStock.RowHeadersDefaultCellStyle.Padding = new Padding(5);
        //    dvgStock.RowPostPaint += (sender, e) =>
        //    {
        //        var grid = sender as DataGridView;
        //        var rowIdx = (e.RowIndex + 1).ToString();
        //        var centerFormat = new StringFormat() { Alignment = StringAlignment.Center };
        //        var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
        //        e.Graphics.DrawString(rowIdx, grid.Font, SystemBrushes.ControlText, headerBounds, centerFormat);
        //    };
        //}
        private void SetupDataGridView()
        {
            // Clear existing columns
            dvgStock.Columns.Clear();

            // ===== Basic Settings =====
            dvgStock.AutoGenerateColumns = false;
            dvgStock.AllowUserToAddRows = false;
            dvgStock.AllowUserToDeleteRows = false;
            dvgStock.MultiSelect = false;
            dvgStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dvgStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvgStock.ReadOnly = true;
            dvgStock.RowHeadersVisible = false;

            // ===== Define Columns =====
            dvgStock.Columns.AddRange(new DataGridViewColumn[]
            {
        new DataGridViewTextBoxColumn
        {
            Name = "StockId",
            DataPropertyName = "StockId",
            HeaderText = "Stock ID",
            Width = 80
        },
        new DataGridViewTextBoxColumn
        {
            Name = "P_Name",
            DataPropertyName = "P_Name",
            HeaderText = "Product Name",
            Width = 150
        },
        new DataGridViewTextBoxColumn
        {
            Name = "Quantity",
            DataPropertyName = "Quantity",
            HeaderText = "Quantity",
            Width = 100
        },
        new DataGridViewTextBoxColumn
        {
            Name = "ReorderLevel",
            DataPropertyName = "ReorderLevel",
            HeaderText = "Reorder Level",
            Width = 100
        },
        new DataGridViewTextBoxColumn
        {
            Name = "S_Name",
            DataPropertyName = "S_Name",
            HeaderText = "Supplier Name",
            Width = 150
        },
        new DataGridViewTextBoxColumn
        {
            Name = "LastUpdated",
            DataPropertyName = "LastUpdated",
            HeaderText = "Last Updated",
            Width = 120,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "dd/MM/yyyy HH:mm"
            }
        }
            });

            // ===== 🎨 STYLING SECTION =====

            // Header style
            dvgStock.EnableHeadersVisualStyles = false;
            dvgStock.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 152, 219); // Blue
            dvgStock.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dvgStock.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dvgStock.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dvgStock.ColumnHeadersHeight = 35;

            // Row (field) style
            dvgStock.DefaultCellStyle.BackColor = Color.White;
            dvgStock.DefaultCellStyle.ForeColor = Color.Black;
            dvgStock.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            dvgStock.DefaultCellStyle.SelectionBackColor = Color.FromArgb(46, 204, 113); // Green highlight
            dvgStock.DefaultCellStyle.SelectionForeColor = Color.White;
            dvgStock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Alternating rows
            dvgStock.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245); // Light gray

            // Grid & borders
            dvgStock.GridColor = Color.LightGray;
            dvgStock.BorderStyle = BorderStyle.None;
            dvgStock.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dvgStock.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // Row height
            dvgStock.RowTemplate.Height = 30;
        }

        private void loadStock()
        {
            this.dvgStock.DataSource = null;
            this.dvgStock.DataSource = this.stockDAL.GetAllStock();
            this.dvgStock.Refresh();
        }
        private void clearTextbox()
        {
            this.stockId.Clear();
            this.dtplastUpdate.Value = DateTime.Now;
            this.cmbProducts.SelectedIndex = -1;
            this.cmbSuppliers.SelectedIndex = -1;
            this.numberQTY.Value = 0; 
            this.numberReorderLevel.Value = 0; 
        }
        private void btnAddStock_Click(object sender, EventArgs e)
        {
            stockDAL.AddStock(this.getDatafromtextBox(false));
            MessageBox.Show("Added Stock success", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.clearTextbox();
            this.loadStock();
        }

        private void btnRefreshStock_Click(object sender, EventArgs e)
        {
            this.clearTextbox();
            this.loadStock();
        }

        private void dvgStock_CellClick(object sender, DataGridViewCellEventArgs e)
        {
                
        }
        private void SetComboSelectedValue(ComboBox combo, object cellValue)
        {
            if (cellValue == null || cellValue == DBNull.Value || string.IsNullOrWhiteSpace(cellValue.ToString()))
            {
                combo.SelectedIndex = -1;
                return;
            }
            if (!int.TryParse(cellValue.ToString(), out int id))
            {
                combo.SelectedIndex = -1;
                return;
            }
            bool exists = false;
            foreach (var item in combo.Items)
            {
                if (item is DataRowView drv)
                {
                    if (drv.Row.Table.Columns.Contains(combo.ValueMember) &&
                        int.TryParse(drv[combo.ValueMember].ToString(), out int val) &&
                        val == id)
                    {
                        exists = true;
                        break;
                    }
                }
                else
                {
                    var prop = item.GetType().GetProperty(combo.ValueMember);
                    if (prop != null)
                    {
                        var v = prop.GetValue(item);
                        if (v != null && int.TryParse(v.ToString(), out int val2) && val2 == id)
                        {
                            exists = true;
                            break;
                        }
                    }
                }
            }
            combo.SelectedValue = exists ? (object)id : null;
            if (!exists) combo.SelectedIndex = -1;
        }
        private void btnDeleteStock_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(this.stockId.Text))
            {
                MessageBox.Show("Please select a valid stock item to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this Stock?",
                                                 "Confirm Delete",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (dvgStock.SelectedRows.Count == 0 && dvgStock.SelectedCells.Count == 0)
                {
                    MessageBox.Show("Please select an item to remove", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int stockIdValue = Convert.ToInt32(this.stockId.Text); // Corrected variable name and usage
                int rowsAffected = stockDAL.deleteStock(stockIdValue);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Product deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.clearTextbox();
                    this.loadStock();
                }
                else
                {
                    MessageBox.Show("Delete failed. Please check again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void validateDataStock()
        {
            if (cmbProducts.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a product.");
            }
            if (cmbSuppliers.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a supplier.");
            }
            if (numberQTY.Value <= 0)
            {
                MessageBox.Show("Quantity must be greater than zero.");
            }
            if (numberReorderLevel.Value < 0)
            {
                MessageBox.Show("Reorder level cannot be negative.");
            }
        }

        private Stock getDatafromtextBox(bool id)
        {
            this.validateDataStock();
            Stock s = new Stock();
            if (id)
            {
                s.StockId = Convert.ToInt32(this.stockId.Text);
            }
            s.Quantity = (int)this.numberQTY.Value;
            s.ReorderLavel = (int)this.numberReorderLevel.Value;
            s.LastUpdae = this.dtplastUpdate.Value;
            s.ProductId = (int)this.cmbProducts.SelectedValue;
            s.SupplierId = (int)this.cmbSuppliers.SelectedValue;
            return s; 
        }

        
        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(this.stockId.Text))
            {
                MessageBox.Show("Please select a valid stock item to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            this.validateDataStock();
           DialogResult result = MessageBox.Show("Are you sure you want to update this Stock?",
                                                 "Confirm Update",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                if (dvgStock.SelectedRows.Count == 0 && dvgStock.SelectedCells.Count == 0)
                {
                    MessageBox.Show("Please select an item to update", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int rowsAffected = stockDAL.updateStock(this.getDatafromtextBox(true));
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Stock updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.clearTextbox();
                    this.loadStock();
                }
                else
                {
                    MessageBox.Show("Update failed. Please check again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.dvgStock.DataSource = null;    
            this.dvgStock.DataSource = this.stockDAL.GetStockReorderLevel();
            this.dvgStock.Refresh();    
        }

        private void dvgStock_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dvgStock.Rows[e.RowIndex];
                this.stockId.Text = row.Cells["StockId"].Value.ToString();
                this.numberQTY.Value = Convert.ToInt32(row.Cells["Quantity"].Value);
                this.numberReorderLevel.Value = Convert.ToInt32(row.Cells["ReorderLevel"].Value);
                this.dtplastUpdate.Value = Convert.ToDateTime(row.Cells["LastUpdated"].Value);
                SetComboSelectedValue(this.cmbProducts, row.Cells["P_Name"].Value);
                SetComboSelectedValue(this.cmbSuppliers, row.Cells["S_Name"].Value);
            }
        }

        private void btnLowStock_Click(object sender, EventArgs e)
        {
            this.dvgStock.DataSource = null;
            this.dvgStock.DataSource = this.stockDAL.GetProductLowStock();
            this.dvgStock.Refresh();
        }
    }
}
