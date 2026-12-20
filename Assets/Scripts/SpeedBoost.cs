using UnityEngine;

// CHILD CLASS 3: a speed pad makes the player FASTER and then disappears.
public class SpeedBoost : Interactable
{
    [SerializeField] private float bobHeight = 0.25f;
    [SerializeField] private float bobSpeed = 3f;

    private float startY;
    private float time;

    private void Start()
    {
        startY = transform.position.y;
        destroyAfterUse = true;
    }

    protected override void Apply(PlayerController player)
    {
        player.MoveSpeed += amount; // the guard in the MoveSpeed setter keeps it <= maxSpeed
        Debug.Log("Speed boost! Speed: " + player.MoveSpeed);
    }

    // Override of the virtual Tick: move like the parent, and also float up and down.
    public override void Tick(float deltaTime, float worldSpeed)
    {
        base.Tick(deltaTime, worldSpeed);
        time += deltaTime;
        Vector3 position = transform.position;
        position.y = startY + Mathf.Sin(time * bobSpeed) * bobHeight;
        transform.position = position;
    }

    // Override of ResetState: keep the parent's behaviour, then add our own.
    public override void ResetState()
    {
        base.ResetState();              // parent: back to the start position, SetActive(true)
        time = 0f;
    }
}
