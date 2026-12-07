# 第八轮：172 dice + CardChoice + Registry + CounterBeat 之后，还需要什么

## 当前状态（2026-12-03）

- 172 个 dice（新增 `CounterBeat`），68 条 combo，dice 源码约 31,198 行；config 类 175 个。
- 已完成并测试：
  - `DiceRegistry` 结构化：Issue 带 DiceName/Kind、`IncompleteDice`、`registry.strict`（默认 false）、`!rtd_health` 显示 strict/incomplete。
  - `rarity.disabled_dice`：可配置软禁用抽取池（全局生效，地图不覆盖）。
  - `CardChoice`：先定稀有度再同档三选一、排除已持有、同档不足补位并标注、每回合一次免费重抽、`pity_epic/pity_legendary` 默认 0。
  - 默认不自动弹卡：`auto_open` 只表示服务器允许；玩家用 `!rtd card on/off` 开启自己的自动弹卡偏好；`!rtd` 手动始终可用。
  - `CounterBeat`：受击后 0.5s 内按 E，获得 0.6s 40% 减伤，8s 冷却；减伤走 `DamageReductionManager`，不直接改 `info.Damage`。
- 测试：Registry 79/79、Config 43/43、构建 0 warning / 0 error。
- 未部署：正式服仍是 12-01 旧 DLL；配置 `card_choice.enabled=false`，`dice_tier` 还没加 `CounterBeat`。
- 已知未做：生命周期基类钩子、Combo 数据集中、Listener 中央分发器、永久删 dice、pity 默认开启。

## 需要你回答

### Q1 架构：还剩什么值得做？

在这些改动之后，请给 P0/P1/P2：
- 生命周期基类钩子（160+ Add/Remove/Reset/Destroy）还值得做吗？触发条件是什么？
- Combo 双份真相（68 对硬编码 + dice 内 `HasPartner`）现在做，还是等 combo 数量再涨？
- Listener 中央分发器（103 OnTick / 53 伤害钩子 / 55 死亡 handler）有性能证据吗？没有就明确不做。
- 反编译源码局部恢复，做到哪一步停？
- 还有没有我漏掉的更高优先级架构问题？

### Q2 抽取方式：CardChoice 是否足够？

- 同档三选一 + 排除已持有 + 一次重抽 + 保底默认关闭，这套够不够？还需要 ban、权重、多骰模式特殊处理吗？
- 默认不自动弹卡（玩家 `!rtd card on` 才自动弹）会不会导致使用率太低？需不需要首次进服提示一次？
- 保底什么时候应该开启？给触发条件，不要现在默认开。
- 多骰模式（一回合可持有 2～3 个）下，候选应不应该排除已持有组合？有没有更好的规则？

### Q3 重复度与删减

- 172 个 dice 里，真正“玩家感知重复”的簇有哪些？给具体类名。
- 建议软禁用几个、合并几个、重做几个？最终数量区间？
- 之前提的 `GunHealer` / `InfoHole` / `PoisonBlade` 是否仍然成立？`GunHealer` 是否应该保留做团队医疗重做？
- 明确回答“需不需要删减 dice 数量”，不要只说“看数据”。

### Q4 新 dice：CounterBeat 之后下一批 10 个

要求：
- 必须是 172 个里没有的“新动词/新决策”，不是数值皮肤。
- 每个给：中文名 + ClassName、玩家动作、效果、实现要点、风险、建议稀有度。
- 不准需要新模型/新粒子；不准纯 DoT/纯每 N 秒自动触发。
- 如果与现有 dice 重叠，直接标“重复”并换一个。

### Q5 新 combo：10 条

优先用现有 172 个 dice；每条给 A+B、combo 名、效果、为什么不是数值叠加、实现落点。
不要重复已有的 68 条。

### Q6 下一步优先级

- 部署 CardChoice / CounterBeat 验证，还是继续做新内容？
- 给一个 2 周计划：部署、测试服验收、软禁用、第二批新 dice 的顺序。
- 明确哪些事必须等用户授权。

## 输出要求

- 不要重复前几轮已经做过的建议（Registry/CardChoice/默认不自动弹卡/CounterBeat 已落地）。
- 明确区分“已完成 / 还需要 / 不要做”。
- 直接给结论和类名，不要写原则性长文。
- 如果某个建议需要游戏内数据，写清楚“没有数据时先用什么默认值”。
