$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$log = Join-Path $here 'sonuc.txt'
$enc = New-Object System.Text.UTF8Encoding($true)
$script:out = New-Object System.Text.StringBuilder
function Yaz($t) { Write-Host $t; [void]$script:out.AppendLine([string]$t) }
$ok = $false
try {
    Yaz ("Tarih: " + (Get-Date -Format 'yyyy-MM-dd HH:mm:ss'))
    $c = New-Object System.Data.SqlClient.SqlConnection 'Server=(localdb)\MSSQLLocalDB;Database=SchoolAutomationDB;Integrated Security=True;Connect Timeout=60'
    $c.add_InfoMessage({ param($s, $e) Yaz $e.Message })
    $c.Open()
    Yaz ("Bağlandı: SQL Server " + $c.ServerVersion)
    $yedek = Join-Path $here ('SchoolAutomationDB_yedek_' + (Get-Date -Format 'yyyyMMdd_HHmmss') + '.bak')
    $k = $c.CreateCommand(); $k.CommandTimeout = 300
    $k.CommandText = 'BACKUP DATABASE SchoolAutomationDB TO DISK=@p WITH COPY_ONLY'
    [void]$k.Parameters.AddWithValue('@p', $yedek)
    [void]$k.ExecuteNonQuery()
    Yaz ("Yedek alındı: " + $yedek)
    $k = $c.CreateCommand(); $k.CommandTimeout = 300
    $k.CommandText = [IO.File]::ReadAllText((Join-Path $here '1_ornek_veri.sql'))
    [void]$k.ExecuteNonQuery()
    $k = $c.CreateCommand(); $k.CommandTimeout = 120
    $k.CommandText = [IO.File]::ReadAllText((Join-Path $here '2_kontrol.sql'))
    $ds = New-Object System.Data.DataSet
    [void](New-Object System.Data.SqlClient.SqlDataAdapter $k).Fill($ds)
    foreach ($t in $ds.Tables) { Yaz (($t | Format-Table -AutoSize | Out-String -Width 200).TrimEnd()) }
    $ok = $true
    Yaz "`r`nTAMAM"
} catch {
    Yaz ("HATA: " + $_.Exception.Message)
} finally {
    if ($c) { $c.Dispose() }
    [IO.File]::WriteAllText($log, $script:out.ToString(), $enc)
}
if (-not $ok) { exit 1 }
