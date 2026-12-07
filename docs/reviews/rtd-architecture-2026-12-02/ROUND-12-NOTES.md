# 第十二轮记录：1 个 P1 修复

日期：2026-12-03
原始回复：`round-12-response.md`

## GPT 结论

- 发现 1 个 P1，无 P0。
- P1：`CounterBeat.Reset` 只遍历 `_players` 注销 `DamageReductionManager`。如果 `_players` 已空但 `_states` 仍有 SteamID，减伤 entry 会永久残留，下一回合继续生效。
- ScopedTimer、CardChoice、EchoMark 清理没有可确认的 P1。
- 修复后：构建、测试、验证 RoundEnd/Disconnect 无残留，然后停止修 bug，进入测试服验证。

## 修复

`CounterBeat.Reset` 改为以 `_states.Keys` 为准：

```csharp
public override void Reset()
{
    foreach (ulong steamId in _states.Keys)
        DamageReductionManager.UnregisterBySteamId(steamId, "CounterBeat");
    _states.Clear();
    base.Reset();
}
```

理由：`DamageReductionManager` 只在 `OnPlayerButtonsChanged` 中注册，而该玩家必然有 `_states` entry；`_players` 可能被外部/基类提前清空，不能作为唯一注销依据。

## 验证

- 构建：0 warning / 0 error。
- RegistryTests：79/79（`types=173 configs=173 enabled=173 incomplete=0`）。
- ConfigTests：43/43。

## 未验证

- RoundEnd 后 `DamageReductionManager` 是否真的无 CounterBeat 残留；
- Disconnect / 死亡 / 换图后同上；
- 下一回合不会继承旧减伤。

这些必须测试服实测。按 GPT 的结论，验证通过后停止修 bug，进入测试服验收。

## 累计修复（第十一 + 十二轮）

1. EchoMark 计时器版本保护。
2. CardChoice 重抽失败不扣次数、不回退已排除候选、提示不矛盾。
3. Registry strict 关闭后池恢复。
4. CounterBeat Reset 以 `_states` 注销减伤，避免残留。
