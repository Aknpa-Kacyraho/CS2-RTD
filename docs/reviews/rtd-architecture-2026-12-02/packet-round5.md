# 第五轮：上线前最后三个问题

前四轮已经定了：先部署、再验证 CardChoice、再软禁用、最后 CounterBeat。这轮只解决上线前的具体不确定性，不再重复计划。

## 事实更新

- 本机有 dedicated 测试服脚本和 `gslt.txt`，可以起本地测试服；也可以本机 listen server。
- 当前正式服部署的是 12-01 的旧 DLL；最新 CSS 日志里没有 RTD 异常（有一条 NRE 属于 RockTheVote 的 ChangeNextMap，与 RTD 无关）。
- 部署配置 `RollTheDice.json` 已有 `card_choice` 块但 `enabled=false`，缺少新字段（same_tier_candidates / exclude_held / reroll_per_round / pity_*），反序列化会用默认值。
- 没有白名单机制。`card_choice.enabled=true` 后，所有活着的真人每回合开始 1 秒自动弹 15 秒菜单。
- CardChoice 的抽取逻辑目前和 CSS 类型耦合在 partial 类里，没有无头测试。

## Q1 验证路径

在没有白名单、没有第二个测试玩家的情况下，最短验证路径是什么？

- 本机 dedicated + 自己一个真人 + bots（`IsCardChoiceEligible` 排除 bot）够不够验证：弹卡、数字键选择、超时随机、重抽、死亡取消、断线取消、菜单共存？
- 哪些场景必须两个真人才能验证？CardChoice 本身需要吗？
- 是否值得把抽卡逻辑抽成不依赖 CSS 的纯函数，做无头测试（tier 分布、候选不重复、已持有排除、同档不足补位、重抽排除、保底计数）？还是游戏内跑几局就够？
- 如果做无头测试，最小抽取边界应该怎么划，避免为了测试大改生产代码？

## Q2 强制弹卡的产品风险

`auto_open=true` 每回合对所有真人弹 15 秒菜单，可能打扰不想选卡的玩家。第一版应该选：

A. 全服自动弹（当前实现）。
B. 默认不自动弹，玩家用 `!rtd` 手动开卡（auto_open=false）。
C. 加玩家偏好 `!rtd card on/off`，默认开或默认关。
D. 低成本折中：只在购买时间前几秒弹、死亡不弹、连续 N 回合不选就停止自动弹。

请给明确推荐，并说明：
- 如果选 B，三选一使用率会不会太低，无法验证？
- 如果选 C，玩家偏好存哪里（现有 `PlayerConfig` 有 RtdOnSpawn / ShowDiceInTab，可以加字段）？
- 有没有比"每回合强制菜单"更轻的交互（例如聊天里三行编号、按 1/2/3 选，不用 CenterHtmlMenu）？

## Q3 CounterBeat 的具体设计

给一个最小状态机和第一版参数：

- 触发：受到玩家伤害后 N 秒窗口；是否排除 BOT、队友、爆炸/燃烧伤害？
- 按 E：减伤多少、持续多久、是否有反击伤害、冷却多少？
- 窗口外按 E：是否提示、是否消耗冷却？
- 与 `Invulnerability` / `GuardianAngel` / `Thorns` / `ReverseCausality` 的优先级？
- 死亡 / 换回合 / 断线 / 换图清理？
- 是否需要 `NeedsBackgroundTick`？
- 第一版建议参数（窗口 0.35s？减伤 50%？冷却 8s？）并说明理由。
- 实现落点：`OnPlayerTakeDamagePre` + `OnPlayerButtonsChanged` + 一个 per-player state 字典，是否够？有没有更简单的做法？

## Q4 计划压缩

- 两周计划能否压缩到 7～10 天？哪些步骤可以并行，哪些绝对不能并行？
- 如果本周只有 2 个晚上能上线操作，优先做哪两步？
- 部署 DLL 和打开 CardChoice 之间，最少需要观察多久？

## 输出要求

- 直接给决策，不要重复原则。
- Q2 给明确选项和推荐。
- Q3 给参数表和状态机。
- 如果某个验证必须两个真人，直接说；不要假设有测试团队。
