
# Classic zombie game - BUT WORSE

<img width="707" height="1000" alt="Kill the zombies! (1)" src="https://github.com/user-attachments/assets/dc74afd8-838a-4bfb-8fc9-36b566a4563b" />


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
- PlayerHelath – this script controls how much helath the player has as well as how much damage they take and when/what happens when they die.
- Zombie – The zombie script controls the navmesh part of them, so they move towards the players position at all times. It also controls their health, kills them when they have no health left, plays a sound as well as triggering the winning scene if all enemys are dead.
- Shoot – the shooting script controls the gun. It controls reloading, the magazine size, how fast it shoot, the range and factors like that. it also plays sounds as feedback for shooting and reloading.
- Retry – A simple scene transition that loads a scene. Used to load the game scene and thereby the level again, so it is playable once again.

### Assets dowloaded from the internet
- First person camera and player capsule.
- Low poly guns. Different ones to choose from with the purpuse of the develeper to have the ability to change the gun and it's stats (in the inspector).
- The zombie prefab with bodyparts and arms.

### Timetable

<img width="276" height="381" alt="Screenshot 2026-12-01 100410" src="https://github.com/user-attachments/assets/941dbbbc-92ff-41a1-93f4-f41c7a199fd0" />


### Clip from the game
[But-Worse (1).gif](https://github.com/user-attachments/assets/f2b37bd9-56cd-46a4-a050-d2dd9fc74b8b)
