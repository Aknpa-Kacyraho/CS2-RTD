**English** | [简体中文](README.zh-CN.md)

# RollTheDice — CS2 Dice Plugin (Kacyra Enhanced Edition)

[![License](https://img.shields.io/badge/License-GPLv3-blue)](LICENSE)

**A deeply modified version based on [Kandru/cs2-roll-the-dice](https://github.com/Kandru/cs2-roll-the-dice)**, expanded to 173 dice, 69 Combo Synergies, four-tier rarity rolls, clickable choose-one-of-three cards, multi-dice stacking, a unified invulnerability/buff system, cheat command guard, and many other new mechanics.

> **Original project**: [Kandru/cs2-roll-the-dice](https://github.com/Kandru/cs2-roll-the-dice) by [@Kandru](https://github.com/Kandru) & [@derkalle4](https://github.com/derkalle4)  
> This project follows the GPLv3 license and retains all copyrights of the original authors.

---

## Table of Contents

- [Features Overview](#features-overview)
- [Dice List](#dice-list)
- [Installation Guide](#installation-guide)
- [Commands](#commands)
- [JSON Configuration](#json-configuration)
- [Balance Tuning Guide](#balance-tuning-guide)
- [Build Guide](#build-guide)
- [FAQ](#faq)
- [License](#license)

---

## Features Overview

Compared with the original 35 dice, this version is greatly expanded:

| Feature | Description |
|------|------|
| **173 dice** | Covering combat, survival, team, economy, global and various other effects |
| **6 synthesis / evolution dice** | Ice Dragon, Fire Dragon, Death Knight Complete, Beyond Heaven, Phoenix, Radar Station (combo rarity tier, still rollable with extremely low probability) |
| **69 Combo Synergies** | When two players hold a specific dice pair, both players' effects are enhanced, judged in real time based on whether the holders are on the same team |
| **Four-tier rarity rolls** | Common / Rare / Epic / Legendary + combo tier; weights and per-dice tiers are configurable; rolling Legendary/combo broadcasts server-wide |
| **Multi-dice stacking** | Players can hold multiple different types of dice at the same time |
| **Unified buff system** | Damage / damage reduction / movement speed are settled uniformly through `StackingBonusManager`, supporting stacking and timed durations |
| **Unified invulnerability** | `Invulnerability` is uniformly intercepted by the main plugin's damage hook and shared by revival-type dice |
| **Cheat command guard (CheatGuard)** | Under `sv_cheats 1`, only when there are ≥2 real players, intercepts non-admin cheat commands and common cheat cvars |
| **Categorized particle effects** | All 173 dice have individually assigned particles, covering four categories: "player entity (persistent attachment/orbit/trail), shooting combat (muzzle/kill/killer/headshot/damage feedback), round events (trigger/round start/round end), UI (HUD panel/particle preview menu)"; **the higher the rarity, the more categories covered**. All persistent effects use independent particles followed every tick, **with no permanent auras** |
| **Clickable 3-choice cards** | After subscribing to the workshop UI addon, choose dice with mouse clicks; if the client has no UI or is not verified, dice are automatically granted at random. The server depends on PanoramaManager + workshop item `3849987613` |
| **Effect shown on selection** | After choosing/randomly receiving dice, chat automatically shows the name and full effect, with no need to manually run `!rtd status` |
| **Round MVP reward** | The round MVP gets 1 extra die next round; real players only, does not stack |
| **Soft/hard pity** | Epic 18 pulls hard pity, Legendary 60 pulls hard pity; soft pity is gradual, so rarity does not flood |
| **Wolf pack opt-in** | `!rtd pack on/off`; by default only buffs yourself, teammates only accept Wolf pack/wolf howl buffs after opting in |
| **Dice quality refactor** | Capitalist, JumpHeal, PistolMaster, PoisonBlade, Thorns, Frostmourne, Echo, Prophet, NoExplosives, Jammer, Lucky, Lottery, IronHead, Bank, InfiniteAmmo |
| **Fully Chinese UI** | All prompts, dice names, and descriptions have been localized into Chinese |
| **Highly configurable** | Every die's parameters are configured via JSON, supporting map-level overrides |

### Design Philosophy

- Dice names favor creative short names (such as "Nirvana", "Wind Step", "Life on the Line"), with descriptions in plain, easy-to-understand language
- Values prefer random ranges (such as `min: 40, max: 120`) over fixed values
- Global effects last the whole round; when a temporary buff expires only its own bonus is removed
- Combos prioritize cross-player triggers (so they can be experienced even when each player has only 1 die)

---

## Dice List

### 🔥 Combat Enhancement (Damage / Attack)

| Class Name | Dice Name | Effect Summary |
|------|--------|---------|
| `Berserker` | Berserker | The lower the HP, the higher the damage, up to +300% |
| `DamageMultiplier` | Force of Destruction | Damage ×1.4~2.2 (random) |
| `Cutter` | Assassin's Creed | One-hit kill with a knife, +30% speed |
| `DeagleKing` | Desert Eagle | Desert Eagle damage ×3 |
| `SniperElite` | Sniper Elite | Sniper rifle damage ×3 |
| `PistolMaster` | Pistol Master | Pistol damage +100% (except Revolver) |
| `GrenadeKing` | Grenade King | Grenade damage greatly increased |
| `Fireball` | Fireball | Incendiary grenade explosion radius + fire damage |
| `FireLord` | Flame Lord | Immune to fire, all throwables become Molotovs |
| `ThunderChain` | Thunder Tribulation | Kills trigger chain lightning ricochets |
| `PoisonBlade` | Poisoned Blade | Attacks apply poison damage over time |
| `IceBeam` | Ice Beam | Attacks have a chance to freeze enemies |
| `Amber` | Amber | When hit, chance to freeze the attacker |
| `Disarm` | Disarm | Attacks can knock weapons out of enemies' hands |
| `Martyrdom` | Martyrdom | Explodes on the spot upon death |
| `DeadHand` | Dead Hand | Shooting deals 15HP self-damage, hitting restores 30HP; hitting a bot kills it instantly |
| `RouletteGambler` | Roulette Gambler | 2% chance to die when shooting, otherwise stacks speed/damage |
| `Overheat` | Overheat | Every 5s stacks speed/damage, kills reduce stacks |
| `SwordSaint` | Sword Saint | Immune to bullet damage while holding a knife |
| `GunGod` | Gun God | Immune to throwables and knife damage, 66% damage reduction |
| `Awakener` | Awakener | Level up on kills: damage ×2 + speed ×1.5 |
| `Forsaken` | Forsaken | Bullets always headshot |
| `ReverseCausality` | Reverse Causality | Damage taken is delayed 5s, during which damage is doubled |
| `Vampire` | Vampire | Restores own HP by dealing damage |
| `ReturnToSender` | Return to Sender | Chance on shooting to send enemies back to spawn |
| `Combo` | Combo | Consecutive hits stack: +10% damage per stack (max 10 stacks), ≥5 stacks restore 5HP per hit, full stacks +15% movement speed and mark enemies for 5s |
| `PainConverter` | Pain Converter | Taking enemy damage builds pain proportional to HP lost (max 100), press E to release a 5s burst: damage / movement speed / healing |
| `Anatomist` | Anatomist | Headshot damage ×1.6, non-headshot damage ×0.8 |
| `IronHead` | Iron Head | Headshot damage taken reduced by 99% |
| `Guillotine` | Guillotine | Deals lethal damage to enemies with HP < 35% |
| `LastStand` | Last Stand | When only the last round remains in the magazine, that shot deals ×3 damage |

### 🛡️ Health and Armor

| Class Name | Dice Name | Effect Summary |
|------|--------|---------|
| `Giant` | Giant | Maximized body size, MaxHP ×4 |
| `RoyalBarrier` | Royal Barrier | Extremely high HP and armor, but extremely slow movement |
| `Shield` | Shield | Extra armor + 50% damage reduction |
| `Regeneration` | Fountain of Life | Restores HP every second |
| `Gaia` | Mother Earth | +1HP per second, max 500HP |
| `GunHealer` | Gun Healer | Restores 5HP each time you shoot |
| `JumpHeal` | Pop Rocks | Restores 5-8HP when jumping |
| `Mosquito` | Mosquito | Tiny body (20%), 22HP |
| `GuardianAngel` | Guardian Angel | Blocks the next lethal hit |
| `Evasion` | Evasion | Chance to evade attacks |
| `Nirvana` | The Other Shore | When hit, chance to teleport back to spawn + full HP |
| `DuskDawn` | Dusk and Dawn | Burst healing when near death |
| `FrontlineBeast` | Frontline Beast | On kill return to spawn + full HP + speed ×2 |
| `Sacrifice` | Sacrifice | Triggers group revival when 4 teammates die |
| `SacrificeSelf` | Self-Sacrifice | Press E to sacrifice yourself, whole team +20% damage +50% speed |
| `WheelOfFate` | Wheel of Fate | 66% chance to revive upon death |
| `Respawn` | Nirvana | Revives after death |
| `InfiniteProliferation` | Infinite Proliferation | Revives 4 times, HP halved each time |
| `Emperor` | Emperor | Revives after a teammate's first death |
| `Phoenix` | Phoenix | Lethal damage triggers Nirvana, 10s invulnerability then explosion and healing (combo tier) |
| `Crouch` | Crouch | While crouching, 30% damage reduction and restores 5HP per second |
| `Kinship` | Bond | When a teammate dies, self gets 1s invulnerability; when you die, surviving teammates get 1s invulnerability |

### ⚡ Speed and Movement

| Class Name | Dice Name | Effect Summary |
|------|--------|---------|
| `IncreaseSpeed` | Wind Step | Increased speed (random range) |
| `SpeedOnKill` | Thrill of the Hunt | Kills grant a speed burst + throwables |
| `HighGravity` | Crushing Weight | Ultra-high gravity + 60% damage reduction |
| `Satellite` | Satellite | Very low gravity + accurate mid-air shooting |
| `Skyline` | Skyline | Press E to fly for 3 seconds |
| `Void` | Void | Press E to enter the void: invulnerable + noclip + invisible |
| `Gargoyle` | Gargoyle | Press E to turn to stone for 3s, immune to bullets |
| `Titanfall` | Titanfall | Locked for 60s, awakens after HP/armor rise to 500 |
| `Adrenaline` | Adrenaline | Speed burst when HP < 40% |

### 🎯 Weapons and Equipment

| Class Name | Dice Name | Effect Summary |
|------|--------|---------|
| `InfiniteAmmo` | Infinite Ammo | Unlimited ammo, no reload needed |
| `NoRecoil` | Iron Grip | No recoil, damage +10% |
| `WeaponRoulette` | Weapon Roulette | Randomly switches weapon after each shot, damage ×1.3 |
| `ResetOnReload` | Quick Hands | Reloading triggers respawn |
| `LongerFlashes` | Flash Master | Longer flashbang duration + slow |
| `SmokeVision` | Smoke Buster | See through smoke |
| `ToxicSmoke` | Deadly Toxic Smoke | Smoke grenades are poisonous |
| `SmokeBomb` | Smoke Escape | At HP < 25% automatically drops smoke + turns invisible |
| `SlyFox` | Sly Fox | Random fuse time for throwables |
| `NoExplosives` | Misfire | Randomly disables explosives for 2 enemies |
| `DecoyDummy` | Decoy Dummy | Gets real decoy grenades, resupplied periodically |
| `ReloadGap` | Reload Window | 80% damage reduction while reloading, +40% damage within 3s after finishing |

### 🌍 Global Effects (Affecting the Whole Map)

| Class Name | Dice Name | Effect Summary |
|------|--------|---------|
| `FogOfWar` | Fog Walker | Fog of war, limited vision |
| `Jammer` | Jammer | Server-wide HUD blocked, holder keeps crosshair |
| `Nightglow` | Night Glow | Map is extremely dark, but all players glow |
| `FourHorsemen` | Four Horsemen | Assigns War/Pestilence/Famine/Death across the map |
| `ChaosStorm` | Chaos Storm | Every 45s, living players' positions are randomly swapped |
| `WASDChaos` | WASD Chaos | Everyone's WASD is randomly rotated |
| `NukeLeak` | Nuclear Leak | All players die after 60s |
| `Ragnarok` | Ragnarok | 30s invulnerability, round ends after 60s |
| `Cthulhu` | Cthulhu | 1HP and cannot move, all wiped after 100s |
| `FinalJudgment` | Falling Sky | Press E to grow a pale dome at the landing point, spread a mass of magic circles high in the sky, and after 20s fire a sky-piercing pillar of light down; within 50m of the landing point decays 2000→250, the closer the whiter, CD 90s |
| `Twilight` | Twilight | All players' spawn points are randomly swapped |
| `Synced` | Synced | Everyone reloads in sync |
| `Lottery` | Lottery | Everyone randomly receives 0~5000 dollars |

### 💰 Economy System

| Class Name | Dice Name | Effect Summary |
|------|--------|---------|
| `Bank` | Bank | Every 15s 2 random teammates receive a random amount |
| `Capitalist` | Capitalist | Gains 500 for each player death |
| `Pickpocket` | Pickpocket | Attacks steal money from enemies |
| `Bounty` | Bounty Hunter | Kills grant a bounty + extra dice for the designated target |
| `LoanShark` | Loan Shark | Gets a 50000 loan, goes bankrupt if no kill |
| `Miser` | Miser | Damage reduction after spending a total of 785 |
| `Empress` | Empress | Money income +100%, revives a teammate every 2000 |

### 👥 Team / Support

| Class Name | Dice Name | Effect Summary |
|------|--------|---------|
| `Pope` | Pope | All teammates +100% HP |
| `Priest` | Priest | Attacking teammates heals them |
| `Knight` | Knight | Holder has 300HP; teammates drain 50HP from the holder every 10s (team blood bank) |
| `Goddess` | Goddess | 2 random teammates get an extra die |
| `Bugle` | Charge Bugle | First 60s of the round: whole team +100% speed +20% damage |
| `Paladin` | Paladin | 200 extra armor, being hit stacks speed/HP |
| `Necromancer` | Necromancer | Spends 50HP to revive a fallen teammate |
| `DivineResurrection` | Divine Miracle | Kills have a chance to revive teammates |
| `Prophet` | Prophet | Every 5s +1 Foresight stack (max 10), each stack blocks one instance of enemy damage |
| `ImposterSyndrome` | Sixth Sense | Notification when spotted by radar + decoys highlight enemies |

### 🌀 Special Mechanics

| Class Name | Dice Name | Effect Summary |
|------|--------|---------|
| `World` | World | Gains +3 extra dice |
| `Fool` | Fool | Secretly adds 1 die, attacks 50% ineffective, when hit 50% chance to be invulnerable for 2s |
| `DragonSoul` | Dragon Soul | 250HP, two Dragon Souls combine into Ice/Fire Dragon |
| `Mimic` | Mimic | Kills grant the victim's dice |
| `Trickster` | Trickster | Fake dice, truth revealed on the first kill |
| `Reincarnation` | Reincarnation | Each death gives one more die next round |
| `Evolution` | Evolution | Randomly evolves every 25s, up to 5 times |
| `Corona` | Corona | Burns to death after 45s → revives as Sun God |
| `Countdown` | Countdown | When time is up, rewinds to spawn at full state |
| `Izayoi` | Izayoi | Time powers run rampant |
| `Heaven` | Heaven | Press E to open the gates of Heaven, time accelerates |
| `Afterimage` | Afterimage | Leaves spatial afterimages, press E to rewind space-time |
| `Dragonborn` | Dragonborn | After 2 kills press E to become a dragon: 300HP + 300 armor |
| `Parasite` | Parasite | Gains buffs when an attacked target dies |
| `Plague` | Plague | Infected with plague, spreads to enemies |
| `Karma` | Karma | Speed ×1.5 + healing, spreads on kill |
| `SoulEater` | Soul Eater | Kills absorb souls to heal + gain throwables |
| `Taotie` | Taotie | Attacks devour the target's dice + 100HP |
| `Lucky` | Lucky Star | Periodically gains random gold + Buff |
| `FourtyTwo` | 42 | Every 22s gains 6s invulnerability + 2s speed boost |
| `Eclipse` | Eclipse | Cycles between new moon / full moon |
| `Cupid` | Cupid | On death randomly takes one player with you |
| `Traitor` | Traitor | Killing a teammate randomly kills an enemy |
| `Payback` | Payback | Whoever kills you loses -50HP + money reset to zero |
| `Redemption` | Redemption | +40% damage, on death revives the player they killed |
| `DivinePunishment` | Divine Punishment | Every 2 kills randomly executes an enemy |
| `C4Expert` | C4 Expert | CT instant defuse, T plant explodes in 3s |
| `HotPotato` | Hot Potato | Players near the C4 continuously take damage |
| `BoneMaggot` | Bone Maggot | Hitting an enemy marks them with a glow for 5s |
| `Tactician` | Tactician | Every 15s reveals enemy positions for 1s |
| `InfoHole` | Information Black Hole | Enemy radar blocked |
| `RadarJammer` | Radar Jammer | After a kill blacks out enemy radar for 20s |
| `RadarStation` | Radar Station | All enemies glow, movement speed ×0.6 (combo tier) |
| `ShadowWarrior` | Shadow Warrior | Press E to summon a clone |
| `Hermit` | Hermit | Silent footsteps, almost completely invisible |
| `LaserCage` | Laser Cage | A rotating laser cage surrounds you |
| `Drone` | Drone | A drone orbits and attacks automatically |
| `BlackHole` | Mini Black Hole | Pulls in nearby weapons and throwables |
| `WhiteHole` | White Hole | On death creates a white hole pushing enemies away |
| `GravityWell` | Black Hole | On death creates a gravity well pulling the whole map |
| `Singularity` | Singularity | Press E to release map-wide gravity |
| `Supernova` | Sword of Light: Supernova | Press E: after charging, summons a railgun and releases a 5s wall-piercing white-blue beam; enemies in the path continuously take -100HP/s, CD 30s |
| `RepulsionField` | Repulsion Field | Nearby throwables automatically bounce back |
| `PlayAsChicken` | Chicken God | Turns into a big chicken, 300HP + 40% speed |
| `HangedMan` | Hanged Man | Loses 1HP per second, kills reverse it |
| `Jester` | Jester | Moving drains HP + speed, kills reverse it |
| `DeathKnight` | Death Knight | Gains 1% damage reduction per 1HP lost, heals while holding a knife |
| `Frostmourne` | Frostmourne | 60% damage reduction + healing while holding a knife |
| `God` | God | 90s trial: 3× speed / 3× damage, +500 armor, 60% damage reduction; kills restore 150HP and grant brief invulnerability |
| `Prayer` | Prayer | Prays every 20s, 3 successes wipe all enemies |
| `Wolf` | Wolf | Each wolf gives all wolves +30HP +30 armor +10% damage +10% speed |
| `WolfKing` | Wolf King | 300HP +40% damage +40% speed, teammates are guaranteed to get Wolf |
| `Fibonacci` | Fibonacci | Immune + heal when taking Fibonacci-sequence damage |
| `Deaf` | Deaf | Deafened + press E to see enemies through walls |
| `Rally` | Rally | Each living teammate within 400~500 units provides an aura of damage / damage reduction to self and nearby teammates (max 5 stacks) |
| `Echo` | Echo | 0.8s after hitting an enemy, deals one additional echo hit to the same target |
| `Curse` | Curse | After dying, marks the killer with increased damage taken; surviving teammates get a short damage bonus |
| `Yagorou` | Yagorou | Brief invulnerability after kills; once per round immune to a lethal hit |
| `Teneril` | Teneril | When a teammate dies, randomly curses an enemy (slow + reduces current HP) |
| `Excalibur` | Excalibur | Hold E to charge, release to cast: threads of light assemble into a sword, slashing down a golden band of light piercing the whole map (through walls), 500 damage on hit, CD 90s |
| `Fate` | Fate | Killed players' dice always drop, and can trigger Balance/Omen/Fate effects |
| `MagneticPulse` | Magnetic Pulse | Dealing 20+ damage within 1s pulls nearby enemies to your side and slows them by 40%, CD 12s |
| `Thorns` | Thorns | 100% of damage taken is reflected back to the attacker |

### 🧬 Synthesis / Evolution Dice (combo rarity tier)

> Normally triggered mainly by combining specific dice; they also participate in random rolls at the combo tier (weight 2), so they are extremely hard to roll directly. `DragonSoul` (Dragon Soul) and `WolfKing` (Wolf King) use independent special pools.

| Class Name | Dice Name | Synthesis Condition |
|------|--------|---------|
| `IceDragon` | Ice Dragon | Triggered by two Dragon Souls: 222HP + 333 armor, attacks apply freeze |
| `FireDragon` | Fire Dragon | Triggered by two Dragon Souls: 333HP + 222 armor, attacks apply burn |
| `DeathKnightComplete` | Death Knight Complete | Death Knight + Frostmourne: 333HP/333 armor, 99% damage reduction |
| `BeyondHeaven` | Beyond Heaven | World/Izayoi + Heaven: press E to pause time for 9s, other players cannot move/shoot |
| `Phoenix` | Phoenix | The Other Shore + Guardian Angel: lethal damage triggers Nirvana |
| `RadarStation` | Radar Station | All enemies glow, own movement speed ×0.6 |

---

## v1.4.18 Second-Pass Cleanup

- Added dedicated disconnect cleanup for Fate/Excalibur/FinalJudgment/MagneticPulse/Necromancer/ReverseCausality, covering the entity ownership map.
- The Excalibur light sword still goes through the per-frame teardown queue; FinalJudgment cleans up the dome/sky/light pillar/shock ring.
- `AnnounceDiceRarity`/`BroadcastDiceSound` split out to `RollTheDice.Announce.cs`, main class 2730→2659.
- No performance indexing / generic cleanup of remaining entity maps / live-server verification; see the guide for reasons.

## v1.4.17 Final Cleanup

- TOML config now also goes through atomic reload; both JSON/TOML failures roll back.
- Izayoi + Heaven renamed "Moonlit Heaven", 68 Combo display names are unique.
- Suppress Dice's own `NotifyPlayers` during Add, roll broadcasts keep only one reveal set; when HUD is off, chat supplements the effect description.
- Fate's dawn freeze/revive/cleanup migrated to `MoveLockManager.ReleaseTo`, Dice no longer writes MoveType directly.
- Disconnect cleanup extended to ulong primitive/string/enum/HashSet state; entity map skipped.
- No performance indexing / main class split / live-server verification; see the guide for reasons.

## v1.4.16 Atomic Config Reload

- JSON config reload changed to "validate first, then snapshot, then apply, roll back on failure"; a setter exception midway no longer leaves a half-applied config.
- The identity of the Config object held by CSS is kept unchanged; TOML still uses CSS native Reload.
- Setter exceptions are unwrapped, error messages show the real cause.
- Added tests for normal copy, rollback, and JSON parse/apply.
- No changes to config Keys, Dice values, or commands.

## v1.4.15 Dice Design Optimization

- TAB Combo labels no longer "greedily consume" shared Dice: first collect all matched Combos, then keep the uninvolved Dice.
- `Adrenaline + Berserker + Overheat` now displays both "Berserk Bloodline" and "Frenzy".
- Standalone Dice are retained, Combo order is stable, `[A]+N` compression unchanged.
- No changes to Combo data, values, probabilities, or the TAB toggle.

## v1.4.14 Dice Broadcast Optimization

- The center HUD description when rolling a Dice now uses the same localized text as `!rtd status`, no more English/Unknown/outdated descriptions.
- HUD dynamic text is HTML-encoded, so `&`/`<`/`>` no longer break the layout.
- Legendary/Combo server-wide broadcasts use real names, without the TAB `[Dice]` prefix.
- No changes to broadcast copy, sound effects, toggles, probabilities, or Dice effects.

## v1.4.13 Dice Synergy Optimization

- `HasPartner` changed to scan the holder list of partner Dice, no longer allocating a server-wide player list every time.
- `RefreshCombos` skips 171 empty virtual calls when no Dice overrides `OnDiceSetChanged`.
- Combo announcements use real names, no longer carrying the TAB `[Dice]` prefix.
- Registry adds validation for self-synergy, duplicate pairs, and empty display names.
- No changes to the pairings, names, effects, or values of the 68 Combos.

## v1.4.12 Config Pre-check Alignment

- Pre-check now uses the same JSON options as CSS: comments allowed, trailing commas rejected, consistent with Reload rules.
- Pre-check and map overlay now use `Config.GetConfigPath()`, no longer hand-assembling the plugin directory path.
- `.toml` configs skip JSON pre-check, still handled by CSS.
- Corrected understanding: CSS Reload fully deserializes first and then copies properties, so type errors will not partially update.
- No changes to config Keys, Dice values, commands, or movement state.

## v1.4.11 Movement Scope Evolution

- `MoveLockManager` upgraded to a named scope stack: the last activated wins, and when the last scope ends it restores the `MoveType` + `ActualMoveType` from before entry.
- `Skyline`/`Void` noclip switched to unified scopes, no longer directly writing MoveType; death/removal explicitly releases, reducing respawn residue.
- `!rtd_health` adds `move_locks=keys/players`.
- New pure-logic tests for `MoveScopeStack` and 4 source guards.
- No changes to the duration, cooldown, damage, or rewards of flight/void/freeze/Nirvana.

## v1.4.10 Config and Command Bug Fixes

- Full type validation before config reload: errors like `"enabled": "yes"` fail before mutating memory, and the old config stays in effect.
- `!givedice` allows 0 arguments, so the existing "available Dice" list is now reachable; behavior with a player argument is unchanged.
- Auto roll no longer removes the player's existing Dice first when no Dice can be rolled.
- No changes to probabilities, damage, durations, rewards, command arguments, or config Keys.

## v1.4.9 Lifecycle Hotfix

- When a valid controller disconnects, `CleanupHolderState` runs after Dice's own `Remove`.
- Covers the path where the old `Remove` only deleted `_players` and left secondary controller dictionaries; leftovers not found after `PruneInvalid` can also be cleaned up.
- No changes to probabilities, damage, durations, rewards, commands, or config Keys.

## v1.4.8 Old/New Dice Lifecycle Alignment

- Unified cleanup for disconnects and `PruneInvalid`: first run Dice's own `OnHolderRemoved`, then fall back to removing leftover controller key dictionaries/sets.
- `Phoenix` adds disconnect cleanup: light wings, halo, max health, and 9 player state dictionaries; halo teardown no longer depends on a valid Pawn.
- `Amber` immediately releases freeze and movement lock when the Dice is removed.
- `Amber`/`Phoenix` switched to `MoveLockManager`, no longer directly writing `MoveType`; freeze/float visuals unchanged.
- No changes to probabilities, damage, durations, rewards, commands, or config Keys.

## v1.4.7 Read-only Dice Catalog

- New `!rtd list`: overview of counts per rarity; `!rtd list 传说` (Legendary) browses by rarity; `!rtd list <关键词>` searches by Chinese name/class name.
- Owned dice are marked with a green `✓`; the list has a cap and shows the remaining count, so it will not flood chat.
- `!rtd help` adds descriptions for the new subcommands.
- No changes to roll probabilities, cooldowns, damage, command arguments, or config Keys.

## v1.4.6 Command UI Unification

- New `DiceUi`: rarity labels/colors/sorting, Dice names/descriptions, dice rows, and the three-column layout are consolidated in one place.
- `!rtd status` title shows the count, dice sorted by rarity; `!rtd help` adds a hint line.
- `!givedice` without a target now uses Chinese names, a three-column layout, and shows the count.
- `!rtd_health` split into four lines for easier admin scanning.
- No changes to roll probabilities, cooldowns, damage, command arguments, or config Keys.

## v1.4.5 Dice Metadata Validation

- New read-only `DiceRegistry`: validates Dice types, configs, rarity, localized names, Combo references, and `dicefx` profile at startup.
- `!rtd_health` adds `registry=ok` / `registry=E{错误}/W{警告}` (errors/warnings).
- Added 8 Registry regression assertions, covering type, construction, and config alignment of 171 Dice; CI runs automatically.
- No changes to roll probabilities, cooldowns, damage, durations, commands, config Keys, or player-visible copy.

## v1.4.4 Architecture Optimization

- Extracted `PlayerNameService`: real name cache, TAB refresh Timer, and known dice/combo prefixes now have an independent owner.
- Main class reduced from ~2851 lines to ~2668 lines; name/TAB behavior unchanged.
- No changes to Dice probabilities, cooldowns, damage, commands, config format, or player-visible copy.

## v1.4.3 Stability Fixes

- Disconnect fallback cleanup of player-level Invulnerability/MoveLock/StackingHealth/StackingBonus; 13/14 health Dice add cleanup by SteamID (Phoenix delayed due to wing/light-effect entities).
- `MoveLockManager` restores the pre-lock MoveType, no longer fixed to Walk.
- `StackingHealth` uses the actual base MaxHealth, no longer assuming 100.
- `DynamicHandlers` no longer registers the original dangerous callback when wrapping fails; registration/unregistration is isolated per Dice.
- `DiceEffects` isolates exceptions per player and rate-limits logging.
- Round end cleans movement/health/Buff; map config Reload adds diagnostics and failure fallback.
- Added config regression tests and CI; TEST/rarity docs aligned with 171 Dice.

## v1.4.2 Stability Fixes

- Fixed the v1.4.0 issue where an empty-holder short-circuit froze teardown queues: FinalJudgment/Excalibur/Supernova continue to Tick while fade-out queues are not empty.
- Auto roll counts as one pull; manual `!rtd` cannot stack another die on top of it.
- Map config changed to scalar override merge, so disabling one item no longer resets the other dice to defaults.
- TAB names only strip known dice/combo tags, preserving real `[CLAN]`.
- Warmup phase `RoundActive=false`; when a disconnected controller becomes invalid, holders are cleaned up by SteamID.
- `!rtd status` uses localized descriptions; map change cleans test magic circle entities; player configs merged by SteamID.
- Config reload/map override/OnConfigParsed split into `RollTheDice.Config.cs`, main class about 2.76k lines.

## v1.4.1 Architecture Cleanup

- Main class split into `RollTheDice.Help.cs` and `RollTheDice.CheatGuard.cs`, main file about 2.7k lines.
- `RefreshCombos` only calls `OnDiceSetChanged` for dice "held by affected teams"; empty dice are skipped.
- TAB name combo parsing switched to `_diceByName`, no longer scanning 171 dice for each combo.
- New `scripts/check-rtd-architecture.ps1`: fails when a bare `new Timer` is added or the main class exceeds 2900 lines.

## v1.4.0 Architecture and Stability

- Dice timers unified through `ScopedTimer`, with `KillTimers` on round end/map change/unload, preventing old callbacks from crossing rounds.
- Dice without holders no longer enter `OnTick` / damage hooks (empty-holder short-circuit).
- Each player's TAB name refresh keeps at most one 1-second timer, no longer stacking with dice rolls.
- Config reload and map change no longer write back config, avoiding overwriting manual edits.
- Map change cleans the `GameRules` cache, test magic circles, and particle precache sets; round start cleans reincarnation pending state.
- New `_diceByName` index and roll pool cache, `HasDiceActive` is O(1).
- `rtd_health` adds roundActive, fx profile, and timer count.

## v1.3.1 User Experience

- New `!rtd tab`: toggle the dice prefix in TAB names (persisted by SteamID, on by default).
- New `!rtd help`: see rolling, auto roll, status query, and skin entry on one screen.
- New `!rtd status`: current dice, tier, description, cooldown, auto state, and pulls this round.
- Roll HUD adds an effect description; the chat footer hints `!rtd status 查看效果` (view effects).
- The combo tier is now called "Combo", no longer mixed with "Legendary".
- The per-round server announcement changed to, after 20 seconds, only privately messaging real players who "haven't rolled and are still alive".
- Multi-dice "already rolled" lists all names; unknown subcommands no longer accidentally trigger a roll.
- `!rtd auto` persists and is retained after reconnect/reload.

## v1.2.2 Stability Fixes

- Close `RoundActive` on round end/map end/unload: delayed callbacks such as the black hole 10s collapse explosion and necromancer 1s revival no longer take effect across rounds.
- `PlayerResolver` caches pawn→controller per tick, so at damage peaks each damage only does an O(1) lookup.
- Unload/map change no longer deletes thousands of CBeams in the same frame, avoiding `CopyExistingEntity` crashes; leftover beams are cleaned by the engine on map change.
- Damage hooks of all dice are uniformly wrapped: non-player entities (props/world/grenades) will not be cast to `CCSPlayerPawn`.
- Admin command `!rollthedice` now requires `@rollthedice/admin` (previously any player could execute it).
- The central damage hook resolves players by entity handle, so non-player entities are no longer cast to `CCSPlayerPawn`.
- "Auto roll every X seconds" changed to a single cancellable timer, no longer stacking with the number of rounds.
- After a player disconnects, dice holders are cleaned up by SteamID; the same die is no longer held twice by the same player.
- `!rollthedice reload` and map change rebuild dice, so per-dice config and map overrides actually take effect.
- Plugin unload no longer reloads/writes back config, avoiding overwriting manual edits.
- New `!rtd_health` admin self-check command.

## Installation Guide

### Prerequisites

- CS2 1.41.9.7 (2026-11-16 update)
- [CounterStrikeSharp](https://github.com/roflmuffin/CounterStrikeSharp) **1.0.380** (net10.0 runtime)
- [Metamod:Source](https://www.sourcemm.net/) **2.0.0-dev+1483** (dev build)
- **PanoramaManager 0.4.5** (MIT): `PanoramaManager.dll` must be placed in the same plugin directory as `RollTheDice.dll`
- **Client UI addon (optional, enables clickable 3-choice)**: workshop item [`3849987613`](https://steamcommunity.com/sharedfiles/filedetails/?id=3849987613); for dedicated servers use MAM `mm_client_extra_addons "3849987613"`, for listen servers subscribe or put the layout into `game\csgo\panorama`

### Installation Steps

1. Download the latest version from [Releases](../../releases)
2. Copy the `RollTheDice` folder into the server's `/addons/counterstrikesharp/plugins/` directory; also place `PanoramaManager.dll` in that directory
3. Language files are already in `lang/` (Chinese content), no extra configuration needed
4. Restart the server, or execute `css_plugins reload RollTheDice` in the console

### Updating

Overwrite all plugin files directly; the plugin will hot-reload automatically.

---

## Commands

### Player Commands

| Command | Description |
|------|------|
| `!rtd` / `!dice` | Roll the dice |
| `!rtd auto` | Enable/disable auto roll (automatically roll each round) |
| `!rtd status` | View currently held dice |
| `!rtd tab` | Toggle the dice prefix on TAB names |
| `!rtd combo` | View the Combo Synergies active for the current team (including participants) |
| `!rtd pack` | View the Wolf pack buff opt-in status |
| `!rtd pack on/off` | Enable/disable accepting Wolf pack/wolf howl buffs from teammates' Wolf |
| `!rtd card` | View clickable 3-choice status (verified/unverified/disabled) |
| `!rtd card on/off` | Enable/disable clickable 3-choice; when disabled, grant randomly each round |
| `!rtd card test` / `!rtd cardhud` | Show the clickable test card |
| `!rtd help` | Show help |

> `!rollthedice` is **not** a player roll command; it is an admin command (see the table below).

**Bind a key to roll** (enter in the console):
```
bind o rtd
```

### Admin Commands (requires `@rollthedice/admin` permission)

| Command | Description |
|------|------|
| `!givedice` | Roll a random die for all players |
| `!givedice PlayerName` | Roll a random die for the specified player |
| `!givedice * DiceName` | Give the specified die to all players |
| `!givedice PlayerName DiceName` | Give the specified die to the specified player |
| `!rollthedice <reload\|enable\|disable\|createmapconfig\|deletemapconfig>` | Reload config / enable or disable plugin / map config management |
| `!rtd_health` | Print a runtime status summary (round, timers, effect count) |
| `!rtdfx reload` | Reload `dicefx.json` |
| `!rtdeffect <particles/....vpcf> [self\|crosshair\|near] [秒]` | Play the specified particle (for troubleshooting / previewing effects; the final argument is in seconds) |
| `!rtdsigil`, `!rtddome`, `!rtdsky`, `!rtdex`, `!rtdpillar` | Effect debug previews |
| `!rtdinfo [name]` | Print a player's internal dice state |

> Dice names are case-insensitive and correspond to class names in the `RollTheDice.Dices/` directory (such as `Glow`, `IncreaseSpeed`).
> The particle path for `rtdeffect` may include `.vpcf` or `.vpcf_c` (normalized automatically).

### Server Console Commands

| Command | Description |
|------|------|
| `rollthedice reload` | Reload config |
| `rollthedice enable` | Enable the plugin |
| `rollthedice disable` | Disable the plugin |
| `rollthedice createmapconfig` | Create an independent config for the current map |
| `rollthedice deletemapconfig` | Delete the current map's independent config |

---

## JSON Configuration

Config file location: `/addons/counterstrikesharp/configs/plugins/RollTheDice/RollTheDice.json`

A complete config file is generated automatically on first plugin load. Below are all configuration options:

### Global Settings

```json
{
  "enabled": true,                // Global switch; false disables the plugin
  "debug": false,                 // Debug mode, for troubleshooting
  "allow_rtd_during_warmup": false, // Whether rolling is allowed during warmup
  "trigger": {
    "event": "RoundStart",        // Auto roll trigger timing: "RoundStart" or "RoundFreezeEnd"
    "force_all_players": false,   // true = force all players to auto roll
    "allow_player_auto_rtd": true, // Allow players to use !rtd auto for auto rolling
    "roll_the_dice_every_x_seconds": 0 // Auto roll every X seconds, 0 = disabled
  },
  "cooldown_rounds": 0,           // Roll cooldown in rounds (choose one of cooldown_rounds / cooldown_seconds)
  "cooldown_seconds": 0,          // Roll cooldown in seconds (choose one of cooldown_rounds / cooldown_seconds)
  "price_to_dice": 0,             // Cost to roll ($), 0 = free
  "allow_dice_after_respawn": false, // Whether rolling again is allowed after respawn
  "notify_player_via_chatmsg": true,   // Notify via chat message
  "notify_player_via_centermsg": true  // Notify via center-screen message
```

### Dice Configuration

Each die has its own config block under `dices`:

```json
{
  "dices": {
    "berserker": {
      "enabled": true,            // Whether this die is enabled
      "max_damage_multiplier": 4.0, // Max damage multiplier (1.0 = no bonus, 4.0 = +300%)
      "min_health_threshold": 1   // Minimum HP threshold to trigger (reaches max multiplier at 1HP)
    },
    "increase_speed": {
      "enabled": true,
      "min_speed": 1.5,           // Minimum speed multiplier
      "max_speed": 2.0            // Maximum speed multiplier (actual value is random within the range)
    }
  }
}
```

#### Configuration Pattern Explanation

Most dice follow these naming conventions:

| Suffix | Meaning | Example |
|------|------|------|
| `_min` / `_max` | Random range; a value within the range is picked randomly on roll | `"min_speed": 1.5, "max_speed": 2.0` |
| Single value | Fixed value | `"gravity_scale": 0.4` |
| No parameters | Pure toggle dice | `"enabled": true` |

### Map-Specific Configuration

```json
{
  "maps": {
    "de_dust2": {
      "dices": {
        "low_gravity": { "enabled": false }  // Disable low gravity on dust2
      }
    }
  }
}
```

Add a map name under `maps` (such as `de_dust2`, `de_inferno`); only **explicitly written** scalar fields are overridden, and the rest inherit the global config; `rarity` and nested blocks do not participate in overrides. You can also use the `rollthedice createmapconfig` command to auto-generate a template.

### Sound Configuration

```json
{
  "sounds": {
    "dice_sound": "sounds/ui/coin_pickup_01.vsnd",  // Roll sound effect (empty string = disabled)
    "play_on_command_only": false,  // true = play sound effect only on manual !rtd
    "volume": 0.5  // Roll sound effect volume (0.0 ~ 1.0)
  },
  "precache": {
    "soundevent_file": "soundevents/soundevents_rollthedice.vsndevts"
  }
}
```

### Effects Configuration (Particles / Effects)

```jsonc
{
  "effects": {
    "enabled": true,  // Master switch: false = disable all particles (for performance/troubleshooting)
    "trails": true,   // false = only disable "persistent" effects (footstep trail / persistent attachment / orbit), keep triggered effects
    "hud": true       // Show HUD panel in the center of the screen when rolling a die (die name + tier + covered effect categories)
  }
}
```

Which particle each die uses is written in the design table in the source `RollTheDice.Utils/DiceEffects.cs` (one die per line);
there is no need to, and do not, modify individual dice files. Effects are organized by category, and **the higher the rarity, the more categories are covered**:

| Category | Field | Timing | Example |
|------|------|------|------|
| Player entity · Persistent attachment | `hold` | Continuously attached to the player (follows every tick, no Parent) | Shield / Paladin → armor glow |
| Player entity · Orbit | `orbit` | Rotates around the player (follows every tick) | God / Wolf King → orbiting aura |
| Player entity · Footstep trail | `trail` | Periodically leaves small particles at the **feet** | Flame Lord → small embers; Poisoned Blade → spores; Ghost → mist |
| Shooting combat · Muzzle/tracer | `onFire` | When firing (0.05s throttle; skips knife/grenade/C4) | Gun dice → muzzle sparks |
| Shooting combat · Kill | `onKill` | Killing an enemy at the **corpse** | Fire Dragon → fire coverage |
| Shooting combat · Killer | `onKillSelf` | On **yourself** when killing | Sniper Elite → shell casings |
| Shooting combat · Headshot | `onKillHeadshot` | **Headshot** kill (otherwise falls back to `onKill`) | Legendary dice → headshot blood splatter |
| Shooting combat · Death | `onDeath` | Your own death | Phoenix → rising from fire |
| Shooting combat · Damage feedback | `onHurt` / `onHit` | Being hit / hitting an enemy (0.25s throttle each) | Armor ricochet |
| Shooting combat · Headshot marker | `onHitHeadshot` | Hitting the head (otherwise falls back to `onHit`) | Headshot blood splatter |
| Rounds and events | `burst` / `roundStart` / `roundEnd` / `remove` | Roll / round start / round end / effect end | Legendary dice → full category coverage |

**Rarity determines coverage, and whether it is "custom-tuned"**:

- **Common**: only `burst`.
- **Rare**: + `onKill` (these two tiers are auto-filled from the main particle theme, generic).
- **Epic / Legendary / Combo**: **individually tuned per entry** — **every event of every die is selected separately** with particles matching that die's semantics (no theme auto-fill), covering persistent attachment/orbit/muzzle/kill/killer/headshot/death/damage feedback/headshot marker/round start/round end.

> For example, "God" = golden aura rays + golden flash + armor glow; "Ragnarok" = storm lightning / electric light / arc lightning; "Void" = ghostly mist; "Nuclear Leak" = hazard zone + radioactive embers; "Mosquito/Taotie" = blood; "Yog/Singularity" = black embers + distortion. Even two Legendary dice will not use the same particle set.

> **No more "permanent auras"**: in the old version almost every die attached a permanent particle to the player (all fire-type ones were `env_fire_large`),
> which looked like a ball of fire stuck to the body, ugly and blocking the view. Now all persistent effects use "independent particle entities repositioned every tick",
> only used for dice with genuine semantics such as shields/barriers (`hold`) and Legendary/Combo (`orbit`), and there is no unknown behavior from attaching Parent.

**Particle menu (preview each effect category)**: Admins can use `!rtdeffect <preset>` to preview categories; `preset` values:
`muzzle` / `tracer` / `kill` / `killer` / `headshot` / `hurt` / `hit` / `aura` / `orbit` / `trail` / `roundstart` / `roundend` / `death`;
you can also use `!rtdeffect <particles/....vpcf> [self|crosshair|near] [秒]` to play any particle directly.

**Host (listen server local client) can't see particles?** Particle resources are precached via `OnServerPrecacheResources`,
and this callback **only fires when loading a map** → you must change map or restart the server for it to take effect; `css_reload` is not enough.

### Rarity Configuration

```jsonc
{
  "dices": {
    "rarity": {
      "tier_weights": { "common": 70, "rare": 20, "epic": 6, "legendary": 2, "combo": 2 },
      "broadcast_legendary": true,
      "dice_tier": {
        "Fate": "legendary",
        "God": "legendary",
        "Shield": "rare",
        "GunGod": "rare",
        "Anatomist": "common"
        // ... unlisted default to common
      }
    }
  }
}
```

- `tier_weights`: pull weights for each tier (normalized across the tiers actually present in the current pool, so tier probabilities equal the configured values).
- `dice_tier`: per-die tier assignment; the full list is in the repository's `docs/dice-cn-tier.txt` and `docs/dice-rarity-list.md`.
- `broadcast_legendary`: whether to broadcast server-wide when rolling Legendary / combo (default `true`).

### Cheat Command Guard (CheatGuard)

The dice "no spread" and "time" effects require server `sv_cheats 1`; to prevent joining players from using it to cheat, the plugin has a built-in guard:

```jsonc
{
  "cheat_guard": {
    "enabled": true,
    "bypass_permission": "@css/root",
    "blocked_commands": [
      // Player action commands
      "noclip", "god", "buddha", "notarget", "hurtme",
      "give", "impulse",
      "setpos", "setang", "setpos_exact", "setang_exact", "getpos",
      "ent_create", "ent_remove", "ent_remove_all", "ent_fire", "ent_dump", "ent_info", "ent_text", "ent_teleport", "ent_bbox",
      "thirdperson",
      // cheats master switch + movement/speed/ammo/time/weapon feel/economy/round flow (common cheat cvars, expanded 2026-09-21)
      "sv_cheats",
      "sv_infinite_ammo", "sv_gravity", "sv_accelerate", "sv_airaccelerate",
      "sv_air_max_wishspeed", "sv_friction", "sv_staminajumpcost", "sv_staminalandcost",
      "sv_maxspeed", "sv_maxvelocity", "sv_enablebunnyhopping", "sv_autobunnyhopping",
      "host_timescale", "phys_timescale",
      "weapon_accuracy_nospread", "weapon_recoil_scale", "weapon_air_spread_scale",
      "mp_buy_anywhere", "mp_buytime", "mp_freezetime", "mp_startmoney", "mp_maxmoney",
      "mp_roundtime", "mp_roundtime_defuse", "mp_maxrounds", "mp_restartgame",
      "mp_warmuptime", "mp_warmup_end", "mp_autoteambalance", "mp_limitteams",
      "mp_teammates_are_enemies", "mp_pause_match", "mp_unpause_match"
    ]
  }
}
```

- Blocks "player action" cheat commands and common cheat cvars (infinite ammo / gravity / bhop acceleration / time scale / no spread / economy and round settings, etc.).
- **Players only**: commands executed by the server console or plugins have `player == null` and are always allowed — `sv_infinite_ammo` in cfg, the dice's own `host_timescale` (`Server.ExecuteCommand`), and no-spread/radar (`ReplicateConVar`) are all unaffected, so `sv_*` / `mp_*` / `weapon_*` can be listed safely.
- **Still not blocked**: `bot_*` / `map` / `changelevel` / `kickid` / `banid` (round start and admin flow; blocking them by mistake once prevented local bot matches from starting); regular players' `drop` (drop weapon command) is also not blocked.
- **Only enabled with ≥2 real players (non-bot/HLTV)**: single-player / local bot matches are completely unaffected.
- Admins specified by `bypass_permission` are always allowed.
- Client-side local cvars (wallhack `r_drawothermodels`, wireframe `mat_wireframe`) cannot be received by the server and cannot be blocked — an engine limitation.

---

## Balance Tuning Guide

### Quick Start: Adjusting Dice Strength

All dice parameters are in `RollTheDice.json`. Below are common tuning scenarios:

#### 1. Disable an Overpowered Die

```json
"dices": {
  "god": {
    "enabled": false   // change true to false
  }
}
```

#### 2. Adjust Value Ranges

```json
// Example: weaken Wind Step's speed
"increase_speed": {
  "enabled": true,
  "min_speed": 1.2,    // was 1.5 → 1.2
  "max_speed": 1.5     // was 2.0 → 1.5
}
```

#### 3. Adjust Probability-Based Dice

```json
// Example: lower The Other Shore's trigger chance
"nirvana": {
  "enabled": true,
  "min_chance": 0.15,  // was 0.30 → 0.15 (15%)
  "max_chance": 0.30   // was 0.50 → 0.30 (30%)
}
```

#### 4. Multiple Dice Sources

Each player only holds **1** die by default; the code has **no** `max_dice_count` config option. Extra dice only come from specific dice:

| Source | Bonus |
|---|---|
| `World` | `dices.world.extra_dice_count` (default 3) |
| `Reincarnation` | Pending extra dice `PendingExtraDice` +N |
| `Goddess` | Blessed teammates +1 |

To reduce stacking strength, disable or weaken the above dice rather than looking for a cap config.

#### 5. Set Cooldown

```json
"cooldown_rounds": 2   // can only roll once every 2 rounds
// or
"cooldown_seconds": 120 // can only roll once every 120 seconds
```

### Advanced: Understanding Dice Distribution

This version uses **two-stage four-tier rarity pulling**:

1. **Assign tier**: each die has a tier in `dices.rarity.dice_tier` (`common` / `rare` / `epic` / `legendary` / `combo`), unlisted ones default to `common`.
2. **Pick tier**: normalized draw among "the tiers actually present in the current pullable pool" according to `dices.rarity.tier_weights` — so tier probabilities equal the configured values, without shifting with the number of dice in each tier. Default weights: Common 70 / Rare 20 / Epic 6 / Legendary 2 / combo 2.
3. **Pick die**: pick a die uniformly at random within that tier.
4. **Special pool**: `DragonSoul` and `WolfKing` are `IsSpecial`, using independent probability pools and not participating in the tier draws above.

When `legendary` or `combo` is rolled, server-wide broadcast is on by default (`broadcast_legendary`); every die sends the player a message in the tier color: "🎲 You rolled [tier] Name".

### Adjusting Special Dice Probabilities

```csharp
// Adjust in source (requires recompiling):
// DragonSoul.cs: SecondRoundProbability = 0.1  → 10% chance teammates get an extra Dragon Soul
// WolfKing.cs: SecondRoundProbability = 0.9    → 90% chance teammates get Wolf
```

### Map-Level Balance

Different maps suit different dice combinations. For example:

```json
{
  "maps": {
    "de_dust2": {
      "dices": {
        "satellite": { "enabled": false },  // disable levitation on long-range maps
        "giant": { "enabled": false }        // disable giant size on narrow-corridor maps
      }
    },
    "de_nuke": {
      "dices": {
        "low_gravity": { "enabled": false }  // disable low gravity on multi-level maps
      }
    }
  }
}
```

### Common Balance Suggestions

| Problem | Solution |
|------|---------|
| Some dice appear too often | Disable via `dices.xxx.enabled = false` |
| Game pace is too fast | Increase `cooldown_rounds` or set `price_to_dice` |
| Multiple dice are too strong | Disable or weaken `World` / `Reincarnation` / `Goddess` (the only sources of extra dice) |
| Don't want players rolling during warmup | `allow_rtd_during_warmup: false` |
| Want manual rolling only | `trigger.force_all_players: false` and `trigger.allow_player_auto_rtd: false` |
| For admin testing | `!givedice PlayerName DiceName` force-grants a die |
| A die is too OP on a map | Disable it individually via the `maps` map config |

---

## Build Guide

### Requirements

- .NET 10.0 SDK
- CounterStrikeSharp official NuGet packages

### Build Steps

Run in the repository root (containing `RollTheDice.csproj`):

```powershell
dotnet restore RollTheDice.csproj
dotnet build RollTheDice.csproj -c Release
```

The output is at `bin/Release/RollTheDice.dll` (the csproj sets `AppendTargetFrameworkToOutputPath=false`, so there is no `net10.0/` subdirectory). `lang/` is also copied to the output directory using `PreserveNewest`.

### Deployment

Put the following into `addons/counterstrikesharp/plugins/RollTheDice/`:

```
RollTheDice.dll
RollTheDice.deps.json
lang/
```

The plugin directory name must match the dll name; **do not** copy host dlls such as `CounterStrikeSharp.API.dll`, and do not overwrite only the dll while missing `deps.json` and `lang/`.

---

## FAQ

### Q: Why have some dice never been seen?

A: Dice are pulled in two rarity stages: first pick the tier by `tier_weights` (Common 70 / Rare 20 / Epic 6 / Legendary 2 / combo 2), then pick one uniformly within that tier. The Legendary tier total probability is only 2%, so any single Legendary die is even rarer; the combo tier (Ice Dragon, Fire Dragon, Death Knight Complete, Beyond Heaven, Phoenix, Radar Station) is normally triggered mainly through synthesis.

### Q: Why do Combo Synergies rarely trigger?

A: The dice pool has 171 dice, so the probability of two players rolling a specific pair at the same time is extremely low. This is a mathematical fact, not a bug. To experience combos, you can use the `!givedice` command for manual testing.

### Q: How do I test a specific die?

A: Admins use `!givedice * DiceName` to give the specified die to everyone, or `!givedice YourName DiceName` to give it to themselves.

### Q: Config changes don't take effect?

A: Execute `rollthedice reload` to reload the config, or `css_plugins reload RollTheDice` to reload the plugin.

### Q: How do I make dice only enabled on specific maps?

A: Use the `maps` config. Add a map name under `maps` and override the `enabled` state in `dices`. You can also use the `rollthedice createmapconfig` command to auto-generate it.

### Q: Plugin not working?

A: Check:
1. `"enabled": true` in `configs/plugins/RollTheDice/RollTheDice.json`
2. Whether there are errors in the CSS console log
3. `css_plugins list` to confirm the plugin is loaded

### Q: Host (local listen server) can't see dice particle effects, but teammates can?

A: This is CS2's resource loading mechanism: particles must be precached during map load via `OnServerPrecacheResources`,
and this callback **only fires when loading a map**. Executing `css_reload RollTheDice` or reloading the config is **not enough** to let the host see effects;
you need to **change map or restart the server**. Online teammates are generally unaffected.

---

## License

This project is modified based on [Kandru/cs2-roll-the-dice](https://github.com/Kandru/cs2-roll-the-dice) and follows the **GNU General Public License v3.0 (GPLv3)**.

- Original project copyright © [Kandru](https://github.com/Kandru) & [derkalle4](https://github.com/derkalle4)
- Modified portions copyright © Kacyra

Full license text is in [LICENSE](LICENSE).

> GPLv3 requirement: if you distribute a modified version of this project, you must also open-source it under GPLv3 and retain the original copyright notices.

---

## Acknowledgments

- [Kandru](https://github.com/Kandru) — Author of the original RollTheDice
- [derkalle4](https://github.com/derkalle4) — Original development
- [CounterStrikeSharp](https://github.com/roflmuffin/CounterStrikeSharp) — CS2 plugin framework
- [CS2-Warcraft-Plugin](https://github.com/abnerfs/cs2-warcraft-plugin) — Reference for some entity APIs
- [jRandomSkills](https://github.com/IMFROMCYBERTRUCK/jRandomSkills) — Reference for some skill implementations
