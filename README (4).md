# 2D Roguelike — Snow Theme

A turn-based 2D survival game developed in Unity, following the Unity Learn 2D Roguelike tutorial.

## Chosen Assignment Option

Unity Learn 2D Roguelike tutorial project, with a playable Web build published on Unity Play.

## Play the Game

**[Play RoguelikeWeb on Unity Play](https://play.unity.com/en/games/6ab568ee-9d7e-4f4b-8a25-15038b7a62b2/roguelikeweb)**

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

Use the exact Unity Editor version recorded in `ProjectSettings/ProjectVersion.txt`.

1. Clone this repository or download and extract its ZIP.
2. Open Unity Hub and add the project folder containing Assets, Packages, and ProjectSettings.
3. Open the project using the version recorded in that file.
4. Wait for Unity to import assets and restore packages.
5. Go to File → Build Profiles → Scene List and open the first enabled game scene listed in the Web profile.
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
4. Select Build and Run and choose a local output folder outside Assets, using a simple path with English folder names.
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

