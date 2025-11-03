using System;

class Product
{
    public double Price { get; set; }
    public double Discount { get; set; }

    public double FinalPrice()
    {
        return Price - (Price * Discount / 100);
    }
}

/*class Program
{
    static void Main()
    {
        Product p = new Product { Price = 2000, Discount = 10 };

        Console.WriteLine($"Original Price: {p.Price}");
        Console.WriteLine($"Discount: {p.Discount}%");
        Console.WriteLine($"Final Price: {p.FinalPrice()}");
    }
}*/
