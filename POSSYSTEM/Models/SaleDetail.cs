using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSYSTEM.Models
{
    public class SaleDetail
    {
        private int saleDId;
        private int sId;
        private int pId;
        private int qty;
        private decimal price;
        private decimal amount;
        private decimal dis;
        public int SaleDetailId { get => saleDId; set => saleDId = value; }
        public int SaleId { get => sId; set => sId = value; }
        public int ProductId { get => pId; set => pId = value; }    
        public int Quantity { get => qty; set => qty = value; }
        public decimal Price { get => price; set => price = value; }    
        public decimal TotalAmount { get => amount; set => amount = value; }
        public decimal Discount { get => dis; set => dis = value; }

    }
}
