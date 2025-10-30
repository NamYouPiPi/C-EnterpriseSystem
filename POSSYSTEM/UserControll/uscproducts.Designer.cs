using System.Drawing;
using System.Globalization;

namespace POSSYSTEM.UserControll
{
    partial class uscproducts
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(uscproducts));
            this.pcProducts = new System.Windows.Forms.PictureBox();
            this.P_Name = new System.Windows.Forms.Label();
            this.P_Stock = new System.Windows.Forms.Label();
            this.p_SalePrice = new System.Windows.Forms.Label();
            this.p_dis = new System.Windows.Forms.Label();
            this.txtucName = new System.Windows.Forms.TextBox();
            this.txtSalePrice = new System.Windows.Forms.TextBox();
            this.txtPStock = new System.Windows.Forms.TextBox();
            this.txtDiscount = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pcProducts)).BeginInit();
            this.SuspendLayout();
            // 
            // pcProducts
            // 
            this.pcProducts.Image = ((System.Drawing.Image)(resources.GetObject("pcProducts.Image")));
            this.pcProducts.Location = new System.Drawing.Point(5, 13);
            this.pcProducts.Margin = new System.Windows.Forms.Padding(4);
            this.pcProducts.Name = "pcProducts";
            this.pcProducts.Size = new System.Drawing.Size(68, 81);
            this.pcProducts.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcProducts.TabIndex = 0;
            this.pcProducts.TabStop = false;
            // 
            // P_Name
            // 
            this.P_Name.AutoSize = true;
            this.P_Name.Location = new System.Drawing.Point(95, 13);
            this.P_Name.Name = "P_Name";
            this.P_Name.Size = new System.Drawing.Size(67, 22);
            this.P_Name.TabIndex = 1;
            this.P_Name.Text = "Name :";
            // 
            // P_Stock
            // 
            this.P_Stock.AutoSize = true;
            this.P_Stock.Location = new System.Drawing.Point(95, 43);
            this.P_Stock.Name = "P_Stock";
            this.P_Stock.Size = new System.Drawing.Size(70, 22);
            this.P_Stock.TabIndex = 1;
            this.P_Stock.Text = "Stock : ";
            this.P_Stock.Click += new System.EventHandler(this.P_Stock_Click);
            // 
            // p_SalePrice
            // 
            this.p_SalePrice.AutoSize = true;
            this.p_SalePrice.Location = new System.Drawing.Point(95, 72);
            this.p_SalePrice.Name = "p_SalePrice";
            this.p_SalePrice.Size = new System.Drawing.Size(68, 22);
            this.p_SalePrice.TabIndex = 1;
            this.p_SalePrice.Text = "Price : ";
            this.p_SalePrice.Click += new System.EventHandler(this.p_SalePrice_Click);
            // 
            // p_dis
            // 
            this.p_dis.AutoSize = true;
            this.p_dis.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.p_dis.Location = new System.Drawing.Point(71, 94);
            this.p_dis.Name = "p_dis";
            this.p_dis.Size = new System.Drawing.Size(92, 22);
            this.p_dis.TabIndex = 1;
            this.p_dis.Text = "Category :";
            // 
            // txtucName
            // 
            this.txtucName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtucName.Font = new System.Drawing.Font("Cambria", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtucName.Location = new System.Drawing.Point(161, 13);
            this.txtucName.Name = "txtucName";
            this.txtucName.ReadOnly = true;
            this.txtucName.Size = new System.Drawing.Size(163, 20);
            this.txtucName.TabIndex = 2;
            // 
            // txtSalePrice
            // 
            this.txtSalePrice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSalePrice.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSalePrice.Location = new System.Drawing.Point(161, 71);
            this.txtSalePrice.Name = "txtSalePrice";
            this.txtSalePrice.ReadOnly = true;
            this.txtSalePrice.Size = new System.Drawing.Size(163, 21);
            this.txtSalePrice.TabIndex = 2;
            // 
            // txtPStock
            // 
            this.txtPStock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPStock.Font = new System.Drawing.Font("Cambria", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPStock.Location = new System.Drawing.Point(161, 42);
            this.txtPStock.Name = "txtPStock";
            this.txtPStock.ReadOnly = true;
            this.txtPStock.Size = new System.Drawing.Size(163, 20);
            this.txtPStock.TabIndex = 2;
            // 
            // txtDiscount
            // 
            this.txtDiscount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDiscount.Font = new System.Drawing.Font("Cambria", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDiscount.Location = new System.Drawing.Point(161, 97);
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.ReadOnly = true;
            this.txtDiscount.Size = new System.Drawing.Size(143, 20);
            this.txtDiscount.TabIndex = 2;
            // 
            // uscproducts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.txtPStock);
            this.Controls.Add(this.txtDiscount);
            this.Controls.Add(this.txtSalePrice);
            this.Controls.Add(this.txtucName);
            this.Controls.Add(this.p_dis);
            this.Controls.Add(this.p_SalePrice);
            this.Controls.Add(this.P_Stock);
            this.Controls.Add(this.P_Name);
            this.Controls.Add(this.pcProducts);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "uscproducts";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Size = new System.Drawing.Size(317, 144);
            this.Load += new System.EventHandler(this.uscproducts_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pcProducts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pcProducts;
        private System.Windows.Forms.Label P_Name;
        private System.Windows.Forms.Label P_Stock;
        private System.Windows.Forms.Label p_SalePrice;
        private System.Windows.Forms.Label p_dis;
        private System.Windows.Forms.TextBox txtucName;
        private System.Windows.Forms.TextBox txtSalePrice;
        private System.Windows.Forms.TextBox txtPStock;
        private System.Windows.Forms.TextBox txtDiscount;

        public decimal SalePrice
        {
            get
            {
                // ប្រើ CultureInfo.InvariantCulture ប្រសិនបើ អ្នកប្រើ dot '.' ជា decimal separator
                if (decimal.TryParse(this.txtSalePrice?.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal salePrice))
                    return salePrice;
                return 0m;
            }
            set
            {
                txtSalePrice.Text = value.ToString("0.00", CultureInfo.InvariantCulture);
            }
        }
        public int ProductId { get; set; }
        public string ProductName
        {
            get => this.txtucName?.Text ?? string.Empty;
            set => txtucName.Text = value;
        }

        public int ProductStock
        {
            get
            {
                if (int.TryParse(this.txtPStock?.Text, out int stock))
                    return stock;
                return 0; 
            }
            set
            {
                txtPStock.Text = value.ToString();
            }

        }
        public string Category
        {
            get
            {
               return this.txtDiscount?.Text ?? string.Empty;
            }
            set
            {
                this.txtDiscount.Text = value;
            }
        }
    
        public Image ProductImage         {
            get => pcProducts?.Image;
            set
            {
             
                pcProducts.Image?.Dispose();
                pcProducts.Image = value;
            }
        }

    }
}
