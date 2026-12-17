# MG6
1. Does a loop inside Update run across frames?
A for loop runs all its iterations before Update returns. If I spawn five rats in a loop, all five appear in the same frame. A huge loop could delay rendering and cause noticeable lag. To spread the work across frames, I could use a coroutine that yields between iterations.
2. What goes wrong when jumping through platforms?
From the left shelf, jumping straight up lets the cat pass through the solid wooden ceiling and land on top. The code disables the entire cat collider whenever vertical velocity is positive. That means it ignores solid ground too. Only platforms should let the cat jump through them from below.

