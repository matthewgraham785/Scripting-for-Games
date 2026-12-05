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

I added a second camera to follow the vehicle. Both `Main Camera` and `Secondary Camera` use `FollowPlayer.cs` to update their position in `LateUpdate()`. I can adjust each camera's world-space offset in the Inspector. The main camera uses `(0, 5, -10)` and the second camera uses `(0.21, 4.98, -0.21)`.

- I use **W/S** to drive forward and backward and **A/D** to steer. The saved `Move` action binds WASD as a 2D Vector. `PlayerController.cs` reads it in `FixedUpdate()`, with speed and turn speed both set to 10 in the scene.
- I press **C** to switch between the two vehicle cameras. The scene's Camera Manager runs CameraSwitcher.cs, which starts on Main Camera and makes one camera GameObject active at a time.
- I still need to test WASD because the script no longer calls `MoveAction.Enable()`. I also need to replace the missing `Assets/Scenes/SampleScene.unity` entry with `Assets/Scenes/Prototype 1.unity` in Build Profiles before building.

I used ChatGPT as required by the camera-switching assignment. I asked how to switch between two Unity cameras with the C key, then added the code and configured the scene myself. I still need to verify compilation and camera switching in Unity.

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

- I move the farmer left and right with the Horizontal input axis and press **Space** to launch a steak. The imported PlayerController.cs takes an inactive steak from the pool and places it at the farmer.
- SpawnManager has ObjectPooler.cs with Steak assigned to **Object To Pool** and **Amount To Pool** set to 20. The pool creates 20 inactive steaks at startup and reuses them as they become available.
- SpawnManager starts spawning random animals after two seconds and repeats every 1.5 seconds. Brown_Cow, White_Cow, and Dog have DetectCollisions.cs, which deactivates the object entering the animal's trigger and destroys the animal. Steak and all three animal prefabs have DestroyOutOfBounds.cs. It deactivates objects past Z = 30 and destroys objects below Z = -10 after logging “Game Over!”
- Active Input Handling is set to **Both**.

Codex checked the saved scripts, scene, and prefab assignments against the pooling checklist. I still need to verify the pool in Play mode by firing, watching a steak deactivate after a hit or a miss, and firing again to see it reused. I removed the duplicate scripts from the three animals already in the scene. Each now has one copy of each script, and the prefab assets still have both scripts for spawned animals.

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

I completed Prototype 3 and am ready to move on to the challenge. I keep this project in `Prototype 3 For Scripting Class/Prototype 3 For Scripting Class/`, using Unity 6000.4.0f1. I open `Assets/Scenes/Prototype 3.unity`.

- Space makes the player jump while grounded and before game over. `PlayerController.cs` uses an Input System action and applies an upward Rigidbody impulse. The saved jump force is 500, and `Start()` multiplies global physics gravity by `gravityModifier`, set to 1.75. Colliding with an object tagged `Ground` allows another jump.
- Jumping triggers the Animator's `Jump_trig`, stops the dirt particles, and plays the assigned jump sound through the player's Audio Source. Landing starts the dirt particles again.
- Hitting an object tagged `Obstacle` sets `gameOver`, plays the explosion particles and crash sound, and sets `Death_b` to true and `DeathType_int` to 1 for the death animation. The script also prints "Game Over!!!" in the Console.
- `MoveLeft.cs` moves the background and obstacles left using `Time.deltaTime` until game over. The saved Background speed is 2 and the Obstacle prefab speed is 15. Obstacles are destroyed after passing X = -15 while gameplay is running.
- `RepeatBackground.cs` resets Background to its starting position after it travels half its Box Collider width, about 56.4 units, to repeat the scenery.
- `SpawnManager.cs` creates the assigned `Assets/Prefabs/Obstacle.prefab` at `(25, 0, 0)` after two seconds and every two seconds afterward. Its game-over check prevents new obstacles after a crash. Jumping and leftward movement also stop after game over.

Codex helped troubleshoot obstacle movement, particle references, and the missing player Audio Source, then reviewed the saved scripts and scene for this documentation update. It did not write or edit gameplay code during this session. The saved scene now includes the player's Audio Source, sound clip assignments, and scene particle references. Codex did not run compilation or Play mode or verify completion against a supplied rubric; a final Unity check should cover jumping and landing, both sounds, particle effects, death animation, stopped spawning and movement, obstacle cleanup, and the background loop.

