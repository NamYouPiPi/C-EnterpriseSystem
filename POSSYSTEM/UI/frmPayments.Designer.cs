namespace POSSYSTEM.UI
{
    partial class frmPayments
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
            this.tota = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAmountPaid = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtreturnpay = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.not = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbCurrency = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbPaymentStatus = new System.Windows.Forms.ComboBox();
            this.btnRefunded = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.totalDue = new System.Windows.Forms.Label();
            this.txtDueAmount = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // tota
            // 
            this.tota.AutoSize = true;
            this.tota.Location = new System.Drawing.Point(43, 95);
            this.tota.Name = "tota";
            this.tota.Size = new System.Drawing.Size(99, 22);
            this.tota.TabIndex = 1;
            this.tota.Text = "Total Due :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(220, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(148, 37);
            this.label2.TabIndex = 2;
            this.label2.Text = "Payment ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(23, 146);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(147, 22);
            this.label3.TabIndex = 1;
            this.label3.Text = "Payment Method:";
            // 
            // txtAmountPaid
            // 
            this.txtAmountPaid.Location = new System.Drawing.Point(185, 296);
            this.txtAmountPaid.Name = "txtAmountPaid";
            this.txtAmountPaid.Size = new System.Drawing.Size(269, 30);
            this.txtAmountPaid.TabIndex = 0;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(34, 299);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(123, 22);
            this.label5.TabIndex = 1;
            this.label5.Text = "Amount Paid :";
            // 
            // txtreturnpay
            // 
            this.txtreturnpay.Location = new System.Drawing.Point(185, 347);
            this.txtreturnpay.Name = "txtreturnpay";
            this.txtreturnpay.Size = new System.Drawing.Size(269, 30);
            this.txtreturnpay.TabIndex = 0;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(43, 355);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(114, 22);
            this.label6.TabIndex = 1;
            this.label6.Text = "Return Paid :";
            // 
            // not
            // 
            this.not.Location = new System.Drawing.Point(185, 400);
            this.not.Multiline = true;
            this.not.Name = "not";
            this.not.Size = new System.Drawing.Size(269, 61);
            this.not.TabIndex = 0;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(81, 408);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(82, 22);
            this.label7.TabIndex = 1;
            this.label7.Text = "Remark :";
            // 
            // cmbPaymentMethod
            // 
            this.cmbPaymentMethod.FormattingEnabled = true;
            this.cmbPaymentMethod.Items.AddRange(new object[] {
            "Cash",
            "Card ",
            "PayPal",
            "ABA",
            "AC"});
            this.cmbPaymentMethod.Location = new System.Drawing.Point(185, 138);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Size = new System.Drawing.Size(269, 30);
            this.cmbPaymentMethod.TabIndex = 3;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(77, 193);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(93, 22);
            this.label8.TabIndex = 1;
            this.label8.Text = "Currency :";
            // 
            // cmbCurrency
            // 
            this.cmbCurrency.FormattingEnabled = true;
            this.cmbCurrency.Items.AddRange(new object[] {
            "USD",
            "Reil"});
            this.cmbCurrency.Location = new System.Drawing.Point(185, 185);
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.Size = new System.Drawing.Size(269, 30);
            this.cmbCurrency.TabIndex = 3;
            this.cmbCurrency.SelectedIndexChanged += new System.EventHandler(this.cmbCurrency_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(100, 247);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 22);
            this.label4.TabIndex = 1;
            this.label4.Text = "Status";
            // 
            // cmbPaymentStatus
            // 
            this.cmbPaymentStatus.FormattingEnabled = true;
            this.cmbPaymentStatus.Items.AddRange(new object[] {
            "Pending",
            "Completed",
            "Failed,",
            "Refunded"});
            this.cmbPaymentStatus.Location = new System.Drawing.Point(185, 239);
            this.cmbPaymentStatus.Name = "cmbPaymentStatus";
            this.cmbPaymentStatus.Size = new System.Drawing.Size(269, 30);
            this.cmbPaymentStatus.TabIndex = 3;
            // 
            // btnRefunded
            // 
            this.btnRefunded.BackColor = System.Drawing.Color.Tan;
            this.btnRefunded.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefunded.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnRefunded.Location = new System.Drawing.Point(56, 486);
            this.btnRefunded.Name = "btnRefunded";
            this.btnRefunded.Size = new System.Drawing.Size(141, 54);
            this.btnRefunded.TabIndex = 4;
            this.btnRefunded.Text = "Cancel";
            this.btnRefunded.UseVisualStyleBackColor = false;
            this.btnRefunded.Click += new System.EventHandler(this.btnRefunded_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Chartreuse;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(354, 486);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(141, 54);
            this.button1.TabIndex = 4;
            this.button1.Text = "Completed";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // totalDue
            // 
            this.totalDue.AutoSize = true;
            this.totalDue.Location = new System.Drawing.Point(197, 95);
            this.totalDue.Name = "totalDue";
            this.totalDue.Size = new System.Drawing.Size(0, 22);
            this.totalDue.TabIndex = 5;
            // 
            // txtDueAmount
            // 
            this.txtDueAmount.Location = new System.Drawing.Point(185, 72);
            this.txtDueAmount.Multiline = true;
            this.txtDueAmount.Name = "txtDueAmount";
            this.txtDueAmount.ReadOnly = true;
            this.txtDueAmount.Size = new System.Drawing.Size(269, 45);
            this.txtDueAmount.TabIndex = 6;
            // 
            // frmPayments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(550, 580);
            this.Controls.Add(this.txtDueAmount);
            this.Controls.Add(this.totalDue);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnRefunded);
            this.Controls.Add(this.cmbPaymentStatus);
            this.Controls.Add(this.cmbCurrency);
            this.Controls.Add(this.cmbPaymentMethod);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tota);
            this.Controls.Add(this.not);
            this.Controls.Add(this.txtreturnpay);
            this.Controls.Add(this.txtAmountPaid);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmPayments";
            this.Text = "frmPayments";
            this.Load += new System.EventHandler(this.frmPayments_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label tota;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAmountPaid;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtreturnpay;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox not;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbPaymentMethod;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmbCurrency;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbPaymentStatus;
        private System.Windows.Forms.Button btnRefunded;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label totalDue;
        private System.Windows.Forms.TextBox txtDueAmount;
    }
}