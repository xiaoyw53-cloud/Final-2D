# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
#### One problem I had was keeping the guide’s clue on the screen while the player explored the map. The first day’s clue tells the player to look for a blue herb at night. I wanted the player to be able to read that clue again after walking away from the guide. I also needed to show short messages like “Press E to talk” and “Night has fallen.” If all of these messages used the same text box, a new message could replace the clue.
#### I gave the clue its own text field in the HUD class. When the player presses E near the guide, GameController.Talk() sets _hasClue to true and calls RefreshObjective(). That method shows the herb’s name, the clue, and the player’s progress. Short messages use a separate field. Now the player can talk to the guide, walk away, and wait for night while the clue stays visible.

### Milestone 2
#### One technical problem I encountered was accidentally selecting Clean Build in Unity and choosing the wrong output folder. After that, almost everything in my Assets folder disappeared except for the Main scene. My scripts, sprites, animations, and sound effects were missing. At first, I thought I had lost my entire game. However, I realized that the Main scene was still there, so I started thinking about how to restore the missing resources. For example, my GameController.cs script contains a StartGame() method that starts the background music and prepares the game. Without this script, the game could not function properly.
#### To solve this problem, I used a backup of my project to restore the missing assets and their original .meta files. This helped Unity reconnect the resources to the objects in my Main scene. After restoring the project, I created a separate folder called “web” and used it as the output folder for my new Web build. I successfully generated the new build. From this experience, I learned how important it is to keep backup copies of my project and always double-check the output folder before building a game.

## Playtesting Reports
### Milestone 1
#### Report 1
TODO.

#### Report 2
TODO.

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
