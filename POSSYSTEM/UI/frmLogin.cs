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

namespace POSSYSTEM.Presentation
{
    public partial class frmLogin : Form
    {
        private readonly Auth auth = new Auth();

        public frmLogin()
        {
            InitializeComponent();
        }
        
       

        private void frmLogin_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

     

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {

            //MessageBox.Show("Developed by Team Alpha \nContact:");
            string username = this.txtusername.Text.Trim();
            string password = this.txtpwd.Text.Trim();
            string username1 = username;
            Users users = new Users
            {
                UserName = username1,
                Password = password
            };
            //frmDashboard.GlobleName = username1;
            auth.Authentication(users);

            //MessageBox.Show(result.ToString());
            //if (result > 0)
            //{
            //frmDashboard(this, users);
           var frmDashboard = new frmDashboard(users);
            MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            frmDashboard.Show();
            this.Hide();

            //}
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string message = "Are you sure you want to exit?";
            string title = "Exit Confirmation";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, title, buttons);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
