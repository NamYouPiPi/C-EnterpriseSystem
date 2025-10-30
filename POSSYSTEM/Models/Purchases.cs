using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSYSTEM.Models
{
    public class Purchases
    {
        private int pId;
        private int sId;

        private DateTime pDate;
        private int contactId;


        public int ContactId
        {
            get { return contactId; }
            set { contactId = value; }
        }

        public int PurchaseId
        {
            get { return pId; }
            set { pId = value; }
        }
        public int SupplierId
        {
            get { return sId; }
            set { sId = value; }
        }
       
        public DateTime PurchaseDate
        {
            get { return pDate; }
            set { pDate = value; }
        }
    }
}
