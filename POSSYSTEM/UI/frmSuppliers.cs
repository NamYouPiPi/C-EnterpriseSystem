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
using POSSYSTEM.Models;
namespace POSSYSTEM.Presentation
{
    public partial class frmSuppliers : Form
    {   
       private readonly SupplierDAL supplierDal = new SupplierDAL();
      private readonly  ProductDAL pro = new ProductDAL();

        public frmSuppliers()
        {
            InitializeComponent();
        }

        private void SetupSuppliersDataGridView()
        {
            // 🧱 Basic setup
            dvgsp.Columns.Clear();
            dvgsp.AutoGenerateColumns = false;
            dvgsp.AllowUserToAddRows = false;
            dvgsp.AllowUserToDeleteRows = false;
            dvgsp.MultiSelect = false;
            dvgsp.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dvgsp.ReadOnly = true;
            dvgsp.RowHeadersVisible = true;
            dvgsp.RowHeadersWidth = 50;
            dvgsp.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvgsp.RowTemplate.Height = 30;

            // 🧩 Define columns
            dvgsp.Columns.AddRange(new DataGridViewColumn[]
            {
        new DataGridViewTextBoxColumn { Name = "SupplierId", DataPropertyName = "SupplierId", HeaderText = "ID", FillWeight = 10 },
        new DataGridViewTextBoxColumn { Name = "SupplierName", DataPropertyName = "SupplierName", HeaderText = "Name", FillWeight = 30 },
        new DataGridViewTextBoxColumn { Name = "SupplierPhone", DataPropertyName = "SupplierPhone", HeaderText = "Phone", FillWeight = 20 },
        new DataGridViewTextBoxColumn { Name = "SupplierEmail", DataPropertyName = "SupplierEmail", HeaderText = "Email", FillWeight = 25 },
        new DataGridViewTextBoxColumn { Name = "SupplierAddress", DataPropertyName = "SupplierAddress", HeaderText = "Address", FillWeight = 40 }
            });

            // 🎨 ===== STYLING =====

            // Header style (Blue header, white bold text)
            dvgsp.EnableHeadersVisualStyles = false;
            dvgsp.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 152, 219); // Blue header
            dvgsp.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dvgsp.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dvgsp.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dvgsp.ColumnHeadersHeight = 35;
            dvgsp.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // Row style (white rows, black text, green selection)
            dvgsp.DefaultCellStyle.BackColor = Color.White;
            dvgsp.DefaultCellStyle.ForeColor = Color.Black;
            dvgsp.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dvgsp.DefaultCellStyle.SelectionBackColor = Color.FromArgb(46, 204, 113); // Green selection
            dvgsp.DefaultCellStyle.SelectionForeColor = Color.White;
            dvgsp.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Alternating row color (light gray for readability)
            dvgsp.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);

            // Grid & borders (clean look)
            dvgsp.GridColor = Color.LightGray;
            dvgsp.BorderStyle = BorderStyle.None;
            dvgsp.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // Row numbering
            dvgsp.RowPostPaint -= Dvgsp_RowPostPaint;
            dvgsp.RowPostPaint += Dvgsp_RowPostPaint;

            // Sorting mode
            foreach (DataGridViewColumn col in dvgsp.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.Automatic;
            }
        }

        // ✅ Add row numbers on the left
        private void Dvgsp_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            string rowIdx = (e.RowIndex + 1).ToString();
            var centerFormat = new StringFormat()
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            Rectangle headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, grid.Font, SystemBrushes.ControlText, headerBounds, centerFormat);
        }

       

        private void LoadSuppliers()
        {
            this.dvgsp.DataSource = null;
            this.dvgsp.DataSource = supplierDal.GetListSuppliers();
            // Keep DataGridView layout settings minimal here; Setup handles column/formatting.
            this.dvgsp.Refresh();
        }
        private void frmSuppliers_Load(object sender, EventArgs e)
        {
            SetupSuppliersDataGridView();
            this.LoadSuppliers();
        }

     
        private void btnSClear_Click()
        {
            this.txtSId.Clear();
            txtSName.Clear();
            txtSPhone.Clear();
            txtSEmail.Clear();
            txtSAddress.Clear();
            this.txtSearch.Clear();
        }
      
    


        private void dvgsp_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dvgsp.Rows.Count)
            {
                var row = this.dvgsp.Rows[e.RowIndex];
                txtSId.Text = row.Cells["SupplierId"].Value?.ToString() ?? string.Empty;
                txtSName.Text = row.Cells["SupplierName"].Value?.ToString() ?? string.Empty;
                txtSPhone.Text = row.Cells["SupplierPhone"].Value?.ToString() ?? string.Empty;
                txtSEmail.Text = row.Cells["SupplierEmail"].Value?.ToString() ?? string.Empty;
                txtSAddress.Text = row.Cells["SupplierAddress"].Value?.ToString() ?? string.Empty;
            }
        }

        private void btnrefresh_Click_1(object sender, EventArgs e)
        {
            this.btnSClear_Click();
            this.LoadSuppliers();   
        }


        private Suppliers GetDatafromTextBox(bool id)
        {
            if (string.IsNullOrWhiteSpace(txtSName.Text))
            {
                MessageBox.Show("Supplier Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null; 
            }
            if (string.IsNullOrWhiteSpace(txtSPhone.Text))
            {
                MessageBox.Show("Supplier Phone is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null; 
            }
            if (string.IsNullOrWhiteSpace(txtSEmail.Text))
            {
                MessageBox.Show("Supplier Email is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null; 
            }
            if (string.IsNullOrWhiteSpace(txtSAddress.Text))
            {
                MessageBox.Show("Supplier Address is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null; 
            }

            Suppliers s = new Suppliers();
            if (id)
            {
                s.SupplierId = int.Parse(txtSId.Text);
            }
            s.SupplierName = this.txtSName.Text;
            s.SupplierPhone = this.txtSPhone.Text;
            s.SupplierEmail = this.txtSEmail.Text;
            s.SupplierAddress = this.txtSAddress.Text;
            return s;
        }
        private void btnSAddNew_Click_1(object sender, EventArgs e)
        {
           int result = supplierDal.InsertSupplier(this.GetDatafromTextBox(false));
            if (result > 0)
            {
                MessageBox.Show("Supplier Added Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.LoadSuppliers();
                this.btnSClear_Click();
            }
            else
            {
                MessageBox.Show("Failed to add Supplier. Please check the input data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show($"Are you sure you want to update this Supplier  ?",
                                                 "Confirm Update",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {


                int rowsAffected = supplierDal.UpdateSupplier(this.GetDatafromTextBox(true));

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Supplier updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnSClear_Click();
                    this.LoadSuppliers();
                }
                else
                {
                    MessageBox.Show("Update failed! Please check again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dvgsp.CurrentRow.Cells["SupplierId"].Value);
            DialogResult result = MessageBox.Show($"Are you sure you want to Delete this Supplier  {id} ?",
                                                "Confirm Update",
                                                MessageBoxButtons.YesNo,
                                                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {

                int rowsAffected = supplierDal.DeleteSupplier(id);
                // Step 5: Feedback
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Supplier Deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnSClear_Click();
                    this.LoadSuppliers();
                }
                else
                {
                    MessageBox.Show("Delete failed! Please check again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var keyword = txtSearch.Text.Trim().ToLower();
            var results = supplierDal.SearchSuppliers(keyword);
            dvgsp.DataSource = results;
            dvgsp.Refresh();

        }
    }
}
