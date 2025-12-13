using System;
namespace ControlWork;

public interface IItem
{
    bool Use(object target);
    double GetWeight();
    int GetPrice();
}

public abstract class ItemBase : IItem
{
    public string Name { get; protected set; }
    public double Weight { get; protected set; }
    public int Price { get; protected set; }

    protected ItemBase(string name, double weight, int price)
    {
        Name = name;
        Weight = weight;
        Price = price;
    }
}
