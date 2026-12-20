# Wallhack Project — Unity 4.0.3 (Windows PC)

This folder is the first native Unity port of the browser game. It uses Unity's built-in renderer and legacy input APIs so it remains compatible with Unity 4.0.3.

## Create the Unity project
1. Open Unity 4.0.3 and create a new 3D project.
2. Copy the `Assets` folder from this directory into the new project's root.
3. Create an empty GameObject named `GameBootstrap` and attach `GameBootstrap.cs`.
4. Press Play. The bootstrap creates the industrial arena, first-person player, bots, lighting and basic HUD.

## Controls
- WASD — move
- Mouse — look
- Space — jump
- Left mouse — fire
- R — reload
- Escape — release mouse; click to capture it again

## Port status
This is a playable foundation, not yet a feature-complete conversion. The browser project contains additional weapon models, skins, progression, unlocks, admin controls, ESP/Chams options, scoreboards, audio, effects and online mode. Those systems need separate Unity implementations and testing in the Unity 4.0.3 editor.

## Compatibility notes
- Built-in Render Pipeline (Unity 4 legacy renderer).
- No URP, HDRP, Shader Graph or modern Unity-only APIs.
- The Unity Editor is required to create/import the scene and verify the project on Windows.
