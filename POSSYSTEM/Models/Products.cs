using System;

namespace POSSYSTEM.Data
{
    public class Products
    {
        private int Pro_Id;
        private int C_Id;

        private string Pro_Name;
        private byte[] Pro_Image;
        private string Pro_Unit;
        private decimal Pro_CostPrice;
        private decimal Pro_Saleprice;
        private bool IsActive;
        private DateTime c_at;

        public int ProductId
        {
            get { return this.Pro_Id; }
            set { this.Pro_Id = value; }
        }
        public int CategoryId
        {
            get { return this.C_Id; }
            set { this.C_Id = value; }
        }
        public byte[] ImageProduct
        {
            get { return this.Pro_Image; }
            set { this.Pro_Image = value; }
        }
        public string ProductName
        {
            get { return this.Pro_Name; }
            set { this.Pro_Name = value;}
        }
        public string ProductUnit
        {
            get { return this.Pro_Unit; }
            set { this.Pro_Unit = value;}
        }

        public decimal CostPrice
        {
            get { return this.Pro_CostPrice; }
            set { this.Pro_CostPrice = value;}
        }
        public decimal SalePrice
        {
            get { return this.Pro_Saleprice; }
            set { this.Pro_Saleprice = value;}
        }
        public bool Status
        {
            get { return this.IsActive; }
            set {this.IsActive = value;}
        }
        public DateTime CreateAt
        {
            get { return this.c_at; }
            set { this.c_at = value;}
        }
    }
}
