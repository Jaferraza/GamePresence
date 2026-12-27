param([switch]$Check)
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$fx="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
New-Item -ItemType Directory -Force -Path work,outputs | Out-Null
function Invoke-Compiler {
    & "$fx\csc.exe" /nologo /optimize+ /codepage:65001 @args
    if ($LASTEXITCODE) { throw "Build failed" }
}
Copy-Item -LiteralPath LICENSE -Destination outputs\LICENSE
Invoke-Compiler /target:winexe /r:System.Drawing.dll /r:System.Windows.Forms.dll /out:work\Session.exe '/resource:LICENSE,LICENSE' src\Helper.cs
$common=@('/resource:LICENSE,LICENSE','/resource:work\Session.exe,helper','/resource:src\games.tsv,games','src\Core.cs')
if ($Check) {
    Invoke-Compiler /out:work\Checks.exe @common checks\Library.cs
    & .\work\Checks.exe
    if ($LASTEXITCODE) { throw "Checks failed" }
}
& .\src\Icon.ps1
# WPF resolves these pack resources inside the executable, including offline.
$resources=[System.Resources.ResourceWriter]::new("$PSScriptRoot\work\GamePresence.g.resources")
try {
    foreach ($asset in Get-ChildItem src/fonts -File) {
        $resources.AddResource(("fonts/"+$asset.Name.ToLowerInvariant()),[IO.File]::OpenRead($asset.FullName),$true)
    }
} finally { $resources.Dispose() }
$ui=@("/r:$fx\WPF\PresentationCore.dll","/r:$fx\WPF\PresentationFramework.dll","/r:$fx\WPF\WindowsBase.dll","/r:$fx\System.Xaml.dll",'/r:System.Windows.Forms.dll','/r:System.Drawing.dll')
$desktop=@('/target:winexe','/win32icon:work\Presence.ico','/resource:src\Window.xaml,window','/resource:work\GamePresence.g.resources,GamePresence.g.resources','src\App.cs','src\Dusk.cs')
Invoke-Compiler /out:outputs\GamePresence.exe @desktop @common @ui
if ($Check) {
    New-Item -ItemType Directory -Force -Path work\ui | Out-Null
    Invoke-Compiler /define:UI_CHECK /out:work\ui\GamePresence.exe @desktop @common @ui checks\Interface.cs
}
