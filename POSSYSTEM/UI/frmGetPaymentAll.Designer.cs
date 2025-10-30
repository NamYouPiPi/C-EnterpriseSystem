namespace POSSYSTEM.UI
{
    partial class frmGetPaymentAll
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.payment = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dvgPayment = new System.Windows.Forms.DataGridView();
            this.saledetail = new System.Windows.Forms.TabPage();
            this.dvgSaleDetail = new System.Windows.Forms.DataGridView();
            this.tabControl1.SuspendLayout();
            this.payment.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dvgPayment)).BeginInit();
            this.saledetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvgSaleDetail)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.payment);
            this.tabControl1.Controls.Add(this.saledetail);
            this.tabControl1.Location = new System.Drawing.Point(5, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1166, 584);
            this.tabControl1.TabIndex = 0;
            // 
            // payment
            // 
            this.payment.Controls.Add(this.panel1);
            this.payment.Controls.Add(this.dvgPayment);
            this.payment.Location = new System.Drawing.Point(4, 31);
            this.payment.Name = "payment";
            this.payment.Padding = new System.Windows.Forms.Padding(3);
            this.payment.Size = new System.Drawing.Size(1158, 549);
            this.payment.TabIndex = 0;
            this.payment.Text = "Payment";
            this.payment.UseVisualStyleBackColor = true;
            this.payment.Click += new System.EventHandler(this.payment_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Cornsilk;
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1152, 82);
            this.panel1.TabIndex = 5;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::POSSYSTEM.Properties.Resources.payment_gateway;
            this.pictureBox1.Location = new System.Drawing.Point(29, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(133, 74);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(413, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(186, 45);
            this.label1.TabIndex = 2;
            this.label1.Text = "Payments";
            // 
            // dvgPayment
            // 
            this.dvgPayment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgPayment.Location = new System.Drawing.Point(-2, 215);
            this.dvgPayment.Name = "dvgPayment";
            this.dvgPayment.RowHeadersWidth = 51;
            this.dvgPayment.RowTemplate.Height = 24;
            this.dvgPayment.Size = new System.Drawing.Size(1158, 329);
            this.dvgPayment.TabIndex = 4;
            // 
            // saledetail
            // 
            this.saledetail.Controls.Add(this.dvgSaleDetail);
            this.saledetail.Location = new System.Drawing.Point(4, 31);
            this.saledetail.Name = "saledetail";
            this.saledetail.Padding = new System.Windows.Forms.Padding(3);
            this.saledetail.Size = new System.Drawing.Size(1158, 549);
            this.saledetail.TabIndex = 1;
            this.saledetail.Text = "SaleDetail";
            this.saledetail.UseVisualStyleBackColor = true;
            this.saledetail.Click += new System.EventHandler(this.saledetail_Click);
            // 
            // dvgSaleDetail
            // 
            this.dvgSaleDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgSaleDetail.Location = new System.Drawing.Point(3, 154);
            this.dvgSaleDetail.Name = "dvgSaleDetail";
            this.dvgSaleDetail.RowHeadersWidth = 51;
            this.dvgSaleDetail.RowTemplate.Height = 24;
            this.dvgSaleDetail.Size = new System.Drawing.Size(1153, 386);
            this.dvgSaleDetail.TabIndex = 0;
            // 
            // frmGetPaymentAll
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1173, 589);
            this.ControlBox = false;
            this.Controls.Add(this.tabControl1);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmGetPaymentAll";
            this.Text = "frmGetPaymentAll";
            this.Load += new System.EventHandler(this.frmGetPaymentAll_Load);
            this.tabControl1.ResumeLayout(false);
            this.payment.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dvgPayment)).EndInit();
            this.saledetail.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dvgSaleDetail)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage payment;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dvgPayment;
        private System.Windows.Forms.TabPage saledetail;
        private System.Windows.Forms.DataGridView dvgSaleDetail;
    }
}