param([switch]$Test)
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$fx="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
New-Item -ItemType Directory -Force -Path work,outputs | Out-Null
function Invoke-Compiler {
    & "$fx\csc.exe" /nologo /optimize+ /codepage:65001 @args
    if ($LASTEXITCODE) { throw "Build failed" }
}
Invoke-Compiler /target:winexe /r:System.Drawing.dll /r:System.Windows.Forms.dll /out:work\Session.exe src\Helper.cs
$common=@('/resource:work\Session.exe,helper','/resource:src\games.tsv,games','src\Core.cs')
if ($Test) {
    Invoke-Compiler /out:work\Tests.exe @common tests\Tests.cs
    & .\work\Tests.exe
    if ($LASTEXITCODE) { throw "Tests failed" }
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
Invoke-Compiler /target:winexe /win32icon:work\Presence.ico /out:outputs\GamePresence.exe '/resource:src\Window.xaml,window' '/resource:work\GamePresence.g.resources,GamePresence.g.resources' @common @ui src\App.cs src\Dusk.cs tests\Interface.cs
