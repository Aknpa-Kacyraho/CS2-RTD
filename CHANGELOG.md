# Changelog

## 1.7.5 — 2026-12-08

### Changed

- 抽取播报去重：一次抽取只保留“你抽到了 [稀有度] 名字”+“└ 效果描述”两行，删除重复的“你获得了：X，效果：…”和“随机发放：X”提示。
- 超时提示改为“超时未选，已随机发放。”，并在抽取播报前显示，不再重复骰子名。

### Tests

- Registry 79/79；Config 43/43；构建 0 warning / 0 error；lang 无缺失/重复 key。

## 1.7.4 — 2026-12-08

### Fixed

- `!rtd status` 的“自动弹卡”状态改为读取实际生效的 `CardHudEnabled`；此前读取已废弃的 `CardChoiceAutoOpen`，导致 `!rtd card on` 后仍显示“关”。

### Tests

- Registry 79/79；Config 43/43；构建 0 warning / 0 error。

## 1.7.3 — 2026-12-07

### Fixed

- 补齐 `FourHorsemen` 四个子骰子的 `_other` / `_player` 文案，`dice_*` key 完整。
- 去掉 `IceBeam` / `RoyalBarrier` / `Shield` / `World` 描述中的未替换占位符，避免自动显示效果时缺少数值。
- `!rtd status` 提示改为“获得时效果已自动显示”，不再引导玩家手动查效果。

### Tests

- Registry 79/79；Config 43/43；构建 0 warning / 0 error；lang 无缺失 key、无重复 key。

## 1.7.2 — 2026-12-07

### Changed

- 选中/随机获得 dice 后，聊天自动显示骰子名字与完整效果，不再需要手动 `!rtd status` 或 `!rtd card info`。
- 覆盖卡片选择、随机发放、`!givedice` 和管理员发放路径。

### Tests

- Registry 79/79；Config 43/43；构建 0 warning / 0 error。

## 1.7.1 — 2026-12-07

### Changed

- **`Lucky`**：每 N 秒获得幸运币（最多 5）；按 E 兑现，每枚 +$100 并随机加速/增伤/回血/护甲。
- **`Lottery`**：按 E 押注 $500，本回合击杀 1 人返还 $1500；否则失去押注。
- **`IronHead`**：爆头伤害减免 99%；被爆头后 2 秒内身体受到 25% 额外伤害。
- **`Bank`**：按 E 给队内最穷 2 名队友各 +$800，自己获得 $200 利息；CD 15s。

### Tests

- Registry 79/79；Config 43/43；构建 0 warning / 0 error；dedicated 加载成功。

## 1.7.0 — 2026-12-07

### Changed

- **`Prophet`**：每层抵挡增加 0.25 秒冷却，避免霰弹枪/多段伤害一发消耗多层；保持纯被动。
- **`NoExplosives`**：被动 200 范围；按 E 开启 3 秒 500 范围反投掷力场，CD 20s。
- **`Jammer`**：移除整回合永久 HUD 屏蔽；被动移速 +10%；按 E 开启 3 秒范围 HUD 干扰，CD 20s。

### Docs

- 新增 `docs/REMAINING-WORK.md`：收尾清单、真人验证清单、回滚路径。

### Tests

- Registry 79/79；Config 43/43；构建 0 warning / 0 error；dedicated 加载成功。

## 1.6.2 — 2026-12-07

### Changed

- **`Thorns`**：被动反弹 10% 原始伤害；按 E 开启 3 秒荆棘领域，反弹 50%（单次上限 25），CD 15s。
- **`Frostmourne`**：持刀击杀叠层（最多 3 层）；每层 5% 持刀减伤 + 每 2 秒 1HP；死亡清空。旧 60% 减伤 / 2HP/s 移除。
- **`Echo`**：连续命中同一目标叠共鸣；回响 20% 起、每层 +10%、最多 4 层/50%；切换目标或脱战重置。

### Deferred

- **`Prophet`**：每层挡一次伤害需要底层伤害事件审计（多段/霰弹枪），留批次 3。
- **`NoExplosives`**：投掷物生命周期与队伍判断风险高，留批次 3。

### Tests

