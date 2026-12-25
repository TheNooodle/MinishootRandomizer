# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.7.0] - 2026-12-25

### Added

- A new setting called "Shop Mode" has been added.
    - Set how the shops in the game works. Three different values can be set.
    - Bounties : Each merchant have a bounty (for example : "Beat the Dungeon 1 boss"). Fulfilling this bounty allows you to obtain the items for free. Logic of shop locations will correspond to the bounty completion. Known, in-logic bounties will show on the map. Known bounties will show a notification when being completed.
    - Wallets : Restrict the maximum number of number crystal to 10. Two progressive wallets can be obtained from the pool, first to raise the cap to 50, and then to remove the cap entirely. Standard enemies can now randomly drop super crystals. Logic of shop locations will correspond to wallet accessibility (and will adapt according to the "Shop Cost Modifier" setting).
    - Legacy : No changes are made to shops. Every item for sale logically requires the same conditions to beat Dungeon 5 (only in-logic, the items are available for sale just like in the vanilla game).
- Adjusted the way the "Academician" and "Ancient Tablets" work :
    - When the "Shop Mode" setting is set to either "Bounties" or "Wallets", the "Academician" will exchange Super Crystals for XP Crystals. If the "Shop Mode" setting is set to "Legacy", the "Academician" will preserve their vanilla behavior.
    - Initially, the "Academician" will exchange 10 Super Crystals for 10 XP Crystals.
    - The more "Ancient Tablets" you have, the more XP Crystals you will get for 10 Super Crystals (5 additional XP Crystals for each "Ancient Tablet").
    - Collecting an "Ancient Tablet" will now automatically inscribe lore to the statue near the "Acamedician".
    - "Acamedician" and "Ancient Tablet" are now considered "Helpful" instead of "Filler".
- A new setting called "Shuffle Merchants" has been added.
    - When set to true, randomizes the 3 merchants that are not in town. The corresponding merchants are the Frogger, the Jar, and the Bush Merchant.
    - Each shop has an additional location, and the corresponding merchant must be "obtained" in order to use the shop.
    - Note : the "Swamp Shop - Extra" location has been moved to the side of the shop, to make way for the new "Swamp Shop - Front item".
- A new setting called "Use Key Rings" has been added.
    - When set to true, replaces the small keys of each dungeon with a single key ring that gives all the keys of that dungeon.
    - The keyrings follow the "Shuffle Small Keys" option : locked in their dungeon if keys are not shuffled, randomized in the world otherwise.

### Changed

- Some locations and items have been renamed. See [docs/dev/history/0-7-0-renames.md](docs/dev/history/0-7-0-renames.md) for the full list.
    - This means that you may have to change your YAML settings file for Archipelago. Refer to the file above for the replacements.
- Changed the way goals are handled :
    - Removed the locations "Dungeon 5 - Beat the boss" and "Snow - Beat the Unchosen".
    - They are replaced by events named "Dungeon 5 boss beaten" and "Unchosen beaten at Snow" respectively.
- Fixed the Spirit Tower showing a purple skull icon on the map when accessible, while having the complection goal being set to "Dungeon 5 and Snow".
- Fixed the Unchosen Statue at the Abyss Church not being moved when starting a second new save file, while not having restarted the game.
- Fixed various problems regarding the APWorld :
    - Fixed location and item count mismatch under certain setting combination.
    - The APWorld should properly work with Universal Tracker now.

## [0.6.2] - 2026-09-26

### Added

- The map screen can now show the interior of various ingame locations, as well as location markers.
    - The game automatically switch the displayed map to the one corresponding to the player current location.
    - You can use the "Power of time" and "Power of protection" keybindings to switch from one map to another.
- The map screen now shows the goal of the current seed at the top right corner of the screen (e.g. "Objective : Dungeon 5 & Snow").
- The map screen now shows the Locations of the marker pointed at in the top right corner of the screen.
    - You can hover on markers with your mouse, or with the cursor at the center of the screen when on gamepad.
    - Already found Locations are hidden, and the remaining ones are color coded: white when in logic, yellow when out of logic, and dark gray when inaccessible.

### Changed

