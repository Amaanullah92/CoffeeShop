using System;

public interface IPaymentProcessor
{
    void ProcessPayment(double amount);
}

public class ConsolePaymentProcessor : IPaymentProcessor
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine("Processing payment of " + amount);
    }
}

public class Menu
{
    public double CoffeePrice { get; private set; }
    public double SandwichPrice { get; private set; }

    public void UpdatePrices(double coffeePrice, double sandwichPrice)
    {
        CoffeePrice = coffeePrice;
        SandwichPrice = sandwichPrice;
    }
}

public class CoffeeShop
{
    private readonly Menu _menu;
    private readonly IPaymentProcessor _paymentProcessor;

    public CoffeeShop(Menu menu, IPaymentProcessor paymentProcessor)
    {
        _menu = menu;
        _paymentProcessor = paymentProcessor;
    }

    public void ProcessOrder(string customerName, bool wantsCoffee, bool wantsSandwich)
    {
        double total = CalculateTotal(wantsCoffee, wantsSandwich);
        PrintOrderSummary(customerName, total);
        ProcessPayment(total);
    }

    private double CalculateTotal(bool wantsCoffee, bool wantsSandwich)
    {
        double total = 0;

        if (wantsCoffee)
        {
            total += _menu.CoffeePrice;
        }
        if (wantsSandwich)
        {
            total += _menu.SandwichPrice;
        }

        return total;
    }

    private void PrintOrderSummary(string customerName, double total)
    {
        Console.WriteLine("Order processed for " + customerName);
        Console.WriteLine("Total amount to pay: " + total);
    }

    public void ProcessPayment(double amount)
    {
        _paymentProcessor.ProcessPayment(amount);
    }

    public void UpdateMenu(double coffeePrice, double sandwichPrice)
    {
        _menu.UpdatePrices(coffeePrice, sandwichPrice);
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        CoffeeShop shop = new CoffeeShop(new Menu(), new ConsolePaymentProcessor());
        shop.UpdateMenu(3.5, 5.0);
        shop.ProcessOrder("Ali", true, true);
        shop.ProcessOrder("Sara", true, false);
        shop.UpdateMenu(4.0, 6.5);
        shop.ProcessOrder("Usman", false, true);
    }
}
