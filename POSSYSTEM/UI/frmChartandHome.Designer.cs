namespace POSSYSTEM.UI
{
    partial class frmChartandHome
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTodaySales = new System.Windows.Forms.Label();
            this.lblTodayOrders = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.lblYesterdaySales = new System.Windows.Forms.Label();
            this.lblYesterdayOrders = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.lblTodayPayments = new System.Windows.Forms.Label();
            this.lblTodayPaymentCount = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblTotalyesterdaypay = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.chartOrders = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblcountPaymentYesterday = new System.Windows.Forms.Label();
            this.dtvTotalSale = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartOrders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtvTotalSale)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(15, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(124, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Today\'s Sales";
            // 
            // lblTodaySales
            // 
            this.lblTodaySales.AutoSize = true;
            this.lblTodaySales.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold);
            this.lblTodaySales.ForeColor = System.Drawing.Color.White;
            this.lblTodaySales.Location = new System.Drawing.Point(15, 50);
            this.lblTodaySales.Name = "lblTodaySales";
            this.lblTodaySales.Size = new System.Drawing.Size(110, 45);
            this.lblTodaySales.TabIndex = 1;
            this.lblTodaySales.Text = "$0.00";
            // 
            // lblTodayOrders
            // 
            this.lblTodayOrders.AutoSize = true;
            this.lblTodayOrders.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.lblTodayOrders.ForeColor = System.Drawing.Color.White;
            this.lblTodayOrders.Location = new System.Drawing.Point(20, 100);
            this.lblTodayOrders.Name = "lblTodayOrders";
            this.lblTodayOrders.Size = new System.Drawing.Size(69, 19);
            this.lblTodayOrders.TabIndex = 2;
            this.lblTodayOrders.Text = "0 Orders";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.CornflowerBlue;
            this.panel1.Controls.Add(this.lblTodayOrders);
            this.panel1.Controls.Add(this.lblTodaySales);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(30, 80);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(250, 130);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(15, 15);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(157, 23);
            this.label5.TabIndex = 0;
            this.label5.Text = "Yesterday\'s Sales";
            // 
            // lblYesterdaySales
            // 
            this.lblYesterdaySales.AutoSize = true;
            this.lblYesterdaySales.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold);
            this.lblYesterdaySales.ForeColor = System.Drawing.Color.White;
            this.lblYesterdaySales.Location = new System.Drawing.Point(15, 50);
            this.lblYesterdaySales.Name = "lblYesterdaySales";
            this.lblYesterdaySales.Size = new System.Drawing.Size(110, 45);
            this.lblYesterdaySales.TabIndex = 1;
            this.lblYesterdaySales.Text = "$0.00";
            // 
            // lblYesterdayOrders
            // 
            this.lblYesterdayOrders.AutoSize = true;
            this.lblYesterdayOrders.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.lblYesterdayOrders.ForeColor = System.Drawing.Color.White;
            this.lblYesterdayOrders.Location = new System.Drawing.Point(20, 100);
            this.lblYesterdayOrders.Name = "lblYesterdayOrders";
            this.lblYesterdayOrders.Size = new System.Drawing.Size(69, 19);
            this.lblYesterdayOrders.TabIndex = 2;
            this.lblYesterdayOrders.Text = "0 Orders";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.LightCoral;
            this.panel2.Controls.Add(this.lblYesterdayOrders);
            this.panel2.Controls.Add(this.lblYesterdaySales);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Location = new System.Drawing.Point(300, 80);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(250, 130);
            this.panel2.TabIndex = 1;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(15, 15);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(162, 23);
            this.label9.TabIndex = 0;
            this.label9.Text = "Today\'s Payments";
            // 
            // lblTodayPayments
            // 
            this.lblTodayPayments.AutoSize = true;
            this.lblTodayPayments.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold);
            this.lblTodayPayments.ForeColor = System.Drawing.Color.White;
            this.lblTodayPayments.Location = new System.Drawing.Point(15, 50);
            this.lblTodayPayments.Name = "lblTodayPayments";
            this.lblTodayPayments.Size = new System.Drawing.Size(110, 45);
            this.lblTodayPayments.TabIndex = 1;
            this.lblTodayPayments.Text = "$0.00";
            this.lblTodayPayments.Click += new System.EventHandler(this.lblTodayPayments_Click);
            // 
            // lblTodayPaymentCount
            // 
            this.lblTodayPaymentCount.AutoSize = true;
            this.lblTodayPaymentCount.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.lblTodayPaymentCount.ForeColor = System.Drawing.Color.White;
            this.lblTodayPaymentCount.Location = new System.Drawing.Point(20, 100);
            this.lblTodayPaymentCount.Name = "lblTodayPaymentCount";
            this.lblTodayPaymentCount.Size = new System.Drawing.Size(88, 19);
            this.lblTodayPaymentCount.TabIndex = 2;
            this.lblTodayPaymentCount.Text = "0 Payments";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.panel3.Controls.Add(this.lblTodayPaymentCount);
            this.panel3.Controls.Add(this.lblTodayPayments);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Location = new System.Drawing.Point(570, 80);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(250, 130);
            this.panel3.TabIndex = 2;
            // 
            // lblTotalyesterdaypay
            // 
            this.lblTotalyesterdaypay.AutoSize = true;
            this.lblTotalyesterdaypay.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalyesterdaypay.ForeColor = System.Drawing.Color.White;
            this.lblTotalyesterdaypay.Location = new System.Drawing.Point(15, 50);
            this.lblTotalyesterdaypay.Name = "lblTotalyesterdaypay";
            this.lblTotalyesterdaypay.Size = new System.Drawing.Size(94, 38);
            this.lblTotalyesterdaypay.TabIndex = 1;
            this.lblTotalyesterdaypay.Text = "$0.00";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.DarkOrange;
            this.panel4.Controls.Add(this.lblcountPaymentYesterday);
            this.panel4.Controls.Add(this.lblTotalyesterdaypay);
            this.panel4.Controls.Add(this.label6);
            this.panel4.Location = new System.Drawing.Point(840, 80);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(250, 130);
            this.panel4.TabIndex = 3;
            // 
            // chartOrders
            // 
            chartArea2.Name = "ChartArea1";
            this.chartOrders.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartOrders.Legends.Add(legend2);
            this.chartOrders.Location = new System.Drawing.Point(30, 260);
            this.chartOrders.Name = "chartOrders";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Orders";
            this.chartOrders.Series.Add(series2);
            this.chartOrders.Size = new System.Drawing.Size(473, 350);
            this.chartOrders.TabIndex = 4;
            this.chartOrders.Text = "chartOrders";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.SteelBlue;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(970, 20);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 40);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(30, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(178, 38);
            this.label2.TabIndex = 7;
            this.label2.Text = "Dashboard";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(30, 230);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(227, 26);
            this.label3.TabIndex = 8;
            this.label3.Text = "Orders (Last 7 Days)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(14, 15);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(195, 23);
            this.label6.TabIndex = 0;
            this.label6.Text = "Yesterday\'s Payments";
            // 
            // lblcountPaymentYesterday
            // 
            this.lblcountPaymentYesterday.AutoSize = true;
            this.lblcountPaymentYesterday.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.lblcountPaymentYesterday.ForeColor = System.Drawing.Color.White;
            this.lblcountPaymentYesterday.Location = new System.Drawing.Point(18, 100);
            this.lblcountPaymentYesterday.Name = "lblcountPaymentYesterday";
            this.lblcountPaymentYesterday.Size = new System.Drawing.Size(88, 19);
            this.lblcountPaymentYesterday.TabIndex = 2;
            this.lblcountPaymentYesterday.Text = "0 Payments";
            // 
            // dtvTotalSale
            // 
            this.dtvTotalSale.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtvTotalSale.Location = new System.Drawing.Point(541, 260);
            this.dtvTotalSale.Name = "dtvTotalSale";
            this.dtvTotalSale.RowHeadersWidth = 51;
            this.dtvTotalSale.RowTemplate.Height = 24;
            this.dtvTotalSale.Size = new System.Drawing.Size(549, 350);
            this.dtvTotalSale.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(536, 230);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(144, 26);
            this.label4.TabIndex = 8;
            this.label4.Text = "GetSaleTotal";
            // 
            // frmChartandHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1130, 636);
            this.Controls.Add(this.dtvTotalSale);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.chartOrders);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Times New Roman", 12F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmChartandHome";
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.frmChartandHome_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartOrders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtvTotalSale)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTodaySales;
        private System.Windows.Forms.Label lblTodayOrders;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblYesterdaySales;
        private System.Windows.Forms.Label lblYesterdayOrders;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblTodayPayments;
        private System.Windows.Forms.Label lblTodayPaymentCount;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblTotalyesterdaypay;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartOrders;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblcountPaymentYesterday;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dtvTotalSale;
        private System.Windows.Forms.Label label4;
    }
}