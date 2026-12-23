using System;

// 1. Strategy Interface (common contract)
public interface IPaymentStrategy
{
    void Pay(decimal amount);
}

// 2. Concrete Strategies (separate implementations for each method)
public class KBZPayStrategy : IPaymentStrategy
{
    public void Pay(decimal amount) =>
        Console.WriteLine($"Paid {amount} MMK using KBZPay.");
}

public class CreditCardStrategy : IPaymentStrategy
{
    public void Pay(decimal amount) =>
        Console.WriteLine($"Paid {amount} MMK using Credit Card.");
}

// 3. Context (accepts a strategy and delegates execution to it)
public class ShoppingCart
{
    private IPaymentStrategy? _paymentStrategy;

    // Allows switching the payment strategy at runtime
    public void SetPaymentMethod(IPaymentStrategy paymentStrategy)
    {
        _paymentStrategy = paymentStrategy;
    }

    public void Checkout(decimal amount)
    {
        if (_paymentStrategy is null)
        {
            Console.WriteLine("Please select a payment method first.");
            return;
        }

        _paymentStrategy.Pay(amount);
    }
}

// 4. Usage
class Program
{
    static void Main()
    {
        var cart = new ShoppingCart();

        // Pay with KBZPay
        cart.SetPaymentMethod(new KBZPayStrategy());
        cart.Checkout(50000);

        // Switch to Credit Card
        cart.SetPaymentMethod(new CreditCardStrategy());
        cart.Checkout(120000);
    }
}
