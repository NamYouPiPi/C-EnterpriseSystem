using System;

namespace POSSYSTEM.Data
{
    public class Suppliers
    {
        private int S_Id;
        private string S_Name;
        private string S_Phone;
        private string S_Email;
        private string S_Address;

        public int SupplierId
        {
            get { return S_Id; }
            set { S_Id = value; }
        }

        public string SupplierName
        {
            get { return S_Name; }
            set { S_Name = value; }
        }

        public string SupplierPhone
        {
            get { return S_Phone; }
            set { S_Phone = value; }
        }

        public string SupplierEmail
        {
            get { return S_Email; }
            set { S_Email = value; }
        }
        public string SupplierAddress
        {
            get { return S_Address; }
            set { S_Address = value; }
        }
     
    }
}