Before building, I need to replace `Assets/Scenes/SampleScene.unity` in Build Profiles with `Assets/Scenes/Prototype 3.unity`. The current collision code can print the game-over message again on later collisions, and a Ground collision can restart the dirt particles after game over.

## Challenge 3 for Scripting Class - Balloons, bombs, and money

I completed Challenge 3 using the course starter assets. I keep this project in `Challenge 3 for scripting class/Challenge 3 For Scripting Class/`, using Unity 6000.4.0f1. I open `Assets/Challenge 3/Challenge 3.unity`.

- Holding Space applies upward force to the balloon through the Input System in `PlayerControllerX.cs`. The saved scene sets `floatForce` to 10 and `maxHeight` to 10. `LateUpdate()` clamps the balloon to that height and removes upward velocity so it can fall again.
- Ground collisions reset downward velocity and apply an upward impulse while the game is active. The script's default bounce force is 5, and it includes a bounce sound field.
- Collecting money plays fireworks and the money sound, then destroys the money. Hitting a bomb plays the explosion particles and sound, destroys the bomb, and sets `gameOver`.
- `SpawnManagerX.cs` chooses a random assigned prefab after two seconds and every 1.5 seconds afterward while the game is active. Objects spawn at X = 30, Z = 0, and an integer Y from 5 through 14.
- `MoveLeftX.cs` moves objects left using `Time.deltaTime` until game over and removes objects past X = -10 unless they are tagged `Background`. `RepeatBackgroundX.cs` resets the background after it travels half its Box Collider width.

Codex reviewed the saved scripts, scene, Unity version, and Git status and updated documentation without changing gameplay code. It did not run compilation or Play mode or verify completion against a supplied rubric. Before committing, I still need to check the Console, Space input, height limit, ground bounce, sounds and particles, spawning, cleanup, background looping, and stopped movement and spawning after a bomb collision. The saved Player component has no bounce sound assignment, so I need to check that field in Unity and save the scene. Before building, I need to replace `Assets/Scenes/SampleScene.unity` in Build Profiles with `Assets/Challenge 3/Challenge 3.unity`.

## Prototype 4 for Scripting Class

I completed Prototype 4, a roll-the-ball prototype with enemy waves and a knockback powerup. I keep the project in `Prototype 4 For Scripting Class/Prototype 4 For Scripting Class/`, using Unity 6000.4.0f1. I open `Assets/Scenes/Prototype 4.unity`.

- **W/S** or **Up/Down Arrow** rolls the ball forward or backward relative to the camera. **A/D** or **Left/Right Arrow** rotates the camera around the island and changes the direction the ball rolls.
- I start with three enemies and one powerup. Enemies chase the player and disappear after falling below the island. Once all enemies are gone, the spawn manager adds another powerup and spawns the next wave. The saved wave sizes start at 3, then 2, then 3, and increase by one after that.
- Picking up a powerup shows a ring and lets me knock enemies away on contact for seven seconds. The ring stays visible after the knockback expires in the saved version.

Codex helped troubleshoot the camera setup, spawning, and powerup code, including helping edit an earlier version of the knockback logic. The saved collision handler is in `PlayerController.cs`. Codex reviewed the saved project for this README update. Before building, I need to replace `Assets/Scenes/SampleScene.unity` with `Assets/Scenes/Prototype 4.unity` in Build Profiles.

## Challenge 4 for Scripting Class

I keep this project in `Challenge 4 For Scripting Class/Challenge 4 For Scripting Class/`, using Unity 6000.4.0f1. I open `Assets/Challenge 4/Challenge 4.unity`.

- I fixed enemy knockback so hits push enemies away from my ball. Picking up a powerup starts the five-second timer. When it ends, the stronger knockback and the indicator turn off.
- I set waves to start at one enemy and wait until every enemy is gone before spawning the next wave. Each wave adds one enemy and increases enemy speed by 0.5. Enemies look up `Player Goal` by name.
- I added a Spacebar turbo boost. The script can play a particle effect, and I still need to check the empty **Turbo Particles** field on the player in the saved scene.
- I traced the camera tilt to the rolling ball passing its rotation to `Focal Point`. I moved `Focal Point` to the scene root and kept `Main Camera` under it. Both movement and camera rotation use the generated `InputSystem_Actions` class.

