param([string]$Dotnet='dotnet',[string]$CRT,[string]$Destino,[switch]$Restaurar)
$ErrorActionPreference='Stop'
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE='false'
$env:DOTNET_CLI_TELEMETRY_OPTOUT='1'
Push-Location (Split-Path $PSScriptRoot)
try {
 if(!$Destino){$v=([xml](Get-Content src/AutoVoice.csproj -Raw)).Project.PropertyGroup.Version;$Destino="releases/AutoVoice-$v-win-x64"}
 if($Restaurar){ & $Dotnet restore src --locked-mode; if($LASTEXITCODE){throw 'Falha no restore'} }
 & $Dotnet publish src -c Release --no-restore -p:TestBuild=false -p:UseSharedCompilation=false -p:DebugType=none -p:DebugSymbols=false "-p:PathMap=$PWD=/_/AutoVoice" -o $Destino
 if($LASTEXITCODE){throw 'Falha na publicação'}
 foreach($file in 'AutoVoice.exe','AutoVoice.dll'){
    $raw=[IO.File]::ReadAllBytes((Resolve-Path "$Destino/$file"))
    if([Text.Encoding]::ASCII.GetString($raw).Replace([string][char]0,'') -match '(?i)[A-Z]:[\\/]Users[\\/]'){throw "Caminho de usuário no binário $file. Use uma árvore de compilação limpa."}
 }
 if(!$CRT){$CRT=(Get-ChildItem 'C:/Program Files*/Microsoft Visual Studio/*/*/VC/Redist/MSVC/*/x64/Microsoft.VC*.CRT' -Directory | Sort-Object FullName -Descending | Select-Object -First 1).FullName}
 if(!$CRT){throw 'Informe -CRT com a pasta x64 do Visual C++ Redistributable.'}
 foreach($file in 'msvcp140.dll','msvcp140_1.dll','vcruntime140.dll','vcruntime140_1.dll'){Copy-Item (Join-Path $CRT $file) $Destino}
 $licenses=New-Item -ItemType Directory -Force "$Destino/Licencas"
 $pkgs=if($env:NUGET_PACKAGES){$env:NUGET_PACKAGES}else{"$HOME/.nuget/packages"}
 foreach($pkg in 'naudio','microsoft.ml.onnxruntime','microsoft.netcore.app.runtime.win-x64','microsoft.windowsdesktop.app.runtime.win-x64','system.numerics.tensors'){
   $version=(Get-Content src/obj/project.assets.json -Raw | ConvertFrom-Json).libraries.PSObject.Properties.Name | Where-Object { $_ -like "$pkg/*" } | Select-Object -First 1
   if(!$version){$version=(Get-ChildItem "$pkgs/$pkg" -Directory | Sort-Object LastWriteTime -Descending | Select-Object -First 1).FullName}else{$version="$pkgs/$version"}
   Get-ChildItem "$version/*" -File | Where-Object Name -Match '^(license|third.party|thirdparty)' | ForEach-Object {$suffix=if($_.Extension){""}else{".txt"}; Copy-Item $_.FullName "$licenses/$pkg-$($_.Name)$suffix"}
 }
 Copy-Item docs/Silero-LICENSE.txt,docs/QRCoder-LICENSE.txt,docs/AVISOS.txt $licenses
 Copy-Item LICENSE "$Destino/Licencas/AutoVoice-MIT.txt"
 Copy-Item docs/GUIDE.md "$Destino/LEIA-ME.txt"
 Get-FileHash "$Destino/AutoVoice.exe","$Destino/silero_vad.onnx"
} finally {Pop-Location}
