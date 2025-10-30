using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSYSTEM.Data
{
    public class Customers :PersonContact
    {
        private int c_id;
        private string C_Cod;
        private string C_point;
        private string status;
        private DateTime C_At;
        public  int ContactId { get { return c_id; }  set { this.c_id = value; } }
    
        public string CustomerCode { get { return this.C_Cod; } set { this.C_Cod = value; } }
        public string CustomerPoint { get { return this.C_point; } set { this.C_point = value; } }
        public string Status { get { return this.status; } set { this.status = value; } }
        public DateTime CreateAt { get { return this.C_At; } set { this.C_At = value; } }


    }
}
