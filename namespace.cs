namespace ConsoleApp1;
using system;
public class DeliveryTruck : IDeliverable
{
   private string truckName;
   private int currentLoadWeight;
   private int maxLoadCapacity;

   public DeliveryTruck(string name, iint capacity)
    {
        truckName=name;
        maxLoadCapacity=capacity;
        currentLoadWeight=0;
    }

    public string TruckName =>truckName;

public int CurrentLoadWeight
    {
        get=> currentLoadWeight;
        set
        {
            if (value < 0)
            {
                currentLoadWeight =0;
                Console.WriteLine("warning load cannot be negative");

            }
            else if (value > maxLoadCapacity)
            {
                currentLoadWeight = maxLoadCapacity;
                Console.WriteLine("load exceeds capacity");
            }
            else
            {
                currentLoadWeight = value;
            }
        }
    }
    public virtual void StartEngine()
    {
        Console.WriteLine("Delivery truck engine stared");
    }
    public bool RequiresSpecialDocking => false;

    public void LoadCargo(int weight)
    {
        CurrentLoadWeight+= weight;
        Console.WriteLine($"{weight}kg loaded into{TruckName}");
    }
    public void UnoadCargo(int weight)
    {
        CurrentLoadWeight -= weight;
        Console.WriteLine($"{weight}kg unloaded into{TruckName}");
    }
}
}
