# Spacetracer: A Real-Time Raytraced Spatial Audio Engine

Eric Yoon (eric.yoon@yale.edu)

Advisor: Dr. Michael Shah (michael.shah@yale.edu)

Co-Advisor: Dr. Elliot Canfield-Dafilou (Yale Institute of Sacred Music; elliot.canfield-dafilou@yale.edu)

Department of Computer Science
Yale University
December 11, 2026

## Abstract

While modern video games often implement the latest real-time computer graphics technology, adoption of cutting-edge audio techniques has significantly lagged behind. Two-channel stereo audio with basic inverse-square decay is seen as "good enough."  Modern techniques such as audio raytracing and audio spatialization are well-developed in the research world, yet seldom implemented in commercial video games due to the technical complexity of supporting such systems. I present _Spacetracer_, a spatial audio and audio raytracing plugin for Unity, created with developer experience in mind. Spacetracer is a "plug-and-play" solution to bring the latest audio technology to Desktop 3D and Virtual Reality (VR) apps. 

## Introduction

The Spacetracer plugin implements two main audio technologies: (1) audio raytracing, and (2) binaural spatial audio.

Audio Raytracing is a cousin of 3D Graphics Raytracing, which is a technique conceptualized by pioneers c. 1980 [Turner Whitted,  "An Improved Illumination Model for Shaded Display", Communications of the ACM, 1980]. Sound and light are both able to be represented as rays emanating from sources (lights or speakers) and terminating at the observer (eyes or ears). Sound and light rays are both subject to interactions with materials in the real world: bouncing off of opaque surfaces (reflection/scattering), transmitting through translucent ones, and losing energy due to absorption each bounce. As such, raytracing is suitable for the computation of both realistic graphics and realistic audio.

Spatial Audio is the name for a collection of techniques to enhance the spatial perception of computer-generated sound. In the real world, the anatomy of the human ears and the processing that occurs in the human brain give us the amazing ability to locate the direction and distance of sound sources. Even without visual cues, most humans can pinpoint the angle (relative to their head) and approximate distance of possibly many different sound sources. This may seem surprising, given that we only have two ears; however, the shape of the outer ear, along with occlusion due to the head and torso, gives us additional cues to the location of incoming sounds. By re-creating such anatomical effects with digital signal processing, we can emulate these spatial effects in virtual worlds to enhance a player's perception of their environment.

Spacetracer packages implementations of both of these technologies in a distributable plugin for the Unity3D game engine. Game developers are able to import the Spacetracer package and use pre-built components, without additional code-level setup. With 30% of game developers using the Unity engine [GDC State of the Game Industry 2026], Spacetracer's implementation as a plugin for an existing game engine gives it broad reach. I believe Spacetracer is a welcome, developer-friendly addition to other more technical audio libraries.

### Existing Work

