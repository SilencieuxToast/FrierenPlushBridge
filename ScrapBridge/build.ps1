param(
    [string]$Game = "${env:ProgramFiles(x86)}\Steam\steamapps\common\Lethal Company",
    [string]$Manager = "$env:APPDATA\r2modmanPlus-local\LethalCompany",
    [ValidateSet('FrierenTest','FrierenSolo')]
    [string]$Profile = 'FrierenSolo',
    [switch]$Install
)
$ErrorActionPreference = 'Stop'
$bep = "$Manager\profiles\$Profile\BepInEx"
$managed = "$Game\Lethal Company_Data\Managed"
$sdk = "$PSScriptRoot\..\Build"
$out = "$PSScriptRoot\bin\LE-ScrapBridge"
New-Item -ItemType Directory -Force $out | Out-Null
$refs = @("$bep\core\BepInEx.dll", "$sdk\LethalSDK.dll",
    "$bep\plugins\Evaisa-LethalLib\LethalLib\LethalLib.dll")
$refs += 'mscorlib','System','System.Core','netstandard','Assembly-CSharp',
    'UnityEngine','UnityEngine.CoreModule','UnityEngine.AssetBundleModule',
    'UnityEngine.AudioModule','UnityEngine.PhysicsModule','UnityEngine.ImageConversionModule','Unity.Netcode.Runtime' |
    ForEach-Object { "$managed\$_.dll" }
$argsRefs = $refs | ForEach-Object { "/reference:$_" }
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:library /nostdlib /noconfig `
    "/out:$out\ScrapBridge.dll" "/resource:$PSScriptRoot\scrap.png,scrap.png" @argsRefs "$PSScriptRoot\Plugin.cs" "$PSScriptRoot\BundleLocator.cs"
if ($LASTEXITCODE) { throw 'Build failed' }
Copy-Item "$sdk\LethalSDK.dll" $out
$manifest = Get-Content "$PSScriptRoot\manifest.json" -Raw | ConvertFrom-Json
$zip = "$PSScriptRoot\bin\$($manifest.name)-$($manifest.version_number).zip"
Compress-Archive -Force -DestinationPath $zip -Path "$out\ScrapBridge.dll","$out\LethalSDK.dll",
    "$PSScriptRoot\manifest.json","$PSScriptRoot\icon.png","$PSScriptRoot\..\README.md","$PSScriptRoot\..\LICENSE"
Write-Host "Thunderstore package: $zip"
if ($Install) {
    $dest = "$bep\plugins\LE-ScrapBridge"
    New-Item -ItemType Directory -Force $dest | Out-Null
    foreach ($file in Get-Item "$out\ScrapBridge.dll","$out\LethalSDK.dll") {
        $target = Join-Path $dest $file.Name
        if ((Test-Path $target) -and (Get-FileHash $target).Hash -eq (Get-FileHash $file.FullName).Hash) { continue }
        Copy-Item $file.FullName "$target.new" -Force
        if (Test-Path $target) {
            [IO.File]::Replace("$target.new", $target, "$PSScriptRoot\bin\$Profile-$($file.Name).bak")
        } else {
            Move-Item "$target.new" $target
        }
    }
}
