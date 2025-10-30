using System;

public class Payments
{
    private int paymentId;
    private int saleId;
    private DateTime paymentDate;
    private string paymentMethod;
    private decimal amount;
    private string currency;
    private string status;
    private decimal pay;
    private decimal returnPay;
    private string notes;
    private DateTime createdAt;


    public Payments()
    {
        paymentDate = DateTime.Now;
        createdAt = DateTime.Now;
        currency = "USD";
        status = "Pending";
    }


    public int PaymentId
    {
        get { return paymentId; }
        set { paymentId = value; }
    }

    public int SaleId
    {
        get { return saleId; }
        set { saleId = value; }
    }

    public DateTime PaymentDate
    {
        get { return paymentDate; }
        set { paymentDate = value; }
    }

    public string PaymentMethod
    {
        get { return paymentMethod; }
        set { paymentMethod = value; }
    }

    public decimal Amount
    {
        get { return amount; }
        set { amount = value; }
    }

    public string Currency
    {
        get { return currency; }
        set { currency = value; }
    }

    public string Status
    {
        get { return status; }
        set { status = value; }
    }

    public decimal AmountPaid
    {
        get { return this.pay; }
        set { pay = value; }
    }

    public decimal ReturnAmountPaid
    {
        get { return returnPay; }
        set { returnPay = value; }
    }

    public string Notes
    {
        get { return notes; }
        set { notes = value; }
    }

    public DateTime CreatedAt
    {
        get { return createdAt; }
        set { createdAt = value; }
    }
}
