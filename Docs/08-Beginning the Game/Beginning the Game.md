# Beginning the Game

The core experience of the game is to complete platforming challenges through local cooperative gameplay. Players play as two dwarves connected by a rope, which makes it more difficult for them to jump to higher platforms.

Therefore, in this part, it is very important to design a meaningful and well-planned tutorial.

## Tutorial Objectives

- Players should understand the available controls, including moving (left and right), jumping (up), picking up the gem (down) and throwing the gem.
- Players should understand that their movement ability will be limited when carrying the gem, i.e. they will move more slowly and jump lower than normal.
- Players should understand that their movement is restricted by the rope connecting the two dwarves.
- Players should clearly understand that the game requires them to throw the gem between them to progress through all the levels.

## Tutorial Design Principles

- **Progressive Disclosure:** The available controls should be introduced step by step, rather than all at once. This includes restricting certain actions in the early stages to avoid confusing players. The order of the tutorial will be as follows in the [Tutorial Progression](#tutorial-progression) part.
- **Learning by Doing:** Players will be required to practice each new action before they can move forward. Some simple puzzles will be set up, such as jumping onto a high platform, in which players must use the new mechanics (jumping) they have just learnt.
- **Integrated In-game Tutorial:** The tutorial will take place within the actual game scene rather than on separate instruction screens. Since the controls are simple and intuitive, there is no need to distract players with additional screens.
- **Purely Visual Guidance:** The tutorial will use only icons and visual effects to guide players. Avoiding text will reduce cognitive load and help players stay immersed in the game.

## Tutorial Progression

- **`A`/`D` and `←`/`→`:** Players can move. At this stage, they may find that the rope restricts their movement.
- **`W` and `↑`:** Players can jump. The tutorial will guide them to jump onto a platform.
- **`S` and `↓`:** Players can pick up the gem. The gem will be placed on the platform for players to pick up.
- **`Space` and `Enter`:** Players can throw the gem if they are carrying it. A small platform will be placed so that players must throw the gem to get past it.
- **Rope:** During the whole process, players will gradually discover the difficulties caused by the rope.

## Breakdown of Learning Objectives

| Stage | Learning Objective | Guidance | Player Action | Feedback |
| --- | --- | --- | --- | --- |
| Movement | Learn how to move | Icons | Move the character left and right | The character moves |
| Jump | Learn how to jump | Icons | Jump onto a platform | The character reaches a new platform |
| Pickup | Learn how to pick up the gem | Icons and highlighting of the gem | Stand near the gem and pick it up | The gem appears above the character’s head |
| Throw | Learn how to throw the gem | Icons | Throw the gem onto a platform and then jump onto it | The character reaches a new platform |
