# SOFA convention HRTF files

`SimpleFreeFieldHRIR` is the one we want to support, it's the most widely recorded format.

Data is time-domain (not frequency domain) impulse response. You *could* do a FFT to convert it to a frequency response, but it's easier to keep it in time domain and convolve with the audio signal.

Sources: [Immersive Sound (Roginska)](https://articles.library.yale.edu/discovery/openurl?institution=01YALE_INST&vid=01YALE_INST:01YALE_INST&rft.mms_id=991010652756608651&u.ignore_date_coverage=true)
