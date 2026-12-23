# Compila uma DLL por versao do jogo usando o Roslyn do Visual Studio Build Tools
# e copia para a pasta de mods do jogo somente o que faz parte do mod.
param([string]$Game = 'C:\Program Files (x86)\Steam\steamapps\common\RimWorld')
$ErrorActionPreference = 'Stop'
$mod  = Split-Path $PSScriptRoot
$pk   = "$env:USERPROFILE\.nuget\packages"
$csc  = 'C:\Program Files (x86)\Microsoft Visual Studio\18\BuildTools\MSBuild\Current\Bin\Roslyn\csc.exe'
function Build-Version($version, $refs) {
    $rsp = Join-Path $env:TEMP "letstrade-$version.rsp"
    $lines = @('/nologo', '/noconfig', '/nostdlib+', '/target:library', '/optimize+', '/debug-', '/deterministic+', '/langversion:latest',
        "/out:`"$mod\$version\Assemblies\LetsTradeContinued.dll`"")
    $lines += $refs | ForEach-Object { "/r:`"$_`"" }
    $lines += "`"$PSScriptRoot\LetsTradeContinued\LetsTradeMod.cs`""
    [IO.File]::WriteAllLines($rsp, $lines)
    & $csc "@$rsp"
    if ($LASTEXITCODE -ne 0) { throw "Falha ao compilar para $version" }
    "OK $version"
}
# 1.6: assemblies de referencia do NuGet (.NET Framework)
Build-Version '1.6' (Get-ChildItem "$pk\krafs.rimworld.ref\1.6.4633\ref\net472\*.dll").FullName
# 1.7: assemblies do proprio jogo instalado (.NET 10)
$managed = Get-ChildItem "$game\*.dll" | Where-Object { try { [void][Reflection.AssemblyName]::GetAssemblyName($_.FullName); $true } catch { $false } }
Build-Version '1.7' $managed.FullName

$target = Join-Path $Game 'Mods\lets-trade-continued'
foreach ($dir in '1.6', '1.7', 'Defs', 'Languages', 'Patches') {
    robocopy "$mod\$dir" "$target\$dir" /MIR /R:2 /W:1 /NJH /NJS /NDL /NFL /NP | Out-Null
    if ($LASTEXITCODE -ge 8) { throw "Falha ao copiar $dir" }
}
# About nao e espelhado, para preservar o PublishedFileId.txt criado pela Steam.
Copy-Item "$mod\About\*" "$target\About\" -Force
Copy-Item "$mod\README.md" $target -Force
"Copiado para $target"
exit 0
