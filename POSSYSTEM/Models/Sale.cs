using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSYSTEM.Models
{
    public class Sale
    {
       private int SaleId;
       private  DateTime SaleDate;
        private int cusId;
        private  int empId;
        private decimal total;
        private DateTime cat;
        public int SaleID { get => SaleId; set => SaleId = value; }
        public DateTime SaleDATE { get => SaleDate; set => SaleDate = value; }
        public int CustomerId { get => cusId; set => cusId = value; }
        public int EmployeeId { get => empId; set => empId = value; }
        public decimal TotalAmount { get => total; set => total = value; }
        public DateTime CreatedAt { get => cat; set => cat = value; }
    }
}
