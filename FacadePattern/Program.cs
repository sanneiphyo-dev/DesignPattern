namespace FacadePattern;

// ၁။ Subsystems (နောက်ကွယ်မှ လုပ်ငန်းအဆင့်ဆင့်)
public sealed class PaymentValidator
{
    public bool Validate(string method, decimal amount)
    {
        if (method is not ("KBZPay" or "CreditCard") || amount is <= 0m)
        {
            Console.WriteLine($"[Validator] Invalid payment request ({method}, {amount:N2} MMK).");
            return false;
        }

        Console.WriteLine($"[Validator] Verified {method} for {amount:N2} MMK.");
        return true;
    }
}

public sealed class FeeCalculator
{
    public decimal Calculate(string method, decimal amount) => method switch
    {
        "KBZPay" => 0m,
        "CreditCard" => decimal.Round(amount * 0.025m, 2, MidpointRounding.AwayFromZero),
        _ => 0m
    };
}

public sealed class PaymentGateway
{
    public void Charge(string method, decimal totalAmount)
    {
        Console.WriteLine($"[Gateway] Paid {totalAmount:N2} MMK using {method}.");
    }
}

public sealed class ReceiptNotifier
{
    public void Send(string method, decimal totalAmount)
    {
        Console.WriteLine($"[Receipt] Sent {method} receipt ({totalAmount:N2} MMK).");
    }
}

// ၂။ Facade (Subsystem များကို Method တစ်ခုတည်းဖြင့် စုစည်းပေးခြင်း)
public sealed class PaymentFacade
{
    private readonly PaymentValidator _validator = new();
    private readonly FeeCalculator _feeCalculator = new();
    private readonly PaymentGateway _gateway = new();
    private readonly ReceiptNotifier _notifier = new();

    public void Pay(string method, decimal amount)
    {
        if (!_validator.Validate(method, amount))
        {
            return;
        }

        decimal fee = _feeCalculator.Calculate(method, amount);
        decimal totalAmount = amount + fee;

        Console.WriteLine($"[Facade] Processing {method} (Amount: {amount:N2} MMK, Fee: {fee:N2} MMK)");
        _gateway.Charge(method, totalAmount);
        _notifier.Send(method, totalAmount);
    }
}

// ၃။ Usage (Client က PaymentFacade တစ်ခုတည်းကိုသာ ခေါ်သုံးခြင်း)
internal static class Program
{
    private static void Main()
    {
        PaymentFacade payment = new();

        payment.Pay("KBZPay", 50_000m);
        Console.WriteLine();
        payment.Pay("CreditCard", 120_000m);
    }
}
