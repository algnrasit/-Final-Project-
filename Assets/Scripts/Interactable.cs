using UnityEngine;

// ABSTRACT BASE CLASS for everything that affects the player when touched.
// "abstract" = you cannot put a plain Interactable in the scene, only its children.
// All the shared "touch" code is written ONCE here.
// It also implements the IResettable interface.
public abstract class Interactable : MonoBehaviour, IResettable
{
    // protected: the child classes can use these fields, other classes cannot.
    [SerializeField] protected int amount = 20;   // damage, heal or speed amount
    [SerializeField] private float behindPlayerZ = -8f;  // when an object gets this far behind, it is recycled
    [SerializeField] private float trackLength = 58f;    // how far forward a recycled object jumps
    protected bool destroyAfterUse = false;      // a child sets this to true if it should disappear

    private Vector3 startPosition;

    private void Awake()
    {
        startPosition = transform.position;
    }

    // ABSTRACT method: no body here. Every child MUST write its own version (override).
    protected abstract void Apply(PlayerController player);

    // VIRTUAL method: called every frame by LevelManager through a List<Interactable>.
    // Base version: move toward the player (the track comes to us, like an endless runner).
    // A child MAY override it and call base.Tick to add spinning or floating.
    public virtual void Tick(float deltaTime, float worldSpeed)
    {
        transform.position += Vector3.back * worldSpeed * deltaTime;

        // Passed the player: jump to the far end of the track and come back again.
        if (transform.position.z < behindPlayerZ)
        {
            transform.position += Vector3.forward * trackLength;
            gameObject.SetActive(true);
        }
    }

    // From the IResettable interface: bring the object back when the level restarts.
    public virtual void ResetState()
    {
        transform.position = startPosition;
        gameObject.SetActive(true);
    }

    // Used by objects with "Is Trigger" on (obstacles, crystals, speed pads).
    private void OnTriggerEnter(Collider other)
    {
        Touch(other.gameObject);
    }

    // Same thing for solid objects ("Is Trigger" off). Nothing in the scene is solid now.
    private void OnCollisionEnter(Collision collision)
    {
        Touch(collision.gameObject);
    }

    // Shared code: find the player, call Apply, hide if needed.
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
            gameObject.SetActive(false); // hidden, not destroyed, so ResetState can bring it back
        }
    }
}