Spacetracer is not the first audio library of its kind. Commercial libraries such as FMOD [https://www.fmod.com/unity] give AAA studios and professionals powerful tools, and open-source software such as Steam Audio [https://valvesoftware.github.io/steam-audio/] exposes many options for developers to tune. Furthermore, many VR platforms offer proprietary solutions [https://developers.meta.com/vr/documentation/unity/meta-xr-audio-sdk-unity/] that are platform-specific.

My goal with Spacetracer was to develop a spatial audio library targeted at hobbyist, student, and indie developers intending to make cross-platform experiences. Professional tools remain the best for large studios, as they provide the greatest flexibility and customization; Spacetracer caters to those who want a "plug-and-play" solution with minimal setup or requisite technical knowledge.

## Background

### Raytracing Algorithms

In this section, I will introduce audio raytracing algorithms in the context of graphical raytracing algorithms, a technology with which many game programmers are already familiar.

#### Results from Graphics Raytracing

There are many graphics raytracing algorithms, but the simplest of them can be described as:
1. For each pixel that the virtual camera should render, shoot a ray with the appropriate 3D rotation
2. For each ray, find its intersection with scene meshes; reflect, transmit, or refract accordingly
3. After a maximum number of bounces, or when an ideal opaque object is hit, conduct a standard Phong [Illumination for Computer Generated Pictures, Bui Tuong Phong] lighting lookup to assign the pixel a final color.

> ![Balls](./resources/raytracing.png)
> 
> A graphical scene, generated using raytracing algorithms. Skybox and program by Eric Yoon.

> ![Rays](./resources/rays-diagram.png)
>
> A diagram depicting the path of a ray. By `Kolibri-enwiki` on Wikimedia Commons (CC BY-SA 2.5).

Some notable and/or unintuitive details:
- Unlike light rays in real life, rays in our algorithm emanate from the eye and land on objects. This is so that we only run computation that is directly relevant to the final image output.
- Light rays do not need to travel and intersect with a light source; step 3 falls back to the standard lighting algorithm used in non-raytraced graphical applications. Otherwise, we would need to cast many more rays, due to the sparsity of the set of rays that ends up terminating at a light source.

[Lectures, CPSC 5780 "Computer Graphics", Dr. Theodore Kim, Yale University]
[Fundamentals of Computer Graphics, Marschner and Shirley, 5th ed.]

#### Application to Audio Raytracing

In the audio world, many of the graphics raytracing concepts apply. Specifically:
- Phong lighting lookups → exact same algorithm (inverse distance rolloff, occlusion check)
- Shadow masking → simple straight-line occlusion check
- Mirror surfaces → soundwave reflection (e.g. marble)
- Opaque surfaces → soundwave scattering (e.g. brick) and absorption (e.g. foam)
- Translucent surfaces → soundwave transmission (e.g. a thin curtain)

However, there are some notable differences:
- We need to shoot rays in all directions on a sphere, instead of in just the directions in front of the camera
- In the audio world, _every_ material is reflective, translucent, and opaque at the same time. That is, no real-world material perfectly blocks transmission, perfectly avoids reflection, or perfectly absorbs sound.

We will see that we need to make simplifying assumptions/changes to our algorithm to account for these.

[https://interactiveacoustics.info/]

#### Limitations

Despite (both audio and graphical) raytracing being somewhat "physically-based," we still make simplifying assumptions. Just as we do not simulate the excitation of individual electrons in graphics raytracing and instead fall back to a Phong lighting lookup in the final step, in audio raytracing, we forgo more accurate yet more computationally inefficient techniques such as finite-difference time-domain methods. 

### Spatial Audio

#### The Science of Spatial Audio

It is widely known that the presence of two ears allows us to determine whether a sound is coming from the left or the right side of our head. One may guess that this is due to differences in amplitude between the left and right ears for a given sound. If the signal coming from the left ear is louder, we reasonably conclude that the sound is on the left side of our head. This effect is called an _interaural intensity difference_ (IID).

Less obvious is the effect of _interaural time differences_ (ITDs). The speed of sound is slow enough for our brains to pick up on timing differences between signals originating from our left and right ears. If you were to hear a waveform played in your left ear, then repeated in your right ear with a slight delay (but with the same amplitude), you may perceive the sound as being on the left side of your head.

The respective contributions of IIDs and ITDs are known to vary by sound frequency. It is understood that IIDs are the dominant discriminator for high frequencies, while ITDs have a greater effect for low frequencies. The brain's utilization of both signals is known as "duplex theory."

ITDs and IIDs give us left-right (stereo) perception, but as you may know from lived experience, you are able to locate whether sounds are high/low or front/back relative to your head. Much of this is due to the shape of the pinnae (outer ear): our cartilage is shaped to bounce and filter sounds so that we are able to innately discern the direction of a sound source on a sphere, rather than simply between left and right. The head and torso also contribute to spatial perception, as they may occlude (certain frequencies of) sounds coming from certain directions.

> ![Spatial Perception](./resources/spatial-perception.png)
> 
> Image from _Immersive Sound_, Roginska. The top two graphics depict ITDs and IIDs and their effect on the time-domain audio waveform. The bottom graphic shows how the outer ear applies a natural filter, shaping the frequency-domain spectrogram of a white noise sample.


Note that ITDs and IIDs have a more outsized effect than that of the outer ear. This creates a "cone of confusion" in which a listener may be unable to tell with certainty whether a sound is coming from in front or behind, when the ITDs and IIDs are not substantial. In the real world, humans are able to resolve this confusion through an instinctive tilt of the head; this reflex does not hold in Desktop 3D programs, which may cause disorientation among players. However, this head tilting response applies naturally to VR environments, which allow head tracking. For this reason, I made sure to develop VR demos alongside traditional Desktop 3D demos.
> ![Tilting Head response](./resources/tilting-head.png)
> 
> Image from _Immersive Sound_, Roginska. A human can resolve a confusing spatial perception by rotating their head, amplifying ITD and IID effects.

["Immersive sound: the art and science of binaural and multi-channel audio", Agnieszka Roginska, ISBN 9781138900004. *Available at the Yale Library]

#### Spatial Audio Rendering Techniques

Depending on the speaker setup of the player, many spatial audio rendering techniques are available. For example, if the player has a home theater setup with speakers physically placed around the listener, they can be used to send different signals to achieve physical spatial separation of sounds.

The rendering technique that we are interested in is called _binaural audio through headphones_. We assume we can play two independent signals to each ear, with zero leakage occurring between channels. Spacetracer currently only supports binaural headphones rendering, although it has been architected in a way such that it is easily extensible with regards to support for other rendering methods.

#### Head-Related Transfer Functions

The filtering effect of the outer ear is not well-represented through equations. As such, the industry-standard method of recreating the effects of the outer ear is through using a Head-Related Transfer Function (HRTF).

HRTFs are collections of Head-Related Impulse Response (HRIR) audio filters, mapping $(\text{direction}, \text{distance}) \rightarrow F$. These HRIRs are recorded using in-ear microphones, worn by a dummy or human subject. An impulse (click) is played at a set of directions and distances, and each physically-filtered signal is recorded.

Given a pre-recorded HRTF, if we want to transform a given sound source, we can find the nearest filter $F$ for the sound source's direction and distance (or find three nearest $F$ and interpolate using barycentric coordinates). We then convolve the audio chunk $S * F$ to apply the filter.

Many HRTFs are freely available on the Internet; a standard in the SOFA conventions specifies the file format of these HRTFs ["SOFA conventions", SOFA conventions wiki, https://www.sofaconventions.org/mediawiki/index.php/SOFA_conventions]. IIDs and ITDs are usually included in the time-domain filters provided in the HRIRs, so no additional computation is necessary to achieve these effects.

### Developing Unity Plugins

The Unity game engine provides an application programming interface (API) to allow engine developers to extend Unity's capabilities. A Unity plugin/package consists of editor scripts (which are used to provide game developers with tooling pre-compilation) and game scripts (which are present in the game's compiled binary).

Spacetracer is a combination of editor scripts (e.g. an HRTF loader and an audio material asset type) and game scripts (e.g. the binaural headphones rendered and the raytracer algorithm).

## Implementation

### Binaural Audio Spatializer

The first step in rendering binaural audio is to load in a set of HRTF measurements. This is achieved through the use of a custom `ScriptableObject` asset type and a `ScriptedImporter` subclass. SOFA files are built on top of the HDF5 file format. The PureHDF C# library [PureHDF on Github: https://github.com/Apollo3zehn/PureHDF] is used to read the HRTF file, then custom code extracts all relevant data.

I define an interface `ISpatialRenderer` that applies a filter to a list of incoming audio sources. This is done for extensibility reasons; although headphones binaural rendering is the only method supported today, I wanted the plugin to be able to be expanded in the future.

The class `BinauralHeadphonesRenderer` implements the above interface, and performs the algorithm of applying the HRTF filter.

My initial implementation resulted in audio artifacts when either the source or listener was moving/rotating quickly. Since HRTFs are a collection of physical measurements, and each measurement represents a discrete point in space, quick movements may cause quick jumps from one measurement point to another. To fix this issue, I implemented a feature to crossfade between HRTFs during movement. 

#### Algorithmic Complexity

For each audio chunk, for each source, one time-domain convolution has to be completed. By the nature of this "sliding window" operation, the computational complexity is upper-bounded by $O(n_\text{chunk} + n_\text{filter})$, the sum of the number of samples in the incoming audio chunk and the HRIR filter respectively.

HRIR filters can be assumed to be short, since they measure the filtered output of a very short click. The length of the chunk is platform-dependent; we assume that the Unity game engine sets a reasonable chunk length given the machine's processing power, such that we never "fall behind."

Note that slowdowns in the audio processing thread have a much more noticeable effect than a slowdown in the raytracing computations; in the former case, the player may hear an audible click, while in the latter case, we might simply use outdated position information.

### Audio Raytracing

We are able to port most of our graphics raytracing algorithm over to audio: bounce rays until they hit an opaque surface, then conduct a Phong shading lookup.

One difference between light and audio complicates our algorithm, however. Recall:

> In the audio world, _every_ material is reflective, translucent, and opaque at the same time. That is, no real-world material perfectly blocks transmission, perfectly avoids reflection, or perfectly absorbs sound.

In the graphics world, such cases are so rare that we are able to simulate each outcome in $\{\text{reflect}, \text{scatter}, \text{transmit}\}$ with a new ray; however, if we were to do this for audio, our algorithm would quickly grow to $O(3^n)$ with respect to the number of bounces. We instead take a probabilistic approach: depending on the audio material's properties, we choose a random outcome of the ray, and only invoke that one branch.

First, to define the algorithm that is analogous to the Phong lookup:
> **Subroutine: Point-To-Source** $PTS(\vec v)$
> - For each sound source with position $\vec s$:
>   - Run a line-cast test from position $\vec v$ to position $\vec s$
>   - If line-cast test returns $\emptyset$:
>       - Add source's contribution to final sound

And now our audio-adapted raytracing algorithm:

> **Audio Raytracing Algorithm**
> 1. Run `Point-To-Source` with $\vec v$ as the camera's position (for line-of-sight sources)
> 2. For each ray on a unit sphere:
>       - Define ray's current position $\vec v$ and direction $\vec d$
>       - For $i = 0; i < \text{max \# bounces}$:
>           - Run raycast; set $\vec v \leftarrow \text{intersection point}$
>           - Run `Point-To-Source` $PTS(\vec v)$ 
>           - Choose action `{reflect, transmit, scatter}` with random probability defined by material
>           - Compute new direction $\vec d$ based on action

Finally, we sum up each contribution from `Point-To-Source`. We run each contribution through an inverse distance rolloff function, where distance represents the total distance the ray traveled in its path. (We are dealing with amplitude, not power, so we apply $1/d$ instead of $1/d^2$.)

#### Algorithmic Complexity

Due to the non-branching nature of the algorithm given our probabilistic approach, our algorithm runs in $O(n)$ time with respect to the number of rays. We are able to arbitrarily increase or decrease the number of rays cast per frame; when building to the Meta Quest mobile platform, reducing this number is sometimes necessary to increase performance.

### Audio Materials

> ![Sound baffles](./resources/baffles.png)
>
> Sound-absorbing foam tiles are often found on the walls of recording studios. (Jason Meredith, Wikimedia Commons via Flickr, CC BY 2.0)

Audio materials in Spacetracer are represented by their behavior probabilities at each of six frequency bands. For each frequency band, the amount of energy absorbed, transmitted, scattered, and reflected is given.

When an audio ray hits a material, it chooses its overall behavior (reflect, scatter, or transmit) based on a random draw, weighted by the total energy for each action over all bands. Ideally, we would split the ray into six (one for each band) and simulate them separately, but this would massively increase computational cost. Based on the chosen behavior, the ray's energy in each band is scaled, and the ray moves on to the next bounce.

When the ray finishes its path and connects with an audio source, it is filtered relative to the amounts of surviving energy in each band.

> ![Concrete](./resources/concrete.png)
>
> The "Concrete" audio material in the Unity inspector.

### Unity Plugin API

Spacetracer provides two editor scripts that define asset types. First is `HrtfData`, which allows the developer to drag in any SOFA HRTF file for use by the spatializer. Second is `SpacetracerMaterial`, which enables the developer to specify an audio material such as "Glass" or "Carpet"; they can start with empirical measurements found online, or tune the materials to their artistic taste.

> ![HRTF asset](./resources/hrtf-asset.png)
>
> An example of an `HrtfData` asset.

The developer can use three main game scripts in their project.
- `SpacetracerListener` attaches to a GameObject that also has the Unity built-in `AudioListener` component. It exposes Inspector properties that allow the game developer to choose which HRTF to use, as well as some quality settings that balance computational efficiency and fidelity.

> ![Listener script](./resources/listener-script.png)
>
> The Spacetracer Listener script.

- `SpacetracerSourceRaytraced` attaches to a GameObject that has an `AudioSource` component, and enables raytracing and spatialization.
- `SpacetracerSourceNonPhysical` is similar, but does not enable raytracing. This can be used for sources that will never be occluded in the game, but still need directionality, such as if the player is hearing narration from an earpiece. This skips the expensive raytracing computation and skips directly to the HRTF filtering step.

> ![Source script](./resources/source-script.png)
>
> The Spacetracer Source script.

- `SpacetracerSurface` is a simple component that allows the developer to assign an audio material to a mesh.

### Unity Audio API

The Unity Audio API exposes an `OnAudioFilterRead` callback, which allows any script to transform an audio chunk before it is played by `AudioSource`. Each `SpacetracerSource` is informed of the current filter it should apply by `SpacetracerListener`. It is given a `List` of all valid raytraced paths from listener to source, along with the final HRTF that is to be applied. It then computes one final filter to apply to the chunk, and returns the filtered chunk in the callback.

[Unity docs: https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/monobehaviour/onaudiofilterread]

## Results

I developed a set of interactive examples to demonstrate the abilities of the Spacetracer plugin. You can view video demos of each of the scenes below on YouTube; please wear headphones to enjoy the full effects of the binaural audio renderer.

### Demonstration: Audio Spatializer

![Playground demo](./resources/playground-demo.png)

The Spatial Playground is a VR scene that allows the player to experience binaural audio. They are able to grab any of three audio sources with their controllers, and physically move them around their head.

Three different sound types are provided: (1) music coming from the radio, (2) human speech from the penguin, and (3) foley coming from the scissors, recreating the classic "Virtual Barber Shop" spatial audio demonstration ["Virtual Barber Shop (Audio...use headphones, close ur eyes)" by LovelyVirus on YouTube; 2007. https://www.YouTube.com/watch?v=IUDTlvagjJA].

The player is encouraged to reposition each audio source by grabbing and placing them around the scene using their handheld controllers. The scissors, in particular, can be held and orbited around the head. Two buttons allow the player to toggle between basic stereo and Spacetracer binaural modes, enabling them to hear the difference in realism.

### Demonstration: Raytracing

![Inspector demo](./resources/inspector-demo.png)

[Watch on YouTube](https://www.YouTube.com/watch?v=wSpi6gFCQWM)

This simple demo shown in the Unity Editor shows how changing a scene's geometry can change the sounds that reach the listener due to raytracing. Walls (allowing zero transmission) are moved around the scene in the Unity inspector, demonstrating reflection, occlusion, and how spatial audio and raytracing go hand-in-hand. 

### Demonstration: Open-World Simulation

![GYA6 demo](./resources/gya6-club.png)
![GYA6 demo](./resources/gya6-room.png)

[Watch on YouTube](https://www.YouTube.com/watch?v=CvpEpRGLppw)

_Grand Yale Adventure VI_ (GYA6) is a small open world, showcasing spatial audio, raytracing, and audio material properties.

The player goes on an adventure starting in their dorm room, to a club, to a barbershop. They are placed in familiar scenarios, such as crossing a busy road with loud traffic, or entering a closed-off room of a dance club. Spacetracer can be toggled on and off so the player can hear the effect of the plugin.

> ![GYA6 demo](./resources/gya6-booth.png)
>
> In a closed-off section of the club (the "merch booth"), glass walls stand between the player and the concert. Glass is configured in the game to partially transmit bass frequencies and block out mid and treble frequencies, leading to a realistic sensation of being walled off from a loud environment. 

### Demonstration: Audio-Based Game

![GhostHunters demo](./resources/ghosthunters-demo.png)

[Watch on YouTube](https://www.YouTube.com/watch?v=MgoMnO1XW2s)

To demonstrate that spatial audio truly enables players to locate sound in 3D space, I developed a game where the objective is to hunt down something that you _can't see_. In GhostHunters, your objective is to find and banish ghosts—but you can't see them unless they're directly in front of your flashlight, one that is scarily prone to running out of charge.

## Future Work

One mechanic that was not implemented into Spacetracer is time-based effects. The bookkeeping of time information for each audio ray would enable effects such as Doppler and echo.

However, this is quite a challenge. If an audio listener (i.e. the player) is moving quickly, we cannot simply delay sounds based on their distance; we have to run a "counterfactual" on what sounds would have reached their _new_ location at the current time. This is potentially avoidable by assuming that the instantaneous movement of sound sources/listeners is small, i.e. $\Delta x \ll 1$. However, this assumption will not hold up in games with fast-moving objects such as racing games.

## Notes

### Code

Code for this project is available on [GitHub](https://github.com/ericyoondotcom/Spacetracer).

### Libraries and Assets Acknowledgement

[PureHDF](https://github.com/Apollo3zehn/PureHDF) is a dependency of Spacetracer and is used under license. (MIT)

The Spacetracer demo apps include assets from the [polyperfect Low Poly Ultimate Pack](https://assetstore.unity.com/packages/3d/props/low-poly-ultimate-pack-54733) which are used under license. (Commercial license granted upon purchase to Eric Yoon)

### AI Use Disclosure

Generative AI assisted in part in the creation of this project. In particular:
- Inline code suggestions were used via GitHub Copilot.
- Chatbots with read-only access to the codebase were used to aid in debugging.
- Agents with read and write access to the codebase were used only during the development of demo scenes.

All documents submitted as part of the CPSC 4900 course were human-written in entirety. Agents were used to re-format the final report from Markdown into LaTeX; care was taken to ensure the integrity of original wording.

## Bibliography
