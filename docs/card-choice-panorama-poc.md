# CardChoice 可点击卡片（PanoramaManager）

日期：2026-12-07
状态：`IMPLEMENTED · COMPILED · WORKSHOP PUBLIC · CLIENT VALIDATION PENDING`

## 结论

- **CS2 没有不依赖客户端 addon 的可点击 UI**。`CenterHtmlMenu` / CSS `Menu` 都是键盘菜单，原生购买菜单/无线电/雷达没有通用注入接口。
- `CCSCustomHudLayout`（`custom_hud_layout` 实体）是唯一可点击路径，但布局文件必须在客户端 addon 里。
- 自研的实体/传输/输入/清理层容易踩坑：布局路径必须是 `.vxml_c`、实体要每 tick 保证传输、回合开始会被批量删除、断线槽位会复用、输入捕获不释放会卡鼠标。
- 因此改用 **PanoramaManager 0.4.5**（MIT，`CounterStrikeSharp.API >= 1.0.374`）：它专门处理这些边界，且提供 `IsOpenFor` 作为"客户端没有布局"的可靠运行时信号。

## 集成

### 依赖

`RollTheDice.csproj`：

```xml
<PackageReference Include="PanoramaManager" Version="0.4.5" />
```

`PanoramaManager.dll` 必须复制到插件目录（CSS 每个插件只探测自己的目录）：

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
  - `Show` 返回 `false` 当 `IsOpenFor(player)` 为 false（客户端没有布局时 `Open` 会自行关闭），`OpenCardChoice` 随即回退 `CenterHtmlMenu`；
  - 点击来自 `PanelHandle.OnEvent` 的 `row{i}_btn`，转回 `ResolveCardChoice`。
- `NormalizeCardChoiceConfig`：`ui_mode == "panorama"` 时强制 `candidate_count = 3`（布局固定 3 行）。

### UI addon

路径：`ui-addon/`

- `panorama/layout/custom_game/rtd_cards.vxml` → `.vxml_c`
- `panorama/styles/custom_game/rtd_cards.css` → `.vcss_c`
- 布局遵守 PanoramaManager 默认约定：`menu_title` / `menu_subtitle` / `row{i}` / `row{i}_btn` / `row{i}_title` / `row{i}_sub` / `hidden`
- 根 panel 不能带 `id`（编译器拒绝）；`hidden` 必须是 `visibility: collapse`，否则未使用的行会留下空位。
- 工坊 item：**3849987613**（Public）
- 工坊标题：`RollTheDice 可点击选卡 UI`

构建：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File "D:\Works\CS2\插件源文件\cs2-RollTheDice-main\ui-addon\build.ps1"
```

### 分发

- dedicated：MAM `mm_client_extra_addons "3849987613"`（client-only；**不要**用 `mm_extra_addons` 挂 UI addon）。
  - MAM 1.5.4 曾停止发送 `mm_client_extra_addons`（issue #75），1.6.1 修复；当前 1.7.5。
  - MAM 只在 `-dedicated` 生效。
- listen server：玩家手动订阅工坊 item 3849987613，或 junction 到 `game\csgo\addons\rtd_card_ui`。
- 没有 addon 的玩家：`panorama` 模式会尝试打开，`PanelHandle.Open` 渲染失败后自动关闭，插件回退 `center_html`。不会卡鼠标、不会空白。

## 正式配置

`$css\configs\plugins\RollTheDice\RollTheDice.json`：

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

`panorama_layout` 字段保留但不再使用；`CardHud` 固定使用编译后的 `.vxml_c`。

## 验证步骤

1. 客户端订阅工坊 item 3849987613，确认 `steamapps\workshop\content\730\3849987613` 已下载。
2. 进服输入 `!rtd cardhud`：
   - 成功：看到 3 行可点击卡片；
   - 失败：聊天提示 `Panorama layout unavailable on this client`，说明客户端没有加载 addon。
3. 点击任意行：聊天出现 `cardhud click: 0/1/2`。
4. 关闭/超时后鼠标释放，能正常移动/开枪。
5. 正式三选一：`!rtd` 应显示同样的 3 行卡；点击后获得对应 dice。
6. 双人：A/B 同时打开，文本/显隐互不影响；A 关闭 B 仍在。
7. 没有 addon 的客户端：应回退到数字键 CenterHtml 菜单，不应出现空白/卡鼠标。

## 已知风险

- PanoramaManager README 标注 Linux tested、Windows untested；本项目是 Windows listen/dedicated。CSS 1.0.381 已加载无异常，但客户端渲染仍需真人验证。
- MAM client-only 下载在空服无法验证；需要真实客户端连接 dedicated 才能确认。
- 工坊 item 仍被 Steam 归类为"地图"（上传类型），不影响 MAM 按 addon 内容挂载，但订阅入口可能让玩家误以为是地图。
- `!rtd cardhud` 测试模式是全局开关；双人同时测试会互相覆盖，正式三选一不受影响。
