namespace POSSYSTEM.UI
{
    partial class frmStock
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dvgStock = new System.Windows.Forms.DataGridView();
            this.stockId = new System.Windows.Forms.TextBox();
            this.numberQTY = new System.Windows.Forms.NumericUpDown();
            this.numberReorderLevel = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.dtplastUpdate = new System.Windows.Forms.DateTimePicker();
            this.cmbSuppliers = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbProducts = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnAddStock = new System.Windows.Forms.Button();
            this.btnUpdateStock = new System.Windows.Forms.Button();
            this.btnDeleteStock = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.btnLowStock = new System.Windows.Forms.Button();
            this.btnRefreshStock = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dvgStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numberQTY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numberReorderLevel)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dvgStock
            // 
            this.dvgStock.BackgroundColor = System.Drawing.Color.AntiqueWhite;
            this.dvgStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgStock.Location = new System.Drawing.Point(48, 351);
            this.dvgStock.Margin = new System.Windows.Forms.Padding(4);
            this.dvgStock.Name = "dvgStock";
            this.dvgStock.RowHeadersWidth = 51;
            this.dvgStock.RowTemplate.Height = 24;
            this.dvgStock.Size = new System.Drawing.Size(758, 307);
            this.dvgStock.TabIndex = 0;
            this.dvgStock.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dvgStock_CellClick_1);
            // 
            // stockId
            // 
            this.stockId.Location = new System.Drawing.Point(109, 143);
            this.stockId.Margin = new System.Windows.Forms.Padding(4);
            this.stockId.Name = "stockId";
            this.stockId.ReadOnly = true;
            this.stockId.Size = new System.Drawing.Size(140, 30);
            this.stockId.TabIndex = 1;
            // 
            // numberQTY
            // 
            this.numberQTY.Location = new System.Drawing.Point(726, 201);
            this.numberQTY.Name = "numberQTY";
            this.numberQTY.Size = new System.Drawing.Size(149, 30);
            this.numberQTY.TabIndex = 2;
            // 
            // numberReorderLevel
            // 
            this.numberReorderLevel.Location = new System.Drawing.Point(726, 143);
            this.numberReorderLevel.Name = "numberReorderLevel";
            this.numberReorderLevel.Size = new System.Drawing.Size(149, 30);
            this.numberReorderLevel.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 151);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 22);
            this.label1.TabIndex = 3;
            this.label1.Text = "StockId :";
            // 
            // dtplastUpdate
            // 
            this.dtplastUpdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtplastUpdate.Location = new System.Drawing.Point(100, 196);
            this.dtplastUpdate.Name = "dtplastUpdate";
            this.dtplastUpdate.Size = new System.Drawing.Size(149, 30);
            this.dtplastUpdate.TabIndex = 4;
            // 
            // cmbSuppliers
            // 
            this.cmbSuppliers.FormattingEnabled = true;
            this.cmbSuppliers.Location = new System.Drawing.Point(428, 143);
            this.cmbSuppliers.Name = "cmbSuppliers";
            this.cmbSuppliers.Size = new System.Drawing.Size(154, 30);
            this.cmbSuppliers.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(605, 203);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 22);
            this.label2.TabIndex = 3;
            this.label2.Text = "Quantity :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(265, 145);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(140, 22);
            this.label3.TabIndex = 3;
            this.label3.Text = "Supplier Name :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(265, 201);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(133, 22);
            this.label4.TabIndex = 3;
            this.label4.Text = "Product Name :";
            // 
            // cmbProducts
            // 
            this.cmbProducts.FormattingEnabled = true;
            this.cmbProducts.Location = new System.Drawing.Point(428, 198);
            this.cmbProducts.Name = "cmbProducts";
            this.cmbProducts.Size = new System.Drawing.Size(154, 30);
            this.cmbProducts.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(604, 153);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(103, 19);
            this.label5.TabIndex = 3;
            this.label5.Text = "ReorderLevel";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(19, 201);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(64, 22);
            this.label6.TabIndex = 3;
            this.label6.Text = "create:";
            // 
            // btnAddStock
            // 
            this.btnAddStock.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.btnAddStock.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddStock.Location = new System.Drawing.Point(48, 307);
            this.btnAddStock.Name = "btnAddStock";
            this.btnAddStock.Size = new System.Drawing.Size(105, 37);
            this.btnAddStock.TabIndex = 6;
            this.btnAddStock.Text = "Add New";
            this.btnAddStock.UseVisualStyleBackColor = false;
            this.btnAddStock.Click += new System.EventHandler(this.btnAddStock_Click);
            // 
            // btnUpdateStock
            // 
            this.btnUpdateStock.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btnUpdateStock.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateStock.Location = new System.Drawing.Point(172, 307);
            this.btnUpdateStock.Name = "btnUpdateStock";
            this.btnUpdateStock.Size = new System.Drawing.Size(101, 37);
            this.btnUpdateStock.TabIndex = 6;
            this.btnUpdateStock.Text = "update";
            this.btnUpdateStock.UseVisualStyleBackColor = false;
            this.btnUpdateStock.Click += new System.EventHandler(this.btnUpdateStock_Click);
            // 
            // btnDeleteStock
            // 
            this.btnDeleteStock.BackColor = System.Drawing.Color.Coral;
            this.btnDeleteStock.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteStock.Location = new System.Drawing.Point(300, 307);
            this.btnDeleteStock.Name = "btnDeleteStock";
            this.btnDeleteStock.Size = new System.Drawing.Size(98, 37);
            this.btnDeleteStock.TabIndex = 6;
            this.btnDeleteStock.Text = "Delete";
            this.btnDeleteStock.UseVisualStyleBackColor = false;
            this.btnDeleteStock.Click += new System.EventHandler(this.btnDeleteStock_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.Cornsilk;
            this.button4.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(404, 307);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(134, 38);
            this.button4.TabIndex = 6;
            this.button4.Text = "ReorderLavel";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(269, 19);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(330, 42);
            this.label8.TabIndex = 3;
            this.label8.Text = "Stock Management ";
            // 
            // btnLowStock
            // 
            this.btnLowStock.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnLowStock.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLowStock.Location = new System.Drawing.Point(544, 305);
            this.btnLowStock.Name = "btnLowStock";
            this.btnLowStock.Size = new System.Drawing.Size(117, 42);
            this.btnLowStock.TabIndex = 6;
            this.btnLowStock.Text = "LowStock";
            this.btnLowStock.UseVisualStyleBackColor = false;
            this.btnLowStock.Click += new System.EventHandler(this.btnLowStock_Click);
            // 
            // btnRefreshStock
            // 
            this.btnRefreshStock.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnRefreshStock.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshStock.Location = new System.Drawing.Point(678, 306);
            this.btnRefreshStock.Name = "btnRefreshStock";
            this.btnRefreshStock.Size = new System.Drawing.Size(101, 39);
            this.btnRefreshStock.TabIndex = 6;
            this.btnRefreshStock.Text = "Refresh";
            this.btnRefreshStock.UseVisualStyleBackColor = false;
            this.btnRefreshStock.Click += new System.EventHandler(this.btnRefreshStock_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Thistle;
            this.panel1.Controls.Add(this.label8);
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(894, 95);
            this.panel1.TabIndex = 7;
            // 
            // frmStock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(893, 688);
            this.ControlBox = false;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.btnLowStock);
            this.Controls.Add(this.btnDeleteStock);
            this.Controls.Add(this.btnUpdateStock);
            this.Controls.Add(this.btnRefreshStock);
            this.Controls.Add(this.btnAddStock);
            this.Controls.Add(this.cmbProducts);
            this.Controls.Add(this.cmbSuppliers);
            this.Controls.Add(this.dtplastUpdate);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numberReorderLevel);
            this.Controls.Add(this.numberQTY);
            this.Controls.Add(this.stockId);
            this.Controls.Add(this.dvgStock);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmStock";
            this.Text = "frmStock";
            this.Load += new System.EventHandler(this.frmStock_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dvgStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numberQTY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numberReorderLevel)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dvgStock;
        private System.Windows.Forms.TextBox stockId;
        private System.Windows.Forms.NumericUpDown numberQTY;
        private System.Windows.Forms.NumericUpDown numberReorderLevel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtplastUpdate;
        private System.Windows.Forms.ComboBox cmbSuppliers;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbProducts;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnAddStock;
        private System.Windows.Forms.Button btnUpdateStock;
        private System.Windows.Forms.Button btnDeleteStock;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnLowStock;
        private System.Windows.Forms.Button btnRefreshStock;
        private System.Windows.Forms.Panel panel1;
    }
}