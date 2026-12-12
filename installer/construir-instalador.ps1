<#
.SYNOPSIS
    Genera el instalador del sistema y el .ZIP de entrega.

.DESCRIPTION
    1. Publica la aplicación en Release, autocontenida para Windows x64: incluye .NET, así que el
       equipo donde se instale no necesita tenerlo.
    2. Compila TallerMecanico.iss con Inno Setup 6.
    3. Empaqueta el instalador y LEEME.txt en un .ZIP.

    Todo queda en installer\Output. Requiere el SDK de .NET 10 e Inno Setup 6:
        winget install JRSoftware.InnoSetup

.PARAMETER Iscc
    Ruta de ISCC.exe, si Inno Setup no está en una de sus carpetas habituales.

.EXAMPLE
    .\installer\construir-instalador.ps1
#>
[CmdletBinding()]
param([string] $Iscc)

$ErrorActionPreference = 'Stop'
$raiz = Split-Path -Parent $PSScriptRoot
$proyecto = Join-Path $raiz 'src\TallerMecanico.UI\TallerMecanico.UI.csproj'
$publicacion = Join-Path $PSScriptRoot 'publish'
$salida = Join-Path $PSScriptRoot 'Output'

# La versión sale del proyecto para que el instalador y "Acerca de" coincidan.
$version = ([xml](Get-Content -LiteralPath $proyecto -Raw)).Project.PropertyGroup.Version |
    Where-Object { $_ } | Select-Object -First 1
if (-not $version) { throw "El proyecto no define <Version>: $proyecto" }

if (-not $Iscc) {
    $candidatos = @(
        (Join-Path $env:LOCALAPPDATA 'Programs\Inno Setup 6\ISCC.exe'),
        (Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 6\ISCC.exe'),
        (Join-Path $env:ProgramFiles 'Inno Setup 6\ISCC.exe')
    )
    $Iscc = $candidatos | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
    if (-not $Iscc) {
        $comando = Get-Command ISCC.exe -ErrorAction SilentlyContinue
        if ($comando) { $Iscc = $comando.Source }
    }
}
if (-not $Iscc) { throw 'No se encontró Inno Setup 6. Instálelo con: winget install JRSoftware.InnoSetup' }

Write-Host "== Publicando la versión $version (Release, win-x64, con .NET incluido)"
if (Test-Path -LiteralPath $publicacion) { Remove-Item -LiteralPath $publicacion -Recurse -Force }
dotnet publish $proyecto -c Release -r win-x64 --self-contained true -o $publicacion -p:DebugType=None -p:DebugSymbols=false -nologo
if ($LASTEXITCODE -ne 0) { throw 'dotnet publish falló.' }

Write-Host '== Compilando el instalador'
& $Iscc /Q "/DAppVersion=$version" "/DPublishDir=$publicacion" (Join-Path $PSScriptRoot 'TallerMecanico.iss')
if ($LASTEXITCODE -ne 0) { throw 'Inno Setup no pudo compilar el instalador.' }

$setup = Join-Path $salida "TallerMecanico-Setup-$version.exe"
$zip = Join-Path $salida "TallerMecanico-Instalador-$version.zip"
Write-Host '== Empaquetando el .ZIP'
if (Test-Path -LiteralPath $zip) { Remove-Item -LiteralPath $zip -Force }
Compress-Archive -LiteralPath $setup, (Join-Path $PSScriptRoot 'LEEME.txt') -DestinationPath $zip -CompressionLevel Optimal

Get-Item -LiteralPath $setup, $zip | ForEach-Object {
    Write-Host ('{0}  {1:N1} MB' -f $_.FullName, ($_.Length / 1MB))
}
