# Frieren Plush Bridge

A Lethal Company V80 compatibility fork of HolographicWings' LethalExpansion for [Nuts' FrierenPlush 1.0.4](https://thunderstore.io/c/lethal-company/p/Nuts/FrierenPlush/). It registers both plushies as random scrap through LethalLib. **The original asset file is required separately.**

## Install on the host and every client

1. Use a new r2modman or Thunderstore profile. Install **FrierenPlushBridge** with its dependencies. If upgrading from a manual bridge install, remove the old `LE-ScrapBridge` folder first, keeping a copy of `nuts.lem`.
2. [Download the original FrierenPlush ZIP manually](https://thunderstore.io/package/download/Nuts/FrierenPlush/1.0.4/). Extract only `LethalExpansion/Modules/nuts.lem`. Installing the original through the mod manager pulls in the incompatible legacy loader.
3. In the mod manager, open **Settings → Browse profile folder**. Create `BepInEx/plugins/FrierenAssets` and put `nuts.lem` inside.
4. Keep **LethalExpansion** and **LethalExpansionCore** disabled. Launch modded.

Look for `Registered Frieren (weight 15)` in `BepInEx/LogOutput.log`. The spawn weights are 15 and 1 across all levels, not percentages. There are no spawn keys or debug buttons.

## Source and credits

The [bridge source and Windows build script](https://github.com/SilencieuxToast/FrierenPlushBridge/tree/main/ScrapBridge) are in `ScrapBridge`. Run `.\ScrapBridge\build.ps1` with the game installed in the default Steam library and LethalLib in the `FrierenSolo` r2modman profile. The script produces the Thunderstore ZIP under `ScrapBridge/bin`. The inherited `Build` folder is the old expansion, not the bridge.

Thanks to Nuts for the original mod, Gintoki1234 for the Frieren model, HolographicWings for LethalExpansion, and Evaisa for LethalLib. The SDK and scrap icon come from the MIT-licensed LethalExpansion project. The plush assets are not included. This is an unofficial compatibility fork.
