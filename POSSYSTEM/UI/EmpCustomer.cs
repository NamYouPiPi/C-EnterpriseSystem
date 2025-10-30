using POSSYSTEM.DAL;
using POSSYSTEM.Data;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace POSSYSTEM.UI
{
    public partial class EmpCustomer : Form
    {
        CustomerDAL csDal = new CustomerDAL();
        EmpDAL EmpDAL = new EmpDAL();
        public EmpCustomer()
        {
            InitializeComponent();
         
            cmbCsStatus.Items.Add(new { Text = "Active", Value = 1 });
            cmbCsStatus.Items.Add(new { Text = "Inactive", Value = 0 });
            cmbCsStatus.DisplayMember = "Text";
            cmbCsStatus.ValueMember = "Value";

            cbempStatus.Items.Add(new { Text = "Active", Value = 1 });
            cbempStatus.Items.Add(new { Text = "Inactive", Value = 0 });
            cbempStatus.DisplayMember = "Text";
            cbempStatus.ValueMember = "Value";

        }

        private void CustomerOrEmployees()
        {

            if (this.rdbCustomer.Checked == true)
            {
                PEmployees.Enabled = false;
                pcustomers.Enabled = true;
            }
            else
            {
                PEmployees.Enabled = true;
                pcustomers.Enabled = false;
            }
        }

        private void EmpCustomer_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
            this.loadAllCustomers();
            this.dvgBase.ScrollBars = ScrollBars.Both;
            this.CustomerOrEmployees();
        }
        private void CleartextContactPerson()
        {
            this.fname.Clear();
            this.lname.Clear();
            this.txtphone.Clear();
            this.email.Clear();
            this.txtaddress.Clear();
            this.ContactId.Clear();
        }
        private void CleartextCustomer()
        {

            this.txtCSCode.Clear();
            this.txtcsPoint.Clear();
            this.cmbCsStatus = null;
            this.dtpCsCreate.Value = DateTime.Now;
        }
        private void CleartextEmployee()
        {
            this.txtEmpCode.Clear();
            this.txtempHireDAte.Value = DateTime.Now;
            this.txtEmpSalary.Clear();
            this.txtempPosition.Clear();
            this.cbempStatus = null;
            this.dtpEmpcreate.Value = DateTime.Now;
        }
        private void loadAllCustomers()
        {
            this.dvgBase.DataSource = null;
            this.dvgBase.DataSource = csDal.GetlistCustomers();
            this.dvgBase.Refresh();
        }

        private void LoadAllEmployees()
        {
            EmpDAL empdal = new EmpDAL();
            this.dvgBase.DataSource = null;
            this.dvgBase.DataSource = empdal.GetListEmployee();
            this.dvgBase.Refresh();
        }
      

        private void dvgBase_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) 
            {
                DataGridViewRow row = this.dvgBase.Rows[e.RowIndex]; 

                this.ContactId.Text = row.Cells["ContactId"].Value.ToString(); 
                this.fname.Text = row.Cells["FirstName"].Value.ToString();
                this.lname.Text = row.Cells["LastName"].Value.ToString();
                this.email.Text = row.Cells["Email"].Value.ToString();
                this.txtaddress.Text = row.Cells["Address"].Value.ToString();
                this.txtphone.Text = row.Cells["Phone"].Value.ToString();

                if (rdbCustomer.Checked)
                {
                    this.txtCSCode.Text = row.Cells["CustomerCode"].Value.ToString();
                    this.txtcsPoint.Text = row.Cells["CustomerPoint"].Value.ToString();
                    //this.cmbCsStatus.Text = row.Cells["Status"].Value?.ToString()??null;
                    this.dtpCsCreate.Value = DateTime.Parse(row.Cells["CreateAt"].Value.ToString());
                }
                else if (rdbemployee.Checked)
                {
                    this.txtEmpCode.Text = row.Cells["EmployeeCode"].Value.ToString();
                    this.txtempHireDAte.Value = DateTime.Parse(row.Cells["hiredDate"].Value.ToString());
                    this.txtEmpSalary.Text = row.Cells["Salary"].Value.ToString();
                    this.txtempPosition.Text = row.Cells["jobTitle"].Value.ToString();
                    //this.cbempStatus.Text = row.Cells["status"].Value?.ToString() ?? null;
                    this.dtpEmpcreate.Value = DateTime.Parse(row.Cells["createdAt"].Value.ToString());
                }
            }
        }

        private void dvgBase_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (dvgBase.SelectedRows.Count == 0 && dvgBase.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select an item to update", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (rdbCustomer.Checked)
            {
    
                DialogResult result = MessageBox.Show("Are you sure you want to update this Customer?",
                                                      "Confirm Update",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Customers cs = new Customers()
                    {
                        ContactId = Convert.ToInt32(this.ContactId.Text),
                        FirstName = this.fname.Text,
                        LastName = this.lname.Text,
                        Phone = this.txtphone.Text,
                        Email = this.email.Text,
                        Address = this.txtaddress.Text,
                        CustomerCode = this.txtCSCode.Text,
                        CustomerPoint = this.txtcsPoint.Text,
                        //Status = this.cmbCsStatus?,
                        Status = this.cmbCsStatus?.SelectedValue?.ToString() ?? null,
                        CreateAt = this.dtpCsCreate.Value

                    };
                    int rowsAffected = csDal.update(cs);

                    MessageBox.Show(rowsAffected.ToString());

                    // Step 5: Feedback
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Customers updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.loadAllCustomers();
                        this.CleartextContactPerson();
                        this.CleartextCustomer();
                    }
                    else
                    {
                        MessageBox.Show("Update failed! Please check again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else if (rdbemployee.Checked)
            {

                // Step 2: Confirm update
                DialogResult result = MessageBox.Show("Are you sure you want to update this category?",
                                                      "Confirm Update",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Employees emp = new Employees()
                    {
                        ContactId = Convert.ToInt32(this.ContactId.Text),
                        FirstName = this.fname.Text,
                        LastName = this.lname.Text,
                        Phone = this.txtphone.Text,
                        Email = this.email.Text,
                        Address = this.txtaddress.Text,
                        EmployeeCode = this.txtEmpCode.Text,
                        HireDate = this.txtempHireDAte.Value,
                        Salary = decimal.Parse(this.txtEmpSalary.Text),
                        Position = this.txtempPosition.Text,
                        Statuss = this.cmbCsStatus.Text,

                    };
                    int rowsAffected = EmpDAL.update(emp);



                    // Step 5: Feedback
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Employees updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.LoadAllEmployees();
                        this.CleartextContactPerson();
                        this.CleartextEmployee();
                    }
                    else
                    {
                        MessageBox.Show("Update failed! Please check again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
            }
          
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dvgBase.SelectedRows.Count == 0 && dvgBase.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select an item to remove", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (rdbCustomer.Checked)
            {
                // Step 2: Confirm update
                DialogResult result = MessageBox.Show("Are you sure you want to update this category?",
                                                      "Confirm Update",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    int id = int.Parse(this.dvgBase.CurrentRow.Cells[0].Value.ToString());
                        csDal.delete(id);
                        MessageBox.Show("Customers updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.loadAllCustomers();
                        this.CleartextContactPerson();
                        this.CleartextCustomer();
                }
            }
            else if (rdbemployee.Checked)
            {

                // Step 2: Confirm update
                DialogResult result = MessageBox.Show("Are you sure you want to update this category?",
                                                      "Confirm Update",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    int id = int.Parse(this.dvgBase.CurrentRow.Cells[0].Value.ToString());
                    int rowsAffected = EmpDAL.delete(id);
            
                        MessageBox.Show("Employees updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.LoadAllEmployees();
                        this.CleartextContactPerson();
                        this.CleartextEmployee();
                    
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (rdbCustomer.Checked)
            {
                Customers cs = new Customers()
                {
                    FirstName = this.fname.Text,
                    LastName = this.lname.Text,
                    Phone = this.txtphone.Text,
                    Email = this.email.Text,
                    Address = this.txtaddress.Text,
                    CustomerCode = this.txtCSCode.Text,
                    CustomerPoint = this.txtcsPoint.Text,
                    Status = this.cmbCsStatus.Text,
                    CreateAt = this.dtpCsCreate.Value

                };
                csDal.Save(cs);
                MessageBox.Show("Customer updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.loadAllCustomers();
                //this.ClearFields();
                this.CleartextContactPerson();
                this.CleartextCustomer();
                //ClearFields();
            }
            else if (rdbemployee.Checked)
            {
                DateTime now = DateTime.Now;
                Employees emp = new Employees()
                {
                    FirstName = this.fname.Text,
                    LastName = this.lname.Text,
                    Phone = this.txtphone.Text,
                    Email = this.email.Text,
                    Address = this.txtaddress.Text,
                    EmployeeCode = this.txtEmpCode.Text,
                    HireDate = now,
                    Salary = decimal.Parse(this.txtEmpSalary.Text),
                    Position = this.txtempPosition.Text,
                    Statuss = this.cmbCsStatus.Text,
                    CreateAt = now

                };
                EmpDAL empdal = new EmpDAL();
                empdal.Save(emp);
                MessageBox.Show("Employees updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.LoadAllEmployees();
                this.CleartextContactPerson();
                this.CleartextEmployee();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if(this.rdbCustomer.Checked==true)
            {
                this.loadAllCustomers();
                this.CleartextContactPerson();
                this.CleartextCustomer();
            }
            else
            {
                this.LoadAllEmployees();
                this.CleartextContactPerson();
                this.CleartextEmployee();
            }
        }

      

        private void rdbCustomer_CheckedChanged_1(object sender, EventArgs e)
        {
            this.CustomerOrEmployees();
            this.loadAllCustomers();
        }
       
        private void rdbemployee_CheckedChanged_1(object sender, EventArgs e)
        {
            this.CustomerOrEmployees();
            this.LoadAllEmployees();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to close this from ?", "Confirmation Message",
          MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                frmDashboard frmdashboard = new frmDashboard();
                frmdashboard.Show();
                this.Hide();
            }

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void cmbCsStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
      
}
