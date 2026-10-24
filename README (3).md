# 2D Roguelike — Snow Theme

A turn-based 2D survival game developed in Unity, following the Unity Learn 2D Roguelike tutorial.

## Chosen Assignment Option

[Enter the exact option number and title from the assignment.]

## Play the Game

**Unity Play:** [Paste your published Unity Play URL here.]

The game targets desktop browsers. Open the published link, wait for the game to load, and click inside the game window to activate keyboard input.

## Gameplay

Explore randomly generated boards, collect food, break obstacles, and fight enemies while trying to reach the exit.

- Actions consume food.
- Food pickups restore food.
- Enemies move toward the player each turn and attack when directly adjacent.
- Move toward an enemy or destructible wall to attack it.
- Reach the exit to advance to the next level.
- Running out of food ends the game.

## Controls

| Input | Action |
|---|---|
| W, A, S, D / Arrow keys | Move or interact with an adjacent obstacle or enemy |
| Enter | Restart after game over |

Movement uses Unity's Input System.

## Run in the Unity Editor

**Unity version:** [Enter the exact Editor version from ProjectSettings/ProjectVersion.txt.]

1. Clone this repository or download and extract its ZIP.
2. Open Unity Hub and add the project folder containing Assets, Packages, and ProjectSettings.
3. Open the project using the Unity version listed above.
4. Wait for Unity to import assets and restore packages.
5. Open the game scene: [Enter the scene path, for example Assets/Scenes/SampleScene.unity.]
6. Press Play.

## Build and Publishing

- Platform: Web
- Configuration: Desktop — Release
- Publishing target: Unity Play
- Published-game link: See “Play the Game” above.

To create a new build:

1. Open File → Build Profiles.
2. Select and activate the Web profile.
3. Ensure the game scene is included and enabled in the Scene List.
4. Select Build and Run and choose a local output folder outside Assets, such as C:/Users/azooo/UnityBuilds/RoguelikeWeb.
5. Test the game in the browser.
6. Use Publish to Play to upload the completed build. If locating it manually, select the folder containing index.html.

## Repository Contents

- Assets: Scripts, scenes, prefabs, sprites, animations, and UI assets.
- Packages: Package dependencies.
- ProjectSettings: Unity project configuration.

Generated folders such as Library, Temp, and Logs are excluded because Unity recreates them.

## Credits

Based on the [Unity Learn 2D Roguelike tutorial](https://learn.unity.com/course/2d-roguelike-tutorial).

Uses sprites and other assets supplied with the tutorial, including the snow theme.

