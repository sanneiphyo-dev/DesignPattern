namespace FactoryPattern;

// 1. Product Interface (common contract)
public interface IPayment
{
    void Pay(decimal amount);
}

// 2. Concrete Products (actual implementations)
public sealed class KBZPayPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid {amount:N2} MMK using KBZPay.");
    }
}

public sealed class CreditCardPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid {amount:N2} MMK using Credit Card.");
    }
}

// 3. Factory (creates the right object based on input)
public static class PaymentFactory
{
    public static IPayment Create(string method) => method switch
    {
        "KBZPay" => new KBZPayPayment(),
        "CreditCard" => new CreditCardPayment(),
        _ => throw new ArgumentException($"Unsupported payment method: {method}", nameof(method))
    };
}

// 4. Usage
internal static class Program
{
    private static void Main()
    {
        IPayment kbzPay = PaymentFactory.Create("KBZPay");
        kbzPay.Pay(50_000m);

        IPayment creditCard = PaymentFactory.Create("CreditCard");
        creditCard.Pay(120_000m);
    }
}
