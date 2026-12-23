# Strategy Pattern — `ShoppingCart` & `IPaymentStrategy` နမူနာ

ဒီ project က **Strategy Pattern** ကို C# (.NET 10) နဲ့ `Program.cs` တစ်ဖိုင်တည်းမှာ လွယ်လွယ်ကူကူ နားလည်အောင် ရေးသားထားတဲ့ နမူနာ ဖြစ်ပါတယ်။

## အဓိက အစိတ်အပိုင်း (၃) ခု

1. **Strategy Interface (`IPaymentStrategy`)** — ငွေပေးချေမှု နည်းလမ်းတိုင်း လိုက်နာရမယ့် `Pay(decimal amount)` contract။
2. **Concrete Strategies (`KBZPayStrategy`, `CreditCardStrategy`)** — ငွေပေးချေမှု နည်းလမ်းတစ်ခုချင်းစီကို သီးခြား class တွေအဖြစ် ခွဲရေးထားခြင်း။
3. **Context (`ShoppingCart`)** — `SetPaymentMethod(...)` နဲ့ run-time မှာ payment နည်းလမ်းကို ပြောင်းပြီး `Checkout(amount)` ခေါ်သုံးနိုင်ခြင်း။

## Run လုပ်နည်း

```powershell
dotnet run --project DesignPattern\StrategyPattern.csproj
```

### Output

```text
Paid 50000 MMK using KBZPay.
Paid 120000 MMK using Credit Card.
```
