# External components

This repository and its release ZIP contain this plugin and its original scripts only.
They do not contain game files, decompiled game code, Unity libraries, BepInEx binaries,
community runtime archives, user logs, crash dumps, account data or saved settings.

BepInEx 5.4.23.6 is an external dependency downloaded separately from its official release:
https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.6
Its project license is MIT: https://github.com/BepInEx/BepInEx/blob/v5.4.23.6/LICENSE
Its bundled dependencies retain their respective licenses; consult that distribution.

The plugin references BongoCat and Unity assemblies when building, but does not copy
them into its output. BongoCat and Unity belong to their respective owners. This is
an unofficial community plugin and is not affiliated with or endorsed by them.

The tested game's stripped Mono libraries need separate compatible Windows corlibs.
The local prototype used the community archive discussed in BepInEx issue #1144:
https://github.com/BepInEx/BepInEx/issues/1144
Public attachment availability does not establish redistribution permission. That
archive and its libraries are NOT included or automatically downloaded here. Users
must obtain libraries they are authorized to use. See docs/DEPENDENCIES.md.
