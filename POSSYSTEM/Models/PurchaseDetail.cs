namespace POSSYSTEM.Data
{
    public class PurchaseDetail
    {
        private int PD_Id;
        private int Pro_Id;
        private int P_Id;
        private int PD_Quantity;
        private decimal PD_CostPrice;
        private decimal dis;


        public decimal Discount
        {
            get { return dis; }
            set { dis = value; }
        }

        public int PurchaseDetailId
        {
            get { return PD_Id; }
            set { PD_Id = value; }
        }
        public int ProductId
        {
            get { return Pro_Id; }
            set { Pro_Id = value; }
        }
        public int PurchaseId
        {
            get { return P_Id; }
            set { P_Id = value; }
        }
        public int Quantity
        {
            get { return PD_Quantity; }
            set { PD_Quantity = value; }
        }
        public decimal CostPrice
        {
            get { return PD_CostPrice; }
            set { PD_CostPrice = value; }
        }

    }
}