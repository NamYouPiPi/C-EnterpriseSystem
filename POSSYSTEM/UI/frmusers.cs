using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using POSSYSTEM.DAL;
using POSSYSTEM.Models;
namespace POSSYSTEM.UI
{
    public partial class frmusers : Form
    {
        private readonly Auth userDAl = new Auth();
        public frmusers()
        {
            InitializeComponent();
        }
        byte[] UserPhoto = null;
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    FileStream fs = new FileStream(openFileDialog1.FileName, FileMode.Open, FileAccess.Read);
                    BinaryReader br = new BinaryReader(fs);
                    UserPhoto = br.ReadBytes(Convert.ToInt32(br.BaseStream.Length));
                    MemoryStream ms = new MemoryStream(UserPhoto);
                    Image image = Image.FromStream(ms);
                    userpic.Image = image; 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

      private Users getValuesFromTextbox(bool id)
        {
            Users u = new Users();
            if(id) 
            {
                u.UserId = int.Parse(txtId.Text.Trim());
            }
            u.UserName = txtName.Text.Trim();
            u.Password = txtpassword.Text.Trim();
            u.Image = UserPhoto;
            return u;

        }
        private void btnAddNew_Click(object sender, EventArgs e)
        {
            userDAl.InsertAuth(getValuesFromTextbox(false));
            MessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.loadData();
            this.clearFields();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void frmusers_Load(object sender, EventArgs e)
        {
            loadData();
            this.Dock = DockStyle.Fill;
            //BackColor=
            //panel1.BorderStyle = BorderStyle.FixedSingle;

        }

        public void loadData()
        {
            this.dataGridView1.DataSource = userDAl.GetListUsers();
            this.dataGridView1.Refresh();
        }
        private void clearFields()
        {
            txtId.Clear();
            txtName.Clear();
            txtpassword.Clear();
            userpic.Image = null;
        }
    }
}