- Changed the way the map markers are loaded to minimize game freeze.

## [0.6.1] - 2026-09-06

### Changed

- Fixed not being able to unlock Sunken Temple entrance with Split Supershot enabled and not having Flameshot.

## [0.6.0] - 2026-09-05

### Added

- A new setting called "Split Surf" has been added.
    - When enabled, each water type requires its own Surf item to be navigable.
    - When disabled, the normal Surf item unlocks navigation on all water types.
    - Will replace Surf and 4 filler items.
    - Water types are: Normal, Blue, Soiled, Dungeon and Gold.
    - Logic has been adjusted to accomodate this new setting.
    - Each surf items will be visible in the inventory.
- A new setting called "Split Supershot" has been added.
    - When enabled, the Supershot is broken down into 2 distinct items.
    - Blastshot allows you to break rocks and walls.
    - Flameshot allows you to light torches.
    - Having one these two items will unlock Supershot for combat usage.
    - When enabled, Supershot and one filler item will be replaced.
    - Logic has been adjusted to accomodate this new setting.
    - Both of these items will be visible in the inventory.
- A new setting called "Primordial Crystal Activation Threshold" has been added.
    - Set the Primordial Crystal activation threshold.
    - If your current HP percentage is greater than or equal to this value and you have the Primordial Crystal, it will activate.
    - This allows for more flexibility in the use of the Primordial Crystal, especially in combination with the "Enable Primordial Crystal Logic" option.
    - This option does not affect logic. The value must be between 10 and 100.
- A new setting called "Progressive Boost" has been added.
    - When enabled, the game will fuse the Boost and the Advanced Energy module into two cumulative progressive upgrades.
    - The first upgrade will always allow you to boost, and the second will reduce the energy cost of boosting.
    - Note that both instances of Progressive Boost are marked as "Progression", although the second upgrade does not unlock any location.
- A new setting called "Progressive Powers" has been added.
    - When enabled, the game will fuse all powers and the corresponding idols into two cumulative progressive upgrades.
    - The first upgrade will always allow you to use the corresponding power, and the second will grant you the idol's effect.
    - Note that both instances of Progressive Power of protection are marked as "Progression", although the second upgrade does not unlock any location.
- The APWorld now has a manifest.

### Changed

- **IMPORTANT** Some settings and location names have been renamed. See [docs/dev/history/0-6-0-renames.md](docs/dev/history/0-6-0-renames.md) for the full list.
    - This means that you must change your YAML settings file for Archipelago. Refer to the file above for the replacements.
- Fixed "Dungeon 3 - Behind North West doors" logic : now properly check for a way to use springboards
    - Necessary to unlock the door to said location.
- All shop locations requiring Super Crystals are now locked behind the same conditions as clearing Dungeon 5.
    - As of now, there is no guarantee to have a sufficient amount of Super Crystals to buy the items you need.
    - This is temporary, as work on this very subject will begin soon-ish.
- When the goal is set to "Spirit Tower", the Golden Crystal Heart will now replace a filler item, instead of an Ancient Tablet.

### Known issues

- Rarely, when hovering between a piece of land and a piece of water, Minishoot can fall.

## [0.5.2] - 2025-09-16

### Fixed

- Fixed goals other than "Spirit Tower" not sending a completion message on Archipelago.

## [0.5.1] - 2025-08-25

### Changed

- When generating a seed on Archipelago with the "Completion Goal" setting set to "Spirit Tower", the game will now remove an "Ancient Tablet" from the pool to make place.
    - This is done to ensure that no filler item from other games are removed for the "Golden Crystal Heart".

## [0.5.0] - 2025-08-24

### Added

- A new setting called "Spirit Sanity" has been added.
    - When enabled, the races against spirits are now locations that will award items.
    - Also add 8 Spirit items in the pool to collect.
- A new setting called "Shop Cost Modifier" has been added.
    - This is a percentage that will affect the super crystal cost of items in shops.
- A new setting called "Scarab Items Cost" has been added.
    - This setting set the value of each items available for sale at the Scarab Collector.
- A new setting called "Spirit Tower Requirement" has been added.
    - This setting sets the required number of spirits to enter the Spirit Tower.
