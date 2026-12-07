# CardChoice 可点击卡片（PanoramaManager）

日期：2026-12-07
状态：`CLIENT VALIDATED · WORKSHOP PUBLIC · CAPABILITY GATING IMPLEMENTED`

## 结论

- **CS2 没有不依赖客户端 addon 的可点击 UI**。`CenterHtmlMenu` / CSS `Menu` 都是键盘菜单，原生购买菜单/无线电/雷达没有通用注入接口。
- `CCSCustomHudLayout`（`custom_hud_layout` 实体）是唯一可点击路径，但布局文件必须在客户端 addon 里。
- 服务端**无法查询玩家是否订阅工坊**，也无法从 `PanelHandle.Open` 的返回值判断客户端是否真的渲染了布局。
- 唯一可靠的“客户端已加载 UI”证据是**玩家点击了卡片**（`OnCustomHudClicked`）。

## 集成

### 依赖

`RollTheDice.csproj`：

```xml
<PackageReference Include="PanoramaManager" Version="0.4.5" />
```

`PanoramaManager.dll` 必须复制到插件目录：

```text
$css\plugins\RollTheDice\PanoramaManager.dll
```

### 插件侧

- `RollTheDice.Load`：`Panorama.Init(this)`。
- `RollTheDice.Unload`：`DisposeCardHud()` + `Panorama.Shutdown()`。
- `CardHud`：
  - `Panorama.Spawn("panorama/layout/custom_game/rtd_cards.vxml_c", contract)`；
  - `LayoutContract`：`RootPanelId = "rtd_cards_root"`、`RowCount = 3`、`CaptureInput = true`、`HideFromSpectators = true`、`SharedText = false`；
  - `Show`：`Open(player)` 后用 `SetVariableFor` 写 `row{i}_title` / `row{i}_sub`，用 `SetClassFor` 切 `hidden` 和 `Tier*`；
  - 点击来自 `PanelHandle.OnEvent` 的 `rtd_card_{i}_btn`（**不是** contract 的 `row{i}_btn`，避免被 `RowMap` 吞掉）。

### UI addon

路径：`ui-addon/`

- `panorama/layout/custom_game/rtd_cards.vxml` → `.vxml_c`
- `panorama/styles/custom_game/rtd_cards.css` → `.vcss_c`
- 布局遵守 PanoramaManager 默认变量：`menu_title` / `menu_subtitle` / `row{i}` / `row{i}_title` / `row{i}_sub` / `hidden`
- 按钮 id 使用 `rtd_card_{i}_btn`；点击作为 `PanelAction.Button` 交给插件解析。
- 根 panel 不能带 `id`；`hidden` 必须是 `visibility: collapse`，否则未使用的行会留下空位。
- 工坊 item：**3849987613**（Public）
- 工坊标题：`RollTheDice 可点击选卡 UI`

构建：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File "D:\Works\CS2\插件源文件\cs2-RollTheDice-main\ui-addon\build.ps1"
```

构建脚本会**先编译 CSS，再编译 vxml**；布局用 `s2r://panorama/styles/custom_game/rtd_cards.vcss_c` 引用样式。

### 分发

- dedicated：MAM `mm_client_extra_addons "3849987613"`（client-only；不要用 `mm_extra_addons` 挂 UI addon）。
  - MAM 1.5.4 曾停止发送 `mm_client_extra_addons`（issue #75），1.6.1 修复；当前 1.7.5。
  - MAM 只在 `-dedicated` 生效。
- listen server：订阅工坊 item 3849987613；本机测试可把 `.vxml_c`/`.vcss_c` 放进 `game\csgo\panorama\layout\custom_game` 与 `styles\custom_game`（Panel 直接启动即可，Steam 更新会覆盖）。

## 能力验证分流

服务端无法检测订阅，因此用“点击过卡片”作为能力证明：

| 状态 | 行为 |
|---|---|
| 未验证（`CardHudVerified=false`，`CardHudAttempted=false`） | 首次尝试三选一，8 秒；点击 → 验证并永久开启；超时 → 本回合随机，之后随机 |
| 已验证（`CardHudVerified=true`） | 每回合默认三选一 |
| 已关闭（`CardHudEnabled=false`） | 每回合随机发放 |
| 未验证且已尝试（`CardHudAttempted=true`） | 直接随机，不再弹空白 |

`PlayerConfig` 持久化字段：

```json
{
  "card_hud_verified": false,
  "card_hud_enabled": true,
  "card_hud_attempted": false
}
```

玩家命令：

```text
!rtd card                查看状态
!rtd card on             开启；重置尝试标记，下回合再试一次
!rtd card off            关闭，随机发放
!rtd card test           显示测试卡
!rtd cardhud             同 test
```

没有 UI 的玩家不会回退数字键菜单：`ui_mode=panorama` 下直接随机发放。

## 正式配置

```json
"card_choice": {
  "enabled": true,
  "ui_mode": "panorama",
  "candidate_count": 3,
  "choice_seconds": 15,
  "auto_open": true,
  "reopen_with_command": true,
  "same_tier_candidates": true,
  "exclude_held": true,
  "reroll_per_round": 1,
  "pity_epic": 8,
  "pity_legendary": 30
}
```

未验证玩家的尝试窗口固定为 `min(choice_seconds, 8)` 秒。

## 验证记录

- 客户端卡片显示：已验证（截图确认 3 行卡片、稀有度颜色）。
- 点击：验证通过（改为 `rtd_card_{i}_btn` 后，点击不再被 `RowMap` 吞掉）。
- 构建 0 warning / 0 error；Registry 79/79；Config 43/43。
- 待验证：MAM dedicated 自动下发、双人隔离、未验证玩家的随机降级。

## 已知限制

- 服务端不能知道玩家是否订阅；只能知道玩家是否点击过卡片。
- `PanoramaManager` README 标注 Linux tested；Windows listen/dedicated 已在本机验证显示与点击。
- 工坊 item 被 Steam 归类为“地图”上传类型，不影响 MAM 按 addon 内容挂载。
