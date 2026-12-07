# RTD 三选一：可点击卡片技术交接

> 对象：负责 RollTheDice（CSS/C#）的窗口  
> 目标：每回合开始，屏幕中间出现 3 张卡片，鼠标直接点击选择，不输入数字/命令  
> 结论：**不要接框架的 VScript HUD；用 CounterStrikeSharp 原生的 `CCSCustomHudLayout`。**  
> 代价：必须额外提供一个客户端 Panorama 布局 addon。纯 CSS 插件无法单独画出鼠标可点的卡片。

---

## 0. 一句话结论

- 现有 `RollTheDice.CardChoice.cs` 的抽取、重抽、保底、超时、结算逻辑都可以保留。
- 只替换“展示 + 输入”这一层：把 `CenterHtmlMenu`（数字键）换成 `custom_hud_layout`（鼠标点击）。
- 框架的 `hud_core.vjs` 不能给 RTD 用：它是 VScript，RTD 是 C#；而且框架 HUD 的文本/class 是全局的，多人会串。
- CSS 1.0.380 已经带 `CCSCustomHudLayout` / `SetDialogVariableStringForPlayer` / `SetHasClassForPlayer` / `SetInputCaptureEnabled` / `OnCustomHudClicked`，这才是 RTD 该走的路。
- 这条路目前是“API 齐、原理通、未在 RTD 实机验证”。第一步必须先做最小 PoC，不要直接改 `CardChoice`。

---

## 1. 现状：RTD 已经有 3 选 1，只是输入方式不对

`RollTheDice/RollTheDice.CardChoice.cs` 已经实现：

- 每回合为每个活着的真人生成一组不重复候选（默认 3 个）。
- 先抽稀有度档，再在同档抽候选；最终获得概率仍按 `tier_weights`。
- 已持有 dice 优先排除；不足时用同档已持有补位。
- 每回合免费重抽（`reroll_per_round`）。
- 保底（`pity_epic` / `pity_legendary`）。
- 超时随机选一张。
- 死亡、断线、回合结束清理。
- `!rtd` 重开/重抽。

现在卡在最后一步：`CenterHtmlMenu` 只能用数字键选，不能鼠标点。

关键代码位置：

| 位置 | 作用 |
|---|---|
| `OpenCardChoice()` | 生成候选 + 打开菜单 |
| `ResolveCardChoice()` | 结算选择（index < 0 = 超时随机） |
| `CancelCardChoice()` | 死亡/断线取消 |
| `ClearCardChoices()` | 回合结束/换图/卸载清理 |
| `StartCardChoiceForRound()` | 回合开始延迟 1 秒弹卡 |
| `HandleCardChoiceCommand()` | `!rtd` 重开/重抽 |

---

## 2. 为什么不能直接用框架的 VScript HUD

### 2.1 运行时不同

| | 框架 HUD | RTD |
|---|---|---|
| 语言 | VScript (`cs_script/point_script`) | C# / CounterStrikeSharp |
| 产物 | `dist/hud_core.vjs` 拼进 addon | `RollTheDice.dll` |
| 入口 | 地图里的 `point_script` + `custom_hud_layout` | CSS 插件 |
| 运行环境 | listen server 的 addon | CSS 插件宿主 |

`hudOpen` / `hudOnClick` / `hudText` 都是 `hud_core.vjs` 里的函数，RTD 的 C# 进程里没有这些符号，不能直接调用。

### 2.2 框架 HUD 的数据模型是“全局”的

看 `cs2-npc-framework/src/hud/api.js`：

- `hudText(layout, field, value)` → `SetDialogVariableString(labelId, field, text)`，**没有 player 参数**。
- `hudClass(layout, panel, class, on)` → `SetHasClass(...)`，**对所有玩家**。
- `hudOpen(layout, slot, panel)` 为了兼容，先 `SetHasClass(panelId, hiddenClass, false)` **全局放出面板**，再设 per-player。
- 只有 `hudVisibleForPlayer` 是纯 per-player 显隐。

注意：引擎本身有 `SetDialogVariableStringForPlayer` / `SetHasClassForPlayer`；框架只是没在 `hudText` / `hudClass` 里用。即使以后给框架加 per-player 文本，RTD 仍然不能直接调用 VScript，运行时不同这一点不变。

结果：

