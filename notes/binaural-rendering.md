# Binaural Rendering

## SOFA convention HRTF files

`SimpleFreeFieldHRIR` is the one we want to support, it's the most widely recorded format.

Data is time-domain (not frequency domain) impulse response. You *could* do a FFT to convert it to a frequency response, but it's easier to keep it in time domain and convolve with the audio signal.

Sources: [Immersive Sound (Roginska)](https://articles.library.yale.edu/discovery/openurl?institution=01YALE_INST&vid=01YALE_INST:01YALE_INST&rft.mms_id=991010652756608651&u.ignore_date_coverage=true)

## Filtering

First we find the nearest neighbor HRTF measurement to use. This is done in O(n) time, probably a way to improve this but NBD. We could also average the _n_ nearest measurements but that's DTM.

We convolve the current audio chunk with the HRTF-defined filter. Note that this operation returns in $N+1$ _more_ samples than the length of our original chunk. We need to remember to "spill over" into the next audio chunk that's processed, otherwise we'll hear clicks.


## Interaural Delay

Some HRTFs bake interaural delay into the IR data, others give an additional Delay field. Others will do neither and expect us to calculate our own delay heuristic using Woodsworth model of the head, but we'll ignore this case as it's rare.

To add delay, we simply write our filtered output _d_ samples ahead in a buffer. (This probably should be a ring buffer, but I'm too lazy...)