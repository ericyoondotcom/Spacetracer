# Audio Materials

Each audio material is able to specify absorption/transmission/scattering/reflection energy percentages, per one of six frequency bands.

Each ray that gets shot out has six floats, specifying how much energy it contains in that band.

When we construct the final IR for each source (which takes into consideration all paths + the HRTF), we apply a final EQ to that IR that is a summation of the EQs encountered by each of the rays that reaches the source.

## Datasets

I used [pyroomacoustics dataset](https://pyroomacoustics.readthedocs.io/en/stable/pyroomacoustics.materials.database.html) for absorption data.

Scattering and transmission were estimated.