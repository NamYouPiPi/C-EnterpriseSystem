using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSYSTEM.Models
{
    public class Invoice
    {
        // Sale Header Information
        public int SaleId { get; set; }
        public DateTime SaleDate { get; set; }
        public string InvoiceNumber { get; set; }

        // Customer Information
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerAddress { get; set; }

        // Employee Information
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }

        // Sale Details
        public List<InvoiceItemModel> Items { get; set; }

        // Totals
        public decimal SubTotal { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal GrandTotal { get; set; }

        // Payment Information
        public decimal AmountPaid { get; set; }
        public decimal ChangeAmount { get; set; }
        public string PaymentMethod { get; set; }

        // Company Information
        public string CompanyName { get; set; }
        public string CompanyAddress { get; set; }
        public string CompanyPhone { get; set; }
        public string CompanyEmail { get; set; }

        public Invoice()
        {
            Items = new List<InvoiceItemModel>();
            SaleDate = DateTime.Now;
        }
    }
    public class InvoiceItemModel
    {
        public int ItemNo { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }
    }
}
