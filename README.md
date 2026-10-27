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

## Class repository

I keep all my GAM31000 projects in this one GitHub repository. My local repository root is Scripting for Games/. Each Unity project has its own subfolder and its own Unity Hub entry. For each new class prototype, I add a project folder here and a section to this README.

## Opening my projects

I add each project separately in Unity Hub using Add > Add project from disk (or Locate). I select either `World for Scripting Class/` or `Prototype 1 For Scripting Class/` directly inside my Scripting for Games folder, which is the class repository root. Both projects specify Unity 6000.4.0f1. Both projects are back at their original folder paths. I remove outdated nested Hub listings and add these original paths.

I keep shared instructions and this README at the repository root, along with one private, ignored learning log identifying each entry's project.

## AI assistance

I use Codex to help review scripting errors and update this README and my private learning log, using the code, lesson materials, and details I provide. For Prototype 1, Codex explained a case-sensitive input-action name mismatch and reviewed the current movement and camera scripts; it did not edit those scripts during this review. I still need to confirm the instructor's AI-use and disclosure requirements. These updates are intended to keep the documentation clear and accurate without claiming understanding or progress I have not demonstrated. My learning log stays local and is excluded from GitHub.
