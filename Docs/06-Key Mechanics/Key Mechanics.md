### Key Mechanics

#### Movement

As both players will be using the same keyboard, the movement controls must be kept simple. Each player will have the ability to jump and be able to move left and right. The player characters will make use of rigid bodies to enable physics-based movement – allowing for them to bounce off walls and fall off platforms. There is the possibility of additional controls, such as crouching, however this requires further testing to determine its place within the already established mechanics of the game.



#### Layer Specific Obstacles

As stated in the Character and Settings section, each layer will have a specific obstacle that players must avoid, helping to define the difference between the layers. Obstacles such as explosive magma bubbles, geysers, bouncy mushroom platforms, and cracked platforms, introduce new challenges as the players progress and will help keep them engaged.



#### Rope Connection

The players will be connected by a rope, limiting their movement and allowing them to pull each other along. This will essentially work the same as a collision but in reverse – when players move too far away, their positions and velocities will be resolved to bring them back together. There will also be a visual element to this, the rope will be drawn using a Bézier curve algorithm between the two dwarves and their midpoint, taking into account the slack of the rope based on the distance between the two players.

This mechanic will play well into the idea of local co-op, as both players can only move within a certain distance of each other. This means there will never be a situation where a player is off-screen, and the camera will only have to follow the midpoint between the two players. An example of this mechanic in play could be: if players were on either side of a wall, each navigating a maze of platforms to reach their respective pressure plates, the rope could create a situation in which they must communicate with each other or risk dragging each other off the platforms and falling.



#### Object Interaction

Using a single interaction key each, the players will be able to interact with objects such as the gem. Pressing the key will pick up or drop the object (depending on whether it is currently held), and holding the key for longer lengths of time will throw the object further – allowing players to throw the gem over gaps or to each other. Throughout each layer of the level, there will be puzzles involving pressure plates. These pressure plates will be linked to various doors and moving platforms and will be activated by the player standing on top of them or dropping an object on them. The inclusion of pressure plates will help tie together the rope mechanic and throwable objects – allowing for combinations of these mechanics to be used to solve puzzles.

As an example: one player might place the gem on a pressure plate to activate a moving platform, then stand on the platform with the other player holding a rock and hanging below via the rope. The player below will then drop the rock when they are aligned with another pressure plate – activating a platform that will allow them to travel up to the next section.



#### Character Switching

For single player mode, an additional key will become available to the player that allows them to switch which dwarf they are controlling. Rather than disabling a control scheme for single player, this mechanic will likely just switch the control schemes of the two dwarves. This will allow for the player to pick which control scheme they are more comfortable with (WASD or arrow keys) or allow for the player to use both control schemes (one with each hand) if they feel confident in doing so. The idea of this mechanic is to enable single player functionality whilst not retracting from the local co-op focus of the game.



