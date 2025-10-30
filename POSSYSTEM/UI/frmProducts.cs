using POSSYSTEM.BLL;
using POSSYSTEM.DAL;
using POSSYSTEM.Data;
using POSSYSTEM.DataAccess;
using POSSYSTEM.UserControll;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace POSSYSTEM.Presentation
{
    public partial class frmProducts : Form
    {
       ProductDAL ProDAL = new ProductDAL();
       CategoriesDAL CategoriesBLL = new CategoriesDAL();
        public frmProducts()
        {
            InitializeComponent();
        }

        // start product operation 
        //public void SetUpDateGridView()
        //{
        //    dvgProducts.AutoGenerateColumns = false;
        //    //dvgProducts.SelectionMode = DataGridViewSelectionMode.FullColumnSelect;
        //    dvgProducts.MultiSelect = false;
        //    dvgProducts.ReadOnly = true;

        //    dvgProducts.Columns.Clear();

        //    //dvgProducts.Colunms.Add(new Dat)
        //    dvgProducts.Columns.Add(new DataGridViewTextBoxColumn
        //    {
        //        Name = "Pro_Id",
        //        HeaderText = "Product ID",
        //        DataPropertyName = "Pro_Id",
        //        Width = 100
        //    });
        //    dvgProducts.Columns.Add(new DataGridViewTextBoxColumn
        //    {
        //        Name = "P_Name",
        //        HeaderText = "Name",
        //        DataPropertyName = "P_Name",
        //        Width = 120
        //    });

        //    dvgProducts.Columns.Add(new DataGridViewTextBoxColumn
        //    {
        //        Name = "C_Id",
        //        HeaderText = "Category",
        //        DataPropertyName = "C_Id",
        //        Width = 120
        //    });
        //    dvgProducts.Columns.Add(new DataGridViewTextBoxColumn
        //    {
        //        Name = "P_Unit",
        //        HeaderText = "Unit",
        //        DataPropertyName = "P_Unit",
        //        Width = 120
        //    });




        //    dvgProducts.Columns.Add(new DataGridViewTextBoxColumn
        //    {
        //        Name = "P_SalePrice",
        //        HeaderText = "SalePrice",
        //        DataPropertyName = "P_SalePrice",
        //        Width = 120
        //    });


        //    dvgProducts.Columns.Add(new DataGridViewTextBoxColumn
        //    {
        //        Name = "P_CostPrice",
        //        HeaderText = "CostPrice",
        //        DataPropertyName = "P_CostPrice",
        //        Width = 120

        //    });

        //    dvgProducts.Columns.Add(new DataGridViewTextBoxColumn
        //    {
        //        Name = "Quantity",
        //        HeaderText = "Quantity",
        //        DataPropertyName = "Quantity",
        //        Width = 120
        //    });


        //    dvgProducts.Columns.Add(new DataGridViewTextBoxColumn
        //    {
        //        Name = "ReorderLevel",
        //        HeaderText = "ReorderLevel",
        //        DataPropertyName = "ReorderLevel",
        //        Width = 120

        //    });


        //    dvgProducts.Columns.Add(new DataGridViewTextBoxColumn
        //    {
        //        Name = "P_Image",
        //        HeaderText = "Image",
        //        DataPropertyName = "P_Image",
        //        Width = 120
        //    });


        //    dvgProducts.Columns.Add(new DataGridViewTextBoxColumn
        //    {
        //        Name = "IsActive",
        //        HeaderText = "Status",
        //        DataPropertyName = "IsActive",
        //        Width = 120
        //    });
        public void SetUpDateGridView()
        {
            dvgProducts.AutoGenerateColumns = false;
            dvgProducts.MultiSelect = false;
            dvgProducts.ReadOnly = true;
            dvgProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dvgProducts.AllowUserToAddRows = false;
            dvgProducts.AllowUserToResizeRows = false;
            dvgProducts.RowHeadersVisible = false;

            dvgProducts.Columns.Clear();

            // 🧱 Define Columns
            dvgProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Pro_Id",
                HeaderText = "ID",
                DataPropertyName = "Pro_Id",
                Width = 100
            });

            dvgProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "P_Name",
                HeaderText = "Name",
                DataPropertyName = "P_Name",
                Width = 150
            });

            dvgProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "C_Id",
                HeaderText = "Category",
                DataPropertyName = "C_Id",
                Width = 120
            });

            dvgProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "P_Unit",
                HeaderText = "Unit",
                DataPropertyName = "P_Unit",
                Width = 100
            });

            dvgProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "P_SalePrice",
                HeaderText = "Sale Price",
                DataPropertyName = "P_SalePrice",
                Width = 120
            });

            dvgProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "P_CostPrice",
                HeaderText = "Cost Price",
                DataPropertyName = "P_CostPrice",
                Width = 120
            });

            dvgProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Quantity",
                HeaderText = "Quantity",
                DataPropertyName = "Quantity",
                Width = 100
            });

            dvgProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ReorderLevel",
                HeaderText = "Reorder Level",
                DataPropertyName = "ReorderLevel",
                Width = 130
            });

            dvgProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "P_Image",
                HeaderText = "Image",
                DataPropertyName = "P_Image",
                Width = 120
            });

            dvgProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IsActive",
                HeaderText = "Status",
                DataPropertyName = "IsActive",
                Width = 100
            });

            // 🎨 ====== STYLING SECTION ======

            // Header Style
            dvgProducts.EnableHeadersVisualStyles = false;
            dvgProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 152, 219); // Blue header
            dvgProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dvgProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dvgProducts.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dvgProducts.ColumnHeadersHeight = 35;

            // Default Row Style
            dvgProducts.DefaultCellStyle.BackColor = Color.White;
            dvgProducts.DefaultCellStyle.ForeColor = Color.Black;
            dvgProducts.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            dvgProducts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(46, 204, 113); // Green when selected
            dvgProducts.DefaultCellStyle.SelectionForeColor = Color.White;
            dvgProducts.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Alternating row color for readability
            dvgProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);

            // Grid & Border style
            dvgProducts.GridColor = Color.LightGray;
            dvgProducts.BorderStyle = BorderStyle.None;
            dvgProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dvgProducts.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // Row height
            dvgProducts.RowTemplate.Height = 30;
        }


           





        
        private void frmProducts_Load(object sender, EventArgs e)
        {
            this.LoadAllProducts();
            this.loadAllCategory();
            DataTable dt = CategoriesBLL.GetAllCategories();
            cmbCate.DataSource = dt;
            cmbCate.DisplayMember = "C_Name"; // What user sees
            cmbCate.ValueMember = "C_Id";
            cmbCate.SelectedIndex = -1;  
            cbmIsactive.DisplayMember = "Text";
            cbmIsactive.ValueMember = "Value";


            cbmIsactive.Items.Add(new { Text = "Active", Value = 1 });
            cbmIsactive.Items.Add(new { Text = "Inactive", Value = 0 });
            cbmIsactive.SelectedIndex = 0;

            DataTable dtd = CategoriesBLL.GetAllCategories();
            this.cmbfilterByCategory.Items.Insert(0, string.Empty);
            this.cmbfilterByCategory.SelectedIndexChanged += new System.EventHandler(this.cmbfilterByCategory_SelectedIndexChanged);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            cmbfilterByCategory.DataSource = dtd;
            cmbfilterByCategory.DisplayMember = "C_Name"; // What user sees
            cmbfilterByCategory.ValueMember = "C_Id";
            cmbfilterByCategory.SelectedIndex = -1;
            SetUpDateGridView();
            this.dvgProducts.DataSource = null;
            this.dvgProducts.DataSource = ProDAL.FilterByCategory(Convert.ToInt32(cmbfilterByCategory.SelectedValue));
            this.dvgProducts.Refresh();
        }

        private void LoadAllProducts()
        {
            this.dvgProducts.DataSource = null;
            this.dvgProducts.DataSource = ProDAL.GetAllProducts();
            this.dvgProducts.Refresh();
        }


        private void btneditp_Click(object sender, EventArgs e)
        {
            if (dvgProducts.SelectedRows.Count == 0 && dvgProducts.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select an item to update", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult result = MessageBox.Show("Are you sure you want to update this Products ?",
                                                  "Confirm Update",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
               if( ProDAL.UpdatedProduct (GetValuesFromTextBox (true))>0)
                {
                    MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.LoadAllProducts();
                    this.ClearTextProduct();
                }
                else
                {
                    MessageBox.Show("Update failed! Please check again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
       public Products GetValuesFromTextBox (Boolean id)
        {

        Products p = new Products();
            int categoryId = Convert.ToInt32(cmbCate.SelectedValue);
            if (id) p.ProductId =Convert.ToInt32(this.txtPId.Text);
            p.ProductName = this.txtPName.Text;
            p.CategoryId = categoryId;
            p.ImageProduct = this.picProduct?? null;
            p.ProductUnit = this.txtPunit.Text;
            p.CostPrice = Convert.ToDecimal(this.txtSalePrice.Text);
            p.SalePrice = Convert.ToDecimal(this.txtSalePrie.Text);

            if (cbmIsactive.SelectedValue != null)
            {
                p.Status = (bool)cbmIsactive.SelectedValue;
            }
            else
            {
                p.Status = false; // or set a default value
            }
            p.Status = Convert.ToBoolean(cbmIsactive.SelectedValue);
            return p;

        }

       private void ClearTextProduct()
        {
            this.txtPId.Clear();
            this.txtPName.Clear();
            this.cmbCate.SelectedIndex = -1; // Reset selection instead
            this.txtSalePrice.Clear();
            this.ProImage.Image = null;
            this.txtPunit.Clear ();
            this.txtSalePrie.Clear ();
            this.txtSalePrice.Clear ();
            this.cbmIsactive.SelectedIndex = -1; // Reset selection instead

        }

        private void btnpAdd_Click(object sender, EventArgs e)
        {
            //this.ProDAL
            DialogResult result = MessageBox.Show($"Are you sure you want to update  ?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                ProDAL.AddProduct(GetValuesFromTextBox(false));
                MessageBox.Show("add product success", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.LoadAllProducts();
                this.ClearTextProduct();


            }
        }
        // end of product operation 


        //category operation 

        private void tabPage1_Click(object sender, EventArgs e)
        {
            this.loadAllCategory();
            this.txtId.Enabled = true;
            this.txtId.ReadOnly = true;
        }


        private void loadAllCategory()
        {
            this.dvgCategory.DataSource = null;
            this.dvgCategory.DataSource = CategoriesBLL.GetAllCategories();
            this.dvgCategory.Refresh();

         

        }
        // 
        private void clearTextCategory()
        {
            this.txtId.Clear();
            this.txtc_name.Clear();

        }
        private void txtInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtc_name.Text))
            {
                MessageBox.Show("Please enter a category name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2️⃣ Create category object
                var c = new Categories()
                {
                    CategoryName = txtc_name.Text.Trim(),
                    //DateTime.Now.Date
                };

                // 3️⃣ Call BLL or DAL (depending on your architecture)
                int result = CategoriesBLL.InsertCategory(c); // Make sure this returns an int or bool

                // 4️⃣ Check if insert succeeded
                if (result > 0)
                {
                    MessageBox.Show("Category added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadAllCategory();
                    clearTextCategory();
                }
                else
                {
                    MessageBox.Show("Failed to add category. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Please select a category to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this category?",
                                                  "Confirm Delete",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int categoryId = Convert.ToInt32(txtId.Text);

                //CategoriesDAL dal = new CategoriesDAL();
                int rowsAffected = CategoriesBLL.DeleteCategory(categoryId);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Category deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clearTextCategory();
                    loadAllCategory(); // reload your DataGridView
                }
                else
                {
                    MessageBox.Show("Delete failed. Please check again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


     

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void dvgCategory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > 0)
            {
                var row = dvgCategory.Rows[e.RowIndex];
                txtId.Text = row.Cells[0].Value.ToString();
                txtc_name.Text = row.Cells[1].Value.ToString();

            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Step 1: Validate input
            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtc_name.Text))
            {
                MessageBox.Show("Please select a category and enter a valid name.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Step 2: Confirm update
            DialogResult result = MessageBox.Show("Are you sure you want to update this category?",
                                                  "Confirm Update",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Step 3: Create category object
                Categories cate = new Categories();
                cate.CategoryId = Convert.ToInt32(txtId.Text);
                cate.CategoryName = txtc_name.Text.Trim();

                // Step 4: Call DAL
                CategoriesDAL dal = new CategoriesDAL();
                int rowsAffected = dal.UpdateCategory(cate);

                // Step 5: Feedback
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Category updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clearTextCategory();
                    loadAllCategory();
                }
                else
                {
                    MessageBox.Show("Update failed! Please check again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void cmbCate_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        byte[] picProduct = null;
        private void btnPBrowse_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    FileStream fs = new FileStream(openFileDialog1.FileName, FileMode.Open, FileAccess.Read);
                    BinaryReader br = new BinaryReader(fs);
                    picProduct = br.ReadBytes(Convert.ToInt32(br.BaseStream.Length));
                    MemoryStream ms = new MemoryStream(picProduct);
                    Image image = Image.FromStream(ms);
                    ProImage.Image = image;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dvgProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dvgProducts.Rows[e.RowIndex];
                this.txtPId.Text = row.Cells[0].Value?.ToString()?? null;
                this.txtPName.Text = row.Cells[1].Value.ToString()??null;
                int cateId = Convert.ToInt32(row.Cells[2]?.Value??null);
                cmbCate.SelectedValue = cateId;
                this.txtPunit.Text = row.Cells[3].Value?.ToString() ?? null;
                this.txtSalePrice.Text = row.Cells[4].Value?.ToString() ?? null;
                this.txtSalePrie.Text = row.Cells[5].Value?.ToString() ?? null;
                this.cbmIsactive.SelectedValue = Convert.ToBoolean(row.Cells["IsActive"]?.Value ?? null);
                if (row.Cells["P_Image"].Value != DBNull.Value)
                {
                    byte[] imageData = (byte[])row.Cells["P_Image"].Value;
                    using (var ms = new MemoryStream(imageData))
                    {
                        ProImage.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    ProImage.Image = null;
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.ClearTextProduct();
            this.LoadAllProducts();

        }

        private void btnDel_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Are you sure you want to delete this Products ?",
                                                 "Confirm Delete",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {

                int PId = Convert.ToInt32(txtPId.Text);
                if (dvgProducts.SelectedRows.Count == 0 && dvgProducts.SelectedCells.Count == 0)
                {
                    MessageBox.Show("Please select an item to remove", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //CategoriesDAL dal = new CategoriesDAL();
                ProductDAL dal = new ProductDAL();
                int rowsAffected = dal.DeletedProduct(PId);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Product deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.ClearTextProduct();
                    this.LoadAllProducts();
                }
                else
                {
                    MessageBox.Show("Delete failed. Please check again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cmbfilterByCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbfilterByCategory.SelectedValue != null && int.TryParse(cmbfilterByCategory.SelectedValue.ToString(), out int categoryId))
            {
                dvgProducts.DataSource = ProDAL.FilterByCategory(categoryId);
            }
            else if(cmbfilterByCategory.SelectedIndex == -1)
            {
                dvgProducts.DataSource = ProDAL.GetAllProducts();
            }
            else
            {
                dvgProducts.DataSource = ProDAL.GetAllProducts();
            }
            dvgProducts.Refresh();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                dvgProducts.DataSource = ProDAL.SearchProductByName(searchText);
            }
            else
            {
                dvgProducts.DataSource = ProDAL.GetAllProducts();
            }
            dvgProducts.Refresh();
        }

        private void btnReorderLevel_Click(object sender, EventArgs e)
        {
            this.dvgProducts.DataSource = null;
            this.dvgProducts.DataSource = ProDAL.Reorderlevelproduct();
            this.dvgProducts.Refresh(); 

        }

        private void tabPage2_DragDrop(object sender, DragEventArgs e)
        {

        }

        private void tabPage2_Validated(object sender, EventArgs e)
        {

        }

        private void btnGetLowStock_Click(object sender, EventArgs e)
        {
            StockDAL stockDAL = new StockDAL();
            this.dvgProducts.DataSource = null;
            this.dvgProducts.DataSource = stockDAL.GetProductLowStock();
            this.dvgProducts.Refresh();

        }

        private void dvgProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