- Registry 79/79；Config 43/43；构建 0 warning / 0 error；dedicated 加载成功。

## 1.6.1 — 2026-12-07

### Changed

- **`Capitalist`**：存活收益进入投资账户；击杀 1.5 倍兑现、死亡损失 50%、回合结束全额结算。从挂机经济改为“何时兑现”的决策。
- **`JumpHeal`**：移动积累动能，落地按档位回血（5/10 HP），满动能短暂加速；每回合回复上限 40 HP。从固定落地回血改为移动节奏。
- **`PistolMaster`**：移除无条件手枪 +100%；手枪击杀获得「致命枪手」，下一次手枪命中 +50%，击杀奖励 $150。从武器数值改为连杀奖励。
- **`PoisonBlade`**：近战命中叠毒最多 4 层，每层每秒掉血，满层引爆 8 伤害，4 秒脱战清空。从概率中毒改为连续压制。

### Deferred

- **`Jammer`**：HUD 永久屏蔽存在客户端兼容风险，本轮不改为主动干扰；后续先确认 CSS/CS2 的 HUD 边界。

### Tests

- Registry 79/79；Config 43/43；构建 0 warning / 0 error；dedicated 加载成功。
- 质量框架与批次记录：`docs/dice-quality-review.md`。

## 1.6.0 — 2026-12-07

### Added

- **回合 MVP 奖励**：MVP 下回合额外获得 1 个 dice；先随机发放，三选一玩家仍可选第二个；仅真人、不叠加。
- **`!rtd pack on/off`**：Wolf 狼群增益 opt-in；默认只增强自己，队友开启后才接受狼嚎/狼群数量加成。
- **Combo 跨玩家展示**：`!rtd combo` 按队伍收集 dice，显示 combo 名和参与者，不再只查自己。
- **Dice 质量审计框架**：`docs/dice-quality-review.md`（五维评分、十类优先、三条强度约束）。

### Changed

- **保底**：Epic 18 抽硬保底、Legendary 60 抽硬保底；新增软保底（Epic 第 10 抽起 +0.3/抽，Legendary 第 30 抽起 +0.05/抽）。100 万次模拟：legendary+combo 约 4.8%，每 24 抽平均 1.16 个；旧 8/30 为 7.2% / 1.73 个。
- **`InfiniteAmmo` 重做**：弹匣打空才补满，补弹后 1.5 秒移速 -10%（弹药过载），不再无条件无限弹药。
- Wolf 狼群数量收益 `min(count, 3)` 递减，避免 5 只狼叠 5 倍。

### Fixed

- Combo 不再只按当前玩家 dice 判断；队友持有另一半也能正确显示和触发。
- Wolf/WolfKing 不再强迫队友接受狼群增益。

### Tests

- Registry 79/79；Config 43/43；构建 0 warning / 0 error；dedicated 加载成功。
- 保底模拟 100 万次（脚本 `artifacts/rtd_pity_sim.js`）。

## 1.5.0 — 2026-12-07

### Added

- **可点击三选一卡片**：`ui_mode=panorama` 时用 PanoramaManager 驱动 `custom_hud_layout`，玩家用鼠标点击选择；客户端 UI 由工坊 addon `3849987613` 提供，服务器依赖 `PanoramaManager.dll`（MIT 0.4.5）。
- **能力验证分流**：点击卡片是客户端加载 UI 的唯一可靠证据。已验证玩家默认三选一；未验证玩家只尝试一次，超时/未点击后改为随机发放；`!rtd card on/off/test` 可重新开启、关闭或测试。
- 新 dice：`CounterBeat`（反击窗口）、`EchoMark`（残响标记）。
- 新 combo：`Afterimage + Skyline` = 时空漫游。
- `!rtd combo`：查看当前激活的组合技。

### Changed

- `GunHealer`、`Regeneration`、`IncreaseSpeed`、`Berserker`、`Wolf`、`Giant`、`Pope` 重做为主动技/可交互效果。
- 三选一默认 `ui_mode=panorama`；未验证玩家不再弹数字键菜单，直接随机发放。
- `CardChoice` 同档三选一、排除已持有、每回合一次重抽、`pity_epic=8` / `pity_legendary=30`。

