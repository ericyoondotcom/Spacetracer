# Unity Editor Scripts

## Parsing SOFA files

We can use a `ScriptedImporter` to parse out `.sofa` files into a format that _we_ prefer. This way the parsing is done at compile/build time and the parser code doesn't need to ship with the game

We are using `PureHDF` v1.x to read SOFA files, which are netCDF-4/HDF5 binary files. See [docs](https://apollo3zehn.github.io/PureHDF/reading/index.html)

HDF5 files are kind of like mini filesystems with nested folders (groups) containing files (datasets). HOWEVER, SOFA convention decided to put everything in the root group with names containing dots to indicate heirarchy (e.g. `Data.IR`)

