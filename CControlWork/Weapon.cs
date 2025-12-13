namespace ControlWork;

public class Weapon : ItemBase
{
    private int _damage;
    public Weapon(string name, double weight, int price, int damage) : base(name, weight, price)
    {
        _damage = damage;
    }
    
    public override bool Use(object target)
    {
        Console.WriteLine($"Вы нанесли {_damage} урона");
    }
}