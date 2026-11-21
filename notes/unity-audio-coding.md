# Coding Unity Audio

It's nice to conceptualize spatial audio as "sound packets" being sent out in rays and hitting our ears, but this is not how audio programming in Unity works. Instead, we only get to specify a _filter_ that will be applied to each audio source.

Suppose source A has three paths to get to the listener: one direct path, one path that bounces off of the left wall, and one path that bounces off of the right wall.

We want to construct a _filter_ that simulates what would happen if the sound waves reached us from all three sources. We apply that filter to our original sound chunk.

So, every frame, we construct a new IR filter for that one sound source. The IR takes into account the three paths, the materials of each bounce on that path, and of course our HRTF.
