# 第四轮：优化已落地，讨论接下来的执行顺序

前几轮结论已经变成代码。现在不是继续讨论架构，而是决定“先上线什么、怎么验证、什么时候做新内容”。

## 1. 当前状态

**已改完、已编译、单测通过，但还没有部署到服务器。**

改动：

- `DiceBlueprint` 删除 4 个无引用虚属性（RequiresDrawSimulation / ExcludeFromReroll / TeammateBonusDice / TeammateBonusChance）。
- `RarityConfig.disabled_dice`：可配置软禁用抽取池，地图配置可覆盖；不影响已持有实例。
- `DiceRegistry` 结构化：Issue 带 DiceName/Kind，新增 `IncompleteDice`；`registry.strict` 默认 false，strict 时把缺 config/名称/稀有度的 dice 移出抽取池；`!rtd_health` 显示 strict/incomplete。
- `CardChoice` 重写抽取：先定稀有度 → 同档三选一；优先排除已持有；同档不足用已持有补位并标注；每回合一次免费重抽；`pity_epic` / `pity_legendary` 默认 0（关闭）；`same_tier_candidates=false` 可回退旧行为。
- 新增 `card_choice.reroll` 文案。

验证：

- `dotnet build` 0 warning / 0 error。
- RegistryTests 79/79，ConfigTests 32/32。
- 新增 `no incomplete dice` 断言。

未验证：

- 真实服务器上的卡片打开/选择/超时/重抽/保底。
- `disabled_dice` 是否在部署配置里正确生效。
- strict 模式（默认关闭，暂不启用）。
- 与同服 14 个 CSS 插件（尤其 MenuManagerCore / PlayerSettings）的菜单共存。

## 2. 环境与约束

- CS2 1.42 / CSS 1.0.381；RTD 部署目录 `$css\plugins\RollTheDice`；配置 `$css\configs\plugins\RollTheDice\RollTheDice.json`。
- dll 更新用 `css_reload RollTheDice`；新增配置字段/换图相关改动可能需要完全重启。
- 服务器是娱乐服，玩家在线时间集中在晚上；不能频繁重启。
- 目前 `card_choice.enabled` 默认 false，所以部署这次改动本身不会改变玩家体验。
- 没有数据库/统计后台；只能靠日志、聊天命令、管理员观察。
- 维护者 1 人 + AI，不能同时开太多战线。

## 3. 需要你决定的事

### Q1 上线顺序

候选步骤：

A. 部署 dll（card_choice 保持关闭）→ 打一局确认无异常。
B. 打开 card_choice，先只对管理员/单机验证，再全服。
C. 加 `disabled_dice` 软禁用 GunHealer / InfoHole / PoisonBlade。
D. 做 GunHealer 重做（团队医疗）。
E. 做新 dice CounterBeat（受击后按 E 反制）。
F. 做新 dice TwinSignal（双人同时按 E）。

请给出未来 2 周的执行顺序（按天/阶段），说明每一步的**验收标准**和**回滚方式**。不要假设可以随时重启服务器。

### Q2 CardChoice 上线策略

- 先全服开，还是先管理员白名单/单机？
- `pity_epic` / `pity_legendary` 第一版开不开？如果开，用多少？
- 候选数 3 是否合适？171 池 + 同档三选一，玩家会不会觉得“总是那几张”？
- 重抽每回合 1 次是否足够/过多？
- 需要记录哪些日志字段，才能在不加数据库的情况下判断三选一是否成功？

### Q3 软禁用与永久删减

- 先禁用哪几个？GunHealer / InfoHole / PoisonBlade 是否合适？
- 观察多久、看什么指标，才决定永久删代码？
- 如果玩家反馈“内容变少”，怎么回退？

### Q4 新内容先做哪一个

- 先做 GunHealer 重做（改现有 dice，风险中等，验证“主动化”），还是先做 CounterBeat/TwinSignal（新增 dice，风险分散，验证“新动词”）？
- 如果只能先做一个，选哪个？为什么？
- 新 dice 需要同时改 dice 类 / config 类 / DicesConfig 属性 / lang / rarity，如何避免登记遗漏（现有 Registry 能抓，但测试要跑）？

### Q5 不该现在做的事

列出 3～5 件“看起来很诱人但现在不要做”的事，并说明触发条件。例如：生命周期大迁移、Combo 集中化、Listener 中央分发器、永久删 dice、保底默认开启。

## 4. 输出要求

- 给一张“阶段 / 工作 / 验收 / 回滚 / 风险”表。
- 明确第一周做什么、第二周做什么。
- 如果某一步必须先有数据，写清楚“没有数据时先用什么默认值”。
- 不要重复前几轮已经说过的架构原则。
- 不要建议一次性大改。
