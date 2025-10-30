using POSSYSTEM.DAL;
using POSSYSTEM.Data;
using POSSYSTEM.DataAccess;
using POSSYSTEM.Models;
using POSSYSTEM.Report;
using POSSYSTEM.UI;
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

namespace POSSYSTEM.Presentation
{
    public partial class frmSaleProducts : Form
    {
        Connection dbhelper = new Connection();
        private readonly frmSaleReport frmsalereport = new frmSaleReport();

        private readonly ProductDAL product = new ProductDAL();
        private readonly EmpDAL employee = new EmpDAL();
        private readonly CustomerDAL customer = new CustomerDAL();
        private readonly StockDAL stock = new StockDAL();
        private readonly SaleDAL sale = new SaleDAL();
        private readonly CategoriesDAL categoriesDAL = new CategoriesDAL();
        //private readonly SaleDetailsDAL saledetails = new SaleDetailsDAL();
        private readonly SaleDetailDAL saleDetail = new SaleDetailDAL();
        private decimal totalAmount = 0;
        int categoryId = 0;

        public frmSaleProducts()
        {
            InitializeComponent();
            //LoadCategories();/
        }

        private void frmSaleProducts_Load(object sender, EventArgs e)
        {
            this.filterProducts();
            this.CenterToScreen();
            this.SaleProducts();
            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.HeaderText = "ID";
            colId.Name = "Product_ID";
            dvgOrders.Columns.Add(colId);

            // Product Name
            DataGridViewTextBoxColumn colName = new DataGridViewTextBoxColumn();
            colName.Name = "Product_Name";
            dvgOrders.Columns.Add(colName);

            // Quantity column
            DataGridViewTextBoxColumn txtQty = new DataGridViewTextBoxColumn();
            txtQty.HeaderText = "QTY";
            txtQty.Name = "QTY";
            dvgOrders.Columns.Add(txtQty);

            dvgOrders.Columns.Add("PRICE", "Price");

            // Discount column
            DataGridViewTextBoxColumn txtDiscount = new DataGridViewTextBoxColumn();
            txtDiscount.HeaderText = "Discount";
            txtDiscount.Name = "DISCOUNT";
            dvgOrders.Columns.Add(txtDiscount);
            // Total column
            DataGridViewTextBoxColumn colTotal = new DataGridViewTextBoxColumn();
            colTotal.HeaderText = "Total";
            colTotal.Name = "Total";
            colTotal.ReadOnly = true; // usually total is calculated, not typed
            dvgOrders.Columns.Add(colTotal);
            dvgOrders.AllowUserToAddRows = false;
            dvgOrders.RowHeadersVisible = false;
            dvgOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            this.loadcmb();
        }

        private void loadcmb()
        {
            DataTable dt = employee.GetListEmployee();
            cmbEmployees.DataSource = dt;
            cmbEmployees.DisplayMember = "FirstName";
            cmbEmployees.ValueMember = "ContactId";
            cmbEmployees.SelectedIndex = -1;

            DataTable csdt = customer.GetlistCustomers();
            cmbCustomer.DataSource = csdt;
            cmbCustomer.DisplayMember = "FirstName";
            cmbCustomer.ValueMember = "ContactId";
            cmbCustomer.SelectedIndex = -1;
        }

        private void SaleProducts()
        {
            foreach (Control c in tableLayoutPanel1.Controls)
            {
                if (c is UserControll.uscproducts existingUc)
                {
                    existingUc.ProductImage = null;
                    existingUc.Dispose();
                }
            }
            tableLayoutPanel1.Controls.Clear();

            DataTable dt = product.GetAllCardForSale();
            int row = 0;
            int col = 0;

            foreach (DataRow dr in dt.Rows)
            {
                var uc = new UserControll.uscproducts();

                // Set product ID first
                uc.ProductId = dr.Field<int>("Pro_Id");
                uc.ProductName = dr.Field<string>("ProductName") ?? string.Empty;
                uc.Category = dr.Field<string>("CategoryName") ?? string.Empty;
                uc.ProductStock = dr.Field<int?>("Quantity") ?? 0;
                uc.SalePrice = dr.Field<decimal?>("P_SalePrice") ?? 0m;

                // Wire up the click event
                uc.ProductClicked += (sender, e) =>
                {
                    if (sender is uscproducts clickedProduct)
                    {
                        AddProductToOrder(clickedProduct);
                    }
                };
                byte[] imageData = dr["P_Image"] as byte[];
                if (imageData != null && imageData.Length > 0)
                {
                    using (var ms = new System.IO.MemoryStream(imageData))
                    using (var tmp = Image.FromStream(ms))
                    {
                        uc.ProductImage = new Bitmap(tmp);
                    }
                }
                else
                {
                    uc.ProductImage = null;
                }

                uc.Location = new Point(col * uc.Width, row * uc.Height);
                tableLayoutPanel1.Controls.Add(uc);

                col++;
                if (col >= 4)
                {
                    col = 0;
                    row++;
                }
            }
        }

