using Microsoft.Reporting.WinForms;
using POSSYSTEM.DAL;
using POSSYSTEM.DataAccess;
using POSSYSTEM.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POSSYSTEM.UI
{
    public partial class frmReport : Form
    {
        private readonly StockDAL stock = new StockDAL();
        private readonly EmpDAL employees = new EmpDAL();
        //private readonly CustomerDAL customers = new CustomerDAL();
       private readonly CustomerDAL cs  = new CustomerDAL();
        PaymentDAL paymentDAL = new PaymentDAL();
        SaleDetailDAL saledetail = new SaleDetailDAL();
        public frmReport()
        {
            InitializeComponent();
        }

        public void loadReportCustomers()
        {
                       this.reportViewercustomers.Clear();
            reportViewercustomers.LocalReport.DataSources.Add(cs.GetReportCustomer());
            var CreateAtParam = new ReportParameter("CreateAt", DateTime.Now.ToString("dd-MM-yyyyy"));
            this.reportViewercustomers.RefreshReport();
        }
        //public ReportDataSource GetReportCustomer()

        private void frmReport_Load(object sender, EventArgs e)
        {

            this.reportviewStock.RefreshReport();
            //this.loadReport();
            this.rvstaff.RefreshReport();
            this.reportViewercustomers.RefreshReport();
            this.reportViewerSale.RefreshReport();
            //this.reportViewerProducts.RefreshReport();
            this.reportViewerpayment.RefreshReport();
        }


        public void loadReportStock()
        {
            this.reportviewStock.Clear();
            reportviewStock.LocalReport.DataSources.Add(stock.GetReportStock());
            this.reportviewStock.RefreshReport();
        }

     

        private void btnReportStock_Click(object sender, EventArgs e)
        {
            this.loadReportStock();
        }

       
        public void  loadReportStaff()
        {
            this.rvstaff.Clear();
            rvstaff.LocalReport.DataSources.Add(employees.GetReportEmployees());
            this.rvstaff.RefreshReport();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.loadReportStaff();

        }
       

        private void customers_Click(object sender, EventArgs e)
        {
            this.loadReportCustomers();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.loadReportCustomers();
        }

        private void loadReportPayment()
        {
            DateTime? startDate = dtpStart.Value;
            DateTime? endDate = dtpEnd.Value;
            this.reportViewerpayment.Clear();
            //reportViewerpayment.LocalReport.DataSources.Add(paymentDAL.PaymentReport(startDate , endDate , method));
            this.reportViewerpayment.LocalReport.DataSources.Add(paymentDAL.paymentReport());
            this.reportViewerpayment.RefreshReport();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            loadReportPayment();
        }

     
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnSaleToday_Click(object sender, EventArgs e)
        {
            this.reportViewerSale.Clear();
            this.reportViewerSale.LocalReport.DataSources.Add(saledetail.ReportForSaleToday());
            this.reportViewerSale.RefreshReport();

        }

        private void btnGetreport_Click(object sender, EventArgs e)
        {
            var startDate = this.dtpStartDate.Value;
            var enddate = this.dtpEndate.Value;
         
            this.reportViewerSale.Clear();
            this.reportViewerSale.LocalReport.DataSources.Add(saledetail.ReportforSaleBetweenDate(startDate , enddate));
            this.reportViewerSale.RefreshReport();
        }
    
        private void reportViewerpayment_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            this.reportViewerpayment.Clear();
            this.reportViewerpayment.LocalReport.DataSources.Add(paymentDAL.PaymentToday());
            this.reportViewerpayment.RefreshReport();
        }

        private void ReportSale_Click(object sender, EventArgs e)
        {

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            //this.reportViewerpayment.Clear();
        }
    }
}