Codex reviewed the saved scripts and scene for this documentation update. I still need to confirm which of the two objects named `Player Goal` the enemies target and check the turbo effect in Play mode. Before building, I need to select the Challenge 4 scene in Build Profiles.

## Prototype 5 for Scripting Class

I completed Prototype 5, a game where I click targets as they fly up from the bottom of the screen. I keep the project in `Prototype 5 For Scripting Class/Prototype 5 For Scripting Class/`, using Unity 6000.4.0f1. I open `Assets/Scenes/Prototype 5.unity`.

- I choose **Easy**, **Medium**, or **Hard** on the title screen. Higher difficulties spawn targets more often after the first spawn.
- I left-click good targets to earn points. Clicking a bad target costs one point. Missing a good target ends the round when it reaches `DestroyZone`.
- **Restart** reloads the scene and takes me back to the title screen.

Codex helped debug the DestroyZone trigger and the missing GameOver method. I found and fixed the title screen issue by putting it back under Canvas. Codex reviewed the saved project and updated this README. Before making a build, I need to select the Prototype 5 scene in Build Profiles.


## Challenge 5 for Scripting Class

I completed Challenge 5, a timed target-clicking game. I keep the project in `Challenge 5 for Scripting Class/Challenge 5 For Scripting Class/`, using Unity 6000.4.0f1. I open `Assets/Challenge 5/Challenge 5.unity`.

- I choose **Easy**, **Medium**, or **Hard** to start a 60-second countdown. Harder difficulties spawn targets more often on the four-by-four grid.
- I left-click food to earn points and lose 50 points if I click the skull. Missing a food target can also end the round when it reaches the Sensor.
- **Restart** reloads the scene. Before building, I need to select the Challenge 5 scene in Build Profiles and check the timer, early game over, and restart in Unity. Codex reviewed the saved files for this update.

## Debug The App

I completed Debug The App, an assignment where I fixed errors in a Unity C# script. I keep the project in `DebugTheApp/Debug The App/`, using Unity 6000.4.0f1. I open `Assets/Scene.unity`.

When the scene starts, `CongratScript.cs` displays "Congratulations!" and starts the sparks particle effect. It switches between "Congratulations!" and "All Errors Fixed" about every 1.5 seconds. The scene already has the text and particle references assigned and is enabled in Build Profiles.

Codex reviewed the saved project and helped update this README.

## Counting Prototype for Scripting Class

I started with the counting sample scene from class and turned it into Core Catch, a timed game where I move a bin to catch falling cores. I open the inner `Counting Prototype For Scripting Class/Counting Prototype For Scripting Class/` folder in Unity Hub with Unity 6000.4.0f1, then open `Assets/CoreCatch.unity`.

- I use the **Left Arrow** and **Right Arrow** keys to move the bin under three drop points. The spawner picks a random drop point for each core.
- Each core I catch adds one to the on-screen count. Cores that hit the floor are removed.
- I have 30 seconds to catch as many cores as I can. When time runs out, spawning and scoring stop, and **Restart** appears so I can start a fresh round.

I have Core Catch enabled in Build Profiles. Codex reviewed the saved scripts and scene and helped write this section.

## Class repository

I keep all my GAM31000 projects in this one GitHub repository. My local repository root is Scripting for Games/. Each Unity project has its own subfolder and its own Unity Hub entry. For each new class prototype, I add a project folder here and a section to this README.

## Opening my projects

