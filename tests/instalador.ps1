param([Parameter(Mandatory)][string]$Work)
$ErrorActionPreference='Stop'
$version=([xml](Get-Content src/AutoVoice.csproj -Raw)).Project.PropertyGroup.Version
$setup=(Resolve-Path "releases/AutoVoice-Setup-$version-x64.exe").Path
$base=[IO.Path]::GetFullPath($Work)
$reg='HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\{B4059207-974D-4F3E-BC1F-9DB9024440E9}_is1'
$desktop=Join-Path ([Environment]::GetFolderPath('DesktopDirectory')) 'AutoVoice.lnk'
$menu=Join-Path ([Environment]::GetFolderPath('Programs')) 'AutoVoice.lnk'
$default="$env:LOCALAPPDATA\Programs\AutoVoice"
$marker='HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
function ReadStartup { (Get-ItemProperty -Path $marker -Name AutoVoice -ErrorAction SilentlyContinue).AutoVoice }
$startup=ReadStartup
foreach($path in @($reg,$desktop,$menu,$default,$base)){if(Test-Path -LiteralPath $path){throw "Destino já existe. Ensaio cancelado: $path"}}
if(Get-Process AutoVoice -ErrorAction SilentlyContinue){throw 'AutoVoice em uso'}
$null=New-Item -ItemType Directory -Path $base
$links=New-Object -ComObject WScript.Shell
function CheckSetup([bool]$test,[string]$label){
 if(!$test){throw "FAIL $label"}
 "PASS $label"
}
function InvokeSetupCheck([string]$exe,[string]$options){
 $p=Start-Process -FilePath $exe -ArgumentList "/SP- /VERYSILENT /SUPPRESSMSGBOXES /NORESTART $options" -WindowStyle Hidden -Wait -PassThru
 if($p.ExitCode -ne 0){throw "Exit $($p.ExitCode) $exe"}
}
$manifest=if(Test-Path "releases/SHA256SUMS-$version.txt"){"releases/SHA256SUMS-$version.txt"}else{'releases/SHA256SUMS.txt'}
$inventory=Get-Content $manifest
"SHA256 $((Get-FileHash $setup).Hash)"
foreach($lang in @('ptbr','en')){
 $task=if($lang -eq 'ptbr'){'desktopicon'}else{'!desktopicon'}
 $dir=Join-Path $base "Teste AutoVoice $lang"
 $uninstaller=Join-Path $dir 'unins000.exe'
 $app=Join-Path $dir 'AutoVoice.exe'
 $pref=Join-Path $dir 'preferencias.json'
 $params="/DIR=""$dir"" /LANG=$lang /TASKS=""$task"""
 try{
   InvokeSetupCheck $setup "$params /LOG=""$base\install-$lang.log"""
   CheckSetup ((Test-Path $app) -and (Test-Path $uninstaller) -and (Test-Path $reg)) "$lang per-user install and uninstall entry"
   CheckSetup (!(Test-Path $pref)) "$lang no packaged preferences or silent import"
   foreach($row in $inventory){
     $sha,$file=$row -split '  ',2
     if((Get-FileHash -LiteralPath (Join-Path $dir $file)).Hash -ne $sha){throw "hash $file"}
   }
   CheckSetup ($inventory.Count -gt 0) "$lang $($inventory.Count) hashes match"
   CheckSetup ((Test-Path $menu) -and $links.CreateShortcut($menu).TargetPath -eq $app) "$lang Start menu target"
   if($lang -eq 'ptbr'){
      CheckSetup ((Test-Path $desktop) -and $links.CreateShortcut($desktop).TargetPath -eq $app -and $links.CreateShortcut($desktop).WorkingDirectory -eq $dir) 'desktop shortcut selected, target and working directory'
      '{"Language":"en-US","Key":88,"Delay":500}' | Set-Content $pref
      $hash=(Get-FileHash $pref).Hash
      InvokeSetupCheck $setup "$params /LOG=""$base\update-$lang.log"""
      CheckSetup ((Get-FileHash $pref).Hash -eq $hash) 'settings preserved during reinstall'
   }else{CheckSetup (!(Test-Path $desktop)) 'desktop shortcut cleared'}
 }finally{
    if((Test-Path $uninstaller) -and (Test-Path $reg) -and (Get-ItemProperty $reg).InstallLocation.TrimEnd('\') -eq $dir){
       InvokeSetupCheck $uninstaller "/LOG=""$base\remove-$lang.log"""
    }
 }
 CheckSetup (!(Test-Path $reg) -and !(Test-Path $app) -and !(Test-Path $desktop) -and !(Test-Path $menu)) "$lang uninstall, shortcuts and registration removed"
 if($lang -eq 'ptbr'){CheckSetup ((Get-FileHash $pref).Hash -eq $hash) 'user settings retained after uninstall'}
 CheckSetup ((ReadStartup) -eq $startup) "$lang existing startup unchanged"
}
'DONE'