### Fixed

- **Phoenix 免死**：新增 `DiceDamage` 统一入口，32 个 dice 的 37 处直扣血不再绕过免死；`HandlesWorldDamage` 让摔落/世界伤害也触发；冷却改为每回合一次。
- **HighGravity 摔落免疫**：world damage 钩子不再被 `DiceBlueprint` 过滤。
- `EchoMark` 计时器竞争、`CardChoice` 重抽扣次数/提示矛盾、`Registry strict` 池恢复、`CounterBeat` 减伤残留。

### Dependencies

- 新增 `PanoramaManager 0.4.5`（MIT）；`PanoramaManager.dll` 必须与插件 DLL 同目录。
- 客户端 UI addon：工坊 `3849987613`（Public）；dedicated 可用 MAM `mm_client_extra_addons`，listen server 需订阅或本地布局。

### Tests

- Registry 79/79（173 dice / 69 combos）；Config 43/43；构建 0 warning / 0 error。
- 可点击卡片的显示与点击已在本机 listen server 验证；MAM 下发与多人隔离待真人验证。

## 1.4.20 — 2026-11-27

### Fixed

- `FinalJudgment`（坠落天空）：施法者阵亡后，已锁定的法阵仍会按时引爆。`NeedsBackgroundTick` 现在同时跟踪 `_detonateAt`、`_beam`、`_shock`，`_players` 清空后 `SafeOnTick` 不会再把 `OnTick` 停掉。这同时修掉“死后不爆炸”和“爆炸后法阵不消失”两种表现。
- `Twilight`（黄昏之时）：位置互换只配对真人（`!IsBot`），BOT 不再参与，真人和人机不会被传送到同一个碰撞体里。落点距离小于 64 单位的配对直接跳过。

### Unchanged

- 抽骰概率、权重、冷却、伤害、持续时间、奖励、命令和已有配置 Key。
- `FinalJudgment` 的伤害/半径/延迟；`Twilight` 仍然是每回合一次交换。

### Tests

- Standard 78, real config 79. Added post-death tick and bot-skip guards.

## 1.4.19 — 2026-11-24

### Changed

- Dice reveal chat now prints the effect description on a second line, so players no longer have to type `!rtd status` to learn what they just got. When the description is missing or `Unknown`, the old hint line is kept instead.
- Central HUD stay time is configurable via `effects.hud_duration` (default 8 seconds, clamped to 1–30; values `<= 0` fall back to 8).

### Unchanged

- Draw probabilities, weights, cooldowns, damage, durations, rewards, commands and existing config keys.
- HUD content, rarity broadcast, legendary sound, TAB/combo rules.

### Tests

- Standard 76, real config 77. Added reveal-chat and HUD-duration guards.

## 1.4.18 — 2026-11-23

### Fixed

- Entity-owning dice now clean up on disconnect/prune:
  - Fate: `CleanupFate` (compass glows, per-SteamID state, FateDawn scope).
  - Excalibur: `Cancel` + `FinishBeam` + shock/cooldown cleanup; sword teardown stays on the frame-budgeted fade queue.
  - FinalJudgment: `ClearPending` plus per-caster shock removal and cooldown cleanup.
  - MagneticPulse: `CleanupPlayer` plus slow unregister.
  - Necromancer: invincibility/death-position/revived maps.
  - ReverseCausality: delayed-damage/double-damage maps plus damage-bonus unregister.

### Changed

- `AnnounceDiceRarity` and `BroadcastDiceSound` moved to `RollTheDice.Announce.cs`; main class 2730 → 2659 lines. Behavior unchanged.
- `FinalJudgment.ClearPending` now also removes the caster's shock ring.

### Added

- Entity-dice cleanup override assertion; standard 74, real config 75.

### Not done

- Performance indexing still needs live profiling.
- Other entity maps still require dice-specific cleanup.
- In-game regression still pending.

## 1.4.17 — 2026-11-23

### Fixed

