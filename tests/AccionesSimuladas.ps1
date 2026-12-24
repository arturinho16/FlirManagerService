# Todas las operaciones usan objetos de prueba en memoria.
$ErrorActionPreference = 'Stop'
$src = Get-Content "$PSScriptRoot/../src/FLIRServiceManager/Infrastructure/PowerShellServiceQuery.cs" -Raw
$body = ($src.Split('$collect = {', [StringSplitOptions]::None)[1] -split '(?m)^            }')[0]
$collect = [scriptblock]::Create($body)
function Get-Service { $rows }
function Get-CimInstance { $rows }
function Set-Service($InputObject,$StartupType) { $InputObject.StartMode = $StartupType }
function Start-Service($InputObject) { $InputObject.State = 'Running' }
function Stop-Service($InputObject) { $InputObject.State = 'Stopped' }
$rows = @('Demo','Demo2') | ForEach-Object {
    [pscustomobject]@{Name=$_; ServiceName=$_; State='Stopped'; StartMode='Disabled'}
}
foreach ($step in 'EnableAndStart Running Manual','StopAndDisable Stopped Disabled','Enable Stopped Manual','Start Running Manual','Stop Stopped Manual','Disable Stopped Disabled') {
    $action,$state,$mode = $step.Split(' ')
    $null = & $collect $action Demo2
    if ($rows[1].State -ne $state -or $rows[1].StartMode -ne $mode -or
        $rows[0].State -ne 'Stopped' -or $rows[0].StartMode -ne 'Disabled') { throw $action }
}
foreach ($name in 'Demo*','Ausente','') {
    try { $null = & $collect Enable $name; throw 'Se aceptó un destino inválido' }
    catch { if ($_.Exception.Message -ne 'WindowsUpdateUnavailable') { throw } }
}
'Seis acciones simuladas y rechazo de destinos no exactos correctos.'
