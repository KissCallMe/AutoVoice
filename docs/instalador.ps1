param([string]$Iscc='ISCC.exe',[string]$Payload,[string]$Manifest)
$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot)
try{
 $version=([xml](Get-Content src/AutoVoice.csproj -Raw)).Project.PropertyGroup.Version
 if($version -notmatch '^\d+\.\d+\.\d+$'){throw 'Versão inválida'}
 if(!$Payload){
    $Payload="releases/AutoVoice-$version-win-x64"
    if(!(Test-Path $Payload)){$Payload='releases/AutoVoice-win-x64'}
 }
 if(!$Manifest){
    $Manifest="releases/SHA256SUMS-$version.txt"
    if(!(Test-Path $Manifest)){$Manifest='releases/SHA256SUMS.txt'}
 }
 $Payload=(Resolve-Path $Payload).Path
 if((Get-Item "$Payload/AutoVoice.exe").VersionInfo.FileVersion -ne "$version.0"){throw "Esperada a versão $version.0"}
 $expected=@{}
 foreach($line in Get-Content $Manifest){
    $hash,$relative=$line -split '  ',2
    if($hash -notmatch '^[0-9a-f]{64}$' -or !$relative -or $relative -match 'preferencias\.json'){throw $line}
    $expected[$relative]=$hash
 }
 foreach($file in Get-ChildItem $Payload -Recurse -File -Force){
    $path=[IO.Path]::GetRelativePath($Payload,$file.FullName)
    if($path -in 'preferencias.json','preferencias.json.tmp'){continue}
    if(!$expected.ContainsKey($path) -or (Get-FileHash -LiteralPath $file.FullName).Hash -ne $expected[$path]){throw "Arquivo inesperado ou alterado: $path"}
    $expected.Remove($path)
 }
 if($expected.Count){throw "Arquivos ausentes: $($expected.Keys -join ', ')"}
 & $Iscc /Q "/DAppVersion=$version" "/DPayload=$Payload" docs/AutoVoice.iss
 if($LASTEXITCODE){throw 'Falha no compilador Inno Setup'}
 $file=Get-Item releases/AutoVoice-Setup-$version-x64.exe
 "$((Get-FileHash $file.FullName).Hash)  $($file.Name)" | Tee-Object releases/SETUP-SHA256-$version.txt
}finally{Pop-Location}