- TOML config reload now uses Tomlyn + `ConfigApplier`, so JSON and TOML both validate/app/rollback atomically. Other formats keep CSS Reload.
- `Izayoi + Heaven` combo renamed from「超越天堂」to「月华天堂」; all 68 combo display names are now unique.
- Add-time `NotifyPlayers` output is suppressed; `AnnounceDiceRarity` is the single reveal. HUD on: one chat + one center; HUD off: rarity chat + description chat.
- `Fate` dawn freeze/respawn/cleanup now uses `MoveLockManager.ReleaseTo(player, "FateDawn", MOVETYPE_WALK)` instead of writing `MoveType`/`m_nActualMoveType` directly.
- Disconnect cleanup now also removes ulong-keyed primitive/string/enum/`HashSet<ulong>` state for the disconnected SteamID. Entity-owned maps are deliberately skipped.

### Added

- `MoveLockManager.ReleaseTo`.
- Tests: TOML parse/apply, unique combo names, Fate source guard, ulong cleanup, entity-map preservation, add-suppression guards. Standard 73; real config 74.

### Not done

- Performance indexing needs live profiling.
- Main class split (2730/2900) is still within budget.
- In-game regression still pending.

## 1.4.16 — 2026-11-23

### Fixed

- JSON config reload is now all-or-nothing. `ConfigApplier` snapshots the live config, applies the fully deserialized candidate, and rolls back already-applied properties if a setter throws. CSS `Reload` deserializes before copying but has no rollback.
- Setter failures are unwrapped from `TargetInvocationException` so the reload error shows the real message.
- TOML configs still use CSS's native Reload; JSON uses the validator + atomic applier.

### Added

- Atomic-apply tests: normal copy, rollback after a throwing setter, JSON parse, JSON apply. Standard 65; real config 66.

### Unchanged

- Config keys, defaults, dice values, commands, broadcasts, TAB, combos.
- Config path and JSON options remain aligned with CSS.

## 1.4.15 — 2026-11-23

### Fixed

- TAB combo tags no longer consume a shared dice on the first matching combo. `ResolveComboNames` now collects every active combo first, then keeps only dice that participate in no combo.
- Shared-dice example: `Adrenaline + Berserker + Overheat` now shows both「狂暴血脉」and「狂热」instead of hiding the second.
- Standalone dice are preserved after the combo names; combo order stays definition order.

### Added

- Shared-dice and standalone-dice combo tests; standard 61, real config 62.

### Unchanged

- All 68 combo pairings, names, effects and values.
- TAB tag format, `[A]+N` compression and `!rtd tab` toggle.
- Duplicate display name「超越天堂」is still collapsed to one tag and remains a known data item.

## 1.4.14 — 2026-11-23

### Fixed

- Dice reveal HUD now uses the same localized `dice_<Class>_player` description as `!rtd status`, instead of the cached `dice.Description` field (which could be English, `Unknown Dice`, or stale).
- Dynamic HUD text (name, tier, description, effects) is HTML-encoded, so `&`, `<` and `>` cannot break the center panel.
- Legendary/combo broadcasts use the undecorated true player name instead of the TAB `[Dice]`-decorated name.
- `Unknown`-prefixed descriptions are omitted from the HUD.

### Added

- `DiceUi.HtmlEncode`.
- Broadcast tests: HTML encoding, localized description, source guards. Standard 59; real config 60.

### Unchanged

- Reveal text, sound, all-server toggle, HUD toggle.
- Dice `NotifyPlayers` chat/center layer (not merged with the rarity reveal).
- Probabilities, effects, durations, commands and config keys.

## 1.4.13 — 2026-11-23

### Changed

- `DiceSynergy.HasPartner` now resolves the partner dice once and scans its holder list instead of allocating a new `Utilities.GetPlayers()` list and re-querying the dice dictionary for every player. Same self/teammate semantics.
- `RefreshCombos` skips the per-dice `OnDiceSetChanged` loop unless a dice actually overrides it (`HasDiceSetChangedOverrides`); currently none do.
- Combo announcements use the undecorated player name via `GetTruePlayerName`, so TAB `[Dice]` prefixes no longer leak into chat.

### Added

- `DiceRegistry` combo guards: self-pair, duplicate unordered pair, empty display name (plus existing unknown dice / duplicate display name).
- Combo tests: 68-entry table, no self/duplicate pair, known duplicate display name, resolution, capability flag, source guards. Standard 56; real config 57.

