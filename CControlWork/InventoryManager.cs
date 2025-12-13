namespace ControlWork;

public class InventoryManager
{
    double _maxWeight;
    public double MaxWeight
    {
        get { return _maxWeight; }
    }
    double _currentWeight;
    public double CurrentWeight
    {
        get { return _currentWeight; }
    }
    List<IItem> _items;
}