        // Add method to calculate totals
        private void CalculateTotal()
        {
            totalAmount = 0;
            foreach (DataGridViewRow row in dvgOrders.Rows)
            {
                if (row.Cells["Total"].Value != null &&
                    decimal.TryParse(row.Cells["Total"].Value.ToString(), out decimal rowTotal))
                {
                    totalAmount += rowTotal;
                }
            }
            if (lblTotal != null)
                lblTotal.Text = totalAmount.ToString("C2");
        }

        // Modify AddProductToOrder to calculate totals after adding
        private void AddProductToOrder(uscproducts up)
        {
            if (up == null) return;

            // Check stock before adding
            if (up.ProductStock <= 0)
            {
                MessageBox.Show("This product is out of stock!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = up.ProductId;
            string name = up.ProductName ?? string.Empty;
            decimal price = up.SalePrice;

            // Check if product already exists in grid
            foreach (DataGridViewRow row in dvgOrders.Rows)
            {
                if (row.Cells["Product_ID"].Value != null &&
                    int.TryParse(row.Cells["Product_ID"].Value.ToString(), out int existingId) &&
                    existingId == productId)
                {
                    int currentQty = 1;
                    if (int.TryParse(row.Cells["QTY"].Value?.ToString() ?? "0", out int qty))
                        currentQty = qty + 1;

                    // Check if we have enough stock
                    if (currentQty > up.ProductStock)
                    {
                        MessageBox.Show("Not enough stock available!", "Warning",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    row.Cells["QTY"].Value = currentQty;
                    decimal discount = 0m;
                    if (!decimal.TryParse(row.Cells["DISCOUNT"].Value?.ToString() ?? "0", out discount))
                        discount = 0m;
                    row.Cells["Total"].Value = (currentQty * price) - discount;
                    CalculateTotal();
                    return;
                }
            }

            // Add new row
            object[] values = new object[]
            {
              productId,
                  name,
                   1,              // qty
                  price,          // price
                  0m,             // discount
                  price           // total
            };
            dvgOrders.Rows.Add(values);
            CalculateTotal();
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (dvgOrders.Rows.Count == 0)
            {
                MessageBox.Show("Please add items to the cart first!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCustomer.SelectedValue == null)
            {
                MessageBox.Show("Please select a customer!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbEmployees.SelectedValue == null)
            {
                MessageBox.Show("Please select an employee!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var con = dbhelper.GetConnection())
                {
                    con.Open();
                    using (var transaction = con.BeginTransaction())
                    {
                        int saleId = 0; // Initialize saleId to avoid CS0165 error

                        try
                        {
                            // 1. Create Sale Header
                            Sale s = new Sale()
                            {
                                SaleDATE = DateTime.Now,
                                CustomerId = Convert.ToInt32(cmbCustomer.SelectedValue),
                                EmployeeId = Convert.ToInt32(cmbEmployees.SelectedValue),
                                TotalAmount = totalAmount,
                                CreatedAt = DateTime.Now
                            };
                            saleId = sale.InsertSaleHeader(s); // Ensure saleId is assigned here

                            // 2. Create Sale Details and Update Stock
                            foreach (DataGridViewRow row in dvgOrders.Rows)
                            {
                                int productId = Convert.ToInt32(row.Cells["Product_ID"].Value);
                                int quantity = Convert.ToInt32(row.Cells["QTY"].Value);
                                decimal price = Convert.ToDecimal(row.Cells["PRICE"].Value);
                                decimal discount = Convert.ToDecimal(row.Cells["DISCOUNT"].Value);
                                decimal total = Convert.ToDecimal(row.Cells["Total"].Value);

                                SaleDetail sd = new SaleDetail()
                                {
                                    SaleId = saleId,
                                    ProductId = productId,
                                    Quantity = quantity,
                                    Price = price,
                                    Discount = discount,
                                    TotalAmount = total
                                };
                                saleDetail.AddSaleDetail(sd);

                                // Update Stock
                                stock.UpdateProductStock(productId, quantity);
                            }
                            using (var payForm = new frmPayments(totalAmount))
                            {
                                payForm.SaleId = saleId;
                                payForm.TotalDue = totalAmount;

                                var dr = payForm.ShowDialog(this);  // Use ShowDialog, not Show

                                if (dr != DialogResult.OK)
                                {
                                    transaction.Rollback();
                                    MessageBox.Show("Payment cancelled.", "Checkout", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    return;
                                }

                                // Insert payment inside the same transaction
                                var payment = payForm.Payment;
                                payment.SaleId = saleId;

                                
                            }

                            // Commit transaction AFTER payment is recorded
                            transaction.Commit();
                            using (var reportForm = new frmSaleReport())
                            {
                                reportForm.loadReport(saleId);
                                reportForm.ShowDialog(); // Show the form modally
                            }

                            dvgOrders.Rows.Clear();
                            totalAmount = 0;
                            lblTotal.Text = "0.00";
                            cmbCustomer.SelectedIndex = -1;
                            cmbEmployees.SelectedIndex = -1;
                            SaleProducts();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            throw new Exception("Error processing sale: " + ex.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dvgOrders.SelectedRows.Count == 0 && dvgOrders.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select an item to remove", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get the selected row (either from row selection or cell selection)
            DataGridViewRow row;
            if (dvgOrders.SelectedRows.Count > 0)
            {
                row = dvgOrders.SelectedRows[0];
            }
            else
            {
                row = dvgOrders.Rows[dvgOrders.SelectedCells[0].RowIndex];
            }

            // Confirm deletion
            string productName = row.Cells["Product_Name"].Value.ToString();
            DialogResult result = MessageBox.Show(
                $"Are you sure you want to remove {productName} from the cart?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Remove the row
                dvgOrders.Rows.Remove(row);

                // Recalculate total
                CalculateTotal();
            }   
        }

        
        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to close this from ?", "Confirmation Message",
          MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                frmDashboard frmdashboard = new frmDashboard();
                frmdashboard.Show();
                this.Hide();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            // Clear previous controls
            foreach (Control c in tableLayoutPanel1.Controls)
            {
                if (c is UserControll.uscproducts existingUc)
                {
                    existingUc.ProductImage = null;
                    existingUc.Dispose();
                }
            }
            tableLayoutPanel1.Controls.Clear();

            // Search products using DAL
            DataTable dt = product.SearrchProductCard(searchText); // <--- Use your filter

            int row = 0;
            int col = 0;

            foreach (DataRow dr in dt.Rows)
            {
                var uc = new UserControll.uscproducts();

                uc.ProductId = dr.Field<int>("Pro_Id");
                uc.ProductName = dr.Field<string>("ProductName") ?? string.Empty;
                uc.Category = dr.Field<string>("CategoryName") ?? string.Empty;
                uc.ProductStock = dr.Field<int?>("Quantity") ?? 0;
                uc.SalePrice = dr.Field<decimal?>("P_SalePrice") ?? 0m;

                uc.ProductClicked += (productSender, productEventArgs) =>
                {
                    if (productSender is uscproducts clickedProduct)
                    {
                        AddProductToOrder(clickedProduct);
                    }
                };
  
                byte[] imageData = dr["P_Image"] as byte[];
                if (imageData != null && imageData.Length > 0)
                {
                    using (var ms = new System.IO.MemoryStream(imageData))
                    using (var tmp = Image.FromStream(ms))
                    {
                        uc.ProductImage = new Bitmap(tmp);
                    }
                }
                else
                {
                    uc.ProductImage = null;
                }

                uc.Location = new Point(col * uc.Width, row * uc.Height);
                tableLayoutPanel1.Controls.Add(uc);

                col++;
                if (col >= 4)
                {
                    col = 0;
                    row++;
                }
            }
        }

        private void filterProducts()
        {
            List<Products> productfilter = new List<Products>();
             if (categoryId != 0)
            {
                //productfilter = categoriesDAL.GetProductsByCategory();
                productfilter = productfilter.Where(p => p.CategoryId == categoryId).ToList();
            }
            flpCategories.Controls.Clear();
            foreach (var item in productfilter)
            {
                Button btn = new Button();
                btn.Text = item.ProductName;
                btn.Height = 30;
                btn.Width = 100;
               btn.Click += (object s, EventArgs e) =>
                {
                    categoryId = item.CategoryId;
                    flpCategories.Controls.Add(btn);
                };
                flpCategories.Controls.Add(btn);
                flpCategories.AutoScroll = true;
                //flpCategories.Controls.Add(btn);

            }
        }
       //private void LoadCategories()
       // {
       //     foreach (Categories category in categoriesDAL.GetProductsByCategory())
       //     {
       //         Button btn = new Button();

       //         btn.Text = category.CategoryName.ToString();
       //         btn.Tag = category.CategoryId.ToString();
       //         btn.Height = 30;
       //         btn.Click += (object s, EventArgs e) =>
       //         {
       //             categoryId = category.CategoryId;
       //             flpCategories.Controls.Add(btn);
       //         };
               
       //     }
       //     flpCategories.FlowDirection = FlowDirection.TopDown;
       //     flpCategories.AutoScroll = true;

       // }

       

       // private void Categories_Click(object sender, EventArgs e)
       // {

       // }

       // private void flpCategories_Paint(object sender, PaintEventArgs e)
       // {

       // }
    }
}

