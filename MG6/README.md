# Midnight Stacks

A ninja cat hunts a red rat in a library after closing time. Use A/D or the arrow keys to move, Space to jump, Left Shift to attack and R to restart. Walk right to the red rat and face it before striking.

## Devlog

### 1. Does a loop inside Update run across frames?

A for loop runs all its iterations before Update returns. If I spawn five rats in a loop, all five appear in the same frame. A huge loop could delay rendering and cause noticeable lag. To spread the work across frames, I could use a coroutine that yields between iterations.

### 2. What goes wrong when jumping through platforms?

From the left shelf, jumping straight up lets the cat pass through the solid wooden ceiling and land on top. The code disables the entire cat collider whenever vertical velocity is positive. That means it ignores solid ground too. Only platforms should let the cat jump through them from below.

## Unity setup

Open the project in Unity 6000.5.5f1 and open Assets/Scenes/Main.unity. Wait for scripts to compile. The editor creates the Bookshop palette and separate Ground, Platform and Wall tilemaps under Grid. Save Main before committing. The runtime builds the same layout if it has not been saved yet.

To reproduce the ceiling issue, press Space twice at the starting position, waiting for the first landing. The wooden block belongs to Ground. This behavior is intentional for the assignment exercise.

With Web Build Support installed, use MG6 > Build Web for itch.io. Upload Builds/MidnightStacks-Unity-Web.zip as an HTML game. Test the hosted page before submitting its URL.
