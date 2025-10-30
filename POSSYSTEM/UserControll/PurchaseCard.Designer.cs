namespace POSSYSTEM.UserControll
{
    partial class PurchaseCard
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
       public string ProductName
        {
            get { return txtPname.Text; }
            set { txtPname.Text = value; }
        }
        public decimal Price
        {
            get { return decimal.Parse( txtPrice.Text); }
            set { txtPrice.Text = value.ToString(); }
        }
       
     
        public string Category
        {
            get { return txtCategory.Text; }
            set { txtCategory.Text = value; }
        }
        public int Id
        {
            get; set;
        }


        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtproductName = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.Label();
            this.txtCategory = new System.Windows.Forms.Label();
            this.txtPname = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(10, 19);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 28);
            this.label1.TabIndex = 0;
            this.label1.Text = "Name :";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(10, 47);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 28);
            this.label2.TabIndex = 0;
            this.label2.Text = "Price :";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(4, 75);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 28);
            this.label4.TabIndex = 0;
            this.label4.Text = "Category :";
            // 
            // txtproductName
            // 
            this.txtproductName.AutoSize = true;
            this.txtproductName.Location = new System.Drawing.Point(95, 19);
            this.txtproductName.Name = "txtproductName";
            this.txtproductName.Size = new System.Drawing.Size(0, 22);
            this.txtproductName.TabIndex = 1;
            // 
            // txtPrice
            // 
            this.txtPrice.AutoSize = true;
            this.txtPrice.Location = new System.Drawing.Point(95, 47);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(60, 22);
            this.txtPrice.TabIndex = 2;
            this.txtPrice.Text = "label3";
            // 
            // txtCategory
            // 
            this.txtCategory.AutoSize = true;
            this.txtCategory.Location = new System.Drawing.Point(95, 81);
            this.txtCategory.Name = "txtCategory";
            this.txtCategory.Size = new System.Drawing.Size(60, 22);
            this.txtCategory.TabIndex = 2;
            this.txtCategory.Text = "label3";
            // 
            // txtPname
            // 
            this.txtPname.AutoSize = true;
            this.txtPname.Location = new System.Drawing.Point(101, 19);
            this.txtPname.Name = "txtPname";
            this.txtPname.Size = new System.Drawing.Size(60, 22);
            this.txtPname.TabIndex = 2;
            this.txtPname.Text = "label3";
            // 
            // PurchaseCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.txtCategory);
            this.Controls.Add(this.txtPname);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.txtproductName);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "PurchaseCard";
            this.Size = new System.Drawing.Size(191, 120);
            this.Load += new System.EventHandler(this.PurchaseCard_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label txtproductName;
        private System.Windows.Forms.Label txtPrice;
        private System.Windows.Forms.Label txtCategory;
        private System.Windows.Forms.Label txtPname;
    }
}
