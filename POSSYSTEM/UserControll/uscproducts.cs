using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POSSYSTEM.UserControll
{
    public partial class uscproducts : UserControl
    {
        public event EventHandler ProductClicked;
        public uscproducts()
        {
            InitializeComponent();
            this.Click += Uscproducts_Click;
            foreach (Control control in this.Controls)
            {
                control.Click += Uscproducts_Click;
            }
        }
        private void Uscproducts_Click(object sender, EventArgs e)
        {
            ProductClicked?.Invoke(this, EventArgs.Empty);
        }

        private void uscproducts_Load(object sender, EventArgs e)
        {

        }

        private void P_Stock_Click(object sender, EventArgs e)
        {

        }

        private void p_SalePrice_Click(object sender, EventArgs e)
        {

        }
    }
}
