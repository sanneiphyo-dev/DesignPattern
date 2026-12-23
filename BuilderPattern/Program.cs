using System;

public class Burger
{
    public string Bread { get; set; }
    public string Meat { get; set; }
    public bool HasCheese { get; set; }
    public bool HasSalad { get; set; }

    public void ShowOrder() =>
        Console.WriteLine($"Burger: {Bread}, {Meat}, Cheese: {HasCheese}, Salad: {HasSalad}");
}

// 2. Bulder class (responsible for constructing the object step by step)
public class BurgerBuilder
{
    private readonly Burger _burger = new();

    public BurgerBuilder SetBread(string bread)
    {
        _burger.Bread = bread;
        return this; //using this to chaining methods 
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

    // release the final product
    public Burger Build() => _burger;
}

class Program
{
    static void Main()
    {

        var myBurger = new BurgerBuilder()
            .SetBread("Sesame Bun")
            .SetMeat("Beef")
            .AddCheese()
            .Build();

        myBurger.ShowOrder();
    }
}