I add each project separately in Unity Hub using Add > Add project from disk (or Locate). From my Scripting for Games repository root, I select `World for Scripting Class/`, `Prototype 1 For Scripting Class/`, or `Challenge 1 for Scripting Class/Challenge 1 for Scripting Class/`. For Prototype 2, I select `Prototype 2 For Scripting Class/Prototype 2 For Scripting for Games/`. For Challenge 2, I select `Challenge 2 For Scripting Class/Challenge 2 For Scripting Class/`. For Mod The Cube V1, I select `Mod The Cube V1/Mod The Cube V1/`. For Prototype 3, I select `Prototype 3 For Scripting Class/Prototype 3 For Scripting Class/`. For Challenge 3, I select `Challenge 3 for scripting class/Challenge 3 For Scripting Class/`. For Prototype 4, I select `Prototype 4 For Scripting Class/Prototype 4 For Scripting Class/`. For Challenge 4, I select `Challenge 4 For Scripting Class/Challenge 4 For Scripting Class/`. For Prototype 5, I select `Prototype 5 For Scripting Class/Prototype 5 For Scripting Class/`. For Challenge 5, I select `Challenge 5 for Scripting Class/Challenge 5 For Scripting Class/`. For Debug The App, I select `DebugTheApp/Debug The App/`. For Core Catch, I select `Counting Prototype For Scripting Class/Counting Prototype For Scripting Class/`. All fourteen projects listed here specify Unity 6000.4.0f1. I keep the existing folder paths and use a separate Hub entry for each project.

I keep shared instructions and this README at the repository root, along with one private, ignored learning log identifying each entry's project.

## AI assistance

I use Codex to help review scripting errors and update this README and my private learning log, using the code, lesson materials, and details I provide. For Prototype 1, Codex explained a case-sensitive input-action name mismatch and reviewed the current movement and camera scripts; it did not edit those scripts during this review. For Prototype 2, Codex explained an undeclared `animalIndex` error and reviewed the corrected spawning script and scene assignments; it did not write or edit gameplay code in that session. For Challenge 1, Codex inspected the saved implementation and updated the documentation from my account of the work and testing; it did not edit the scripts in this session. For the latest Prototype 2 update, Codex explained a mismatched spawn-position name, an extra closing parenthesis, a missing space in a field declaration, and an incomplete method declaration. It reviewed the saved spawning and collision changes and updated documentation without editing gameplay code. These updates are intended to keep the documentation clear and accurate without claiming understanding or progress I have not demonstrated. For Challenge 2, Codex reviewed the saved project and documented my completion report without changing gameplay code or running Unity. For Challenge 3, Codex reviewed the saved project and updated documentation from my completion report without editing gameplay code or running Unity. For Prototype 4, Codex helped diagnose camera setup and scripting issues and updated the README from the saved project files. My learning log stays local and is excluded from GitHub.


## Week 7 Mission 7 sample project

I started with Unity Learn’s scene flow and data persistence sample. I open `Junior Programmer Starter Files/Junior-Programmer-Starter-Files-U6/` in Unity Hub with Unity 6000.4.0f1. I committed the starter project as a baseline before beginning the tutorials. Codex checked the files and made that local commit at my request.

In the Menu scene, I connected **Start** to `MenuUIHandler.StartNew()`, which loads the Main scene. Codex checked the saved button connection and scene order.

For the between-scenes lesson, I reworked the team color persistence code while following Unity Learn. The saved project uses `MainManager` to carry the selected color from the menu to the main scene. The starter already included that behavior, and the saved Unity files matched the earlier checkpoint. I still need to verify the color carries over in Play Mode.

For the between-sessions lesson, I followed the walkthrough for `[System.Serializable]`, `SaveColor()`, and `LoadColor()`. I used Exit after choosing blue and confirmed that blue returned when I restarted. I repeated the test with green and confirmed that green returned. Codex checked the saved scripts and recorded my test results in Git at my request.

### Week 7 SimpleBreakout data persistence exercise

I built my Week 7 data persistence exercise in a separate Git repository for SimpleBreakout. My local Unity project is in `Junior Programmer Starter Files/Data Persistence Package/`. I added a start menu that carries the player name into gameplay and used PlayerPrefs to preserve the best score and its player's name across sessions.

Codex helped me set up the separate repository, check what belonged in each repository, review my saved Unity files, and prepare the Week 7 commits and README updates.

### Week 7 submission links

- [Mission 7 Unity sample](https://github.com/matthewgraham785/Mission-7-Sample-Submission)
- [SimpleBreakout data persistence exercise](https://github.com/matthewgraham785/Data-Persistence-Package)

I included this [Scripting for Games repository](https://github.com/matthewgraham785/Scripting-for-Games) as my class portfolio. Codex helped me prepare the dedicated Mission 7 repo from my class project history and check which files and commits belonged in each submission.
