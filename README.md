# Pi3D Example Mini-project

<img width="1414" height="2000" alt="Kill the zombies! (1)" src="https://github.com/user-attachments/assets/dc74afd8-838a-4bfb-8fc9-36b566a4563b" />


## Overview of the Game
The game is inspired by the genre of zombie games. It started out as a worse version of "Call Of Duty : Zombies", but ended up being different from the game, since there is only one wave of zombies at this moment. as well as a lack of doors and crates to open. It would be possible to add more levels and waves with more time.

The goal of the game is to kill all zombies, which loads the "Winning" scene. By getting killed, it instead loads an "Ending" scene. There is an option to retry, which loads the level again.

Main parts of the gameplay includes:
-	The player - the game is first person and is therefore viewed from the players point of view. The player can move with WASD and sprint using SHIFT.
-	Camera – pivoting around the center of the playfield and rotated around with the mouse. Zooming is done with the mouse scroll
-	Gun/shooting – The player has a gun and it has 30 bullets in each magazine and the amount left in the magazine is shown with text on the screen at all times.. the gun can be reloaded so the player gains 30 more bullets. Each shot does 10 damage to the enemy/zombie. It also has burst, so the player can hold the button to keep firing. There is also a crosshair that gets bigger and red whenever a shot hits an enemy as visual feedback.
-	Enemies/Zombies - There are zombies scattered around the level and every one of them is targeting the player from the player starts moving. The goal of the game is to kill all of them. 
-	The world/Level - the level is a smaller arena filled with walls, ramps, platforms, a pipe and a house with windows to shoot out of.
-	Health – the player had 100 health and each hit by a zombie gives 10 damage! The health is shown with text on the screen at all times.

## Running It
1. Download Unity >= 6000.0.60f1
2. Clone or Download the project 
3. The game requires a computer with a mouse and keyboard

## Project Parts

### Scripts
- PlayerHelath – 
- Zombie – 
- Shoot – 
- Retry– 
- MoveCharacter – 
- ObjectSpawner – 
- ScoreKeeper – 

### Models & Prefabs
- A model of the cheese downloaded from [sketchfab](https://sketchfab.com/3d-models/cheese-78642517ca7e43b495e73509810fbbe1)
- Rat and cat models made with Unity primitives
