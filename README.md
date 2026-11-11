# GAM31000 - Scripting for Games

This repository contains my Unity coursework for GAM31000 - Scripting for Games in my BA in Game Design program. It documents my journey through the course and the C# scripting I am learning along the way.

I will update this README after each lesson with what the lesson was intended to teach, what I worked on, and how the scripts in this project connect to those concepts.

## World for Scripting Class

I keep my earlier Unity project in World for Scripting Class/.

### Lesson 1 - Hello World

For this assignment, I created a Hello World script, attached it to a GameObject, and used `Debug.Log` in `Start()` to print "Hello World." in Unity's Console when the scene started. I demonstrated the output to my professor.

The goal was to get our feet wet and start coding: create a C# script, attach it to an object, and see it run. That completed this assignment.

## Prototype 1 for Scripting Class

I keep this Unity prototype in `Prototype 1 For Scripting Class/`, separate from my earlier project. It uses Unity 6000.4.0f1, the course starter assets, and `Assets/Scenes/Prototype 1.unity`.

I have added vehicle movement and a following camera while working through a tutorial:

- `PlayerController.cs` enables an Input System action in `Start()` and reads its `Vector2` value in `Update()`. W/S moves the vehicle forward/backward along its local Z axis, and A/D rotates it around its local Y axis. Both movements use `Time.deltaTime`.
- The saved scene has a WASD 2D Vector binding on `MoveAction`, with `speed` and `turnSpeed` both set to 5 in the Inspector.
- `FollowPlayer.cs` is attached to `Main Camera`, with its `player` field assigned to the vehicle. It updates the camera position in `LateUpdate()` using a fixed world-space offset of `(0, 5, -10)`.

This is my save point before the next tutorial part. I still need to check the Console, WASD movement, steering, and camera follow in Unity; Codex reviewed the saved code and scene but did not run compilation or Play mode. The build scene list still points to the missing `Assets/Scenes/SampleScene.unity`. Before building, I need to replace that entry with `Assets/Scenes/Prototype 1.unity` in Build Profiles.

## Challenge 1 for Scripting Class - Plane challenge

I completed the plane challenge using the provided Unity starter packet. I keep the project at `Challenge 1 for Scripting Class/Challenge 1 for Scripting Class/`, using Unity 6000.4.0f1. I open `Assets/Challenge 1/Challenge 1.unity` to play the challenge.

The goals were constant forward movement, up/down arrow controls for pitch, and a camera that follows beside the plane:

- In `PlayerControllerX.cs`, I changed `Vector3.back` to `Vector3.forward`. Movement and rotation both use `Time.fixedDeltaTime` inside `FixedUpdate()`, bringing the movement to a more reasonable speed. The saved scene uses `speed = 10` and `rotationSpeed = 100`.
- I added `verticalInput` to the rotation calculation so the plane pitches around its local X axis. The script reads `Input.GetAxis("Vertical")`; the input settings support up/down arrows and W/S. I changed Active Input Handling to **Both** after Unity reported an input-system error.
- I assigned the plane to the **Plane** field on `Main Camera`'s `FollowPlayerX` component to fix an unassigned reference error. The camera follows in `Update()` using the plane position plus a fixed world-space offset. My session notes listed `(10, 0, 0)`, but the saved script currently uses `(30, 0, 5)`.
- I created `SpinPropeller.cs` to rotate the propeller around its local Z axis in `Update()`, using `Time.deltaTime`. Its saved spin speed is 500 degrees per second.

I tested the challenge in Unity and confirmed that everything works as intended. Codex checked the saved scripts, scene references, and settings for this documentation update; it did not run Unity or change the implementation. The build scene list still selects `Assets/Scenes/SampleScene.unity`, so I need to select the challenge scene in Build Profiles before building. I also need to reconcile the camera offset in my notes with the saved script.

## Prototype 2 for Scripting Class

I keep this project in `Prototype 2 For Scripting Class/Prototype 2 For Scripting for Games/`, using Unity 6000.4.0f1. I open `Assets/Scenes/Prototype 2.unity`.

I imported the course starter assets and added a farmer, a steak, two cows, and a dog to the scene. I have added player movement, steak launching, automatic animal spawning, trigger collisions, and cleanup when objects leave the play area.

