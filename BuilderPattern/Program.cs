namespace BuilderPattern;

// 1. Product (object constructed step by step)
public sealed class Burger
{
    public string Bread { get; set; } = string.Empty;
    public string Meat { get; set; } = string.Empty;
    public bool HasCheese { get; set; }
    public bool HasSalad { get; set; }

    public void ShowOrder()
    {
        Console.WriteLine($"Burger: {Bread}, {Meat}, Cheese: {HasCheese}, Salad: {HasSalad}");
    }
}

// 2. Builder (constructs the object step by step)
public sealed class BurgerBuilder
{
    private readonly Burger _burger = new();

    public BurgerBuilder SetBread(string bread)
    {
        _burger.Bread = bread;
        return this; // Return 'this' to allow method chaining
    }

    public BurgerBuilder SetMeat(string meat)
    {
        _burger.Meat = meat;
        return this;
    }

    public BurgerBuilder AddCheese()
    {
        _burger.HasCheese = true;
        return this;
    }

    public BurgerBuilder AddSalad()
    {
        _burger.HasSalad = true;
        return this;
    }

    // Return the final built product
    public Burger Build() => _burger;
}

// 3. Usage
internal static class Program
{
    private static void Main()
    {
        Burger myBurger = new BurgerBuilder()
            .SetBread("Sesame Bun")
            .SetMeat("Beef")
            .AddCheese()
            .Build();

        myBurger.ShowOrder();
    }
}
