using UnityEngine;

// CHILD CLASS 3: a speed pad makes the player FASTER and then disappears.
public class SpeedBoost : Interactable
{
    [SerializeField] private float bobHeight = 0.25f;
    [SerializeField] private float bobSpeed = 3f;

    private Vector3 startPosition;
    private float time;

    private void Start()
    {
        startPosition = transform.position;
        destroyAfterUse = true;
    }

    protected override void Apply(PlayerController player)
    {
        player.MoveSpeed += amount; // the guard in the MoveSpeed setter keeps it <= maxSpeed
        Debug.Log("Speed boost! Speed: " + player.MoveSpeed);
    }

    // Override of the virtual Tick: speed pads float up and down.
    public override void Tick(float deltaTime)
    {
        time += deltaTime;
        transform.position = startPosition + Vector3.up * Mathf.Sin(time * bobSpeed) * bobHeight;
    }

    // Override of ResetState: keep the parent's behaviour, then add our own.
    public override void ResetState()
    {
        base.ResetState();              // parent: SetActive(true)
        time = 0f;
        transform.position = startPosition;
    }
}
