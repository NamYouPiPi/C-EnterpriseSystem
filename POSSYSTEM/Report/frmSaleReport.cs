using POSSYSTEM.DAL;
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

namespace POSSYSTEM.Report
{
    public partial class frmSaleReport : Form
    {
       SaleDetailDAL saledeil = new SaleDetailDAL();
        private int _id;
        public frmSaleReport( )
        {
            InitializeComponent();
            //loadReport();

        }
        
         //private   int id = Convert.ToInt32(txtid.Text);

         

        private void frmSaleReport_Load(object sender, EventArgs e)
        {
            //this.loadReport(_id);
         
        }
        
       public  void loadReport(int id )
        {
            this.reportViewer1.Clear();
            reportViewer1.LocalReport.DataSources.Add(saledeil.getReport(id));
            this.reportViewer1.RefreshReport();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }

       
    }
}
