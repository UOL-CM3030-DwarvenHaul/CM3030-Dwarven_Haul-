# Evidence of prototyping

We prototyped in four rounds, with the findings of each one shaping the next. The first round tested whether the rope was achievable, the second planned how players would learn the mechanics, the third improved the movement, and the fourth introduced throwing.

## Round 1: Rope Physics

The rope is the core mechanic of the game and was also the greatest technical risk. Joseph therefore created a Unity prototype with two dwarves connected by a rope of a fixed maximum length. When they move too far apart, their positions and velocities are resolved to bring them back within its limit. Only basic movement was implemented at this stage, as its purpose was to test the rope.

Screenshot_1.png

**What we learned:** The rope was achievable within the scope of the project, but the prototype revealed three issues:

- **Rope appearance:** A straight line between the dwarves didn’t look right, as it appeared stiff even when they were standing close together.
- **Tile collisions:** Each tile had its own collider, causing the dwarves to get snagged on the edges between them.
- **Movement:** Dwarves could jump infinitely in mid-air and had no maximum speed. This was enough to test the rope, but would allow players to skip any platforming challenge.

**What changed:** The rope is now drawn as a curve, with its slack based on the distance between the dwarves. A composite collider was added to merge the tiles into one shape, which fixed the snagging. The movement needed more work, so it became the focus of Round 3.

## Round 2: Paper Prototype

Jiafeng created a paper prototype of the tutorial, split into four scenes: movement, jumping, picking up the gem, and throwing it. Each scene shows the keys that players need to press and the result of their actions. This allowed us to discuss the controls before implementing them.

Tutorial_Paper_Prototype.png

**What we learned:** Seeing the controls laid out started a discussion about the number of keys. The paper prototype uses "S" and "Down Arrow" to pick up the gem, but a separate key, such as "Space", to throw it. As both players share a keyboard, and many keyboards only register six keys at the same time, each additional key increases the risk of inputs being missed.

**What changed:** We decided to try using the interact key for throwing as well, reducing the controls to four keys per player. This was then tested in Round 4.

## Round 3: Movement

Philipp reworked the movement to address the issues found in Round 1. Dwarves can now only jump from the ground, accelerate up to a maximum speed, and jump lower if the key is released early. Players can also still jump for a brief moment after leaving a platform, making the controls more forgiving.

**What we learned:** The movement felt more natural and the dwarves were easier to control. We also found that movement and the rope could not be designed separately, as slowing the dwarves down in mid-air would stop them from swinging. Their momentum is therefore kept when no key is pressed.

**What changed:** With the dwarves now behaving predictably, we had a stable base on which to add throwing.

## Round 4: Throwing

Philipp then implemented throwing in two parts, starting with the dwarves and then adding the gem. Both use the single interact key from Round 2: a short press picks up or drops, whilst holding and releasing the key throws.

### Part 1: Throwing Each Other

In the first part, the dwarves could pick up and throw each other.

**What we learned:** A carried player had no way to escape, meaning that one player could effectively take the other hostage. Testing also showed that the mechanic relies on two people acting at the same time. We had considered a single-player mode, but one person would have to switch between both dwarves, which would not allow for a smooth experience.

**What changed:** A carried player can now press their own interact key to break free. As a team, we also decided to focus solely on local co-op, and will design the levels and puzzles around two players working together.

### Part 2: Throwing the Gem

In the second part, the same mechanic was extended to the gem.

Screenshot_2.png

**What we learned:** The gem was difficult to handle whilst it collided with the dwarves, as it would get in their way. We also discussed charging a throw, where holding the key for longer throws the gem further. Without a limit, a player could keep charging indefinitely.

**What changed:** The gem was moved to its own collision layer so that it passes through the dwarves, making it easier to handle. Charging has not been implemented yet, and the prototype currently uses a fixed throwing force. In the next iteration, we plan to add a maximum charge time, after which the gem will be thrown automatically.
