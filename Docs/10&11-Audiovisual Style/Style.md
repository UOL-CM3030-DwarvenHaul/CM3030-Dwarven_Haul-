# Style

## Visual

Similar to the original version of Spelunky \[Figure 5], the level will be constructed from 16x16 pixel art tiles, with the dwarves and gem each being one tile in size. To ensure consistency across the whole game, assets will be created using a 5-bit colour palette (32 colours). This will be meshed with the vertical design of Jump King \[Figure 5] – with the horizontal aspect of the level being limited to the width of the screen. Unlike Jump King, the camera will follow the players and cause the level to scroll, meaning that gradual transitions between the layers will be necessary to improve the natural cave-like feel of the level. 

Taking inspiration from Caveblazers \[Figure 6], the level will have both a background and foreground tile grid and make use of tile variants to account for the connections between neighbouring tiles. To make the level design process more efficient, Unity’s rule tiles will be used to automatically determine tile variants based on their neighbours. The dwarves and interactable objects will be rendered between the background and foreground tile layers, allowing for tiles such as vines to be displayed in front of them. The lighting will be consistent across the entire level, and any lighting from torches and lanterns will solely be for aesthetics. 

Like the different areas in Spelunky, each layer of the mine with have different tile sets. The inspiration for these layers (the magma chamber, sulphur springs, fungal caverns, and abandoned mines) came from digital art and real-life caves \[Figure 7]. This inspiration will be used to help guide the creation of the pixel art for each layer.

The in-game UI will be kept simple like Spelunky’s, most likely having an arrow and text to show the direction and distance of the gem from the players if it is off-screen and a text element to tell the players how far up they are in meters (with 1 meter equalling 1 tile).

Overall, this type of art style is simple yet visually appealing – easily being achievable within the allotted timeframe of the project.

## Audio

The main inspiration for the audio design is Hollow Knight, which features clear and responsive sound effects that reinforce the player’s actions, alongside mystical and melodious ambience that defines the dark and tense tone of the game – often acting more like background music. The audio in Hollow Knight has a rather echoey feel to it, which is perfect for the setting of our game – although it is important to ensure that this won’t detract from the clarity of the sound effects for player interactions. Furthermore, it could become confusing if both players make use of the exact same sound effects for movement and interactions. Instead of having to find two different sound effects per player action, we will use pitch to differentiate between them, shifting the pitch higher for one player and lower for the other.

For interactions such as the gem dropping to the ground, we will use thudding sound effects. However, to better fit the dwarven characters, actions such as jumping will produce a grunting sound – which we could possibly record ourselves. Using Hollow Knight’s approach to ambience, we could make environmental sounds, such as magma bubbling or droplets of water splashing, act more like background music to increase the immersion of the game.