- 每个玩家的 3 张候选不同，但文本只能显示同一份。
- A 打开/B 打开会互相影响；A 关闭时全局 class 可能把 B 也关掉。
- `docs/MODULE_CONTRACT.md` 明确写了：多人同时打开菜单不受支持；MP-01~05 还没过。

框架 HUD 的点击链路本身是通的（`basic-hud` 的 A/B 按钮实机验证过），但它只到**单客户端 L2**，不是多人服务器 UI。

### 2.3 Dedicated Server 根本不跑 VScript

框架 README / `docs/LIMITATIONS.md` 写得很清楚：

> CS2 Dedicated Server + `customgamemode`：VScript 完全不执行。

RTD 很可能跑在 dedicated（或至少不能假设只跑 listen）。即使做一个 CSS↔VScript 的桥，VScript 侧在 dedicated 不执行，整条路也没有意义。

### 2.4 所以不要做“混合桥”

有人可能会想：CSS 里发命令给 VScript，VScript 画卡片，点击再发命令回 CSS。不要做：

- 没有官方 IPC。
- `RunScriptInput` / `OnScriptInput` 不触发。
- 跨 Instance 只剩实体属性 / `SetSaveData` / `ConnectOutput`，CSS 侧没有稳定读写口。
- 多一层桥就多一层不同步、重连、换图、热重载问题。

---

## 3. 正确路线：CSS 原生 `custom_hud_layout`

### 3.1 它是什么

`custom_hud_layout` 是 CS2 引擎自带的实体：客户端加载一个 Panorama 布局（`.vxml_c` + `.vcss_c`），服务器通过实体状态控制它。框架的 HUD 底层也是它，只是框架用 VScript 包了一层；CSS 1.0.374+ 直接在 C# 里暴露了同一套能力。

数据流：

```text
服务器 C#                                    客户端 Panorama
  custom_hud_layout 实体  ───────────────►  panorama/layout/custom_game/rtd_cards.vxml_c
  SetDialogVariableStringForPlayer(...)  ─►  {s:name0} / {s:tier0} / {s:desc0}
  SetHasClassForPlayer(...)              ─►  .Hidden / .TierEpic / ...
  SetInputCaptureEnabled(player, true)   ─►  鼠标光标 + 可点击
                                          ◄──  Button id="rtd_card_0"
  Listeners.OnCustomHudClicked(player, layout, buttonId)
```

### 3.2 服务器只能做三件事

布局是客户端固定的，服务器不能动态创建/删除 panel，只能：

1. **改文本**：`SetDialogVariableStringForPlayer(player, panelId, varName, value)`
2. **改 class**：`SetHasClassForPlayer(player, panelId, className, on)`
3. **抓鼠标**：`SetInputCaptureEnabled(player, true/false)`

所以 3 张卡必须是布局里**预先写死的 3 个 slot**，用 class 控制显示/隐藏、稀有度颜色、hover。

### 3.3 点击

```csharp
RegisterListener<Listeners.OnCustomHudClicked>((player, layout, buttonId) =>
{
    // layout 是 CCSCustomHudLayout；buttonId 是按钮的 id
});
```

事件是全局的：所有 `custom_hud_layout` 的点击都会进来。必须用 `layout.Handle == _hud.Handle` 过滤，否则会误处理别的插件/地图的 HUD。

### 3.4 API 版本

- RTD 的 `RollTheDice.csproj` 引用 `CounterStrikeSharp.API` **1.0.380**。
- 已确认 1.0.380 的包里包含：
  - `CCSCustomHudLayout`
  - `CCSCustomHudLayoutExtensions.SetDialogVariableStringForPlayer`
  - `SetHasClassForPlayer`
  - `SetInputCaptureEnabled`
- 当前宿主是 1.0.381，兼容。
- 不要降到 1.0.374 以下。

### 3.5 创建实体

```csharp
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Extensions;
using CounterStrikeSharp.API.Modules.Utils;

CCSCustomHudLayout? hud =
    Utilities.CreateEntityByName<CCSCustomHudLayout>("custom_hud_layout");

if (hud == null)
{
    // 记录日志，回退 CenterHtmlMenu
    return false;
}

using CEntityKeyValues kv = new();
kv.SetString("layout", "panorama/layout/custom_game/rtd_cards.vxml");
kv.SetString("targetname", "rtd_card_hud");
hud.DispatchSpawn(kv);

if (!hud.IsValid)
{
    return false;
}
```

要点：

