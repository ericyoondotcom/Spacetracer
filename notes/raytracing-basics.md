# Audio Raytracing Basics

## Vs. Graphics Raytracing

Audio raytracing is very similar to graphics raytracing. As I learned in Professor Ted Kim's graphics class, the basic algorithm of raytracing is:
1. Shoot rays out from the camera
2. Check intersection for all objects in scene. For reflective surfaces, bounce; for translucent surfaces, scatter or warp.
3. When you hit an opaque object, terminate the ray; do a standard Phong lookup for what color it should be given the light sources.

Just replace "light sources" with "sound sources".

Note that there are two major differences:
1. Each object in a scene acts as (a) a mirror (reflects sound waves), (b) an opaque object (absorbs sound wavews), and (c) a translucent object (transmits sound waves)
2. Light waves can be approximated as traveling instantly; sound waves cannot.

## Simplifying Assumptions

These two major differences lead to some worrying computational complexity problems.
- (1) means that for every ray collision, we have to shoot out at least 2 more rays. This means the number of rays grows exponentially with bounces.
- (2) means that we need to do bookkeeping for time/delay (not hard), but it also means we have to *run counterfactuals* in case our sound sources or listener move. If I teleport 5 meters, I have to run the counterfactual of "what sound waves would be arriving right now, given they took _n_ milliseconds to arrive at the speed of sound?". This is especially troubling given that we traditionally shoot rays from the camera, not from the sound sources.

So, we make the following assumptions/simplifications:
1. For every ray collision, we *randomly* choose whether to reflect, absorb, or transmit based on the material's probabilities. This means our ray count stays constant.
2. We assume that the distance our head / sound sources move is small, $\Delta x \ll 1$.

## Put it together

> **Subroutine: point-to-source**
>
> _This is like the step in graphics raytracing where we calculate the Phong shading as a closed-form expression for a point on an object. Instead of shadow rays, we just calculate whether anything is between the sound source and the point._
> - For each sound source:
>   - Run line-cast test from point to source
>   - If line-cast test doesn't hit anything:
>       - Add ray to sound source 

> **Audio Raytracing Algorithm**
> - Run `point-to-source` before shooting any rays (in the case the source can be heard without reflections)
> - For each ray on a unit sphere:
>   - While bounces < `max # bounces`:
>       - Choose action `{reflect, scatter, transmit, absorb}` with random probability defined by material
>           - Case `reflect`: reflect the ray
>           - Case `scatter`: bounce the ray in a random direction and run `point-to-source`
>           - Case `transmit`: pop the ray out the other side of the object
>           - Case `absorb`: return

> **Source Filter Algorithm**
> - For each ray, convolve it with the appropriate HRTF, and add the sample to the buffer.

## An Optimization Trick

After we run our raytracing algorithm, each source should get a list of rays that can hear it. This could be anywhere from a direct line-of-sight to five bounces.

This could be on the order of hundreds, and HRTF convolution is expensive. However, we can use a trick:
$$
\text{conv}(x, g_1 \cdot \text{h\_front\_left}) + 
\text{conv}(x, g_2 \cdot \text{h\_back\_left}) + \dots
\\=
\text{conv}(x, g_1 \cdot \text{h\_front\_left} + g_2 \cdot \text{h\_back\_left} + \dots)
$$

that means, instead of doing _n_ convolutions for _n_ rays, we can combine the IRs into one big IR and just do one convolution!


## Sources

Professor Kim's graphics class; Live conversation with Prof. Elliot Canfield-Dafilou; and Claude.