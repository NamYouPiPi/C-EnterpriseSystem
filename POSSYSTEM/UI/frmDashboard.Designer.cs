namespace POSSYSTEM.Presentation
{
    partial class frmDashboard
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblname = new System.Windows.Forms.Label();
            this.btnPayment = new System.Windows.Forms.Button();
            this.PicUsers = new System.Windows.Forms.PictureBox();
            this.button2 = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnStock = new System.Windows.Forms.Button();
            this.btnSaleProducts = new System.Windows.Forms.Button();
            this.btnStaff = new System.Windows.Forms.Button();
            this.btnSuppliers = new System.Windows.Forms.Button();
            this.btn_Prodcuts = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PicUsers)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.Controls.Add(this.lblname);
            this.panel1.Controls.Add(this.btnPayment);
            this.panel1.Controls.Add(this.PicUsers);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.btnExit);
            this.panel1.Controls.Add(this.btnStock);
            this.panel1.Controls.Add(this.btnSaleProducts);
            this.panel1.Controls.Add(this.btnStaff);
            this.panel1.Controls.Add(this.btnSuppliers);
            this.panel1.Controls.Add(this.btn_Prodcuts);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(198, 746);
            this.panel1.TabIndex = 0;
            // 
            // lblname
            // 
            this.lblname.AutoSize = true;
            this.lblname.Location = new System.Drawing.Point(6, 149);
            this.lblname.Name = "lblname";
            this.lblname.Size = new System.Drawing.Size(0, 22);
            this.lblname.TabIndex = 18;
            // 
            // btnPayment
            // 
            this.btnPayment.FlatAppearance.BorderSize = 0;
            this.btnPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayment.ForeColor = System.Drawing.Color.Brown;
            this.btnPayment.Image = global::POSSYSTEM.Properties.Resources.payment_method1;
            this.btnPayment.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPayment.Location = new System.Drawing.Point(0, 632);
            this.btnPayment.Name = "btnPayment";
            this.btnPayment.Size = new System.Drawing.Size(220, 50);
            this.btnPayment.TabIndex = 17;
            this.btnPayment.Text = "Payment";
            this.btnPayment.UseVisualStyleBackColor = true;
            this.btnPayment.Click += new System.EventHandler(this.btnPayment_Click);
            // 
            // PicUsers
            // 
            this.PicUsers.Image = global::POSSYSTEM.Properties.Resources.profile;
            this.PicUsers.Location = new System.Drawing.Point(0, 3);
            this.PicUsers.Name = "PicUsers";
            this.PicUsers.Size = new System.Drawing.Size(188, 116);
            this.PicUsers.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PicUsers.TabIndex = 16;
            this.PicUsers.TabStop = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Transparent;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.ForeColor = System.Drawing.Color.Brown;
            this.button2.Image = global::POSSYSTEM.Properties.Resources.monitor;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(4, 548);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(223, 66);
            this.button2.TabIndex = 15;
            this.button2.Text = "Report";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Transparent;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Image = global::POSSYSTEM.Properties.Resources.log_out;
            this.btnExit.Location = new System.Drawing.Point(8, 700);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(180, 46);
            this.btnExit.TabIndex = 14;
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnStock
            // 
            this.btnStock.BackColor = System.Drawing.Color.Transparent;
            this.btnStock.FlatAppearance.BorderSize = 0;
            this.btnStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStock.ForeColor = System.Drawing.Color.Brown;
            this.btnStock.Image = global::POSSYSTEM.Properties.Resources.stock;
            this.btnStock.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStock.Location = new System.Drawing.Point(7, 492);
            this.btnStock.Name = "btnStock";
            this.btnStock.Size = new System.Drawing.Size(223, 50);
            this.btnStock.TabIndex = 1;
            this.btnStock.Text = "Stock";
            this.btnStock.UseVisualStyleBackColor = false;
            this.btnStock.Click += new System.EventHandler(this.btnStock_Click);
            // 
            // btnSaleProducts
            // 
            this.btnSaleProducts.BackColor = System.Drawing.Color.Transparent;
            this.btnSaleProducts.FlatAppearance.BorderSize = 0;
            this.btnSaleProducts.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnSaleProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaleProducts.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaleProducts.ForeColor = System.Drawing.Color.Brown;
            this.btnSaleProducts.Image = global::POSSYSTEM.Properties.Resources.add_to_cart;
            this.btnSaleProducts.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSaleProducts.Location = new System.Drawing.Point(7, 437);
            this.btnSaleProducts.Name = "btnSaleProducts";
            this.btnSaleProducts.Size = new System.Drawing.Size(221, 49);
            this.btnSaleProducts.TabIndex = 0;
            this.btnSaleProducts.Text = "POS";
            this.btnSaleProducts.UseVisualStyleBackColor = false;
            this.btnSaleProducts.Click += new System.EventHandler(this.button7_Click);
            // 
            // btnStaff
            // 
            this.btnStaff.BackColor = System.Drawing.Color.Transparent;
            this.btnStaff.FlatAppearance.BorderSize = 0;
            this.btnStaff.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStaff.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStaff.ForeColor = System.Drawing.Color.Brown;
            this.btnStaff.Image = global::POSSYSTEM.Properties.Resources.icons8_people_40;
            this.btnStaff.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStaff.Location = new System.Drawing.Point(3, 382);
            this.btnStaff.Name = "btnStaff";
            this.btnStaff.Size = new System.Drawing.Size(218, 49);
            this.btnStaff.TabIndex = 0;
            this.btnStaff.Text = "Employee";
            this.btnStaff.UseVisualStyleBackColor = false;
            this.btnStaff.Click += new System.EventHandler(this.btnStaff_Click);
            // 
            // btnSuppliers
            // 
            this.btnSuppliers.BackColor = System.Drawing.Color.Transparent;
            this.btnSuppliers.FlatAppearance.BorderSize = 0;
            this.btnSuppliers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnSuppliers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuppliers.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSuppliers.ForeColor = System.Drawing.Color.Brown;
            this.btnSuppliers.Image = global::POSSYSTEM.Properties.Resources.partnership;
            this.btnSuppliers.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSuppliers.Location = new System.Drawing.Point(8, 310);
            this.btnSuppliers.Name = "btnSuppliers";
            this.btnSuppliers.Size = new System.Drawing.Size(217, 49);
            this.btnSuppliers.TabIndex = 0;
            this.btnSuppliers.Text = "Supplier";
            this.btnSuppliers.UseVisualStyleBackColor = false;
            this.btnSuppliers.Click += new System.EventHandler(this.btnSuppliers_Click);
            // 
            // btn_Prodcuts
            // 
            this.btn_Prodcuts.BackColor = System.Drawing.Color.Transparent;
            this.btn_Prodcuts.FlatAppearance.BorderSize = 0;
            this.btn_Prodcuts.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btn_Prodcuts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Prodcuts.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Prodcuts.ForeColor = System.Drawing.Color.Brown;
            this.btn_Prodcuts.Image = global::POSSYSTEM.Properties.Resources.agile__1_;
            this.btn_Prodcuts.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Prodcuts.Location = new System.Drawing.Point(8, 246);
            this.btn_Prodcuts.Name = "btn_Prodcuts";
            this.btn_Prodcuts.Size = new System.Drawing.Size(219, 49);
            this.btn_Prodcuts.TabIndex = 0;
            this.btn_Prodcuts.Text = "Products";
            this.btn_Prodcuts.UseVisualStyleBackColor = false;
            this.btn_Prodcuts.Click += new System.EventHandler(this.btn_Prodcuts_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Brown;
            this.button1.Image = global::POSSYSTEM.Properties.Resources.house__1_;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(10, 191);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(218, 49);
            this.button1.TabIndex = 0;
            this.button1.Text = "Home";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // mainPanel
            // 
            this.mainPanel.Location = new System.Drawing.Point(194, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(1187, 743);
            this.mainPanel.TabIndex = 1;
            this.mainPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.mainPanel_Paint);
            // 
            // frmDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1385, 746);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDashboard";
            this.Text = "frmDashboard";
            this.Load += new System.EventHandler(this.frmDashboard_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PicUsers)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnSuppliers;
        private System.Windows.Forms.Button btn_Prodcuts;
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Button btnSaleProducts;
        private System.Windows.Forms.Button btnStaff;
        private System.Windows.Forms.Button btnStock;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.PictureBox PicUsers;
        private System.Windows.Forms.Button btnPayment;
        private System.Windows.Forms.Label lblname;
    }
}