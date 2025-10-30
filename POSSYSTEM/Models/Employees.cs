using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSYSTEM.Data
{
    public class Employees : PersonContact
    {
        private string emp_code;
        private DateTime hireDate;
        private decimal salary;
        private string JobTitle;
        private string statuses;
        private DateTime createAt;
        private int c_id;

        public int ContactId { get { return this.c_id; }
       set { this.c_id = value;  }
        }

        public string EmployeeCode { get { return this.emp_code; } set { this.emp_code = value; } }

        public DateTime HireDate 
        { 
            get { return this.hireDate; } 
            set 
            { 
                if (value < new DateTime(1753, 1, 1) || value > new DateTime(9999, 12, 31))
                {
                    throw new ArgumentOutOfRangeException("HireDate must be between 1/1/1753 and 12/31/9999.");
                }
                this.hireDate = value; 
            } 
        }
        public decimal Salary { get { return this.salary; } set { this.salary = value; } }
        public string Position { get { return this.JobTitle; } set { this.JobTitle = value; } }
     
        public string Statuss { get { return this.statuses; } set { this.statuses = value; } }
 
        public DateTime CreateAt { get { return this.createAt; } set { this.createAt = value; } }
     

    }
}