- 地图里**不需要**预置 `custom_hud_layout`；CSS 可以运行时创建。这一点必须先做 PoC 验证。
- `layout` 用地图 keyvalue 的写法（`.vxml`）。如果客户端找不到，再试 `.vxml_c`；以实机为准。
- 换图后实体没了，`OnMapStart` 重新创建。
- 热重载/重复创建时，先按 `targetname` 找旧的并 `Remove()`，避免两个实体抢点击。
- 实体无效就回退，不要假设 `CreateEntityByName` 一定成功。

### 3.6 关键未知：per-player 状态是否真的隔离

CSS API 提供了 `SetDialogVariableStringForPlayer` / `SetHasClassForPlayer`，接口设计上就是给每个玩家独立状态用的。但**框架 HUD 的作者在 VScript 侧实测过**：

> `SetHasClassForPlayer(..., false)` 单独覆盖全局 `Hidden` 不够可靠，所以 `hudOpen` 才先设全局 class，再设 per-player。

这说明“API 存在”不等于“per-player 覆盖一定按预期工作”。RTD 的 3 张卡每个玩家内容都不同，这是整条路的**生死点**，PoC 必须用两个客户端验证：

- A/B 同时打开，文本是否各自独立，不会互相覆盖。
- A 关闭，B 是否仍然可见、可点。
- A 的稀有度 class 是否影响 B。

如果 per-player 文本正常，但 per-player 显隐不稳定，**Plan B**：

1. 每个玩家（或每个 slot）创建一个 `custom_hud_layout` 实体。
2. 每个实体只服务一个玩家，文本/class 用全局 `Set...` 即可，不用 per-player 覆盖。
3. 用 `Listeners.CheckTransmit` 只把该实体发给对应玩家（`CCheckTransmitInfoList` 的 `TransmitEntities.Add/Remove`）。
4. 点击回调里按 `layout.Handle` 找到玩家，释放/隐藏只针对该实体。

Plan B 更重（实体数量、换图/断线清理、可见性过滤），但隔离彻底。  
如果 Plan B 也不成立，就不要做鼠标卡片，保留 `CenterHtmlMenu`。

---

## 4. 集成到 RTD 的设计

### 4.1 保留 CardChoice 逻辑，新增 CardHud 适配层

建议新增 `RollTheDice/RollTheDice.CardHud.cs`，只做“展示/输入”，不碰抽取和结算。

```csharp
private sealed class CardView
{
    public required string Name { get; init; }
    public required string TierLabel { get; init; }
    public required string TierClass { get; init; }
    public required string Description { get; init; }
}
```

`CardHud` 对外只需要：

```csharp
bool Ensure();
void Show(CCSPlayerController player, IReadOnlyList<CardView> cards, string title, string hint);
void Hide(CCSPlayerController player);
void HideAll();
void Dispose();
bool IsOurLayout(CCSCustomHudLayout layout);
```

### 4.2 配置

在 `CardChoiceConfig` 增加：

```csharp
[JsonPropertyName("ui_mode")]
public string UiMode { get; set; } = "center_html";   // center_html | panorama

[JsonPropertyName("panorama_layout")]
public string PanoramaLayout { get; set; } =
    "panorama/layout/custom_game/rtd_cards.vxml";
```

默认保持 `center_html`，这样旧服务器不受影响。`panorama` 模式：

- `candidate_count` 强制 3（或至少 clamp 到 3），因为布局只有 3 个 slot。
- 启动时打印一条日志：`card_ui=panorama layout=...`，方便排查“为什么看不到”。
- `!rtd_health` 增加 `card_ui` 和 `hud=attached|missing`。

### 4.3 生命周期

| 时机 | 动作 |
|---|---|
| `Load` / `RegisterEventHandlers` | 注册 `OnCustomHudClicked` |
| `OnMapStart` | `_cardHud.Ensure()`；失败则本图回退 `CenterHtmlMenu` |
| `OnMapEnd` | `ClearCardChoices(true)` 后 `_cardHud.Dispose()` |
| `Unload` | `ClearCardChoices(true)` + `Dispose()` + 注销 listener |
| `StartCardChoiceForRound` | 不变；1 秒后 `OpenCardChoice` |
| `OpenCardChoice` | 生成候选；`panorama` 模式调 `Show`，否则原菜单 |
| `ResolveCardChoice` | 开头 `Hide(player)`；后面逻辑不变 |
| `CancelCardChoice` | `Hide(player)` |
| `ClearCardChoices` | 对每个 steamId 找到 player 并 `Hide` |
| `OnPlayerDeath` / `OnPlayerDisconnect` | 已有 `CancelCardChoice`，会走到 `Hide` |
| `OnRoundEnd` | 已有 `ClearCardChoices`，会走到 `Hide` |