- A new value for the "Completion Goal" setting has been added.
    - When set to "Spirit Tower", the player must fetch the item inside the Spirit Tower.
    - The "Spirit Tower Requirement" setting still allow to customize the number of spirits required to beat the game.
- DeathLink support has been added via Archipelago.
    - You can enable DeathLink via the connection menu to Archipelago.
    - When the player die, sends a message to all other slots supporting DeathLink.
    - When receiving a DeathLink, it will forcefully kill the player.
    - You can opt-in and opt-out of DeathLink whenever you like, it is not tied to the generated seed.

### Fixed

- Fixed location "Sunken City - Inside the walls" being shown on the tracker as inside the sewers in addition to being in Sunken City.
- Fixed some Archipelago items displaying the wrong owner when multiple slots in the room are playing the same game.
- Fixed Archipelago items with multiple categories being always displayed as filler items when the "Show Archipelago Item Category" setting is enabled.
- Fixed "Dungeon 5 - Beat the boss" not having a cannon level requirement (it now requires all 5 cannon levels when "Ignore Cannon Level Requirements" is set to `false`).
- Fixed another trap dialog clipping out of the screen.

## [0.4.2] - 2025-05-30

### Added

- Added a key counter widget while on the map.
    - This widget show informations about key counts in the first three dungeons.
    - It displays the total number keys, available keys and used keys, all in one comprehensive view.
- Connection credentials to Archipelago will now be remembered through gameplay sessions.
    - Whenever you hit "Connect" on the Randomizer Menu, the randomizer will save your credentials for future uses.
- Added a documentation section in `docs/`.
- Added installation instructions for MacOS.

### Changed

- Updated dependency to Archipelago.MultiClient.Net.
    - This get rid of connection errors to Archipelago servers version 0.6.2+
- Changed the way logic is calculated for the ingame tracker.
- Changed the overall structure of the codebase.

## [0.4.1] - 2025-05-17

### Fixed

- Fixed the game being unresponsive when no elligible locations has been found for trap item appearance.
- Fixed one trap dialog clipping out of the screen

## [0.4.0] - 2025-04-12

### Added

- A new setting called "Add Trap Items" has been added.
    - When enabled, traps will be added in the item pool as filler items.
    - As such, a new item called "Primordial Scarab Dialog" has been added, to trigger a dialog with the Primordial Scarab.
- A new setting called "Trap Items Appearance" has been added.
    - When set to "Major Items Only", trap items will be disguised as major items.
    - When set to "Junk Items Only", trap items will be disguised as junk items.
    - When set to "Anything", trap items can be disguised as any other items.
    - This setting affects Minishoot' Adventures trap items, as well as Archipelago items from other games.
- A new setting called "Enable Primordial Crystal Logic" has been added.
    - cf "Changed"
- A new setting called "Progressive Dash" has been added.
    - When enabled, the game will fuse the Dash and the Spirit Dash into two cumulative progressive upgrades.
    - The first upgrade will always allow you to dash, and the second one will allow you to dash through bullets.
    - As such, a new item called "Progressive Dash" has been added for this setting.
- A new setting called "Dashless Gaps" has been added.
    - When set on "Needs Dash", you will need the dash to cross gaps, regardless of their size.
    - When set on "Needs Boost", you will be able to logically cross gaps with the boost if the gap is small enough.
    - When set on "Needs neither", you will be able to cross certains, very tight gaps without any upgrade.
    - Note that this last value may require you to farm some XP to level up your speed.
- On Archipelago, when another world uses the `/collect` command, this world's items in Minishoot' Adventures will be correctly removed next time the save file is started.
- Added a version check when connecting to an Archipelago server.
    - Each client version will be assigned a range of compatible APWorld it can connect to (based on semantic versioning)
    - For example, client version 0.4.0 (as well as 0.4.1 and 0.4.2) will only be able to connect to APWorld version 0.4.0.
    - If the version of the APWorld is incompatible, the client will force a disconnection.
    - Note that the client will not check the version of Archipelago proper, only the Minishoot' Adventures APWorld.

### Removed

