using POSSYSTEM.DataAccess;
using POSSYSTEM.Presentation;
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
    public partial class frmPayments : Form
    {
        public int SaleId { get; set; }
        public decimal TotalDue { get; set; }
        public Payments Payment { get; private set; }
        PaymentDAL dal = new PaymentDAL();
        public frmPayments()
        {
            InitializeComponent();
        }

        public frmPayments(decimal totalDue)
        {
            InitializeComponent();
            this.TotalDue = totalDue;
            UpdateChange();
        }

        private void frmPayments_Load(object sender, EventArgs e)
        {
            this.loadcmb();
            this.txtAmountPaid.Focus();
            // FIX: Removed invalid assignment to the TextChanged event
            this.txtDueAmount.Text = TotalDue.ToString("C2");
            //this.pay.Text = TotalDue.ToString("F2");
            this.UpdateChange(); // Ensure change is updated correctly
        }

        private void loadcmb()
        {
            // Payment Method dropdown
            cmbPaymentMethod.Items.Clear();
            cmbPaymentMethod.Items.Add("Cash");
            cmbPaymentMethod.Items.Add("Card");
            cmbPaymentMethod.Items.Add("PayPal");
            cmbPaymentMethod.Items.Add("Other");
            cmbPaymentMethod.SelectedIndex = 0;

            // Currency dropdown
            cmbCurrency.Items.Clear();
            cmbCurrency.Items.Add("USD");
            cmbCurrency.Items.Add("EUR");
            cmbCurrency.Items.Add("GBP");
            cmbCurrency.SelectedIndex = 0;

            // Payment Status dropdown
            cmbPaymentStatus.Items.Clear();
            cmbPaymentStatus.Items.Add("Pending");
            cmbPaymentStatus.Items.Add("Completed");
            cmbPaymentStatus.Items.Add("Failed");
            cmbPaymentStatus.SelectedIndex = 0;
        }

        private void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Handle currency change if needed
        }

        // Update change when amount paid changes
        private void txtAmountPaid_TextChanged(object sender, EventArgs e)
        {
            UpdateChange();
        }

        private void UpdateChange()
        {
            if (decimal.TryParse(txtAmountPaid.Text, out decimal paid))
            {
                decimal change = paid - TotalDue;
                if (change < 0) change = 0;
                txtreturnpay.Text = change.ToString("F2");
            }
            else
            {
                txtreturnpay.Text = "0.00";
            }
        }

        // OK Button - Process Payment
        private void btnOK_Click(object sender, EventArgs e)
        {
        }
          

        // Cancel Button
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            // Validate amount paid
            if (!decimal.TryParse(txtAmountPaid.Text, out decimal paid) || paid <= 0)
            {
                MessageBox.Show("Please enter a valid payment amount.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (paid < TotalDue)
            {
                var result = MessageBox.Show($"Payment amount (${paid:F2}) is less than total due (${TotalDue:F2}). Continue?",
                    "Confirm Partial Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes)
                    return;
            }

            decimal change = paid - TotalDue;
            if (change < 0) change = 0;

            // Create Payment object
            Payment = new Payments
            {
                SaleId = this.SaleId,
                PaymentDate = DateTime.Now,
                PaymentMethod = cmbPaymentMethod.SelectedItem?.ToString() ?? "Cash",
                Amount = TotalDue,
                Currency = cmbCurrency.SelectedItem?.ToString() ?? "USD",
                Status = "Completed",
                AmountPaid = Convert.ToDecimal(this.txtAmountPaid.Text),
                ReturnAmountPaid = change,
                Notes = txtDueAmount.Text,
                CreatedAt = DateTime.Now
            };
             dal.InsertPayment(Payment);
                MessageBox.Show("Payment processed successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
 
        
        }

        private void btnRefunded_Click(object sender, EventArgs e)
        {
            frmSaleProducts sale = new frmSaleProducts();
            sale.Show();
            this.Hide();

        }
    }
}
