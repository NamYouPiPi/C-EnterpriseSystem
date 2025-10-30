using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSYSTEM.Data
{
    public class Department
    {
        private int d_id;
        private string d_name;
        private string d_location;
        private DateTime createAt;
        private DateTime updateAt;


        public int DepartmentId { get { return d_id; } set { d_id = value; } }

        public string DepartmentName { get { return d_name; } set { d_name = value; } }
        public string Location { get { return d_location; } set { d_location = value; } }
        public DateTime CreateAt { get { return createAt; } set { createAt = value; } } 
        public DateTime UpdateAt { get {return updateAt; } set { updateAt = value; } }
    }
}
