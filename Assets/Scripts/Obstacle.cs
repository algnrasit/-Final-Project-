// CHILD CLASS 1: an obstacle DECREASES the player's health.
// The touch code (OnCollisionEnter, GetComponent...) is in the base class Interactable.
// It does not override Tick, so it uses the base version (does nothing, stays still).
public class Obstacle : Interactable
{
    protected override void Apply(PlayerController player)
    {
        player.TakeDamage(amount); // "amount" comes from the base class (protected)
    }
}
