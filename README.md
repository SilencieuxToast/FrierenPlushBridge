# Frieren Plush Bridge

A Lethal Company V80 compatibility fork of HolographicWings' LethalExpansion for [Nuts' FrierenPlush 1.0.4](https://thunderstore.io/c/lethal-company/p/Nuts/FrierenPlush/). It registers both plushies as random scrap through LethalLib.

## Install on the host and every client

1. In r2modman or Thunderstore Mod Manager, install **FrierenPlushBridge** and accept **all dependencies**, including Nuts' FrierenPlush.
2. Launch modded. No manual download or file copying is needed.

**Compatibility:** The original mod brings in LethalExpansion. BepInEx selects this newer, plush-only fork in its place. A log message about skipping the older version is expected. Use a separate profile if you rely on other legacy LethalExpansion modules, moons or settings. Do not combine with LethalExpansionCore.

**Upgrading:** If the manager didn't add the new dependency during an update, install or enable **Nuts-FrierenPlush** in the same profile. Old manual asset folders still work; the managed copy takes priority.

Look for `Registered Frieren (weight 15)` in `BepInEx/LogOutput.log`. The spawn weights are 15 and 1 across all levels, not percentages. There are no spawn keys or debug buttons.

## Source and credits

The [bridge source and Windows build script](https://github.com/SilencieuxToast/FrierenPlushBridge/tree/main/ScrapBridge) are in `ScrapBridge`. Run `.\ScrapBridge\build.ps1` with the game installed in the default Steam library and LethalLib in the `FrierenSolo` r2modman profile. The script produces the Thunderstore ZIP under `ScrapBridge/bin`. The inherited `Build` folder is the old expansion, not the bridge.

Thanks to Nuts for the original mod, Gintoki1234 for the Frieren model, HolographicWings for LethalExpansion, and Evaisa for LethalLib. The SDK and scrap icon come from the MIT-licensed LethalExpansion project. The plush assets are not included. This is an unofficial compatibility fork.