- Removed the setting "Simple Temple Exit"
    - This setting should be enabled all the time to avoid having the player getting stuck in temples.
    - This is even more problematic with random settings on Archipelago.
    - As such, it didn't make sense to keep this setting, and is now enabled by default.

### Changed

- The setting "Cannon Level Logical Requirements" has been changed :
    - It is now called "Ignore Cannon Level Requirements".
    - Its function has been reversed (meaning that if set to true, fights will only check the first cannon level).
    - This change has been made to normalize "difficulty settings", i.e. the seed will be harder if set to "true" (this setting was the only outlier, making the seed harder if set to "false").
- The "Primordial Crystal" is no longer considered in logic to destroy rocks and walls.
    - A new setting called "Enable Primordial Crystal Logic" has been added and, if set to true, can re-establish the previous logic.
- In an effort to stabilize seed generation on Archipelago, several changes has been made to the randomizer logic :
    - Changed logic rules that depends on the logic state being able to reach a certain region.
        - For example, the entrance to Swamp Tower would check if the player have access to "Swamp - South West Island" to activate the corresponding button.
        - Those checks were made to ease in a future entrance randomizer (ER) addition, but made seed generation on Archipelago failing some tests.
        - For now, those checks are being replaced by checking the correct item, in a non-ER context. Those will be properly replaced when ER will be a thing.
    - Dungeon 1 :
        - One door leading to "Dungeon 1 - South Item" has been removed. This means that this dungeon now has an extra key.
        - Removed the usage of the "cannot_dash" rule, meaning that small keys will likely be placed in the first part of the dungeon (when they are not shuffled).
    - Dungeon 3 :
        - One door leading to "Dungeon 3 - South corridor" has been removed. This means that this dungeon now has an extra key.
        - Removed the usage of the "cannot_surf" rule.
    - Abyss Church
        - The Unchosen Statue is now opened by default (instead of being opened when the player defeats the boss of Dungeon 5).
- Removed arbitrary logic rules for the fights against the boss of Dungeon 1 and the Busher boss in Forest (the one guarding the Spirit Tower).
    - Those fights now only checks for cannon levels.
- "Dungeon 3 - North arena" now properly checks for the "Boostless Torch Races" setting.
- Renamed all instances of "Mercant" to "Merchant".
- Temporarily removed file saving when receiving either a Small Key or a Boss Key.
    - This change is made to alleviate issues where exiting the map screen can drastically drop the game framerate.
    - This bug circumstances are still unclear, hence the temporary change.

## [0.3.2] - 2025-02-24

### Added

- The randomizer will now properly checks dungeon reward locations when collecting the "skulls" at the 4 dungeons.
- The map will now show objective markers according to the player's goal.
    - Setting the goal to "Dungeon 5" will show the 4 dungeon rewards when accessible, as well as the boss of dungeon 5.
    - Setting the goal to "Snow" will show the objective to beat the Unchosen when accessible.
    - Setting the goal to "Both" will do all of the above.
- The map will now use smaller, more discrete markers to reveal locations or goals that are accessible out-of-logic
    - Right now, out-of-logic checks are considered by your seed settings.
    - In a future update, it will also check key logic for dungeons.
- Restored floating animations for map markers.
- Restored floating animations for item pickups.

### Changed

- Changed custom markers on the map for scarab and spirits (when they are not shuffled) with better icons.

### Fixed

- Fixed cache stampede issue when receiving a remote item while being on the map screen.
- Tracker logic now correctly uses the total number of small key obtained, instead of using the current key count.

## [0.3.1] - 2025-02-01

### Added

- When collecting an item (either locally or by receiving it from a remote source), a message will appear in the bottom right corner.
    - When receiving multiple items at once, messages will queue and display in order.
    - Items will still be collected instantly.

### Fixed

- Fixed tracker logic for spirit tower entrance to correctly require 8 spirits.
    - This change only affects the tracker.

## [0.3.0] - 2025-01-19

### Added

