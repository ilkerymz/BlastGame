# Blast Game

Level-based blast game made for the Dream Games Software Engineering Case Study.

## How to run

1. Open the project with Unity 6000.3.10f1.
2. Open `Assets/Scenes/MainScene`.
3. Select a 9:16 aspect ratio in the Game window and press Play.

To jump to a level, use `Blast > Set Last Played Level...` in the editor menu.

## Structure

- `Assets/Scripts/Core`: game rules in plain C#, with no Unity dependency.
- `Assets/Scripts/Game`: scenes, input, UI and animations.
- `Assets/Scripts/Editor`: editor tools.

The core resolves a tap at once and returns a list of turn steps. `TurnPlayer` plays these steps as animations.

## Decisions

- If there is no valid move on the board, the cubes are shuffled. This does not cost a move.
- The door of a Chalice Box breaks with one damage. The damage source that breaks the door does not collect a chalice.
