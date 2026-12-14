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

## Scripts
All scripts are in `Assets/Scripts/`.
