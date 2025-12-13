namespace ControlWork;

public class Potion : ItemBase
{
    private int _healAmount;

    public Potion(string name, double weight, int price, int healAmount) : base(name, weight, price)
    {
        _healAmount = healAmount;
    }
    
    public override bool Use(object target)
    {
        Console.WriteLine($"Вы восстановили {_healAmount} здоровья");
    }
}