### Unchanged

- All 68 combo pairings, names, effects and values.
- `ResolveComboNames` greedy display rule and TAB tags.
- Dice probabilities, cooldowns, damage, durations, rewards, commands and config keys.

## 1.4.12 — 2026-11-23

### Fixed

- Config pre-validation now uses CounterStrikeSharp's exact `JsonSerializerOptions` (priority) with a same-value fallback outside a CSS host. Comments stay valid; trailing commas are rejected, matching CSS.
- Config reload and map-overlay reads now use `Config.GetConfigPath()` instead of a hand-built path, so plugin-directory renames cannot make validation read a different file than `PluginConfigExtensions.Reload`.
- JSON pre-validation is skipped for `.toml` configs; CSS keeps owning TOML reload.

### Documentation

- Corrected the previous assumption: CSS `Reload` fully deserializes before copying writable properties, so type errors already keep the old config. The remaining partial-update window is a property setter throwing mid-copy.

### Tests

- Added trailing-comma rejection; standard suite 46, real deployed config 47.

### Unchanged

- Config keys, defaults, dice values, commands, movement scopes and lifecycle cleanup.

## 1.4.11 — 2026-11-23

### Changed

- `MoveLockManager` now keeps a named movement-scope stack per player instead of a set of lock-to-Walk keys. The last scope wins; releasing the last scope restores the captured `MoveType` + `ActualMoveType`.
- Added `Lock(player, key, MoveType_t target)`; the old `Lock(player, key)` still locks to `MOVETYPE_NONE`.
- `Skyline` and `Void` now use the shared scope manager for noclip instead of writing `MoveType`/`m_nActualMoveType` directly.
- `Skyline`, `Void` and `Phoenix` explicitly release their scope on removal even when the pawn is already invalid, so a respawn cannot inherit a stale movement lock.
- `!rtd_health` reports `move_locks={keys}keys/{players}p`.

### Added

- `MoveScopeStack` pure stack (empty, push, update priority, pop, unknown key, clear).
- Movement source guards: Amber/Phoenix/Skyline/Void no longer contain `.MoveType =`.
- Registry/UI/Lifecycle/Movement tests now 45.

### Unchanged

- Flight/void/freeze/revive durations, cooldowns, damage, rewards, probabilities and config keys.
- `Fate` still owns its dawn/darktide MoveType transitions; it was not migrated.

## 1.4.10 — 2026-11-23

### Fixed

- Config reload now pre-validates the full `PluginConfig` shape before CSS mutates the live object. A wrong type (for example `"enabled": "yes"`) keeps the previous config instead of risking a half-applied reload.
- `!givedice` now accepts zero arguments, making the existing available-dice list reachable; `!givedice <player> [dice]` is unchanged.
- Auto-roll no longer removes a player's current dice when the drawable pool is empty; it returns before the destructive replace.

### Added

- `ConfigFileValidator` with comment/trailing-comma/case-insensitive support and unknown-field tolerance.
- 5 regression assertions (config validation x4, `!givedice` arity x1); standard suite 34, plus 1 optional real-config check via `RTD_CONFIG_PATH`.

### Unchanged

- Draw probabilities, weights, cooldowns, damage, durations, rewards, command semantics and config keys.

## 1.4.9 — 2026-11-23

### Fixed

- Valid-controller disconnect now calls the shared `CleanupHolderState` after each dice's `Remove`. A legacy `Remove` that dropped `_players` but left secondary controller-keyed maps behind could no longer be found by `PruneInvalid`; this closes that gap.
- `CleanupHolderState` centralizes `OnHolderRemoved` + generic controller-state cleanup; `RemoveBySteamId`, `PruneInvalid` and the disconnect path all use it.

### Added

- Lifecycle assertion for the shared cleanup API; Registry/UI/Lifecycle tests now 29.

### Unchanged

- No probability, damage, duration, reward, command or config changes.

## 1.4.8 — 2026-11-23

### Fixed

