/// <summary>One request: carry an item from a shop to a customer for a fixed pay.</summary>
public class DeliveryJob
{
    public DeliveryLocation Pickup { get; }
    public DeliveryLocation DropOff { get; }
    public string Item { get; }
    /// <summary>In euro cents.</summary>
    public int Pay { get; }
    /// <summary>Straight line from pickup to drop-off, in metres.</summary>
    public float Distance { get => Pickup.DistanceFrom(DropOff.transform.position); }

    public DeliveryJob(DeliveryLocation pickup, DeliveryLocation dropOff, string item, int pay)
    {
        Pickup = pickup;
        DropOff = dropOff;
        Item = item;
        Pay = pay;
    }
}
