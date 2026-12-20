using UnityEngine;

// CHILD CLASS 1: an obstacle DECREASES the player's health.
// The touch code (OnTriggerEnter, GetComponent...) is in the base class Interactable.
// It does not override Tick, so it uses the base version (just moves toward the player).
public class Obstacle : Interactable
{
    private void Start()
    {
        destroyAfterUse = true; // after a hit it disappears, so the player is not hit twice
    }

    protected override void Apply(PlayerController player)
    {
        player.TakeDamage(amount); // "amount" comes from the base class (protected)
    }
}