- Disconnect and `PruneInvalid` now run the same cleanup: `OnHolderRemoved` is called for pruned controllers, then a generic pass removes leftover controller-keyed dictionary/set entries.
- Legacy dice that never implemented `OnHolderRemoved` no longer keep stale `CCSPlayerController` keys until round/map reset.
- `Phoenix`: added disconnect cleanup for wings, glows, max-health restoration and all nine per-player maps; glow teardown no longer requires a valid pawn.
- `Amber`: removing the dice now clears the freeze and releases its movement lock immediately.

### Changed

- `Amber` and `Phoenix` now use `MoveLockManager` instead of writing `MoveType`/`m_nActualMoveType` directly. Movement during freeze/float is unchanged; release restores the pre-lock MoveType instead of forcing Walk.

### Added

- Lifecycle assertions in `RollTheDice.RegistryTests` (cleanup overrides, controller-state field scanner, ulong-state exclusion, dictionary cast, shared cleanup API), now 29 assertions total.

### Unchanged

- Draw probabilities, weights, damage, durations, rewards, commands and config keys.
- `Fate`, `Skyline` and `Void` still own their noclip/revive MoveType transitions; they were not migrated in this release.

## 1.4.7 — 2026-11-23

### Added

- `!rtd list`: read-only dice catalog with three modes:
  - no filter: total count and legendary/combo/epic/rare/common distribution plus usage;
  - tier filter (Chinese or English alias): names in four columns, held dice marked `✓`, at most 24 names;
  - keyword filter: matches localized name or `ClassName`, up to 8 detailed lines.
- `!rtd help` lists the new subcommand.
- 7 new localization keys; all color tags verified by tests.

### Changed

- None to draw probabilities, cooldowns, damage, durations, dice effects, existing commands, config keys or TAB/combo rules.
- Registry/UI tests extended to 20 assertions (tier aliases, keyword matching, held marker, color-tag substitution).

## 1.4.6 — 2026-11-23

### Changed

- Command UI now shares `DiceUi`: rarity labels/colors/order, dice names/descriptions, dice lines and column packing live in one place.
- `!rtd help` adds one hint line after the existing commands.
- `!rtd status` shows the held-dice count in the title and sorts by rarity (legendary → combo → epic → rare → common), then name.
- `!givedice` without a target prints localized names in three columns plus a count header instead of 171 single-column class names.
- `!rtd_health` prints four short diagnostic lines instead of one long line.

### Added

- UI assertions in `RollTheDice.RegistryTests` (rarity labels/colors/order, column packing, name fallback, line shape, admin list label), now 16 assertions total.

### Unchanged

- Draw probabilities, cooldowns, damage, durations, dice effects, command arguments, config keys and TAB/combo rules.

## 1.4.5 — 2026-11-23

### Added

- Read-only `DiceRegistry`: startup check of dice types, `DicesConfig` entries, rarity tiers, `dice_*_name` localization keys, combo references and `dicefx.json` profiles. Findings are logged only; draw weights, dice instances and config values are untouched.
- `!rtd_health` reports `registry=ok` or `registry=E{errors}/W{warnings}`.
- `tests/RollTheDice.RegistryTests`: 8 assertions covering all 171 dice types, construction, config alignment, combo references and the known duplicate combo-name warning. CI now runs it.

### Changed

- No player-visible behavior change. Draw probabilities, cooldowns, damage, durations, commands and config keys are identical to v1.4.4.

## 1.4.4 — 2026-11-23

### Changed

- Extracted `PlayerNameService` from `RollTheDice`: original names, TAB refresh timers and known dice/combo prefixes now have a single owner. Main class dropped from ~2851 to ~2668 lines.
- Name/TAB behavior is intentionally unchanged: same 1-second reapply, same `ShowDiceInTab`, same combo/tag stripping, same round-end restore.

### Fixed

- No new player-visible behavior changes in this release; this is an architecture/maintenance release built on v1.4.3.

## 1.4.3 — 2026-11-23

### Fixed

