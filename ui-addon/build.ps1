# Build the RTD Clickable Cards UI addon.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File ui-addon/build.ps1
#
# Output: ui-addon/addon/ (panorama resources + addoninfo/gameinfo/publish_rules)

param(
    [string]$Cs2Root = "D:\Soft\Steam\steamapps\common\Counter-Strike Global Offensive"
)

$ErrorActionPreference = "Stop"

$ScriptDir = $PSScriptRoot
if (-not $ScriptDir) { throw "cannot resolve script directory" }

$PanoramaSrc = Join-Path $ScriptDir "panorama"
$AddonDir    = Join-Path $ScriptDir "addon"
$BuildName   = "rtd_cards_build"
$BuildRoot   = Join-Path $Cs2Root "content\csgo_addons\$BuildName"
$GameRoot    = Join-Path $Cs2Root "game\csgo_addons\$BuildName"
$Rc          = Join-Path $Cs2Root "game\bin\win64\resourcecompiler.exe"
$CsgoGame    = Join-Path $Cs2Root "game\csgo"

foreach ($required in @($PanoramaSrc, $Rc)) {
    if (-not (Test-Path $required)) { throw "missing: $required" }
}

# ---------- 1. compile panorama ----------
if (Test-Path $BuildRoot) { Remove-Item $BuildRoot -Recurse -Force }
New-Item -ItemType Directory -Force -Path $BuildRoot | Out-Null
Copy-Item $PanoramaSrc (Join-Path $BuildRoot "panorama") -Recurse -Force

$VxmlIn = Join-Path $BuildRoot "panorama\layout\custom_game\rtd_cards.vxml"
if (-not (Test-Path $VxmlIn)) { throw "missing: $VxmlIn" }

# Compile the stylesheet first: the layout references it as s2r://...vcss_c,
# which resourcecompiler cannot resolve unless the compiled css already exists.
$CssIn = Join-Path $BuildRoot "panorama\styles\custom_game\rtd_cards.css"
if (-not (Test-Path $CssIn)) { throw "missing: $CssIn" }
& $Rc -i $CssIn -game $CsgoGame -nop4 | Out-Null
if ($LASTEXITCODE -ne 0) { throw "resourcecompiler css failed: $LASTEXITCODE" }

& $Rc -i $VxmlIn -game $CsgoGame -nop4 | Out-Null
if ($LASTEXITCODE -ne 0) { throw "resourcecompiler failed: $LASTEXITCODE" }

$VxmlOut = Join-Path $GameRoot "panorama\layout\custom_game\rtd_cards.vxml_c"
$VcssOut = Join-Path $GameRoot "panorama\styles\custom_game\rtd_cards.vcss_c"
if (-not (Test-Path $VxmlOut)) { throw "panorama compile failed: $VxmlOut" }
if (-not (Test-Path $VcssOut)) { throw "panorama css compile failed: $VcssOut" }

# ---------- 2. stage addon ----------
if (Test-Path $AddonDir) { Remove-Item $AddonDir -Recurse -Force }
New-Item -ItemType Directory -Force -Path (Join-Path $AddonDir "panorama\layout\custom_game") | Out-Null
New-Item -ItemType Directory -Force -Path (Join-Path $AddonDir "panorama\styles\custom_game") | Out-Null
Copy-Item $VxmlOut (Join-Path $AddonDir "panorama\layout\custom_game\rtd_cards.vxml_c") -Force
Copy-Item $VcssOut (Join-Path $AddonDir "panorama\styles\custom_game\rtd_cards.vcss_c") -Force
Copy-Item $VxmlIn (Join-Path $AddonDir "panorama\layout\custom_game\rtd_cards.xml") -Force
Copy-Item (Join-Path $PanoramaSrc "styles\custom_game\rtd_cards.css") (Join-Path $AddonDir "panorama\styles\custom_game\rtd_cards.css") -Force

[IO.File]::WriteAllText(
    (Join-Path $AddonDir "addoninfo.txt"),
    "{`n    IsPlayable = false`n    IsTemplate = false`n    HideInTools = false`n}`n",
    (New-Object Text.UTF8Encoding($false))
)

[IO.File]::WriteAllText(
    (Join-Path $AddonDir "gameinfo.gi"),
    @'
"GameInfo"
{
	AddonConfig
	{
		"VpkDirectories"
		{
			"include"		"panorama"
			"include"		"addoninfo.txt"
		}
		"AllowAddonDownload"		"1"
	}
}
'@,
    (New-Object Text.UTF8Encoding($false))
)

[IO.File]::WriteAllText(
    (Join-Path $AddonDir "publish_rules.txt"),
    "`"include`" `"panorama`"`n`"include`" `"addoninfo.txt`"`n",
    (New-Object Text.UTF8Encoding($false))
)

# ---------- 3. clean build roots ----------
Remove-Item $BuildRoot -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item $GameRoot -Recurse -Force -ErrorAction SilentlyContinue

$Size = (Get-ChildItem $AddonDir -Recurse -File | Measure-Object Length -Sum).Sum
Write-Host "ok      $AddonDir"
Write-Host "bytes   $Size"
Get-ChildItem $AddonDir -Recurse -File | ForEach-Object {
    Write-Host ("  " + $_.FullName.Replace($AddonDir + '\', '') + "  " + $_.Length)
}
