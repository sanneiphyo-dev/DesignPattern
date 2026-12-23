# Design Patterns in C# (.NET 10)

ဒီ repository မှာ Design Pattern တစ်ခုချင်းစီကို Console App သီးခြား project တွေအဖြစ် လွယ်လွယ်ကူကူ ဖတ်ပြီး စမ်းသပ်နိုင်အောင် ရေးသားထားပါတယ်။

---

## 1. Strategy Pattern (`DesignPattern/StrategyPattern.csproj`)

**Strategy Pattern** ဆိုတာ လုပ်ဆောင်ချက်တစ်ခုကို နည်းလမ်းအမျိုးမျိုးနဲ့ လုပ်ဆောင်နိုင်တဲ့အခါ အဲဒီနည်းလမ်းတစ်ခုချင်းစီကို သီးခြား class တွေအဖြစ် ခွဲထုတ်ပြီး runtime မှာ လိုအပ်သလို ပြောင်းသုံးနိုင်စေတဲ့ Behavioral Design Pattern ဖြစ်ပါတယ်။

### အဓိက အစိတ်အပိုင်းများ (`DesignPattern/Program.cs`)
1. **Strategy Interface (`IPaymentStrategy`)** — ငွေပေးချေမှု နည်းလမ်းတိုင်း လိုက်နာရမယ့် `Pay(decimal amount)` contract။
2. **Concrete Strategies (`KBZPayStrategy`, `CreditCardStrategy`)** — နည်းလမ်းတစ်ခုချင်းစီကို သီးခြား class တွေအဖြစ် ခွဲရေးထားခြင်း။
3. **Context (`ShoppingCart`)** — `SetPaymentMethod(...)` နဲ့ run-time မှာ payment နည်းလမ်းကို ပြောင်းပြီး `Checkout(amount)` ခေါ်သုံးနိုင်ခြင်း။

### Run လုပ်နည်း
```powershell
dotnet run --project DesignPattern\StrategyPattern.csproj
```

### Output
```text
Paid 50000 MMK using KBZPay.
Paid 120000 MMK using Credit Card.
```

---

## 2. Builder Pattern (`BuilderPattern/BuilderPattern.csproj`)

**Builder Pattern** ဆိုတာ property တွေ များပြီး ရှုပ်ထွေးတဲ့ object တစ်ခုကို constructor parameter အရှည်ကြီးတွေ မသုံးဘဲ **တစ်ဆင့်ချင်းစီ (step by step)** ရှင်းရှင်းလင်းလင်း တည်ဆောက်နိုင်စေတဲ့ Creational Design Pattern ဖြစ်ပါတယ်။

### အဓိက အစိတ်အပိုင်းများ (`BuilderPattern/Program.cs`)
1. **Product (`Order`)** — တည်ဆောက်မယ့် object (`CustomerName`, `Item`, `Quantity`, `ShippingAddress`, `IsGiftWrapped`, `Note`)။
2. **Builder (`OrderBuilder`)** — `ForCustomer(...)`, `WithItem(...)`, `ShipTo(...)`, `AddGiftWrap()`, `WithNote(...)` လို fluent method တွေနဲ့ အဆင့်ဆင့် တည်ဆောက်ပြီး `Build()` မှာ validation စစ်ပြီး `Order` ပြန်ပေးပါတယ်။
3. **Usage (`Program.Main`)** — optional step တွေ အကုန်ပါတဲ့ `giftOrder` နဲ့ ရိုးရှင်းတဲ့ `simpleOrder` ကို တူညီတဲ့ builder နဲ့ပဲ တည်ဆောက်ပြထားပါတယ်။

### ဘာကြောင့် သုံးသင့်လဲ
- **ဖတ်ရလွယ်ခြင်း:** `new Order("Aung Aung", "Mouse", 2, "...", true, "...")` လို parameter အရှည်ကြီးအစား method နာမည်တွေနဲ့ ရှင်းရှင်းလင်းလင်း ဖတ်လို့ရပါတယ်။
- **Optional Fields:** မဖြစ်မနေ မလိုတဲ့ field တွေ (`AddGiftWrap`, `WithNote`) ကို လိုအပ်မှပဲ ခေါ်သုံးနိုင်ပါတယ်။
- **Validation တစ်နေရာတည်းမှာ:** `Build()` ထဲမှာ လိုအပ်တဲ့ data တွေ စစ်ဆေးနိုင်ပါတယ်။

### Run လုပ်နည်း
```powershell
dotnet run --project BuilderPattern\BuilderPattern.csproj
```

### Output
```text
Customer : Aung Aung
Item     : Wireless Mouse x2
Address  : Yangon, Kamayut Township
GiftWrap : Yes
Note     : Please deliver after 5 PM.

Customer : Su Su
Item     : USB-C Cable x1
Address  : Mandalay, Chanayethazan
GiftWrap : No
Note     : -
```