- Disconnect fallback now clears player-scoped Invulnerability/MoveLock/StackingHealth/StackingBonus and health-state dictionaries for 13/14 health dice (Phoenix deferred because its wings/glow entities need separate cleanup).
- `MoveLockManager` records and restores the pre-lock MoveType instead of forcing Walk; `Clear/ClearAll` restore when the controller is still valid.
- `StackingHealth` captures the actual base MaxHealth instead of assuming 100; invalid controllers no longer fall back to SteamID 0.
- `DynamicHandlers` no longer registers the raw damage/tick callback when the safety wrapper fails; registration/deregistration failures are isolated per dice/handler.
- `DiceEffects.OnTick` isolates failures per player with rate-limited logging.
- `ChildGuard.Track` de-duplicates child handles; `FogOfWar` removes only the `_playerVisibility` entity it created.
- Round end now clears MoveLock/Stacking/Damage/Speed managers before the next round.
- Map-config reload diagnostics and broader overlay deserialization fallback.
- TEST/dice documentation now covers all 171 dice and corrected rarity counts.

### Added

- `tests/RollTheDice.ConfigTests`: config merge/overlay/reload assertions.
- `.github/workflows/ci.yml`: restore/build/test/JSON validation for Windows net10.0.

## 1.4.2 — 2026-11-22

### Fixed

- **P0 regression from 1.4.0**: empty-holder short-circuit also froze the CBeam
  teardown queues. FinalJudgment/Excalibur/Supernova now expose `NeedsBackgroundTick`
  while `_fade`/`_fading` is non-empty, so beams drain after round end and the
  CopyExistingEntity crash class cannot return.
- Auto-roll now records one roll; a manual `!rtd` can no longer stack a second dice
  on top of the automatic one.
- Map configs are merged as overlays over the global dice config (scalar overrides
  only); disabling one dice in a map no longer resets the other dice to defaults.
- TAB-name stripping only removes known dice/combo tags, preserving real `[CLAN]` tags.
- Warmup branch sets `RoundActive=false`, so delayed damage/revive cannot run in warmup.
- Disconnect with an already-invalid controller removes holders by SteamID instead of
  relying on round-end prune.
- `!rtd status` reads the localized dice description instead of the last notification
  text.
- Map end removes test sigil groups as well as clearing the list.
- Player config writes merge by SteamID instead of replacing the dictionary.
- Config lifecycle (reload/map overlay/OnConfigParsed/player config) moved to
  `RollTheDice.Config.cs`; main class is ~2.76k lines.

## 1.4.1 — 2026-11-22

### Changed

- Split `RollTheDice.cs` into partial `RollTheDice.Help.cs` and
  `RollTheDice.CheatGuard.cs`; main class is now ~2.7k lines (from ~2.9k).
- `RefreshCombos` only calls `OnDiceSetChanged` for dice held by a player in the
  affected team; empty dice are skipped.
- TAB-name combo resolution uses `_diceByName` instead of scanning all 171 dice for
  each combo entry.

### Added

- `scripts/check-rtd-architecture.ps1`: fails on new raw `new Timer(` in dice classes
  or main class growth past 2900 lines; reports pawn casts and empty catches.

## 1.4.0 — 2026-11-22

Architecture/stability release: every dice timer and callback now has an owner.

### Fixed

