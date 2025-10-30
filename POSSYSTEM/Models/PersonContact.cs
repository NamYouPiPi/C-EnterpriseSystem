using POSSYSTEM.DataAccess;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSYSTEM.Data
{
    public  class PersonContact
    {
        private int id;
        private string f_name ;
        private string l_name ;
        private string phone;
        private string mail;
        private string address;
        private string contactType;

        public int ContactId { get { return this.id; } set { this.id = value; }}
        public string FirstName { get { return this.f_name; } set { this.f_name = value; }}
        public string LastName { get { return this.l_name; } set { this.l_name = value; } }
        public string Phone { get { return this.phone; } set { this.phone = value; }}
        public string Email { get { return this.mail; } set { this.mail = value; }}
        public string Address { get { return this.address; } set { this.address = value; }}
       public string ContactType { get { return this.contactType; } set { this.contactType = value; }}

 



    }
}