### 4.4 渲染（每个玩家独立）

不要写全局 `SetDialogVariableString` / `SetHasClass`。只写 ForPlayer：

```csharp
public void Show(CCSPlayerController player, IReadOnlyList<CardView> cards,
                 string title, string hint)
{
    if (_hud is not { IsValid: true } || player == null || !player.IsValid) return;

    _hud.SetDialogVariableStringForPlayer(player, "rtd_cards_title", "title", title);
    _hud.SetDialogVariableStringForPlayer(player, "rtd_cards_hint", "hint", hint);

    for (int i = 0; i < 3; i++)
    {
        string card = "rtd_card_" + i;
        bool used = i < cards.Count;

        _hud.SetHasClassForPlayer(player, card, "Hidden", !used);
        if (!used) continue;

        CardView view = cards[i];
        _hud.SetDialogVariableStringForPlayer(player, card + "_name", "name" + i, view.Name);
        _hud.SetDialogVariableStringForPlayer(player, card + "_tier", "tier" + i, view.TierLabel);
        _hud.SetDialogVariableStringForPlayer(player, card + "_desc", "desc" + i, view.Description);

        foreach (string tierClass in TierClasses)
        {
            _hud.SetHasClassForPlayer(player, card, tierClass, tierClass == view.TierClass);
        }
    }

    _hud.SetHasClassForPlayer(player, "rtd_cards_root", "Hidden", false);
    _hud.SetInputCaptureEnabled(player, true);
}
```

`TierClasses` 就是 `TierCommon/TierRare/TierEpic/TierLegendary/TierCombo` 五个固定 class；`TierClass` 由 `GetDiceTier(dice)` 映射。

关键点：

- 变量名必须每个 slot 唯一：`name0/name1/name2`、`tier0/...`、`desc0/...`。不要三个 Label 都写 `{s:name}`，否则可能共享同一个变量。
- `SetDialogVariableStringForPlayer` 的 `panelId` 是 **Label 自己的 id**，变量名是 `{s:...}` 里的名字。
- 文本是纯文本，不要传 `<font>` / `<br>` / HTML；Panorama 不按中心 HTML 解析。
- 稀有度 class 是固定集合，先全部设 false，再设当前 true，避免 class 叠加。
- 不要每次 Show 创建/删除 panel；固定 3 个 slot。

### 4.5 隐藏（每个关闭路径都要走）

```csharp
public void Hide(CCSPlayerController player)
{
    if (_hud is not { IsValid: true } || player == null || !player.IsValid) return;

    _hud.SetInputCaptureEnabled(player, false);
    _hud.SetHasClassForPlayer(player, "rtd_cards_root", "Hidden", true);
}
```

顺序不重要，但两件事都必须做：

1. 释放鼠标捕获。
2. 把根 panel 隐藏。

漏掉 1 会让玩家一直有光标/不能瞄准；漏掉 2 会让卡片留在屏幕上。

### 4.6 点击

```csharp
private void OnCustomHudClicked(CCSPlayerController player,
                                CCSCustomHudLayout layout,
                                string buttonId)
{
    if (!_cardHud.IsOurLayout(layout)) return;
    if (player == null || !player.IsValid || player.IsBot || player.IsHLTV) return;
    if (!buttonId.StartsWith("rtd_card_", StringComparison.Ordinal)) return;
    if (!int.TryParse(buttonId.AsSpan("rtd_card_".Length), out int index)) return;
    if (index < 0 || index >= 3) return;

    _cardHud.Hide(player);
    ResolveCardChoice(player.SteamID, index, timedOut: false);
}
```

`ResolveCardChoice` 自己还会校验：

- `_cardChoices` 里有没有这个 SteamID。
- 是否已 `Resolved`。
- `RoundSerial` 是否还是当前回合。
- `_isDuringRound` / `CardChoiceEnabled`。
- 玩家是否还活着、是否还有 dice 名额。
- index 是否在候选范围内。

这些校验保留，不要只信点击回调。

### 4.7 超时、重抽、死亡、断线、换图

