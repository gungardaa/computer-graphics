# Basketball Court Assets

## Imported model

The scene uses a basketball prefab imported from Unity Asset Library.

- **Asset**  Basketball by MarpaStudio
- **Project path**  `Assets/MarpaStudio/Built-In/Prefabs/BasketBall.prefab`
- **Asset ID**  `01a12339-4c39-7d1c-8810-b1053138bcb7`

The source record and import details are in the project-root `ASSET_SOURCES.md`.

## Generated court objects

`AgentScripts/BuildBasketballCourt.cs` creates the court floor and markings, chain-link fence, gate, hoops, scoring triggers, and scoreboard. The saved `Cabin_Main` scene does not depend on imported models in this folder.

## Reserved folders

`Ball`, `Fence`, and `Hoops` are reserved for possible future imports and are currently empty. The present scene uses the imported basketball prefab and project-generated court objects.