- `PlayerController.cs` enables the Move and Fire input actions in `Start()`. In `Update()`, the left/right arrows move the farmer using the X value of a `Vector2`, scaled by `Time.deltaTime`. Up/down are bound but do not move the farmer. The saved movement speed is 10, with an X range of -10 to 10. The boundary checks happen before movement, so holding an arrow at an edge can leave the player slightly beyond the limit each frame.
- Space triggers the Fire action and creates a copy of the assigned `Steak` prefab at the farmer's position and rotation using `Instantiate()`.
- I keep `Steak`, `Brown_Cow`, `White_Cow`, and `Dog` prefabs in `Assets/Prefabs/`. Each has `MoveForward.cs`, which moves it along its local forward axis in `Update()` using `Time.deltaTime`. The steak's saved speed is 40; each animal's saved speed is 5.
- Each of those prefabs also has `DestroyOutOfBounds.cs`. It removes objects when their world Z position is greater than 30 or less than -10. Crossing the lower limit also prints "Game Over!" in the Console; this message does not stop gameplay.
- `SpawnManager.cs` uses `InvokeRepeating()` in `Start()` to call `SpawnRandomAnimal()` after 2 seconds and every 1.5 seconds afterward. It selects a random `Brown_Cow`, `Dog`, or `White_Cow` prefab and spawns it at X between -20 and 20, Y = 0, and Z = 20, using the prefab's rotation. Spawning no longer requires S. The old `spawnAction` field remains but is unused.
- The animal prefabs have trigger Box Colliders and `DetectCollisions.cs`. Its `OnTriggerEnter(Collider other)` method destroys the animal and the object entering its trigger. The `Steak` prefab has a trigger Box Collider and a Rigidbody with gravity disabled. The script does not filter by tag or object type.
- Active Input Handling is set to **Both**.

Codex reviewed the saved scripts, scene, and prefab references for this documentation update without editing gameplay code. Compilation and Play mode were not run. I still need to check the Console, left/right movement and boundaries, Space launching steaks, the 2-second spawn delay and 1.5-second interval, steak/animal trigger collisions, and cleanup at both Z limits in Unity. I also need to check the Brown_Cow collider alignment, because its saved center is offset from the root, and confirm that the lower-bound message does not stop gameplay.

The project has reported package-file path errors. Codex found that the reported files exist and their paths are 260–271 characters long, making path length the leading explanation, but a fix has not been verified. I still need to check the Console and scene in Unity. Before building, I also need to replace the `Assets/Scenes/SampleScene.unity` entry in Build Profiles with `Assets/Scenes/Prototype 2.unity`.

## Challenge 2 for Scripting Class - Dogs and balls

I completed Challenge 2 using the course starter assets. I keep this project in `Challenge 2 For Scripting Class/Challenge 2 For Scripting Class/`, using Unity 6000.4.0f1. I open `Assets/Challenge 2/Challenge 2.unity`.

- Space launches the assigned dog prefab through `PlayerControllerX.cs`. The Fire input action uses the Input System, with a one-second cooldown between launches.
- `SpawnManagerX.cs` spawns a random ball prefab after one second, then schedules each next ball after a random delay of 3 to 5 seconds. Balls spawn at Y = 30, Z = 0, and a random X between -22 and 7.
- `MoveForwardX.cs` moves objects along their local forward axis using `Time.deltaTime`. The dog prefab has a saved speed of 30.
- `DetectCollisionsX.cs` destroys the object carrying the script when another collider enters its trigger, without filtering by object type.
- `DestroyOutOfBoundsX.cs` removes objects when X is below -30 or Y is below -5, cleaning up dogs and missed balls.

Codex reviewed the saved scripts, scene, prefabs, and Unity version for this documentation update without changing gameplay code. It did not run compilation or Play mode or verify completion against a supplied rubric. Before building, I need to replace `Assets/Scenes/SampleScene.unity` in Build Profiles with `Assets/Challenge 2/Challenge 2.unity`. A final Unity check should cover the Console, Space input and cooldown, random spawning, collisions, and cleanup.

## Mod The Cube V1

I keep this project in `Mod The Cube V1/Mod The Cube V1/`, using Unity 6000.4.0f1. I open `Assets/ModTheCube/Scene.unity`.

I added rotation, blinking, and random color changes to the cube:

- `Assets/ModTheCube/Cube.cs` sets the starting position to `(3, 4, 1)` and local scale to `(1.3, 1.3, 1.3)` in `Start()`. It sets the assigned renderer's material color to RGBA `(0.5, 1, 0.3, 0.4)`.
- `Update()` rotates the cube using `rotationSpeed * Time.deltaTime`. The saved scene sets rotation speed to `(40, 40, 40)` degrees per second, overriding the script default of `(10, 0, 0)`.
- A timer toggles the MeshRenderer on and off every second in the saved scene. Its `blinkInterval` Inspector value is 1, overriding the script default of 2. Rotation continues while the cube is hidden.
- Each time the renderer turns back on, the script chooses random red, green, and blue values between 0 and 1 and sets alpha to 1. The initial color uses alpha 0.4; later colors use full opacity. The saved material uses a transparent surface, and the scene has the script's `Renderer` reference assigned.

There are no player controls in this script. Codex reviewed the saved code, scene, material, Unity version, and build settings and updated documentation without changing gameplay code. Compilation and Play mode were not run. I still need to check the Console, starting position and scale, initial transparency, rotation on all three axes, one-second visibility changes, and random colors when the cube reappears. Before building, I need to replace `Assets/Scenes/SampleScene.unity` with `Assets/ModTheCube/Scene.unity` in Build Profiles.