- **超时**：现有 `state.Timeout` 调 `ResolveCardChoice(steamId, -1, timedOut: true)`；在 `ResolveCardChoice` 开头 `Hide`，所以超时也会释放鼠标。
- **重抽**：`OpenCardChoice(player, reroll: true)` 重新生成候选后 `Show`，直接覆盖文本；不需要关面板再开。
- **死亡**：已有 `CancelCardChoice`；`Hide`。
- **断线**：已有 `CancelCardChoice`；如果 player 已经无效，`Hide` 里 `IsValid` 会跳过。此时槽位状态可能残留，见下面的“槽位复用”。
- **回合结束**：已有 `ClearCardChoices(true)`；对每个仍在线的玩家 `Hide`。
- **换图**：`OnMapEnd` 清 session + `Dispose`；`OnMapStart` 重建。旧实体句柄必须丢弃。
- **热重载**：`Unload` 里先 `HideAll` + `Dispose` + 注销 listener；否则旧 listener 可能还在。

### 4.8 槽位复用（必须处理）

`custom_hud_layout` 的 per-player 状态是按 **player slot** 存的，不是按 SteamID。新玩家接管同一个 slot 时，可能继承上一个玩家的：

- `InputCaptureEnabled`
- `DialogVariableStrings`
- `HasClasses`

最低限度：

- 玩家断线/死亡时，能拿到 controller 就 `Hide`。
- 新玩家进入/出生时，对该 slot 做一次 `SetInputCaptureEnabled(player, false)` + 根 panel `Hidden=true`。
- 不要依赖“没调用 Show 就是隐藏”；布局可能继承了上一个 slot 的状态。

---

## 5. 布局文件

### 5.1 XML 骨架

固定 3 个 slot，Button 的 `id` 就是点击回调里的 `buttonId`：

```xml
<root>
  <styles>
    <include src="file://{resources}/styles/custom_game/rtd_cards.css" />
  </styles>

  <Panel class="Root">
    <Panel id="rtd_cards_root" class="CardsRoot Hidden">
      <Label id="rtd_cards_title" class="Title" text="{s:title}" />

      <Panel class="CardRow">
        <Button id="rtd_card_0" class="Card TierCommon">
          <Label id="rtd_card_0_name" class="CardName" text="{s:name0}" />
          <Label id="rtd_card_0_tier" class="CardTier" text="{s:tier0}" />
          <Label id="rtd_card_0_desc" class="CardDesc" text="{s:desc0}" />
        </Button>

        <Button id="rtd_card_1" class="Card TierCommon">
          <Label id="rtd_card_1_name" class="CardName" text="{s:name1}" />
          <Label id="rtd_card_1_tier" class="CardTier" text="{s:tier1}" />
          <Label id="rtd_card_1_desc" class="CardDesc" text="{s:desc1}" />
        </Button>

        <Button id="rtd_card_2" class="Card TierCommon">
          <Label id="rtd_card_2_name" class="CardName" text="{s:name2}" />
          <Label id="rtd_card_2_tier" class="CardTier" text="{s:tier2}" />
          <Label id="rtd_card_2_desc" class="CardDesc" text="{s:desc2}" />
        </Button>
      </Panel>

      <Label id="rtd_cards_hint" class="Hint" text="{s:hint}" />
    </Panel>
  </Panel>
</root>
```

规则：

- 真正的根 `<root>` 不要带 `id`；给子 Panel `rtd_cards_root` 加 id。
- 每个带 `{s:...}` 的 Label 必须有自己的 id。
- 变量名每个 slot 唯一。
- 不要动态生成 Panel；3 个 slot 写死。
- `Button` 是点击目标；点击回调里的 `buttonId` 就是它的 id。

### 5.2 CSS 骨架

```css
.Hidden {
    opacity: 0;
    hittest: false;
}

.CardsRoot {
    /* custom_hud 根容器没有可用宽高，水平/垂直居中不可靠；
       先用固定坐标，按 16:9 实机调。 */
    position: 300px 220px 0px;
    flow-children: down;
    width: 960px;
    padding: 20px;
    background-color: #000000cc;
    border: 1px solid #ffffff22;
}

.CardRow {
    flow-children: right;
}

.Card {
    width: 290px;
    height: 380px;
    margin: 0px 10px;
    padding: 16px;
    background-color: #111827ee;
    border: 2px solid #445566;
}

.Card:hover {
    border: 2px solid #ffffff;
}

.TierCommon    { border-color: #8899aa; }
.TierRare      { border-color: #4caf50; }
.TierEpic      { border-color: #b06cff; }
.TierLegendary { border-color: #ffcc33; }
.TierCombo     { border-color: #d9534f; }

.Title { font-size: 24px; color: #ffffff; }
.CardName { font-size: 22px; color: #ffffff; }
.CardTier { font-size: 14px; color: #b0b8c8; }
.CardDesc { font-size: 15px; color: #d0d8e8; }
.Hint { font-size: 14px; color: #8899aa; margin-top: 8px; }
```

