![Let's Trade! (Continued)](About/Preview.png)

# Let's Trade! (Continued)

> [!IMPORTANT]
> ## Notice to the original authors
> **If PyxlyTurtle (earthyturtle) or zhrocks11 asks, this mod will be deleted.**
>
> This is an unofficial fork, made because the original has not been updated for current RimWorld versions. It does not claim that the original authors gave their consent. To request removal, open an issue in this repository or comment on the mod's Workshop page.

An independent fork of [Let's Trade!](https://steamcommunity.com/sharedfiles/filedetails/?id=2373633407) for RimWorld 1.6 and 1.7.

It adds 25 caravan and orbital traders and lets you choose how often each trader appears, including the base game's own caravans and trade ships.

## Changes from the original

- Updated for RimWorld 1.6 and 1.7.
- HugsLib and Harmony are not required. Settings are in `Options → Mod Settings → Let's Trade! (Continued)`.
- Trader frequencies use the base game's scale, so traders from DLCs and other mods keep their share.
- Clothing, art, spacer weapon and exotic stock use the game's current trade categories.
- The original's Combat Extended patch is not included.

## Moving from the original mod

Disable the original first; the two cannot run together. Trader def names are unchanged. Frequency settings are not imported, so set them again.

## Building

Run `Source/build.ps1`. It builds both versions and copies only the mod's own files to the game's `Mods/lets-trade-continued` folder; pass `-Game <path>` if RimWorld is installed elsewhere. It needs the Visual Studio Build Tools, the `Krafs.Rimworld.Ref` 1.6.4633 NuGet package, and an installed copy of RimWorld 1.7.

## License

The code of this fork is licensed under the [GNU GPL v3](LICENSE). The trader definitions and translations that come from the original mod are not covered by it; see below.

## Credits and rights

- **PyxlyTurtle (earthyturtle):** original author ([source repository](https://github.com/earthyturtle/LetsTrade))
- **zhrocks11:** maintainer of the later versions
- **Samir Araujo (SujiroKimimame):** this fork

The trader definitions and translations come from the original mod and remain the work of their authors. The original has no formal license file, and its description asks people not to re-upload it without consent. See the notice at the top of this page.
