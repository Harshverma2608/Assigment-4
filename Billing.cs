using System;

delegate double BillingOperation(double amount);

class Billing
{
    public double ShowTotal(double amt)
    {
        Console.WriteLine($"Original Price: {amt}");
        return amt;
    }

    public double ApplyDiscount(double amt)
    {
        double discounted = amt - (amt * 0.10);
        Console.WriteLine($"After 10% Discount: {discounted}");
        return discounted;
    }

    public double AddTax(double amt)
    {
        double taxed = amt + (amt * 0.18);
        Console.WriteLine($"After 18% GST: {taxed}");
        return taxed;
    }

    public double FinalBill(double amt)
    {
        Console.WriteLine($"Final Payable Amount: {amt}");
        return amt;
    }
}

class Program
{
    static void Main()
    {
        Billing bill = new Billing();

        BillingOperation bo = bill.ShowTotal;
        bo += bill.ApplyDiscount;
        bo += bill.AddTax;
        bo += bill.FinalBill;

        bo(5000);
    }
}