注意：

- 不要用 `display: none`；Panorama 会丢。用 `opacity: 0`。
- `hittest: false` 用来避免隐藏卡片仍然吃点击；如果当前 Panorama 版本不认，删掉它，靠“关闭时释放 input capture”保证不误触。
- `horizontal-align` / `vertical-align` 在 custom_hud 根容器上不可靠；先用固定坐标调。3 张卡在 16:9 下大约占 960px 宽。
- 如果要做“屏幕正中”，先测 `position: 50% 50% 0px` 和负 margin；不成立就用固定坐标 + 分辨率适配。
- 记分板/购买菜单出现时可以隐藏：`.HUD_SCOREBOARD_VISIBLE .CardsRoot { opacity: 0; }`（框架 basic-hud 的 CSS 有例子）。

### 5.3 编译与打包

布局源文件必须是 `.vxml`，样式是 `.css`；编译成 `.vxml_c` / `.vcss_c`：

```powershell
& "$Cs2\game\bin\win64\resourcecompiler.exe" `
    -i "<addon>\panorama\layout\custom_game\rtd_cards.vxml" `
    -game "$Cs2\game\csgo" -nop4
```

打包规则：

- addon 的 `publish_rules.txt` 要 `include panorama`。
- addon 根目录的 `gameinfo.gi` 的 `AddonConfig.VpkDirectories` 要 include `panorama`。
- 只把 `.vxml` / `.css` 放进去不编译，客户端会报找不到 `.vxml_c`。
- 可参考 `cs2-npc-framework/examples/basic-hud/build.ps1` 的编译/打包流程。

### 5.4 挂载与分发（这是最大的硬成本）

`custom_hud_layout` 的布局是**客户端资源**。服务器只发状态，不发 XML。客户端没有这个 addon，就什么都不显示，而且服务器端不会报错。

可选路径：

1. **Dedicated 服务器 + MAM**：`mm_extra_addons "<ui_addon_id>"`，客户端加入时下载。需要 `-dedicated`；listen server 的 MAM 不生效。
2. **Listen server 主机订阅/junction**：主机订阅 UI addon（或 junction 到 `steamapps\workshop\content\730\<id>`），让 addon 在所有地图都挂载；客户端加入时下载。
3. **并进一个已经在所有目标服务器挂载的公开 addon**（例如 `Aknpa_packs`）：不用新 item，但耦合，且要重新上传/确认 `panorama` 打包规则。不要把 `scripts/weapons.vdata_c` 带进去。
4. **只有 Friends Only 好友服**：UI addon 可以 Friends Only；公开服不要假设陌生人能下载 Friends Only 工坊内容。要么 Public/Unlisted，要么并进已公开 addon。这是产品决策，不是代码能绕过的。

如果这四条都做不到，就不要做鼠标卡片；保留 `CenterHtmlMenu` 数字键。

---

## 6. 与现有 `CardChoice` 的具体改动点

### 6.1 `OpenCardChoice`

现在：

```csharp
MenuManager.CloseActiveMenu(player);
CenterHtmlMenu menu = new CenterHtmlMenu(title);
...
MenuManager.OpenCenterHtmlMenu(this, player, menu);
```

改成：

```csharp
if (CardConfig.UiMode == "panorama" && _cardHud.Ensure())
{
    List<CardView> views = BuildCardViews(state.Candidates, player);
    string hint = CardConfig.RerollsLeft...; // 按现有文案拼
    _cardHud.Show(player, views, title, hint);
}
else
{
    MenuManager.CloseActiveMenu(player);
    CenterHtmlMenu menu = new CenterHtmlMenu(title);
    ...
    MenuManager.OpenCenterHtmlMenu(this, player, menu);
}
```

注意：

