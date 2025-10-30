namespace POSSYSTEM
{
    partial class Purchase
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
            this.label6 = new System.Windows.Forms.Label();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.txtGrandTotal = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.suppliers = new System.Windows.Forms.Label();
            this.cmbEmployee = new System.Windows.Forms.ComboBox();
            this.cmbSuppliers = new System.Windows.Forms.ComboBox();
            this.flpProduct = new System.Windows.Forms.FlowLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.purchaseCard6 = new POSSYSTEM.UserControll.PurchaseCard();
            this.purchaseCard7 = new POSSYSTEM.UserControll.PurchaseCard();
            this.purchaseCard8 = new POSSYSTEM.UserControll.PurchaseCard();
            this.dgvOrder = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.btnAllCategory = new System.Windows.Forms.Button();
            this.flpCategory = new System.Windows.Forms.FlowLayoutPanel();
            this.cmemp = new System.Windows.Forms.ComboBox();
            this.flpProduct.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrder)).BeginInit();
            this.flpCategory.SuspendLayout();
            this.SuspendLayout();
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(1017, 126);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(104, 25);
            this.label6.TabIndex = 31;
            this.label6.Text = "Order Item";
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(1029, 718);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(95, 35);
            this.btnRemove.TabIndex = 30;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(1156, 720);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(92, 33);
            this.btnSave.TabIndex = 29;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(1276, 718);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(88, 34);
            this.btnClose.TabIndex = 28;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(1017, 689);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(115, 25);
            this.label5.TabIndex = 27;
            this.label5.Text = "Grand Total";
            // 
            // txtGrandTotal
            // 
            this.txtGrandTotal.Location = new System.Drawing.Point(1102, 683);
            this.txtGrandTotal.Name = "txtGrandTotal";
            this.txtGrandTotal.Size = new System.Drawing.Size(259, 30);
            this.txtGrandTotal.TabIndex = 26;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(1194, 56);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(109, 25);
            this.label4.TabIndex = 25;
            this.label4.Text = "Employees";
            // 
            // suppliers
            // 
            this.suppliers.AutoSize = true;
            this.suppliers.Location = new System.Drawing.Point(1019, 62);
            this.suppliers.Name = "suppliers";
            this.suppliers.Size = new System.Drawing.Size(90, 25);
            this.suppliers.TabIndex = 24;
            this.suppliers.Text = "suppliers";
            // 
            // cmbEmployee
            // 
            this.cmbEmployee.FormattingEnabled = true;
            this.cmbEmployee.Location = new System.Drawing.Point(1199, 87);
            this.cmbEmployee.Name = "cmbEmployee";
            this.cmbEmployee.Size = new System.Drawing.Size(162, 33);
            this.cmbEmployee.TabIndex = 23;
            // 
            // cmbSuppliers
            // 
            this.cmbSuppliers.FormattingEnabled = true;
            this.cmbSuppliers.Location = new System.Drawing.Point(1017, 87);
            this.cmbSuppliers.Name = "cmbSuppliers";
            this.cmbSuppliers.Size = new System.Drawing.Size(163, 33);
            this.cmbSuppliers.TabIndex = 22;
            // 
            // flpProduct
            // 
            this.flpProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpProduct.Controls.Add(this.tableLayoutPanel2);
            this.flpProduct.Controls.Add(this.tableLayoutPanel3);
            this.flpProduct.Location = new System.Drawing.Point(21, 154);
            this.flpProduct.Name = "flpProduct";
            this.flpProduct.Size = new System.Drawing.Size(954, 599);
            this.flpProduct.TabIndex = 17;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.AutoScroll = true;
            this.tableLayoutPanel2.ColumnCount = 5;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 185F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 185F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 185F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 185F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 208F));
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 4;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(948, 595);
            this.tableLayoutPanel2.TabIndex = 0;
            this.tableLayoutPanel2.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel2_Paint);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 5;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 223F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 251F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 143F));
            this.tableLayoutPanel3.Controls.Add(this.purchaseCard6, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.purchaseCard7, 2, 3);
            this.tableLayoutPanel3.Controls.Add(this.purchaseCard8, 1, 3);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 604);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 8;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 238F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 238F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 177F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 299F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 238F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 238F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(963, 595);
            this.tableLayoutPanel3.TabIndex = 0;
            // 
            // purchaseCard6
            // 
            this.purchaseCard6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.purchaseCard6.Category = "";
            this.purchaseCard6.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.purchaseCard6.Id = 0;
            this.purchaseCard6.Location = new System.Drawing.Point(96, -412);
            this.purchaseCard6.Margin = new System.Windows.Forms.Padding(4);
            this.purchaseCard6.Name = "purchaseCard6";
            this.purchaseCard6.Size = new System.Drawing.Size(8, 8);
            this.purchaseCard6.TabIndex = 0;
            // 
            // purchaseCard7
            // 
            this.purchaseCard7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.purchaseCard7.Category = "";
            this.purchaseCard7.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.purchaseCard7.Id = 0;
            this.purchaseCard7.Location = new System.Drawing.Point(350, 64);
            this.purchaseCard7.Margin = new System.Windows.Forms.Padding(4);
            this.purchaseCard7.Name = "purchaseCard7";
            this.purchaseCard7.Size = new System.Drawing.Size(215, 163);
            this.purchaseCard7.TabIndex = 1;
            // 
            // purchaseCard8
            // 
            this.purchaseCard8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.purchaseCard8.Category = "";
            this.purchaseCard8.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.purchaseCard8.Id = 0;
            this.purchaseCard8.Location = new System.Drawing.Point(96, 64);
            this.purchaseCard8.Margin = new System.Windows.Forms.Padding(4);
            this.purchaseCard8.Name = "purchaseCard8";
            this.purchaseCard8.Size = new System.Drawing.Size(238, 163);
            this.purchaseCard8.TabIndex = 1;
            // 
            // dgvOrder
            // 
            this.dgvOrder.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrder.Location = new System.Drawing.Point(1043, 154);
            this.dgvOrder.Name = "dgvOrder";
            this.dgvOrder.RowHeadersWidth = 51;
            this.dgvOrder.RowTemplate.Height = 24;
            this.dgvOrder.Size = new System.Drawing.Size(392, 523);
            this.dgvOrder.TabIndex = 16;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(547, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 25);
            this.label2.TabIndex = 21;
            this.label2.Text = "Category";
            // 
            // btnAllCategory
            // 
            this.btnAllCategory.Location = new System.Drawing.Point(3, 3);
            this.btnAllCategory.Name = "btnAllCategory";
            this.btnAllCategory.Size = new System.Drawing.Size(90, 45);
            this.btnAllCategory.TabIndex = 17;
            this.btnAllCategory.Text = "All";
            this.btnAllCategory.UseVisualStyleBackColor = true;
            // 
            // flpCategory
            // 
            this.flpCategory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpCategory.Controls.Add(this.btnAllCategory);
            this.flpCategory.Location = new System.Drawing.Point(21, 87);
            this.flpCategory.Name = "flpCategory";
            this.flpCategory.Size = new System.Drawing.Size(954, 61);
            this.flpCategory.TabIndex = 19;
            // 
            // cmemp
            // 
            this.cmemp.FormattingEnabled = true;
            this.cmemp.Location = new System.Drawing.Point(1199, 87);
            this.cmemp.Name = "cmemp";
            this.cmemp.Size = new System.Drawing.Size(162, 24);
            this.cmemp.TabIndex = 23;
            // 
            // Purchase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1467, 812);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtGrandTotal);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.suppliers);
            this.Controls.Add(this.cmbEmployee);
            this.Controls.Add(this.cmbSuppliers);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.flpCategory);
            this.Controls.Add(this.flpProduct);
            this.Controls.Add(this.dgvOrder);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Purchase";
            this.Text = "Purchase";
            this.Load += new System.EventHandler(this.Purchase_Load);
            this.flpProduct.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrder)).EndInit();
            this.flpCategory.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtGrandTotal;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label suppliers;
        private System.Windows.Forms.ComboBox cmbEmployee;
        private System.Windows.Forms.ComboBox cmbSuppliers;
        private System.Windows.Forms.FlowLayoutPanel flpProduct;
        private System.Windows.Forms.DataGridView dgvOrder;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAllCategory;
        private System.Windows.Forms.FlowLayoutPanel flpCategory;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private UserControll.PurchaseCard purchaseCard6;
        private UserControll.PurchaseCard purchaseCard7;
        private UserControll.PurchaseCard purchaseCard8;
        private System.Windows.Forms.ComboBox cmemp;
    }
}