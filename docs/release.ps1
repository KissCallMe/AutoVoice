param([string]$Dotnet='dotnet',[string]$Iscc='ISCC.exe',[string]$CRT,[switch]$Restaurar)
$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot)
try{
 $version=([xml](Get-Content src/AutoVoice.csproj -Raw)).Project.PropertyGroup.Version
 if($version -notmatch '^\d+\.\d+\.\d+$'){throw 'Versão inválida'}
 $name="AutoVoice-$version-win-x64"
 $folder="$PWD/releases/$name"
 $zip="$folder.zip"
 if((Test-Path $folder) -or (Test-Path $zip)){throw "Já existe uma publicação para $version. Use uma pasta limpa ou incremente a versão."}
 & ./docs/publicar.ps1 -Dotnet $Dotnet -CRT $CRT -Destino $folder -Restaurar:$Restaurar
 $files=Get-ChildItem $folder -File -Recurse
 if($files.Name -match 'preferencias\.json|\.log$|\.pdb$|\.wav$'){throw 'Arquivos locais encontrados'}
 $files|Sort-Object FullName|ForEach-Object {
    "$((Get-FileHash $_.FullName).Hash)  $([IO.Path]::GetRelativePath($folder,$_.FullName))"
 }|Set-Content "releases/SHA256SUMS-$version.txt"
 [IO.Compression.ZipFile]::CreateFromDirectory($folder,$zip,[IO.Compression.CompressionLevel]::Optimal,$true)
 & ./docs/instalador.ps1 -Iscc $Iscc -Payload $folder -Manifest "releases/SHA256SUMS-$version.txt"
 Get-FileHash $zip,"releases/AutoVoice-Setup-$version-x64.exe"|ForEach-Object {
    "$($_.Hash)  $([IO.Path]::GetFileName($_.Path))"
 }|Tee-Object "releases/AutoVoice-$version-SHA256.txt"
}finally{Pop-Location}
