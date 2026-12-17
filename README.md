# Crystal Parkour

A small 3D parkour game made in Unity 6. You move a cube through a corridor full of obstacles; every obstacle you hit costs health, and the spinning crystals heal you. If your health reaches 0 (or you fall off the map) the game is over.

## Controls
- **W A S D** or **arrow keys**: move
- **Space**: jump

## Roles (Step 1)
- **Main character** = `PlayerController` (the player cube, moved with the keyboard; values set in the Inspector with `[SerializeField]`, start values set in `Start()`)
- **Protected value** = `Health` (setter guard keeps it between 0 and `maxHealth`; calculated property `IsAlive`)
- **Decreases it** = `Obstacle` (hitting an obstacle calls `TakeDamage`)
- **Increases it** = `CrystalPickup` (collecting a crystal calls `Heal`)
- **Data class** = `CrystalData(name, healAmount)` (normal C# class, created with `new` in `CrystalPickup.Start()`)

## Inheritance (Step 2)
- **Base class** = `Interactable : MonoBehaviour`
  - the touch code (`OnTriggerEnter`, `OnCollisionEnter`, `GetComponent`, `Destroy`) is written only once, here
  - virtual method: `protected virtual void Apply(PlayerController player)`
  - protected fields for the children: `amount`, `destroyAfterUse`
- **Child 1** = `Obstacle : Interactable`: overrides `Apply` and calls `player.TakeDamage(amount)`
- **Child 2** = `CrystalPickup : Interactable`: overrides `Apply`, calls `base.Apply(player)` and then `player.Heal(...)`; it sets `destroyAfterUse = true` so the crystal disappears

## Scripts
All scripts are in `Assets/Scripts/`.
