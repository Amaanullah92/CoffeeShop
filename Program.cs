using System;

public class CoffeeShop
{
    public double coffeePrice;
    public double sandwichPrice;

    public void ProcessOrder(string customerName, bool wantsCoffee, bool wantsSandwich)
    {
        double total = 0;

        if (wantsCoffee)
            total += coffeePrice;
        if (wantsSandwich)
            total += sandwichPrice;

        Console.WriteLine("Order processed for " + customerName);
        Console.WriteLine("Total amount to pay: " + total);
        ProcessPayment(total);
    }

    public void ProcessPayment(double amount)
    {
        Console.WriteLine("Processing payment of " + amount);
    }

    public void UpdateMenu(double coffeePrice, double sandwichPrice)
    {
        this.coffeePrice = coffeePrice;
        this.sandwichPrice = sandwichPrice;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        CoffeeShop shop = new CoffeeShop();
        shop.UpdateMenu(3.5, 5.0);
        shop.ProcessOrder("Ali", true, true);
        shop.ProcessOrder("Sara", true, false);
        shop.UpdateMenu(4.0, 6.5);
        shop.ProcessOrder("Usman", false, true);
    }
}
