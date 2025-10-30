namespace POSSYSTEM.UI
{
    partial class frmReport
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
            this.reportStock = new System.Windows.Forms.TabPage();
            this.btnReportStock = new System.Windows.Forms.Button();
            this.reportviewStock = new Microsoft.Reporting.WinForms.ReportViewer();
            this.reportEmployees = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.rvstaff = new Microsoft.Reporting.WinForms.ReportViewer();
            this.customers = new System.Windows.Forms.TabPage();
            this.button2 = new System.Windows.Forms.Button();
            this.reportViewercustomers = new Microsoft.Reporting.WinForms.ReportViewer();
            this.ReportSale = new System.Windows.Forms.TabPage();
            this.dtpEndate = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.btnGetreport = new System.Windows.Forms.Button();
            this.btnSaleToday = new System.Windows.Forms.Button();
            this.reportViewerSale = new Microsoft.Reporting.WinForms.ReportViewer();
            this.payment = new System.Windows.Forms.TabPage();
            this.button3 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.reportViewerpayment = new Microsoft.Reporting.WinForms.ReportViewer();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.reportStock.SuspendLayout();
            this.reportEmployees.SuspendLayout();
            this.customers.SuspendLayout();
            this.ReportSale.SuspendLayout();
            this.payment.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.reportStock);
            this.tabControl1.Controls.Add(this.reportEmployees);
            this.tabControl1.Controls.Add(this.customers);
            this.tabControl1.Controls.Add(this.ReportSale);
            this.tabControl1.Controls.Add(this.payment);
            this.tabControl1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(2, 1);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1140, 702);
            this.tabControl1.TabIndex = 0;
            // 
            // reportStock
            // 
            this.reportStock.Controls.Add(this.btnReportStock);
            this.reportStock.Controls.Add(this.reportviewStock);
            this.reportStock.Location = new System.Drawing.Point(4, 35);
            this.reportStock.Name = "reportStock";
            this.reportStock.Padding = new System.Windows.Forms.Padding(3);
            this.reportStock.Size = new System.Drawing.Size(1132, 663);
            this.reportStock.TabIndex = 0;
            this.reportStock.Text = "Stock";
            this.reportStock.UseVisualStyleBackColor = true;
            // 
            // btnReportStock
            // 
            this.btnReportStock.BackColor = System.Drawing.Color.Yellow;
            this.btnReportStock.FlatAppearance.BorderSize = 0;
            this.btnReportStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReportStock.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReportStock.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnReportStock.Location = new System.Drawing.Point(6, 6);
            this.btnReportStock.Name = "btnReportStock";
            this.btnReportStock.Size = new System.Drawing.Size(153, 50);
            this.btnReportStock.TabIndex = 1;
            this.btnReportStock.Text = "Get Stock";
            this.btnReportStock.UseVisualStyleBackColor = false;
            this.btnReportStock.Click += new System.EventHandler(this.btnReportStock_Click);
            // 
            // reportviewStock
            // 
            this.reportviewStock.AutoScroll = true;
            this.reportviewStock.LocalReport.ReportEmbeddedResource = "POSSYSTEM.Report.RDLC.ReportStock.rdlc";
            this.reportviewStock.Location = new System.Drawing.Point(0, 62);
            this.reportviewStock.Name = "reportviewStock";
            this.reportviewStock.ServerReport.BearerToken = null;
            this.reportviewStock.Size = new System.Drawing.Size(1129, 603);
            this.reportviewStock.TabIndex = 0;
            // 
            // reportEmployees
            // 
            this.reportEmployees.Controls.Add(this.button1);
            this.reportEmployees.Controls.Add(this.rvstaff);
            this.reportEmployees.Location = new System.Drawing.Point(4, 35);
            this.reportEmployees.Name = "reportEmployees";
            this.reportEmployees.Padding = new System.Windows.Forms.Padding(3);
            this.reportEmployees.Size = new System.Drawing.Size(1132, 663);
            this.reportEmployees.TabIndex = 1;
            this.reportEmployees.Text = "Employees";
            this.reportEmployees.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Wheat;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(5, 6);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(225, 56);
            this.button1.TabIndex = 1;
            this.button1.Text = "GetReportEmployees";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // rvstaff
            // 
            this.rvstaff.LocalReport.ReportEmbeddedResource = "POSSYSTEM.Report.RDLC.ReportEmployee.rdlc";
            this.rvstaff.Location = new System.Drawing.Point(5, 68);
            this.rvstaff.Name = "rvstaff";
            this.rvstaff.ServerReport.BearerToken = null;
            this.rvstaff.Size = new System.Drawing.Size(1127, 605);
            this.rvstaff.TabIndex = 0;
            // 
            // customers
            // 
            this.customers.Controls.Add(this.button2);
            this.customers.Controls.Add(this.reportViewercustomers);
            this.customers.Location = new System.Drawing.Point(4, 35);
            this.customers.Name = "customers";
            this.customers.Size = new System.Drawing.Size(1132, 663);
            this.customers.TabIndex = 2;
            this.customers.Text = "Customer";
            this.customers.UseVisualStyleBackColor = true;
            this.customers.Click += new System.EventHandler(this.customers_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Thistle;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.button2.Location = new System.Drawing.Point(3, 3);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(214, 58);
            this.button2.TabIndex = 1;
            this.button2.Text = "Get Customers";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // reportViewercustomers
            // 
            this.reportViewercustomers.LocalReport.ReportEmbeddedResource = "POSSYSTEM.Report.RDLC.Reportcustomer.rdlc";
            this.reportViewercustomers.Location = new System.Drawing.Point(6, 70);
            this.reportViewercustomers.Name = "reportViewercustomers";
            this.reportViewercustomers.ServerReport.BearerToken = null;
            this.reportViewercustomers.Size = new System.Drawing.Size(1123, 589);
            this.reportViewercustomers.TabIndex = 0;
            // 
            // ReportSale
            // 
            this.ReportSale.BackColor = System.Drawing.Color.Transparent;
            this.ReportSale.Controls.Add(this.btnRefresh);
            this.ReportSale.Controls.Add(this.dtpEndate);
            this.ReportSale.Controls.Add(this.label5);
            this.ReportSale.Controls.Add(this.dtpStartDate);
            this.ReportSale.Controls.Add(this.label6);
            this.ReportSale.Controls.Add(this.btnGetreport);
            this.ReportSale.Controls.Add(this.btnSaleToday);
            this.ReportSale.Controls.Add(this.reportViewerSale);
            this.ReportSale.Location = new System.Drawing.Point(4, 35);
            this.ReportSale.Name = "ReportSale";
            this.ReportSale.Size = new System.Drawing.Size(1132, 663);
            this.ReportSale.TabIndex = 3;
            this.ReportSale.Text = "Sale";
            this.ReportSale.Click += new System.EventHandler(this.ReportSale_Click);
            // 
            // dtpEndate
            // 
            this.dtpEndate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndate.Location = new System.Drawing.Point(630, 24);
            this.dtpEndate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtpEndate.Name = "dtpEndate";
            this.dtpEndate.Size = new System.Drawing.Size(165, 34);
            this.dtpEndate.TabIndex = 23;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(514, 30);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(109, 26);
            this.label5.TabIndex = 21;
            this.label5.Text = "End Date :";
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(314, 26);
            this.dtpStartDate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(165, 34);
            this.dtpStartDate.TabIndex = 24;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(198, 32);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(109, 26);
            this.label6.TabIndex = 22;
            this.label6.Text = "StartDate :";
            // 
            // btnGetreport
            // 
            this.btnGetreport.BackColor = System.Drawing.Color.Yellow;
            this.btnGetreport.FlatAppearance.BorderSize = 0;
            this.btnGetreport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetreport.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGetreport.Location = new System.Drawing.Point(837, 18);
            this.btnGetreport.Margin = new System.Windows.Forms.Padding(4);
            this.btnGetreport.Name = "btnGetreport";
            this.btnGetreport.Size = new System.Drawing.Size(112, 42);
            this.btnGetreport.TabIndex = 20;
            this.btnGetreport.Text = "Generate";
            this.btnGetreport.UseVisualStyleBackColor = false;
            this.btnGetreport.Click += new System.EventHandler(this.btnGetreport_Click);
            // 
            // btnSaleToday
            // 
            this.btnSaleToday.BackColor = System.Drawing.Color.Turquoise;
            this.btnSaleToday.FlatAppearance.BorderSize = 0;
            this.btnSaleToday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaleToday.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaleToday.Location = new System.Drawing.Point(17, 19);
            this.btnSaleToday.Name = "btnSaleToday";
            this.btnSaleToday.Size = new System.Drawing.Size(136, 41);
            this.btnSaleToday.TabIndex = 1;
            this.btnSaleToday.Text = "SaleToday";
            this.btnSaleToday.UseVisualStyleBackColor = false;
            this.btnSaleToday.Click += new System.EventHandler(this.btnSaleToday_Click);
            // 
            // reportViewerSale
            // 
            this.reportViewerSale.LocalReport.ReportEmbeddedResource = "POSSYSTEM.Report.RDLC.SaleReportRangDay.rdlc";
            this.reportViewerSale.Location = new System.Drawing.Point(3, 68);
            this.reportViewerSale.Name = "reportViewerSale";
            this.reportViewerSale.ServerReport.BearerToken = null;
            this.reportViewerSale.Size = new System.Drawing.Size(1126, 600);
            this.reportViewerSale.TabIndex = 0;
            // 
            // payment
            // 
            this.payment.Controls.Add(this.button3);
            this.payment.Controls.Add(this.label2);
            this.payment.Controls.Add(this.label1);
            this.payment.Controls.Add(this.dtpStart);
            this.payment.Controls.Add(this.dtpEnd);
            this.payment.Controls.Add(this.btnGenerate);
            this.payment.Controls.Add(this.reportViewerpayment);
            this.payment.Location = new System.Drawing.Point(4, 35);
            this.payment.Name = "payment";
            this.payment.Size = new System.Drawing.Size(1132, 663);
            this.payment.TabIndex = 5;
            this.payment.Text = "Payment";
            this.payment.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Thistle;
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(20, 0);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(179, 46);
            this.button3.TabIndex = 9;
            this.button3.Text = "PaymentToday";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(365, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(115, 26);
            this.label2.TabIndex = 8;
            this.label2.Text = "Start Date :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Location = new System.Drawing.Point(652, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 26);
            this.label1.TabIndex = 7;
            this.label1.Text = "End Date :";
            // 
            // dtpStart
            // 
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStart.Location = new System.Drawing.Point(486, 11);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(149, 34);
            this.dtpStart.TabIndex = 6;
            // 
            // dtpEnd
            // 
            this.dtpEnd.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEnd.Location = new System.Drawing.Point(782, 12);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(162, 34);
            this.dtpEnd.TabIndex = 5;
            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = System.Drawing.Color.Thistle;
            this.btnGenerate.FlatAppearance.BorderSize = 0;
            this.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerate.Location = new System.Drawing.Point(961, 3);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(150, 43);
            this.btnGenerate.TabIndex = 4;
            this.btnGenerate.Text = "Generate";
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.Click += new System.EventHandler(this.button3_Click);
            // 
            // reportViewerpayment
            // 
            this.reportViewerpayment.LocalReport.ReportEmbeddedResource = "POSSYSTEM.Report.RDLC.ReportPayment.rdlc";
            this.reportViewerpayment.Location = new System.Drawing.Point(0, 52);
            this.reportViewerpayment.Name = "reportViewerpayment";
            this.reportViewerpayment.ServerReport.BearerToken = null;
            this.reportViewerpayment.Size = new System.Drawing.Size(1132, 616);
            this.reportViewerpayment.TabIndex = 0;
            this.reportViewerpayment.Load += new System.EventHandler(this.reportViewerpayment_Load);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.Wheat;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Location = new System.Drawing.Point(964, 21);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(149, 38);
            this.btnRefresh.TabIndex = 25;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // frmReport
            // 
            this.AcceptButton = this.button1;
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1139, 707);
            this.ControlBox = false;
            this.Controls.Add(this.tabControl1);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmReport";
            this.Text = "frmReport";
            this.Load += new System.EventHandler(this.frmReport_Load);
            this.tabControl1.ResumeLayout(false);
            this.reportStock.ResumeLayout(false);
            this.reportEmployees.ResumeLayout(false);
            this.customers.ResumeLayout(false);
            this.ReportSale.ResumeLayout(false);
            this.ReportSale.PerformLayout();
            this.payment.ResumeLayout(false);
            this.payment.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage reportStock;
        private Microsoft.Reporting.WinForms.ReportViewer reportviewStock;
        private System.Windows.Forms.TabPage reportEmployees;
        private System.Windows.Forms.Button btnReportStock;
        private Microsoft.Reporting.WinForms.ReportViewer rvstaff;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TabPage customers;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewercustomers;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TabPage ReportSale;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewerSale;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnSaleToday;
        private System.Windows.Forms.DateTimePicker dtpEndate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnGetreport;
        private System.Windows.Forms.TabPage payment;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewerpayment;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Button btnRefresh;
    }
}