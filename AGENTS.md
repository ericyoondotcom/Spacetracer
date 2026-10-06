# Spacetracer

A raytraced audio plugin for Unity with spatial audio support.

## Project Overview

I aim to create a plugin for the Unity game engine that enables the frictionless implementation of advanced audio techniques into new and existing games. The plugin will utilize physically-based audio computation, including: audio raytracing; realistic interaction of sound waves with scene geometry; customizable materials, defined by physical properties that can be measured in real-world tests; and physical phenomena such as the Doppler effect. Additionally, I seek to implement spatial audio techniques, including the binaural rendering of sounds.

After the plugin is developed, I aim to create a collection of 3D applications demonstrating the advantages of these advanced audio techniques. Some of these demos will involve a virtual reality component.

### Background & Related Works

Audio raytracing and spatial audio technologies, though seldom implemented in commercial games, are well-explored areas. Numerous research papers exist for each of the techniques I will implement; as such, my project is one of implementation rather than discovery. Existing libraries, such as the Steam Audio SDK, demonstrate many of the technologies I plan to include in my project. Nevertheless, making my own plugin from scratch is an excellent learning opportunity, and will allow me to make design decisions that differ from those made by existing libraries. For example, I aim to make my plugin as developer-friendly as possible, requiring little additional setup (“plug-and-play” into any existing Unity game). To ensure I am able to freely license and distribute my code, I will not look at the source of any existing audio library during development; my implementation will be my own, based only on the mathematical and algorithmic descriptions provided by the original research papers.

### Demonstrations

Each “demo app” will showcase a different feature of the audio plugin:

- “Busy road”: Doppler effect  
- “Concert hall”: reverberations and sound reflections  
- “Padded room”: physically-based material properties affecting sound propagation  
- “Cubicles”: sound occlusion by world geometry  
- “Barbershop”: a recreation of the “virtual barber shop” binaural audio demo

Each of these demonstrations will be available as a WebGL app to be played on desktop, or as an app for the Meta Quest.

These demonstrations can be used as signposts marking progress of plugin development. That is, I will continue implementing features until all of the demos feel sufficiently realistic.

### Planned Approaches

My plugin will consist of C# code for Unity, including both game scripts and editor scripts. Beyond standard C# libraries, I do not intend to use any existing audio tools.

My goal is to package my library as a Unity asset, which could later be published on the Unity Asset Store. As such, code must be encapsulated, with a clear distinction between the private internals and the public API for use by game developers.

### Stretch Goals

In the case of remaining time in the project, one additional element I could introduce is a measurement of my plugin’s recreation of real-world sound. For example, I place multiple speakers in different locations around a lecture hall, and use a microphone to record the relative amplitudes of different frequencies at different points around the room. Then, I could recreate the lecture hall in the game engine, assign appropriate materials, and record computed audio output values; I could then compare these output values to the real values obtained using the microphone. This is within the spirit of physically-based rendering; however, its utility to a game developer may be limited as artistic choices often outweigh realism.

## Code Style
- DO NOT LEAVE ANY COMMENTS IN YOUR CODE.
- Use C# style conventions (PascalCase method names, braces on newline, etc).
- Prefer `[SerializeField]` over `public` when exporting variables to the inspector
- Never use `.Find()`; use singletons or serialize component/gameobject references instead
