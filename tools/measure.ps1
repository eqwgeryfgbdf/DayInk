param([Parameter(Mandatory)][string]$Exe,[Parameter(Mandatory)][string]$Label,[string]$Scene="winter",[ValidateSet("8","eco","15","30","still")][string]$Rate="30")
$ErrorActionPreference='Stop'
$root=Join-Path $PWD ".build\perf-$Label"
New-Item -ItemType Directory $root -Force | Out-Null
$p=Start-Process -WindowStyle Hidden -FilePath $Exe -ArgumentList "--render-test `"$root`" $Scene $Rate" -PassThru
function Read-RenderCounters {
    for($i=0;$i -lt 5;$i++){
        if($p.HasExited){throw "Exited: $($p.ExitCode)"}
        $rows=Get-CimInstance Win32_PerfRawData_GPUPerformanceCounters_GPUEngine | Where-Object Name -Match "^pid_$($p.Id)_.*engtype_3D"
        if($rows){break}
        Start-Sleep -Milliseconds 400
    }
    if(!$rows -and $Rate -ne "still"){throw "No GPU 3D counters"}
    $p.Refresh()
    return [pscustomobject]@{CPU=$p.TotalProcessorTime.TotalMilliseconds;Gpu=($rows|Measure-Object RunningTime -Sum).Sum;Memory=$p.WorkingSet64;Time=[DateTime]::UtcNow.Ticks}
}
"test pid $($p.Id)"
Start-Sleep -Milliseconds 5800
$a=Read-RenderCounters
Start-Sleep -Seconds 6
$b=Read-RenderCounters
if(!$p.WaitForExit(16000)){throw 'render test timeout'}
if($p.ExitCode){throw "render test error $($p.ExitCode)"}
"from $($a|ConvertTo-Json -Compress) to $($b|ConvertTo-Json -Compress)"
$seconds=($b.Time-$a.Time)/1e7
$result=[pscustomobject]@{Label=$Label;Scene=$Scene;Mode=$Rate;Seconds=[Math]::Round($seconds,3);WorkingSetMiB=[Math]::Round($b.Memory/1MB,1);GPU3D_ms_per_s=$(if($null -ne $a.Gpu -and $null -ne $b.Gpu){[Math]::Round(($b.Gpu-$a.Gpu)/10000/$seconds,3)});CPU_ms_per_s=[Math]::Round(($b.CPU-$a.CPU)/$seconds,3);Measured=(Get-Content "$root\frames.txt" -Raw).Trim()}
$result | ConvertTo-Json | Set-Content "$root\results.json" -Encoding utf8
$result | Format-List
