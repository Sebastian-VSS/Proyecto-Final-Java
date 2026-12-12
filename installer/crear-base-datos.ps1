<#
.SYNOPSIS
    Crea la base de datos TallerMecanicoDB con el script del proyecto, solo si todavía no existe.

.DESCRIPTION
    Lo ejecuta el instalador después de copiar los archivos, aunque también puede usarse a mano.
    Se conecta con la autenticación de Windows del usuario que lo ejecuta.

    Nunca borra ni modifica una base de datos existente: si TallerMecanicoDB ya está en el
    servidor, termina sin hacer cambios. Si el script falla a la mitad, elimina la base de datos
    incompleta que acaba de crear para que se pueda intentar de nuevo.

    Usa System.Data.SqlClient, que viene con Windows, así que no requiere sqlcmd.

    Códigos de salida (los interpreta el instalador):
      0  La base de datos se creó.
      1  Error al ejecutar el script.
      2  No se pudo conectar al servidor.
      3  La base de datos ya existía; no se tocó.
      4  No se encontró el script SQL.

.EXAMPLE
    .\crear-base-datos.ps1 -Servidor ".\SQLEXPRESS" -Script ".\TallerMecanicoDB.sql"
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)] [string] $Servidor,
    [Parameter(Mandatory = $true)] [string] $Script,
    [string] $Log
)

$ErrorActionPreference = 'Stop'
$NombreBase = 'TallerMecanicoDB'

function Write-Log([string] $Mensaje) {
    $linea = '{0:yyyy-MM-dd HH:mm:ss}  {1}' -f (Get-Date), $Mensaje
    Write-Host $linea
    if ($Log) {
        Add-Content -LiteralPath $Log -Value $linea -Encoding UTF8
    }
}

function Invoke-Sql([System.Data.SqlClient.SqlConnection] $Conexion, [string] $Sql) {
    $comando = $Conexion.CreateCommand()
    $comando.CommandText = $Sql
    $comando.CommandTimeout = 300
    try {
        return $comando.ExecuteScalar()
    }
    finally {
        $comando.Dispose()
    }
}

if ($Log -and (Test-Path -LiteralPath $Log)) {
    Remove-Item -LiteralPath $Log -Force
}

if (-not (Test-Path -LiteralPath $Script)) {
    Write-Log "No se encontró el script SQL: $Script"
    exit 4
}

$cadena = "Server=$Servidor;Database=master;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=20"
$conexion = New-Object System.Data.SqlClient.SqlConnection $cadena
# Los PRINT del script quedan en la bitácora.
$conexion.add_InfoMessage({ param($origen, $evento) Write-Log $evento.Message })

try {
    $conexion.Open()
}
catch {
    Write-Log "No se pudo conectar a ${Servidor}: $($_.Exception.GetBaseException().Message)"
    exit 2
}

try {
    $existe = Invoke-Sql $conexion "SELECT DB_ID(N'$NombreBase');"
    if ($existe -isnot [System.DBNull]) {
        Write-Log "La base de datos $NombreBase ya existe en $Servidor; se conservó sin cambios."
        exit 3
    }

    # El script separa sus lotes con GO, que no es SQL sino una marca de sqlcmd/SSMS.
    $texto = [System.IO.File]::ReadAllText($Script, [System.Text.Encoding]::UTF8)
    $lotes = [regex]::Split($texto, '^\s*GO\s*$', 'Multiline, IgnoreCase') | Where-Object { $_.Trim() }
    Write-Log "Creando $NombreBase en $Servidor ($(@($lotes).Count) lotes)..."

    try {
        foreach ($lote in $lotes) {
            [void](Invoke-Sql $conexion $lote)
        }
    }
    catch {
        Write-Log "Error al ejecutar el script: $($_.Exception.GetBaseException().Message)"
        try {
            [void](Invoke-Sql $conexion 'USE master;')
            [void](Invoke-Sql $conexion "IF DB_ID(N'$NombreBase') IS NOT NULL BEGIN ALTER DATABASE [$NombreBase] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [$NombreBase]; END")
            Write-Log 'Se eliminó la base de datos incompleta.'
        }
        catch {
            Write-Log "No se pudo eliminar la base de datos incompleta: $($_.Exception.GetBaseException().Message)"
        }
        exit 1
    }

    Write-Log "La base de datos $NombreBase se creó correctamente en $Servidor."
    exit 0
}
finally {
    $conexion.Dispose()
}
