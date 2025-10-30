using POSSYSTEM.DAL;
using POSSYSTEM.Data;
using POSSYSTEM.DataAccess;
using POSSYSTEM.Models;
using POSSYSTEM.UserControll;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POSSYSTEM
{
    public partial class Purchase : Form
    { 
        SupplierDAL spdal = new SupplierDAL();  
        EmpDAL empdal =    new EmpDAL();
        ProductDAL productDal = new ProductDAL();
        public Purchase()
        {
            InitializeComponent();
            //var da =  spdal.();
            DataTable dt = spdal.GetAllSuppliers();
            cmbSuppliers.DataSource = dt;
            cmbSuppliers.DisplayMember = "S_Name";
            cmbSuppliers.ValueMember = "S_Id";

            DataTable empdt = empdal.GetListEmployee();
            cmbEmployee.DataSource = empdt;
            cmbEmployee.DisplayMember = "FirstName";
            cmbEmployee.ValueMember = "ContactId";
            //flpBrand.BorderStyle = BorderStyle.FixedSingle;
            //flpCategory.BorderStyle = BorderStyle.FixedSingle;
            flpProduct.BorderStyle = BorderStyle.FixedSingle;

            dgvOrder.Columns.Clear();

            // Product ID
            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.HeaderText = "ID";
            colId.Name = "Product_ID";
            dgvOrder.Columns.Add(colId);

            // Product Name
            DataGridViewTextBoxColumn colName = new DataGridViewTextBoxColumn();
            colName.HeaderText = "Description";
            colName.Name = "Product_Name";
            dgvOrder.Columns.Add(colName);

            // Quantity column
            DataGridViewTextBoxColumn txtQty = new DataGridViewTextBoxColumn();
            txtQty.HeaderText = "QTY";
            txtQty.Name = "QTY";
            dgvOrder.Columns.Add(txtQty);

            dgvOrder.Columns.Add("PRICE", "Price");

            // Discount column
            DataGridViewTextBoxColumn txtDiscount = new DataGridViewTextBoxColumn();
            txtDiscount.HeaderText = "Discount";
            txtDiscount.Name = "DISCOUNT";
            dgvOrder.Columns.Add(txtDiscount);
            // Total column
            DataGridViewTextBoxColumn colTotal = new DataGridViewTextBoxColumn();
            colTotal.HeaderText = "Total";
            colTotal.Name = "Total";
            colTotal.ReadOnly = true; // usually total is calculated, not typed
            dgvOrder.Columns.Add(colTotal);
            dgvOrder.AllowUserToAddRows = false;
            dgvOrder.RowHeadersVisible = false;
            dgvOrder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }
        Connection conn = new Connection();
        private void Purchase_Load(object sender, EventArgs e)
        {
            var con = conn.GetConnection();
            SqlCommand cmd = new SqlCommand("SELECT p.Pro_Id, p.P_Name, p.P_CostPrice, c.C_Name FROM Products AS p INNER JOIN Categories AS c ON p.C_Id = c.C_Id;", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            flpProduct.Controls.Clear();
            foreach (DataRow products in dt.Rows)
            {
                PurchaseCard pc = new PurchaseCard();
                if (products[0] != DBNull.Value) pc.Id = Convert.ToInt32(products[0]);
                pc.ProductName = products[1]?.ToString() ?? string.Empty;
                pc.Price = products[2] != DBNull.Value ? Convert.ToDecimal(products[2]) : 0m;
                pc.Category = products[3]?.ToString() ?? string.Empty;
                pc.Margin = new Padding(6);
                pc.Cursor = Cursors.Hand;
                pc.Click += (s, ev) => AddProductToOrder(pc);
                flpProduct.Controls.Add(pc);
            }
        }
        private void AddProductToOrder(PurchaseCard pc)
        {
            if (pc == null) return;
            int productId = pc.Id;
            string name = pc.ProductName ?? string.Empty;
            decimal price = pc.Price;
            foreach (DataGridViewRow row in dgvOrder.Rows)
            {
                if (row.Cells["Product_ID"].Value != null &&
                    int.TryParse(row.Cells["Product_ID"].Value.ToString(), out int existingId) &&
                    existingId == productId)
                {
                    int qty = 1;
                    if (int.TryParse(row.Cells["QTY"].Value?.ToString() ?? "0", out int currentQty))
                        qty = currentQty + 1;
                    row.Cells["QTY"].Value = qty;
                    decimal discount = 0m;
                    if (!decimal.TryParse(row.Cells["DISCOUNT"].Value?.ToString() ?? "0", out discount))
                        discount = 0m;
                    row.Cells["Total"].Value = (qty * price) - discount;
                    return;
                }
            }
            object[] values = new object[]
            {
                productId,
                name,
                1,              // qty
                price,          // price
                0m,             // discount
                price           // total
            };
            dgvOrder.Rows.Add(values);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgvOrder.Rows.Count == 0)
            {
                MessageBox.Show("Cart is empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var purchaseDal = new PurchaseDAL();
                var detailDal = new PurchaseDetailDAL();

                // Get supplier and employee IDs from combo boxes
                int supplierId = Convert.ToInt32(cmbSuppliers.SelectedValue);
                int employeeId = Convert.ToInt32(cmbEmployee.SelectedValue);
           
                Purchases p = new Purchases
                {
                    SupplierId = supplierId,
                    ContactId = employeeId,
                    PurchaseDate = DateTime.Now
                };
                MessageBox.Show($"Supplier ID: {p}");
                // Insert purchase master
                int purchaseId = purchaseDal.InsertPurchase(p);
                if (purchaseId <= 0)
                {
                    MessageBox.Show("Failed to create purchase.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Loop through cart rows and insert details
                foreach (DataGridViewRow row in dgvOrder.Rows)
                {
                    if (row.IsNewRow) continue;
                    if (row.Cells["Product_ID"].Value == null) continue;

                    PurchaseDetail pd = new PurchaseDetail
                    {
                        PurchaseId = purchaseId,
                        ProductId = Convert.ToInt32(row.Cells["Product_ID"].Value),
                        Quantity = Convert.ToInt32(row.Cells["QTY"].Value ?? 0),
                        CostPrice = Convert.ToDecimal(row.Cells["PRICE"].Value ?? 0m),
                        Discount = Convert.ToDecimal(row.Cells["DISCOUNT"].Value ?? 0m)
                    };

                    detailDal.InsertPurchaseDetail(pd);
                }

                MessageBox.Show("Purchase saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvOrder.Rows.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving purchase: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}