using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSYSTEM.Models
{
    public class Users
    {
        private int id;
        private string uname;
        private string pwd;
        private byte[] image;
        public int UserId { get { return id; } set { id = value; } }
        public string UserName { get { return uname; } set { uname = value; } }
        public string Password { get { return pwd; } set { pwd = value; } }
        public byte[] Image { get { return image; } set { image = value; } }
    }
}