- Dice timers: added `ScopedTimer`/`KillTimers`; replaced 33 `new Timer` call sites
  (ThunderChain's two static 0.5s cleanup timers stay raw). `DestroyModules` and round
  end kill every scoped timer, so delayed callbacks cannot outlive a reload/round.
- `SafeOnPlayerTakeDamagePre` returns immediately when the dice has no holder.
- `DynamicHandlers` wraps `OnTick`; a dice without a holder no longer enters its tick.
- TAB-name refresh keeps at most one pending timer per SteamID instead of stacking one
  per dice change.
- `ReloadConfigFromDisk` no longer writes the in-memory config back to disk; map start
  and reload cannot overwrite a manual edit.
- `RoundActive` is initialized on Load/OnMapStart for mid-round hot reloads.
- Map end clears `GameRules` entity caches, `_sigilTests`, and the fx precache set;
  round start clears Reincarnation pending state.

### Performance

- `_diceByName` index + cached drawable/normal pools; `HasDiceActive` is O(1).
- `GetDrawablePool`/`GetNormalPool` no longer allocate on every roll.
- `rtd_health` now reports roundActive, fx profile count, and auto/reminder/TAB timers.

### Diagnostics

- `DynamicHandlers` logs unknown listener/event names and missing methods instead of
  silently disabling a dice feature.

## 1.3.1 — 2026-11-22

### Added

- `!rtd tab`: toggle the dice prefix in the TAB name. Persisted per SteamID in
  `player_configs`, default on. `!rtd status` shows the current switch.
- `!rtd help` lists the new command.

## 1.3.0 — 2026-11-22

### Added

- `!rtd help` (`!rtd ?`) player help card: roll, auto-roll, status, WeaponPaints entry,
  and an admin-only line when the player has `@rollthedice/admin`.
- `!rtd status` (`!rtd info`): every held dice with tier and description, auto-roll
  state, cooldown (rounds/seconds), and rolls used this round.
- The roll HUD now includes the dice description and stays 5 seconds.

### Changed

- Unknown `!rtd <arg>` no longer silently rolls a dice; it prints the help card.
- `!rtd auto` is persisted to the plugin config, so it survives reconnect/reload.
- `combo` dice are labelled **组合** instead of **传说**; the global broadcast uses the
  same label.
- The old every-round global announcement is now a private reminder sent 20 seconds
  after round start, only to alive players who have not rolled.
- “Already rolled” lists every held dice name, not only the first one.
- Player-facing English error replaced with Chinese.

## 1.2.2 — 2026-11-22

### Fixed

- Added `DiceBlueprint.RoundActive`, set false on round end/map end/unload and true on
  round start. Delayed callbacks that can damage or revive (BlackHole's 10s collapse,
  Necromancer's 1s weapon restore) no longer leak into the next round.

### Performance

- `PlayerResolver.FromEntity` now caches pawn-handle → controller for the current
  `Server.TickCount`. Damage hooks do O(1) lookups instead of scanning every player
  twice per dice per hit.

## 1.2.1 — 2026-11-22

### Fixed

- Unload/map-end no longer synchronously flushes thousands of CBeams. That one-frame
  teardown is the known `CopyExistingEntity: missing client entity` crash path.
  Residual beams are left for the engine to clear on changelevel.
- `Supernova.Reset` (round end) no longer calls `Flush`; it uses the frame-budgeted
  teardown queue driven by `OnTick`.
- Every dice damage hook is wrapped by `DynamicHandlers`. Non-player victim or attacker
  entities are rejected before any dice can cast them to `CCSPlayerPawn`. This is a
  coverage fix on top of the v1.2.0 central-hook change.

## 1.2.0 — 2026-11-22

Stability and lifecycle release. Target: CS2 1.41.9.7 / CounterStrikeSharp 1.0.380.

### Fixed

- `rollthedice` admin command had no permission attribute; any player could run
  `!rollthedice disable|reload|createmapconfig`. It now requires `@rollthedice/admin`.
- The central damage hook cast every damaged entity to `CCSPlayerPawn`, including
  props, the world and grenades. It now resolves players by entity handle
  (`PlayerResolver.FromEntity`), which avoids pawn-schema reads on non-player entities.
- `RollTheDiceEveryXSeconds` scheduled another timer from inside its own callback and
  started a new chain every round. It is now one repeating timer with a stored handle,
  killed on round end, map end and unload.
- Dice holders were tracked by controller reference. Add now de-duplicates by SteamID;
  remove resolves holders by SteamID; invalid controllers are pruned on disconnect.
- `rollthedice reload` did not rebuild dice, so per-dice values and map overrides stayed
  stale. Reload and map start now run `DestroyModules → LoadMapConfig → InitializeModules`.
- `Config.Enabled=false` did not stop automatic rolling. Round start/freeze-end now
  check the global and map-level switch.
- Unload called `ReloadConfigFromDisk()`, which writes the in-memory config back to disk
  and could overwrite manual edits. Unload no longer touches config files.
- A single dice constructor failure could leave the plugin permanently half-initialized.
  Module construction is now collected and committed atomically; failures are logged.

### Added

- `!rtd_health` admin command: version, map, enabled state, dice count, holder count,
  round state and effects switch.
- Startup summary line in the server console.
- `VERSION` file (single release version for tags and docs).

### Notes

- `!rollthedice reload` rebuilds all dice, so current dice effects are cleared. Run it
  between rounds.