- The ingame map now shows accessible locations for the player to get, acting as an ingame tracker of sort.
    - Locations are indicated with markers, just like in the vanilla game using the Ancien Astrolabe.
    - Indoor locations are indicated with possible entrances being marked, like the vanilla game.
    - Scarabs and spirits are marked with a special marker when they are not shuffled to help new players route locations such as the spirit tower or the scarab collector items.
    - Note : dungeon rewards are **not yet** indicated on the tracker when accessible.
- With the addition of the ingame tracker, when starting a new game file, the following items are given for free :
    - All maps (scanned with entrances, buildings and point of interests shown)
    - Ancient Astrolabe
    - Compass
    - Explorer NPC
    - Those items are replaced by filler items.
- Added a patch that removes the trigger in the starting grotto that asks the player what type of aiming do they want.
- Added a patch that removes NPCs introduction cutscenes.
- Added a new Super Crystals item (the red money the player can spend at the shop).
- Replaced items (such as tracker items and the extra cannon level, cf "Removed") are now replaced by filler items.
    - Those filler items are Super Crystals drops of various amounts.
    - On Archipelago, in case a location cannot be filled, it will be filled with a filler item instead.
- A new setting called "Boostless Springboards" has been added.
    - When enabled, the springboards can logically be used with the dash, instead of needing the boost.
- A new setting called "Boostless Spirit Races" has been added.
    - When enabled, most races against spirits can logically be beaten with the dash, instead of needing the boost.
    - Note that the races at Beach, Scarab Temple and Sunken City still logically need the boost.
- A new setting called "Boostless Torch Races" has been added.
    - When enabled, torch races (where the player must navigate through torch gates in a limited time) can be cleared without the need for boost.
- A new setting called "Show Archipelago item category" has been added.
    - When enabled, Archipelago items sprites will indicate if its an important item (with an arrow pointing up), an helpful one (with the default icon), or not important (with a black and white sprite).

### Removed

- Removed the extra progressive cannon level and replaced it with a filler item.

### Changed

- Archipelago items sprites now have a black outline to increase visibility in certain areas.
- Changed the logic for the location "Crystal Grove Tower - Top of tower"
    - Now no longer needs the dash or boost to get to the top.
- Changed the logic for the vanilla access to Dungeon 3 Exterior (without the surf, using the turtle)
    - Now properly requires the usage of Supershot to light torches if the player doesn't have access to Surf (D3 used to be accessible with Dash/Boost and Primordial Crystal)
    - Can no longer be cleared with the boost to get to the button to activate the bridge to D3.
    - The boost used to be considered because the coyote time to get to the button could be used to clear the gap.

## [0.2.1] - 2024-12-01

### Changed

- Changed Dungeon 2 logic :
    - "Hidden by plants" now needs Dash and a way to destroy rocks (this is a fix, as this location used to have no requirements at all)
    - Small gaps in this dungeon now needs the Dash, and are no longer in logic with the Boost
        - You can still use the Boost to cross those gaps, as the coyote time prevent you from falling
        - For now, you will need to dash across them.
        - This mainly impact all locations after the entrance area, as well as the "North West arena" location
    - "South West arena" will now require the proper amount of cannon level depending on your settings

## [0.2.0] - 2024-12-01

### Added

- Changelog file.
- New setting : Scarab Sanity
    - Adds 18 new locations, where the scarabs in the vanilla game are hidden.
    - Those locations only appear when their respective destroyable objects are entirely destroyed.

### Changed

- Changed Cemetery logic :
    - "West pot" and "Item under enemy" are no longer obtainable with Dash.
    - While the jump required to get to those locations is relatively easy to do with a gamepad, doing it with a keyboard is a lot more difficult. While there might be some additional settings altering the logic in the future, for now you will need Surf to obtain the items there.
    - "Crying house" is still obtainable with Dash and Power of Protection.
- Changed Dungeon 1 logic :
    - Added a missing XP Crystal location : "Inside the crystal wall" (in the vanilla game, it's a x5 shard).
- Replaced mentions of "debris" (both in location names and logic rules) by "crystals" to insure coherence

### Fixed

- Fixed linear shop locations being inserted at the wrong index (#3).
- Fixed item "Enchanted Powers" not having a proper model and not displaying shop prompt.

## [0.1.0] - 2024-11-24

### Added

- Initial pre-release
