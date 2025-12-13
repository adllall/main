namespace ControlWork;

public class Armor : ItemBase
{
    private int _defense;
    private int _strengthRequirement;
    public Armor(string name, double weight, int price, int strengthRequirement, int defense) : base(name, weight, price)
    {
        _defense = defense;
        _strengthRequirement = strengthRequirement;
    }

    public override bool Use(object target)
    {
        if (target is int) {
            int heroStrength = (int)target;
            if (heroStrength >= _strengthRequirement)
            {
                Console.WriteLine("Вы экипировали броню"); }
            else{
                Console.WriteLine($"Недостаточно силы! Требуется: {_strengthRequirement}");
                return false;
    }
    }

}