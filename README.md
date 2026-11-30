# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
#### One problem I had was keeping the guide’s clue on the screen while the player explored the map. The first day’s clue tells the player to look for a blue herb at night. I wanted the player to be able to read that clue again after walking away from the guide. I also needed to show short messages like “Press E to talk” and “Night has fallen.” If all of these messages used the same text box, a new message could replace the clue.
#### I gave the clue its own text field in the HUD class. When the player presses E near the guide, GameController.Talk() sets _hasClue to true and calls RefreshObjective(). That method shows the herb’s name, the clue, and the player’s progress. Short messages use a separate field. Now the player can talk to the guide, walk away, and wait for night while the clue stays visible.

### Milestone 2
TODO.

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
