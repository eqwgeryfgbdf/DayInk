param([Parameter(Mandatory)][string]$Exe,[Parameter(Mandatory)][string]$OutDir)
$ErrorActionPreference='Stop'
New-Item -ItemType Directory -Path $OutDir -Force | Out-Null
$folder=(Resolve-Path $OutDir).Path
$p=Start-Process -FilePath $Exe -WindowStyle Hidden -ArgumentList "--sweep `"$folder`"" -PassThru
$points=while(!$p.HasExited){
    $gpu=Get-CimInstance Win32_PerfRawData_GPUPerformanceCounters_GPUEngine -Filter "Name LIKE 'pid_$($p.Id)_%engtype_3D'" -ErrorAction SilentlyContinue
    if($gpu){
        [pscustomobject]@{Ticks=[datetime]::UtcNow.Ticks;GPU=($gpu | Measure-Object -Property RunningTime -Sum).Sum}
    }
    Start-Sleep -Milliseconds 270
}
if($p.ExitCode){throw "Sweep failed $($p.ExitCode)"}
$results=foreach($r in Import-Csv "$folder\timings.csv"){
    $inWindow=@($points | Where-Object { $_.Ticks -ge [long]$r.StartTicks -and $_.Ticks -le [long]$r.EndTicks })
    $cost=$null
    if($inWindow.Count -ge 2){
        $first=$inWindow[0];$last=$inWindow[-1]
        if($last.GPU -ge $first.GPU){
            $cost=[Math]::Round(1000*($last.GPU-$first.GPU)/($last.Ticks-$first.Ticks),3)
        }
    }
    $r | Select-Object Id,Fps,Sample,Updates,CPUmsPerSec,MemoryMiB,@{Name='GPU3DmsPerSec';Expression={$cost}}
}
$results | Export-Csv "$folder\sweep.csv" -NoTypeInformation
$results | Group-Object Id,Fps | Select-Object Name,Count
