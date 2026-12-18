# Allow Mod Maintainer Update
**Supported versions: 1.6 ~ 1.7**

For updated info and demonstrations check out the [Steam Workshop page](https://steamcommunity.com/sharedfiles/filedetails/?id=3858181381)

This mod unlocks RimWorld's **Upload on Steam** button for mods where you are listed as a Steam Workshop co-author or maintainer rather than the primary owner.

By default, RimWorld checks whether your Steam ID matches the original uploader (`steamAuthor`) and disables the update button locally if it doesn't. However, Steam's backend actually allows listed Workshop contributors to push file updates. This mod patches out RimWorld's local UI restriction so co-authors can update mods directly in-game.

## How to Use
1. Make sure you are added as a **Contributor** on the mod's Steam Workshop page.
2. Place your local mod folder (with `About/PublishedFileId.txt` included) inside RimWorld's `Mods` directory.
3. Enable **Harmony** and **Allow Mod Maintainer Update**, then turn on **Development Mode** in RimWorld's options.
4. Open the **Mods** menu, select the mod you maintain, and click **Upload on Steam** to push your update.

> **Note:** This only unlocks the UI button in RimWorld. Steam still enforces contributor permissions on its servers, so attempting to update a mod you aren't a listed contributor on will fail with an access denied error.
