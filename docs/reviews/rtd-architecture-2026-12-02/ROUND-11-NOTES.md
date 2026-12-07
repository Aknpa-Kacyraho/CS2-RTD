# 第十一轮记录：bug 修复评审与 3 个 P2 修复

日期：2026-12-03
原始回复：`round-11-response.md`

## GPT 评审结论

- 没有 P0。
- 没有已证实的 P1。
- 3 个 P2 值得修复：
  1. EchoMark 旧 `FeedbackTimer` 与新标记的生命周期竞争。
  2. CardChoice 重抽候选耗尽时回退旧候选，且失败重抽仍扣次数。
  3. Registry strict 关闭后缓存池没有恢复。
- 伤害钩子顺序、死亡/断线清理、`disabled_dice`、多骰模式等证据不足，不列为已确认 bug。

## 已修复

### 1. EchoMark 计时器竞争

`EchoMark.cs`：

- `MarkState` 增加 `MarkVersion`；
- 创建新标记前 `CancelScopedTimer` + `FeedbackTimer = null`；
- 回调捕获 `markVersion`，`FinishMark` 只在版本匹配时结束；
- `CancelMark` / `Reset` 递增版本，旧回调即使触发也不能结束新标记。

### 2. CardChoice 重抽语义

`RollTheDice.CardChoice.cs`：

- 重抽没有新候选时，保留原候选，**不扣重抽次数**；
- 明确提示 `card_choice.no_new_candidates`；
- 首次生成没有候选才移除状态并提示；
- 只有成功生成新候选才重置计时器、扣次数、加入 `OfferedClasses`。

### 3. Registry strict 池恢复

`RollTheDice.cs` 的 `ApplyRegistryStrictMode`：

- 不再在 `strict != true` 时直接 return；
- 始终重建 `_drawablePool` / `_normalPool`；
- strict 关闭时 `blocked` 为空，池恢复完整；
- strict 开启且 `IncompleteDice` 非空时才过滤并打印日志。

## 验证

- 构建：0 warning / 0 error。
- RegistryTests：79/79，`types=173 configs=173 enabled=173 incomplete=0`。
- ConfigTests：43/43。
- `lang/en.json` JSON 解析通过。

## 补充修复：CardChoice 重抽提示矛盾

`OpenCardChoice` 改为返回 `bool`（本次是否成功生成新候选）：

- 重抽成功：扣次数、重置计时器、返回 `true`，`!rtd` 回复“已重抽”；
- 重抽失败：保留原候选、不扣次数、内部提示“没有新的候选”，`!rtd` 不再回复“已重抽”；
- 普通重开：返回 `false`，回复“已重新打开”。

这修掉了原先“失败重抽仍回复已重抽”的提示矛盾。


未验证（必须游戏内）：

- EchoMark 连续标记/死亡/断线时旧计时器不误触发；
- CardChoice 候选耗尽时重抽提示且不扣次数；
- strict 开/关/重载后的实际抽取池；
- 伤害钩子顺序（GPT 明确说证据不足，不能宣称已通过）。

## 当前状态

173 Dice；InfoHole 默认软禁用；CardChoice/CounterBeat/EchoMark 已实现；构建/测试通过；**未部署**。
