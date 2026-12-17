// CHILD CLASS 1: an obstacle DECREASES the player's health.
// The touch code (OnCollisionEnter, GetComponent...) is in the base class Interactable.
public class Obstacle : Interactable
{
    protected override void Apply(PlayerController player)
    {
        player.TakeDamage(amount); // "amount" comes from the base class (protected)
    }
}
