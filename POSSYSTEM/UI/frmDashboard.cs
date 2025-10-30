using POSSYSTEM.Data;
using POSSYSTEM.Models;
using POSSYSTEM.Report;
using POSSYSTEM.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POSSYSTEM.Presentation
{
    public partial class frmDashboard : Form
    {
        private List<Form> formCollection = new List<Form>();


        private frmProducts frmProduct = new frmProducts();
        private frmSuppliers frmSuppliers = new frmSuppliers();
        private EmpCustomer frmcs = new EmpCustomer();
        private frmStock frmStock = new frmStock();
        private SaleReportRangday SaleReportRangday = new SaleReportRangday();
        private readonly  frmReport frmReport  = new frmReport();
        private readonly frmGetPaymentAll payment = new frmGetPaymentAll();
        
        private readonly frmChartandHome frmChartandHome = new frmChartandHome();
        private readonly Users users  = new Users();
        private void ShowForm (Form targetForm)
        {
            foreach (Form form in formCollection)
            {
                if(form == targetForm)
                {
                    form.Show();
                    form.BringToFront();
                }
                else
                {
                    form.Hide();
                }
            }

        }
        private Users currentUser;
        public frmDashboard(Users loggedInUser)
        {
            InitializeComponent();
            this.currentUser = loggedInUser;
        }
        public string GlobleName { get; private set; }

        private void frmDashboard_Load(object sender, EventArgs e)
          {

            if (currentUser != null && !string.IsNullOrEmpty(currentUser.UserName))
            {
                this.lblname.Text = "Welcome " + currentUser.UserName;
                //this.PicUsers.Image = Image.FromStream(new System.IO.MemoryStream(currentUser.Image));
                //this.PicUsers.Image = currentUser.Image != null ? Image.FromStream(new System.IO.MemoryStream(currentUser.Image)) : null;
            }
            else
            {
                this.lblname.Text = "Welcome Guest";
            }
            this.FormBorderStyle = FormBorderStyle.None;
            this.CenterToScreen();
            // products 
       
            frmProduct.TopLevel = false;
            this.mainPanel.Controls.Add(frmProduct);
            frmProduct.Dock = DockStyle.Fill;
            formCollection.Add(frmProduct);
            
            // suppliers 

            frmSuppliers.TopLevel = false;
            this.mainPanel.Controls.Add(frmSuppliers);
            frmSuppliers.Dock = DockStyle.Fill;
            formCollection.Add(frmSuppliers);

            // cusomter and employee 
           frmcs.TopLevel = false;
            this.mainPanel.Controls.Add(frmcs);
            frmcs.Dock = DockStyle.Fill;
            formCollection.Add(frmcs);
            // show default form 

            // stock
            frmStock.TopLevel = false;
            this.mainPanel.Controls.Add(frmStock);
            frmStock.Dock = DockStyle.Fill;
            formCollection.Add(frmStock);
 

            // report for sale 
               SaleReportRangday.TopLevel = false;
            this.mainPanel.Controls.Add(SaleReportRangday);
            SaleReportRangday.Dock = DockStyle.Fill;
            formCollection.Add(SaleReportRangday);



            // rerport form 
            frmReport .TopLevel = false;
            this.mainPanel.Controls.Add( frmReport );
            frmReport .Dock = DockStyle.Fill;
           formCollection.Add( frmReport );

            // payment 
            payment.TopLevel = false;
            this.mainPanel.Controls.Add(payment);
            payment.Dock = DockStyle.Fill;
            formCollection.Add(payment);


            // home and chart
            frmChartandHome.TopLevel = false;
            this.mainPanel.Controls.Add(frmChartandHome);
            frmChartandHome.Dock = DockStyle.Fill;
            formCollection.Add(frmChartandHome);
         


        }

        public frmDashboard()
        {
            InitializeComponent();
        }

       
      

        private void btn_exit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to logout?", "Confirmation Message",
              MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                frmLogin frmRelog = new frmLogin();
                frmRelog.Show();
                this.Hide();
            }

        }

        private void btn_Prodcuts_Click(object sender, EventArgs e)
        {
            ShowForm(frmProduct);
        }

        private void button7_Click(object sender, EventArgs e)
        {
         frmSaleProducts frmSaleProducts = new frmSaleProducts();
            frmSaleProducts.Show();
            this.Hide();

        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            ShowForm(frmSuppliers);
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
           ShowForm(SaleReportRangday);
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            ShowForm(frmcs);
            //EmpCustomer frmEmpCust = new EmpCustomer();
            // frmEmpCust.Show();
            // this.Hide();

        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            ShowForm(frmStock);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to logout?", "Confirmation Message",
             MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                frmLogin frmRelog = new frmLogin();
                frmRelog.Show();
                this.Hide();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShowForm(frmReport);
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            ShowForm(payment);
        }


        private void button1_Click(object sender, EventArgs e)
        {
            ShowForm(frmChartandHome);
        }

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
