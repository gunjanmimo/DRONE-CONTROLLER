using UnityEngine;

/// <summary>
/// The player's money, in euro cents. It can go below zero: charging and towing are then on credit,
/// so an empty wallet never ends the game.
/// </summary>
public class Wallet : MonoBehaviour
{
    public int Balance { get; private set; }

    public void Add(int amount)
    {
        Balance += amount;
    }

    public void Spend(int amount)
    {
        Balance -= amount;
    }
}
