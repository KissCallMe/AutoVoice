param([string]$Exe,[string]$Log,[int]$Seconds=300)
$ErrorActionPreference='Stop'
$exePath=(Resolve-Path -LiteralPath $Exe).Path
$p=Start-Process -FilePath $exePath -PassThru -WindowStyle Hidden
try {
  Start-Sleep -Seconds 5
  $p.Refresh()
  if($p.HasExited -or !$p.MainWindowHandle){throw 'Janela não iniciada'}
  "Windows $([Environment]::OSVersion.Version) | CPUs $([Environment]::ProcessorCount) | PID $($p.Id) | $($p.MainWindowTitle) | SHA-256 $((Get-FileHash (Join-Path (Split-Path $exePath) AutoVoice.dll)).Hash)" | Set-Content $Log
  $start=$p.TotalProcessorTime.TotalSeconds
  $watch=[Diagnostics.Stopwatch]::StartNew()
  $mods=$p.Modules | Where-Object ModuleName -in 'onnxruntime.dll','vcruntime140.dll','msvcp140.dll','coreclr.dll','NAudio.Wasapi.dll' | ForEach-Object { "$($_.ModuleName) local=$((Split-Path $_.FileName) -eq (Split-Path $exePath))" }
  Add-Content $Log ($mods -join ', ')
  for($i=0;$i -lt $Seconds;$i+=10){
    $tcp=@(Get-NetTCPConnection | Where-Object OwningProcess -eq $p.Id).Count
    $udp=@(Get-NetUDPEndpoint | Where-Object OwningProcess -eq $p.Id).Count
    $gap=1000*($i+10)-$watch.Elapsed.TotalMilliseconds
    if($gap -gt 0){Start-Sleep -Milliseconds ([int]$gap)}
    $p.Refresh()
    if($p.HasExited){throw 'Processo interrompido'}
    $cpu=($p.TotalProcessorTime.TotalSeconds-$start)*100/$watch.Elapsed.TotalSeconds/[Environment]::ProcessorCount
    's={0:F1} cpu={1:F3} ws={2:F1} private={3:F1} handles={4} responding={5} tcp={6} udp={7}' -f $watch.Elapsed.TotalSeconds,$cpu,($p.WorkingSet64/1MB),($p.PrivateMemorySize64/1MB),$p.HandleCount,$p.Responding,$tcp,$udp | Add-Content $Log
  }
} finally {
  if(!$p.HasExited){$null=$p.CloseMainWindow();$null=$p.WaitForExit(10000)}
  "closed=$($p.HasExited) exit=$($p.ExitCode)" | Add-Content $Log
  $p.Dispose()
}