- 只有 `center_html` 分支才 `CloseActiveMenu`；`panorama` 分支不要误关玩家别的菜单。
- `Show` 之前确保 `state.ExpiresAt` 已设置；标题里的秒数用现有 `remaining` 计算。
- `Show` 失败要回退菜单，不要静默什么都不显示。

### 6.2 `ResolveCardChoice`

开头加：

```csharp
CCSPlayerController? player = Utilities.GetPlayerFromSteamId(steamId);
if (player != null && player.IsValid)
{
    _cardHud.Hide(player);
}
```

然后再做原有的 `state.Resolved` / round / alive / candidate 校验。

不要在 `Hide` 之前 return；否则鼠标捕获可能留在玩家身上。

### 6.3 `CancelCardChoice` / `ClearCardChoices`

同样在拿到 player 后 `_cardHud.Hide(player)`。

`ClearCardChoices` 里如果 player 已经无效（断线），跳过 `Hide` 是正常的；新玩家进同一 slot 时再 reset。

### 6.4 事件注册

在 RTD 的 `RegisterEventHandlers()` / `DeregisterEventHandlers()` 里加：

```csharp
RegisterListener<Listeners.OnCustomHudClicked>(OnCustomHudClicked);
...
RemoveListener<Listeners.OnCustomHudClicked>(OnCustomHudClicked);
```

不要在 `Load` 里注册两次；热重载会重复。

### 6.5 `OnMapStart` / `OnMapEnd`

`OnMapStart`：

```csharp
_cardHud.Ensure();
```

`OnMapEnd`：

```csharp
ClearCardChoices(closeMenus: true);
_cardHud.Dispose();
```

`Dispose` 里 `Remove()` 实体并置空句柄。换图后不要复用旧句柄。

---

## 7. 最小 PoC（先做这个，不要直接上 3 卡）

目标：证明 **CSS 运行时创建 `custom_hud_layout` + 点击回 C#** 这条链能跑。

1. 做一个最小 addon：`rtd_poc.vxml`，只有一个 `Button id="poc_btn"` 和一个 Label。
2. CSS 插件里 `Utilities.CreateEntityByName<CCSCustomHudLayout>("custom_hud_layout")`，设 `layout`，`DispatchSpawn`。
3. 对一个玩家 `SetHasClassForPlayer(..., "Hidden", false)` + `SetInputCaptureEnabled(player, true)`。
4. 点击按钮，确认 `OnCustomHudClicked` 收到 `buttonId="poc_btn"`，并且 `layout.Handle` 是刚创建的实体。
5. 关闭：`SetInputCaptureEnabled(player, false)` + `Hidden=true`，确认鼠标还给游戏。

PoC 通过后再接 `CardHud`。如果 PoC 失败，先查：

| 现象 | 先查 |
|---|---|
| 完全不显示 | addon 是否挂载；`.vxml_c` 是否编译；`layout` 路径是否对；客户端是否有文件 |
| 显示了但点不到 | `SetInputCaptureEnabled` 是否为 true；Button 是否有 `id`；是否 `hittest: false` 把它关了 |
| 点击回调不触发 | listener 是否注册；`layout.Handle` 是否过滤错；按钮 id 是否为空 |
| 一个人点，所有人有反应 | 是否误用了全局 `SetDialogVariableString` / `SetHasClass` |
| 关闭后还有光标 | 是否漏了 `SetInputCaptureEnabled(false)`；是否有别的 layout 还在 capture |

---

## 8. 验收清单

### 8.1 单人

- [ ] 3 张卡片同时出现，名称/稀有度/描述正确。
- [ ] 点第 1/2/3 张，分别结算对应 index。
- [ ] 点击后卡片消失、鼠标释放、能正常移动/开枪。
- [ ] 超时随机选一张，卡片消失、鼠标释放。
- [ ] `!rtd` 重开：卡片重新出现，文本不串。
- [ ] 重抽：3 张换成新候选，稀有度 class 不叠加。

### 8.2 双人（重点）

- [ ] A、B 同时打开，各自看到自己的 3 张卡，文本不同。
- [ ] A 点击，只结算 A；B 的面板不受影响。
- [ ] A 关闭/超时，B 仍然可见、可点。
- [ ] A 断线，B 不受影响。
- [ ] A 死亡，A 的卡片关闭，B 不受影响。

### 8.3 生命周期

