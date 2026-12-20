using UnityEngine;

// CHILD CLASS 2: a crystal INCREASES the player's health and then disappears.
// The touch code (OnTriggerEnter, GetComponent, hiding) is in the base class Interactable.
public class CrystalPickup : Interactable
{
    [SerializeField] private string crystalName = "Blue Crystal";
    [SerializeField] private float spinSpeed = 90f;

    // An object of the DATA CLASS.
    private CrystalData data;

    private void Start()
    {
        data = new CrystalData(crystalName, amount); // created with "new"
        destroyAfterUse = true;                      // protected field from the base class
    }

    protected override void Apply(PlayerController player)
    {
        player.Heal(data.HealAmount);
        Debug.Log("Collected " + data.CrystalName);
    }

    // Override of the virtual Tick: move like the parent, and also spin.
    public override void Tick(float deltaTime, float worldSpeed)
    {
        base.Tick(deltaTime, worldSpeed);
        transform.Rotate(0f, spinSpeed * deltaTime, 0f);
    }
}
