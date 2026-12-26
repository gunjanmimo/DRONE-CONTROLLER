using UnityEngine;

/// <summary>A stand where parcels are picked up or delivered.</summary>
public class DeliveryLocation : LandingSpot
{
    #region Variables
    [Tooltip("What customers order from here. Leave empty if this place only receives deliveries.")]
    [SerializeField] private string[] items = new string[0];
    [Tooltip("Where a parcel stands on the shelf.")]
    [SerializeField] private Transform parcelSpot;

    public string[] Items { get => items; }
    public bool SendsOrders { get => items.Length > 0; }
    public Transform ParcelSpot { get => parcelSpot; }
    #endregion
}
