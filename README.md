# GAM31000 – Scripting for Games

This project contains my coursework for GAM31000 – Scripting for Games in my BA in Game Design program. I am using it to practice C# scripting in Unity as I work through the course assignments.

## Project setup

- Unity Editor: **6000.4.0f1**, recorded in `ProjectSettings/ProjectVersion.txt`.
- Script editor: **VS Code** (intended editor; confirm the external editor selection in Unity).
- Universal Render Pipeline package: **17.4.0**; a render pipeline asset is assigned in Graphics settings.
- Input System package: **1.19.0**; `activeInputHandler` is set to `1` (Input System).
- `Assets/` holds project assets and their `.meta` files, `Packages/` records dependencies, and `ProjectSettings/` records project configuration.

## Current scripts and progress

`Assets/Scripts/Hello World.cs` declares the `HelloWorld` MonoBehaviour. Its `Start` and `Update` methods are empty, so it currently implements no gameplay behavior. The filename differs from the class name, which should be reviewed before attaching it as a component. It has been left unchanged during repository setup.

`Assets/Scenes/SampleScene.unity` exists and is listed in the build settings. It contains Main Camera, Directional Light, and Global Volume objects. No controls or assignment features have been documented yet.

## Open and check the project

1. In Unity Hub, add this project folder and open it using Unity **6000.4.0f1**. Allow the existing packages to resolve and assets to import.
2. In Unity, open **Edit > Preferences > External Tools** and confirm **External Script Editor** points to VS Code.
3. Open `Assets/Scenes/SampleScene.unity` and inspect the Console for import or compilation errors.
4. Enter Play mode, check the Console, and exit Play mode. The empty script has no implemented behavior to test.

Repository setup was checked through file inspection and Git ignore checks using temporary Git metadata. Unity compilation and Play mode have not been verified. Assignment instructions, the rubric, and the course AI-use policy have not been provided.

## AI assistance

Codex inspected the existing project and prepared the repository instructions, starter documentation, and Git exclusions. It did not modify gameplay code, scenes, packages, or project settings. I still need to confirm the instructor's AI-use and disclosure requirements before using AI for substantive assignment solutions.
