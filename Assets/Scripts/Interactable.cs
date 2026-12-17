using UnityEngine;

// BASE CLASS for everything that affects the player when touched.
// All the shared "touch" code is written ONCE here.
// The child classes (Obstacle, CrystalPickup) only say WHAT happens.
public class Interactable : MonoBehaviour
{
    // protected: the child classes can use these fields, other classes cannot.
    [SerializeField] protected int amount = 20;   // damage or heal amount
    protected bool destroyAfterUse = false;      // a child sets this to true if it should disappear

    // VIRTUAL method: the children override it to do something different.
    protected virtual void Apply(PlayerController player)
    {
        Debug.Log(gameObject.name + " touched the player.");
    }

    // Used by objects with "Is Trigger" on (crystals).
    private void OnTriggerEnter(Collider other)
    {
        Touch(other.gameObject);
    }

    // Used by solid objects (obstacles).
    private void OnCollisionEnter(Collision collision)
    {
        Touch(collision.gameObject);
    }

    // Shared code: find the player, call Apply, destroy if needed.
    private void Touch(GameObject other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null || !player.IsAlive)
        {
            return;
        }

        Apply(player); // runs the CHILD's version (override)

        if (destroyAfterUse)
        {
            Destroy(gameObject);
        }
    }
}