## Prototype 3 for Scripting Class

I keep this project in `Prototype 3 For Scripting Class/Prototype 3 For Scripting Class/`, using Unity 6000.4.0f1. I open `Assets/Scenes/Prototype 3.unity`.

I have added jumping, a repeating background, automatic obstacle spawning, and collision-based game-over behavior:

- `PlayerController.cs` enables the Jump input action in `Start()`. Space applies an upward impulse to the player's Rigidbody when `isGrounded` is true. Jump force is 10 in the saved scene, and `gravityModifier` is 1.75. `Start()` multiplies global physics gravity by that value. Jumping sets `isGrounded` to false; only a collision with an object tagged `Ground` sets it back to true.
- Colliding with an object tagged `Obstacle` sets `gameOver` to true and prints "Game Over!!!" in the Console. The Ground scene object and Obstacle prefab have the matching tags, which are defined in the project settings. The message can print again on later collisions after game over.
- `MoveLeft.cs` finds the object named `Player` and reads its `PlayerController.gameOver` value. It moves objects left along their local X axis using `Time.deltaTime` while game over is false. The saved Background speed is 2, and the Obstacle prefab speed is 15, overriding the script default of 30. Both stop moving after an obstacle collision.
- `RepeatBackground.cs` is attached to `Background` alongside a Box Collider. In `Start()`, it stores the starting position and half the collider's X size. In `Update()`, it resets the background to its starting position after it moves left beyond that distance. The saved collider width is about 112.8, giving a repeat distance of about 56.4 units.
- `SpawnManager.cs` uses `InvokeRepeating()` to call `SpawnObstacle()` after two seconds and every two seconds afterward. It creates the assigned `Assets/Prefabs/Obstacle.prefab` at `(25, 0, 0)` using the prefab's rotation. The prefab has a Mesh Renderer, Box Collider, Rigidbody, and MoveLeft component.

The obstacles initially spawned outside the camera view and stayed there because the prefab was missing MoveLeft. Codex identified the missing component, I added it in Unity, and I confirmed that the fix worked.

Game over currently stops leftward movement, but spawning continues and Space can still trigger a jump when grounded. Obstacle cleanup is not implemented, so obstacles accumulate. Codex reviewed the saved changes and updated documentation without changing gameplay code or running compilation or Play mode. I still need to check Space jumping and landing, obstacle collisions and the Console message, stopped movement, continued spawning after game over, and a full background loop for visible seams in Unity. Before building, I need to replace `Assets/Scenes/SampleScene.unity` in Build Profiles with `Assets/Scenes/Prototype 3.unity`.

## Class repository

I keep all my GAM31000 projects in this one GitHub repository. My local repository root is Scripting for Games/. Each Unity project has its own subfolder and its own Unity Hub entry. For each new class prototype, I add a project folder here and a section to this README.

## Opening my projects

I add each project separately in Unity Hub using Add > Add project from disk (or Locate). From my Scripting for Games repository root, I select `World for Scripting Class/`, `Prototype 1 For Scripting Class/`, or `Challenge 1 for Scripting Class/Challenge 1 for Scripting Class/`. For Prototype 2, I select `Prototype 2 For Scripting Class/Prototype 2 For Scripting for Games/`. For Challenge 2, I select `Challenge 2 For Scripting Class/Challenge 2 For Scripting Class/`. For Mod The Cube V1, I select `Mod The Cube V1/Mod The Cube V1/`. For Prototype 3, I select `Prototype 3 For Scripting Class/Prototype 3 For Scripting Class/`. All seven projects listed here specify Unity 6000.4.0f1. I keep the existing folder paths and use a separate Hub entry for each project.

I keep shared instructions and this README at the repository root, along with one private, ignored learning log identifying each entry's project.

## AI assistance

I use Codex to help review scripting errors and update this README and my private learning log, using the code, lesson materials, and details I provide. For Prototype 1, Codex explained a case-sensitive input-action name mismatch and reviewed the current movement and camera scripts; it did not edit those scripts during this review. For Prototype 2, Codex explained an undeclared `animalIndex` error and reviewed the corrected spawning script and scene assignments; it did not write or edit gameplay code in that session. For Challenge 1, Codex inspected the saved implementation and updated the documentation from my account of the work and testing; it did not edit the scripts in this session. For the latest Prototype 2 update, Codex explained a mismatched spawn-position name, an extra closing parenthesis, a missing space in a field declaration, and an incomplete method declaration. It reviewed the saved spawning and collision changes and updated documentation without editing gameplay code. These updates are intended to keep the documentation clear and accurate without claiming understanding or progress I have not demonstrated. For Challenge 2, Codex reviewed the saved project and documented my completion report without changing gameplay code or running Unity. My learning log stays local and is excluded from GitHub.

