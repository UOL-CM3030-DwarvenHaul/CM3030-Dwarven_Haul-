# Evidence of prototyping

Prototyping was split into three parts, each answering a different question: whether the rope was technically achievable, whether the main mechanics could be taught clearly, and whether the game felt good to play.

## Rope Physics Prototype

The rope connection is the core mechanic of the game, and also the greatest technical risk. Therefore, Joseph began by creating a Unity prototype to determine whether it was achievable. In this prototype, two dwarves are connected by a rope with a fixed maximum length. When they move too far apart, their positions and velocities are resolved to bring them back within its limit. The rope itself is drawn as a curve that accounts for slack.

The prototype showed that the rope was achievable within the scope of the project, giving us a foundation on which to build the remaining mechanics.

[ Screeenshot_1 ]

## Paper Prototype

Alongside this, Jiafeng created a paper prototype of a scene from the tutorial. It demonstrates the main mechanics: moving, jumping, picking up and throwing the gem, and being restricted by the rope. Working on paper allowed us to plan how these mechanics would be introduced to players before committing time to building the tutorial in Unity.

[ Tutorial_Paper_Prototype.png ]

## Movement and Throwing Prototype

Philipp then built upon the rope prototype, starting with the player movement. Acceleration and deceleration were added, along with variable jump heights and a short window in which players can still jump after leaving a platform. Momentum is also kept in the air, so that players can swing from the rope.

Following this, the ability to pick up, drop, and throw objects was added using a single interaction key per player. This applies not only to the gem, but also to the dwarves. Players can pick up and throw each other, and a carried dwarf can break free.

[ Screenshot_2 ]

## Design Decision: Co-op Only

We had originally considered supporting both single-player and co-op modes. However, the throwing prototype made it clear that the mechanic relies on two players acting at the same time, one throwing, whilst the other moves into position or catches the gem. A single player would have to switch between both dwarves, which would not allow for a smooth experience. As a team, we therefore decided to focus solely on local co-op, designing the levels and puzzles around two players working together.
