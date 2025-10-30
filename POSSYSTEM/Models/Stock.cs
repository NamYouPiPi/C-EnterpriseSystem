using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSYSTEM.Data
{
    public class Stock
    {
        private int s_id;
        private int p_id;
        private int qty;
        private int reorder;
        private DateTime l_update;
        private int spp_id;




       public int SupplierId 
       {
            get { return this.spp_id;  }
            set { this.spp_id = value; }
       }

        public int StockId { get { return s_id; } set { s_id = value; } }

        public int ProductId { get { return p_id; } set { this.p_id = value; } }
        public int Quantity { get { return qty; } set { qty = value; } }
        public int ReorderLavel { get { return this.reorder; } set { this.reorder = value; } }
        public DateTime LastUpdae { get { return l_update; } set { l_update = value; } }
    }
}
