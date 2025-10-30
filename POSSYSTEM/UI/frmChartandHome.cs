using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;   
using System.Windows.Forms;
using POSSYSTEM.DAL;
using System.Windows.Forms.DataVisualization.Charting;

namespace POSSYSTEM.UI
{
    public partial class frmChartandHome : Form
    {
        //private readonly HomeDAL homeDAL = new HomeDAL();
        private readonly HomeDAL homeDAL = new HomeDAL();

        public frmChartandHome()
        {
            InitializeComponent();
        }

        private void frmChartandHome_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
            LoadCharts();
            this.loadGetSaleTotal();
        }

       
       
        private void loadGetSaleTotal()
        {
            this.dtvTotalSale.DataSource = null;
            this.dtvTotalSale.DataSource = homeDAL.GetTodayStats();
            this.dtvTotalSale.Refresh();

        }
        private void LoadCharts()
        {
            try
            {
                LoadOrdersChart();
      
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading charts: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void LoadOrdersChart()
        {
            // Get data for last 7 days
            DataTable ordersData = homeDAL.GetSalesChartData(7);

            // Clear existing series
            chartOrders.Series.Clear();
            chartOrders.ChartAreas.Clear();

            // Create chart area
            ChartArea chartArea = new ChartArea("OrdersArea");
            chartArea.AxisX.Title = "Date";
            chartArea.AxisX.TitleFont = new Font("Times New Roman", 10, FontStyle.Bold);
            chartArea.AxisX.LabelStyle.Format = "MM/dd";
            chartArea.AxisX.LabelStyle.Angle = -45;
            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.MajorGrid.LineColor = Color.LightGray;
            
            chartArea.AxisY.Title = "Orders Count";
            chartArea.AxisY.TitleFont = new Font("Times New Roman", 10, FontStyle.Bold);
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
            
            chartOrders.ChartAreas.Add(chartArea);

            // Create series for Orders Count
            Series seriesOrders = new Series("Orders");
            seriesOrders.ChartType = SeriesChartType.Column;
            seriesOrders.Color = Color.CornflowerBlue;
            seriesOrders.BorderWidth = 2;
            seriesOrders.IsValueShownAsLabel = true;
            seriesOrders.LabelForeColor = Color.Black;
            seriesOrders.Font = new Font("Times New Roman", 9, FontStyle.Bold);

            // Create series for Sales Amount (on secondary axis)
            Series seriesSales = new Series("Sales Amount");
            seriesSales.ChartType = SeriesChartType.Line;
            seriesSales.Color = Color.Green;
            seriesSales.BorderWidth = 3;
            seriesSales.MarkerStyle = MarkerStyle.Circle;
            seriesSales.MarkerSize = 8;
            seriesSales.MarkerColor = Color.DarkGreen;
            seriesSales.YAxisType = AxisType.Secondary;
            seriesSales.IsValueShownAsLabel = true;
            seriesSales.LabelFormat = "C0";
            seriesSales.Font = new Font("Times New Roman", 8, FontStyle.Bold);

            // Add secondary Y axis for sales amount
            chartArea.AxisY2.Title = "Sales Amount ($)";
            chartArea.AxisY2.TitleFont = new Font("Times New Roman", 10, FontStyle.Bold);
            chartArea.AxisY2.LabelStyle.Format = "C0";
            chartArea.AxisY2.MajorGrid.Enabled = false;

            // Bind data
            foreach (DataRow row in ordersData.Rows)
            {
                DateTime date = Convert.ToDateTime(row["SaleDate"]);
                int orderCount = Convert.ToInt32(row["OrderCount"]);
                decimal totalSales = Convert.ToDecimal(row["TotalSales"]);

                seriesOrders.Points.AddXY(date, orderCount);
                seriesSales.Points.AddXY(date, totalSales);
            }

            chartOrders.Series.Add(seriesOrders);
            chartOrders.Series.Add(seriesSales);

            // Add legend
            Legend legend = new Legend();
            legend.Docking = Docking.Top;
            legend.Font = new Font("Times New Roman", 10, FontStyle.Regular);
            chartOrders.Legends.Add(legend);

            // Set title
            Title title = new Title("Orders & Sales Trend (Last 7 Days)");
            title.Font = new Font("Times New Roman", 12, FontStyle.Bold);
            chartOrders.Titles.Add(title);
        }

       
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            //LoadDashboardData();
            LoadDashboardData();
            LoadCharts();
     
        }

        //private void chartOrders_Click(object sender, EventArgs e)
        //{

        //}

   
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            //LoadDashboardData();
            LoadCharts();
   
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {

        }

       
        private void LoadDashboardData()
        {
            lblTodayOrders.Text = homeDAL.GetTodayOrderCount().ToString();
            lblYesterdayOrders.Text = homeDAL.GetYesterdayOrderCount().ToString();

            lblTodaySales.Text = homeDAL.GetTodaySalesTotal().ToString("C2");
            lblYesterdaySales.Text = homeDAL.GetYesterdaySalesTotal().ToString("C2");
            //lblTotalEmployees.Text = homeDAL.get().ToString();
            //lblTotalyesterdaypay.Text = homeDAL.GetTodayPaymentCount().ToString();
            lblTodayPayments.Text = homeDAL.GetTodayPaymentsTotal().ToString("C2");
            lblTodayPaymentCount.Text = homeDAL.GetTodayPaymentCount().ToString();
            
            this.lblTodayPaymentCount.Text = homeDAL.GetTodayPaymentCount().ToString();
            this.lblTotalyesterdaypay.Text = homeDAL.GetYesterdayPaymentsTotal().ToString("C2");
            this.lblcountPaymentYesterday.Text = homeDAL.GetCountYesterDay().ToString();

        }

        private void lblTodayPayments_Click(object sender, EventArgs e)
        {

        }
    }
}
