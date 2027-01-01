# ULTRARANDOMIZER
ULTRAKILL randomizer mod.\
Version 1.0.1
#

### What each randomizer does:

Weapon Randomizer: Shuffles what weapons are given to you throughout the game. The piercer in 0-1 could be the Railcannon, the Whiplash, or even the Alternate Shotgun.

Simple Randomizer: Randomly equips and unequips weapons, arms, and alts on loading a level.

### To setup the full-game randomizer (Weapon Randomizer):

1. Configure using Weapon Randomizer Settings panel in PluginConfigurator. (Config settings explained later)
2. Set the seed using the Set Seed input field or randomize it with the Randomize Seed button.
3. Click the Randomize Game button.
4. Make a new save file, and play the game.

Note:
As long as the seed doesn't change, the same game will be loaded on startup, so no need to set the seed everytime.
Seed only works on the Weapon Randomizer game mode.

### To setup the Simple Randomizer:

1. Configure using Simple Randomizer Settings panel in PluginConfigurator.
2. Load any completed save file
3. Enter any level, and play.

## Plugin Configuration

<details>
<summary>Weapon Randomizer Settings</summary>

### Gear Settings

Start With Feedbacker | If checked, the blue arm (Feedbacker) will not be randomized.\
Start With Piercer | If checked, the blue revolver (Piercer) will not be randomized.\
Shuffle Arms | If checked, the blue, red, and green arms (Feedbacker, Knuckleblaster, Whiplash) will all be randomized.\
Shuffle Guns | If checked, the Revolver, Shotgun, Nailgun, Railcannon, and Rocket Launcher pickups will be randomized.\
Shuffle Variants | If checked, the variant of the randomized weapon will also be randomized. Note: requires Shuffle Guns to be checked.\
Shuffle Alts | If checked, the Alternate Revolver, Alternate Nailgun, and Alternate Shotgun pickups will be randomized.\
Shuffle Shop | If checked, weapon variants will be shuffled between panels in the terminal. (i.e, Sawed-On Shotgun in the Nailgun tab)

### Shop Settings

Blue Revolver Cost | Set cost of the Piercer Revolver in the shop if it can be bought.\
Blue Shotgun Cost | Set cost of the Core Eject Shotgun in the shop if it can be bought.\
Blue Nailgun Cost | Set cost of the Attractor Nailgun in the shop if it can be bought.\
Blue Railcannon Cost | Set cost of the Electric Railcannon in the shop if it can be bought.\
Blue Rocket Launcher Cost | Set cost of the Freeze-Frame Rocket Launcher in the shop if it can be bought.\
Allow Purchase of Pickups | If checked, allows weapons that will be found in the future to be bought early in the shop. Otherwise, it will be listed as UNAVAILABLE

### Misc Settings

Defaults Before Alts | If checked, default weapons will always be found before its alt. (i.e, no Alternate Revolver before getting the Piercer/Marksman/Sharpshooter)\
Redundant Randomization | If checked, weapons will not randomize to themselves. (i.e, The Shotgun in 0-3 will not give you the Core Eject Shotgun)

</details>

<details>
<summary>Simple Randomizer Settings</summary>

### General Settings

Minimum Weapons | 0-20. The minimum amount of weapons to be given. (Can be overrode if Include Arms or Include Alts is off)\
Maximum Weapons | 0-20. The maximum amount of weapons to be given.\
Include Arms | Will randomize the arms. (Feedbacker, Knuckleblaster, Whiplash)\
Include Alts | Will randomize alternate weapons. (Alternate Revolver, Alternate Nailgun, Alternate Shotgun)\
No Alts Without Defaults | Will not give you an alternate weapon without at least one normal variant. (i.e, no Alternate Revolver before getting the Piercer/Marksman/Sharpshooter)

</details>

<details>
<summary>Effect Settings</summary>

### Secret Settings

Secrets Apply Random Effects | Whether getting a secret will apply an effect listed below.\
Secret Effect Duration | How long timed effects will last.\
Secret Effect Chance | The % chance that picking up a secret will apply an effect.\
Secrets Apply Positive Effects | Whether secrets can apply buffs.\
Secrets Apply Negative Effects | Whether secrets can apply debuffs.\
Dual Wields Can Have Effects | Whether dual wield powerups can have a bonus effect.\
Overheals Can Have Effects | Whether overheals can have a bonus effect.

### Possible Effects

Positive Effects:

Dual Wield Effect | Applies dual wield (base game). TIMED\
Overheal Effect | Applies 200 HP (base game).\
Infighting Effect | Turns on infighting between enemies. TIMED\
Bonus Pay Effect | Gives you a set amount of P. (Same as Pay Cut Effect)\
High Stamina Effect | Increases the rate of stamina regeneration. TIMED\
Quick Cooldown Effect | Increases the rate of weapon cooldowns. (Alt fires, railcannon charge, nails, etc.) TIMED

Negative Effects:

Radiance Effect | Gives all enemies radiance. TIMED\
Hard Damage Effect | Sets your HP and gives you a set amount of hard damage to match.\
Sandify Effect | Applies sand a certain amount of enemies. (Can be timed or permanent)\
Pay Cut Effect | Takes away a set amount of P. (Same as Bonus Pay Effect)\
No Stamina Effect | Sets stamina to 0 and disables stamina regeneration. TIMED\
No Alternative Fire Effect | Disables all alternate fires. (And disables railcannon charge) TIMED

### Effect Settings

Secret Radiance Tier | 0-10. Sets the tier for radiance.\
Secret Radiance Buff Damage | Whether the radiance effect buffs damage.\
Secret Hard Damage Amount | 0-99. Amount of hard damage to apply for Hard Damage Effect.\
Secret Percent To Sand | 0-100. How many enemies to apply sand to.\
Secret Sand Wears Off | Whether Sandify Effect is timed.\
Secret Points Amount | 0-100000. How many points to give/remove on Bonus Pay and Pay Cut.

</details>

Mod development streamed in part on my [Twitch](https://www.twitch.tv/midwestindigo21)