- [ ] 回合结束：所有人的卡片关闭，鼠标释放。
- [ ] 换图：旧实体消失，新图重新创建；没有重复实体。
- [ ] 插件热重载：listener 不重复；旧 HUD 不残留。
- [ ] 玩家死亡/断线：`CancelCardChoice` 走到 `Hide`。
- [ ] 新玩家接管旧 slot：不会继承旧玩家的光标/文本/class。

### 8.4 环境

- [ ] 16:9 和 4:3 下卡片都在屏幕内。
- [ ] 记分板/购买菜单打开时卡片不挡。
- [ ] 没有 UI addon 时：`panorama` 模式不崩，能回退/明确日志。
- [ ] 10 个玩家同时选，服务器无明显卡顿；标题倒计时不要每 tick 写 netvar。

---

## 9. 风险与决策

### 9.1 风险

- `custom_hud_layout` 是 Valve **experimental** 功能，CS2 更新可能改 API/行为。
- CSS 的 `CCSCustomHudLayout` 封装是 1.0.374+；RTD 已引用 1.0.380，但升级 CSS 时要回归。
- 布局 addon 的分发是最大风险：没有 addon 就没有 UI，而且服务器端无报错。
- per-player 状态按 slot 存，断线/换人可能继承输入捕获。
- `SetInputCaptureEnabled` 可能影响移动/射击；必须在实机确认，必要时只在 freeze time 弹卡或加出生保护。
- `Hidden` 用 `opacity: 0` 时，隐藏面板是否还吃点击取决于 `hittest`；要实测。

### 9.2 决策建议

| 条件 | 建议 |
|---|---|
| 服务器是 dedicated，能上 MAM + UI addon | 做 `panorama` 模式，默认关，验收后开 |
| 服务器是 listen，主机能长期挂 UI addon | 可做，先 PoC |
| 服务器公开，但不想发 Public/Unlisted addon | 不要做鼠标卡片，保留 `CenterHtmlMenu` |
| 只想快速改善观感 | 保留数字键，优化 `CenterHtmlMenu` 的标题/颜色/排序 |
| 想用现成可点击菜单 | 评估 PanoramaMenuManagerCS2 / cs2-ui-kit，但会引入第三个插件/addon，且和你现有的 MenuManagerCore 可能冲突；不要盲装同名核心 |

### 9.3 不要做的事

- 不要把框架的 `hud_core.vjs` 拼进 RTD 的 dll（语言/运行时都不同）。
- 不要写 CSS↔VScript 的命令桥。
- 不要用全局 `SetDialogVariableString` / `SetHasClass` 渲染玩家各自的卡片。
- 不要每次 Show 创建/删除 panel；固定 3 个 slot。
- 不要在 `panorama` 模式里继续调 `MenuManager.CloseActiveMenu` 而不判断，可能误关别的菜单。
- 不要把 `.vxml` 原文件当客户端资源；必须编译 `.vxml_c` 并打进 addon。

---

## 10. 建议的落地顺序

1. **PoC**：最小布局 + CSS 创建实体 + 单按钮点击（第 7 节）。
2. **CardHud 适配层**：`Ensure/Show/Hide/Dispose`，先只接单人。
3. **接 `OpenCardChoice` / `ResolveCardChoice` / `Cancel` / `Clear`**，保留 `CenterHtmlMenu` 回退。
4. **双人测试**：重点验证 per-player 文本、A 关闭不影响 B、slot 复用。
5. **生命周期**：超时、重抽、死亡、断线、回合结束、换图、热重载。
6. **分发**：确定 UI addon 的挂载方式和可见性；在目标服务器实测客户端能看到。
7. **默认关闭**：`ui_mode=center_html` 保持不变；`panorama` 验收通过后再改默认。

---

## 11. 参考

- `RollTheDice/RollTheDice.CardChoice.cs`（现有三选一逻辑）
- `RollTheDice/CardChoiceConfig.cs`（配置）
- `RollTheDice/RollTheDice.cs`（事件注册、OnMapStart/OnMapEnd、死亡/断线）
- `cs2-npc-framework/docs/HUD.md`（Panorama 布局限制、编译、三条件）
- `cs2-npc-framework/examples/basic-hud/`（可参考的布局/编译/打包）
- `cs2-npc-framework/src/hud/api.js`（框架 HUD 的全局限制，作为反例）
- CounterStrikeSharp `CCSCustomHudLayout` / `CCSCustomHudLayoutExtensions`（1.0.380+）
