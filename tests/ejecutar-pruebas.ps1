<#
.SYNOPSIS
    Ejecuta las pruebas automatizadas y genera los reportes de resultados y de cobertura.

.DESCRIPTION
    1. Compila la solución y ejecuta todas las pruebas xUnit con dotnet test.
    2. Guarda los resultados en TestResults: resultados.trx (Visual Studio / Azure DevOps)
       y resultados.html (se abre en cualquier navegador).
    3. Mide la cobertura de código con coverlet y genera un reporte HTML con ReportGenerator
       en TestResults\cobertura\index.html.
    4. Muestra un resumen y termina con código distinto de 0 si alguna prueba falla, para que
       el flujo de integración continua marque la ejecución como fallida.

    Lo usa también el flujo de GitHub Actions (.github/workflows/pruebas.yml).

.PARAMETER SoloUnitarias
    Omite las pruebas de integración (las que necesitan SQL Server o archivos en disco).

.PARAMETER Servidor
    Servidor de SQL Server para las pruebas de integración. Por omisión, LocalDB.

.PARAMETER Configuracion
    Configuración de compilación: Debug (predeterminada) o Release.

.PARAMETER Abrir
    Abre los reportes HTML al terminar.

.EXAMPLE
    .\tests\ejecutar-pruebas.ps1
.EXAMPLE
    .\tests\ejecutar-pruebas.ps1 -SoloUnitarias -Abrir
.EXAMPLE
    .\tests\ejecutar-pruebas.ps1 -Servidor ".\SQLEXPRESS"
#>
[CmdletBinding()]
param(
    [switch] $SoloUnitarias,
    [string] $Servidor,
    [ValidateSet('Debug', 'Release')] [string] $Configuracion = 'Debug',
    [switch] $Abrir
)

$ErrorActionPreference = 'Stop'
$raiz = Split-Path -Parent $PSScriptRoot
$solucion = Join-Path $raiz 'TallerMecanico.sln'
$resultados = Join-Path $raiz 'TestResults'
$cobertura = Join-Path $resultados 'cobertura'

# Se vacía la carpeta (en lugar de borrarla) por si está abierta en una consola.
if (Test-Path -LiteralPath $resultados) { Get-ChildItem -LiteralPath $resultados -Force | Remove-Item -Recurse -Force }
if ($Servidor) { $env:TALLER_TEST_SERVER = $Servidor }

$argumentos = @(
    'test', $solucion, '-c', $Configuracion, '--nologo',
    '--results-directory', $resultados,
    '--logger', 'trx;LogFileName=resultados.trx',
    '--logger', 'html;LogFileName=resultados.html',
    '--logger', 'console;verbosity=normal',
    '--collect', 'XPlat Code Coverage',
    '--settings', (Join-Path $PSScriptRoot 'cobertura.runsettings')
)
if ($SoloUnitarias) { $argumentos += @('--filter', 'Category!=Integration') }

Write-Host '== Ejecutando las pruebas' -ForegroundColor Cyan
& dotnet @argumentos
$codigoPruebas = $LASTEXITCODE

Write-Host '== Generando el reporte de cobertura' -ForegroundColor Cyan
Push-Location $raiz
try {
    & dotnet tool restore | Out-Null
    # Solo la carpeta de primer nivel: dotnet test deja otra copia idéntica adjunta al TRX.
    & dotnet reportgenerator "-reports:$resultados\*\coverage.cobertura.xml" "-targetdir:$cobertura" `
        '-reporttypes:Html;TextSummary;MarkdownSummaryGithub' '-title:Sistema de Gestión para Taller Mecánico' '-verbosity:Warning'
    if ($LASTEXITCODE -ne 0) { throw 'ReportGenerator no pudo generar el reporte de cobertura.' }
}
finally {
    Pop-Location
}

# Resumen a partir del archivo TRX.
$trx = Get-ChildItem -LiteralPath $resultados -Filter 'resultados.trx' -Recurse | Select-Object -First 1
[xml] $xml = Get-Content -LiteralPath $trx.FullName -Raw -Encoding UTF8
$contadores = $xml.TestRun.ResultSummary.Counters
$nombres = @{ Line = 'líneas'; Branch = 'ramas'; Method = 'métodos' }
$lineas = foreach ($linea in Get-Content -LiteralPath (Join-Path $cobertura 'Summary.txt') -Encoding UTF8) {
    if ($linea -match '^\s*(Line|Branch|Method) coverage:\s*(.+)$') {
        'Cobertura de {0}: {1}' -f $nombres[$Matches[1]], ($Matches[2] -replace ' of ', ' de ')
    }
}

Write-Host ''
Write-Host '== Resumen' -ForegroundColor Cyan
$color = if ($codigoPruebas -eq 0) { 'Green' } else { 'Red' }
Write-Host ("Pruebas: {0}  Correctas: {1}  Fallidas: {2}  Omitidas: {3}" -f `
    $contadores.total, $contadores.passed, $contadores.failed, ([int]$contadores.total - [int]$contadores.executed)) -ForegroundColor $color
$lineas | ForEach-Object { Write-Host $_ }
Write-Host "Reporte de resultados: $(Join-Path $resultados 'resultados.html')"
Write-Host "Reporte de cobertura:  $(Join-Path $cobertura 'index.html')"

# En GitHub Actions el resumen también aparece en la página de la ejecución.
if ($env:GITHUB_STEP_SUMMARY) {
    $estado = if ($codigoPruebas -eq 0) { '✅ Todas las pruebas pasaron' } else { '❌ Hay pruebas fallidas' }
    @(
        "## $estado", '',
        '| Pruebas | Correctas | Fallidas |', '|---:|---:|---:|',
        "| $($contadores.total) | $($contadores.passed) | $($contadores.failed) |", ''
    ) | Add-Content -LiteralPath $env:GITHUB_STEP_SUMMARY -Encoding UTF8
    Get-Content -LiteralPath (Join-Path $cobertura 'SummaryGithub.md') -Encoding UTF8 |
        Add-Content -LiteralPath $env:GITHUB_STEP_SUMMARY -Encoding UTF8
}

# Anotaciones de GitHub Actions: se ven en la página de la ejecución incluso sin iniciar sesión.
if ($env:GITHUB_ACTIONS -eq 'true') {
    function ConvertTo-Anotacion([string] $texto) { $texto.Replace('%', '%25').Replace("`r", '%0D').Replace("`n", '%0A') }
    foreach ($fallida in @($xml.TestRun.Results.UnitTestResult | Where-Object { $_.outcome -eq 'Failed' })) {
        $mensaje = ($fallida.Output.ErrorInfo.Message -replace '\s+', ' ').Trim()
        Write-Host ('::error title=Prueba fallida::' + (ConvertTo-Anotacion "$($fallida.testName): $mensaje"))
    }
    $tipo = if ($codigoPruebas -eq 0) { 'notice' } else { 'error' }
    $texto = '{0} pruebas: {1} correctas, {2} fallidas. {3}.' -f $contadores.total, $contadores.passed, $contadores.failed, ($lineas -join '; ')
    Write-Host ("::$tipo title=Resultado de las pruebas::" + (ConvertTo-Anotacion $texto))
}

if ($Abrir) {
    Invoke-Item (Join-Path $resultados 'resultados.html')
    Invoke-Item (Join-Path $cobertura 'index.html')
}

exit $codigoPruebas
