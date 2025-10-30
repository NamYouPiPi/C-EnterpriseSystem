using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POSSYSTEM.Report
{
    public partial class SaleReportRangday : Form
    {
        private readonly DAL.SaleDetailDAL saledeil = new DAL.SaleDetailDAL();
        public SaleReportRangday()
        {
            InitializeComponent();
        }

        private void SaleReportRangday_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }

        private void btnSaleToday_Click(object sender, EventArgs e)
        {
            this.reportViewer1.Clear();
            this.reportViewer1.LocalReport.DataSources.Add(saledeil.ReportForSaleToday());
            this.reportViewer1.RefreshReport();
            //this.ShowDialog();
        }

        

      
        private void btnGenerate_Click_1(object sender, EventArgs e)
        {
            var startDate = this.dtpStartDate.Value;
            var enddate = this.dtpEndate.Value;
            //var start = startDate.;
            var formate = "MM/dd/yyyy";
            var start = startDate;
            var end = enddate.Date;
            this.reportViewer1.Clear();
              MessageBox.Show(startDate.ToString() + " " + enddate.ToString());
            this.reportViewer1.LocalReport.DataSources.Add(saledeil.ReportforSaleBetweenDate(start, end));
            this.reportViewer1.RefreshReport();
            //this.ShowDialog();
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            this.reportViewer1.Clear();
        }
    }
}
