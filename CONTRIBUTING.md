# Desenvolvimento · Development

Para relatar um problema ou sugerir uma mudança, abra uma [Issue](https://github.com/KissCallMe/AutoVoice/issues/new/choose). Evite anexar credenciais, gravações e preferências pessoais.

Use Windows x64, PowerShell 7, .NET SDK 10, Visual C++ 2022 Redistributable x64 e Inno Setup 6.7.3. O arquivo `src/packages.lock.json` fixa os pacotes NuGet. A restauração inicial requer internet. O Silero VAD v6.2 fica em `src/silero_vad.onnx`, com o hash em [AVISOS](docs/AVISOS.txt).

## Compilar · Build

```powershell
dotnet restore src --locked-mode
dotnet build src -c Release --no-restore
```

## Verificar · Test

```powershell
dotnet publish src --no-restore -c Release -p:TestBuild=true -p:DefineConstants=UPDATE_CHECKS -p:StartupObject=Voice.UpdateChecks -p:OutputType=Exe -p:DisableWinExeOutputInference=true -o artifacts/checks
& ./artifacts/checks/AutoVoice.exe
```

Os testes acima rodam sem emitir teclas e sem baixar uma atualização. Para ensaios manuais, use o receptor independente em uma pasta separada e feche outras instâncias. Não faça testes de entrada em jogos. O aplicativo de produção não inclui os comandos de ensaio.

The checks above run without emitting input or downloading updates. For manual tests use the independent receiver in a separate folder. Close other copies first and keep input testing out of games. Test commands are excluded from production builds.

## Empacotar · Package

```powershell
./docs/release.ps1 -Restaurar -Iscc 'C:\Program Files (x86)\Inno Setup 6\ISCC.exe'
```

Ajuste o caminho do ISCC. Se a detecção do Visual C++ falhar, passe `-CRT` com o caminho da pasta x64 Microsoft.VC143.CRT. Use uma pasta de saída limpa. Somente redistribua bibliotecas conforme suas licenças.

Adjust the ISCC path. Pass `-CRT` with the x64 Microsoft.VC143.CRT directory if discovery fails. Use a clean output folder. Check redistribution rights before packaging.

## Publicar uma atualização · Publish an update

1. Atualize `Version` em `src/AutoVoice.csproj` e a versão do guia. Use três números, por exemplo `1.3.2`. Revise e envie as mudanças para o GitHub.
2. Rode os testes e o comando de empacotamento acima. Confira o instalador, o ZIP e os dois hashes.
3. Em **Releases → Draft a new release**, selecione o commit revisado e use uma tag como `v1.3.2`. Anexe `AutoVoice-Setup-1.3.2-x64.exe`, `AutoVoice-1.3.2-win-x64.zip` e `AutoVoice-1.3.2-SHA256.txt`. Mantenha os nomes gerados pelo script.
4. Publique como versão estável mais recente. A consulta ocorre na próxima abertura de cada aplicativo com a opção habilitada. Um commit isolado não oferece atualização. O [link permanente](https://github.com/KissCallMe/AutoVoice/releases/latest) permanece igual.

Set a three-part version in the project, update the guide, test and package. Publish a stable release tagged `vX.Y.Z` with the generated installer, portable ZIP and checksum file. Mark it as latest. Clients check on startup. The updater uses the [GitHub Releases API](https://docs.github.com/en/rest/releases/releases#get-the-latest-release), the exact versioned installer name and GitHub's SHA-256 digest. This integrity check depends on the security of the publishing account. Forks should change the repository constant in `src/Updates.cs`, the installer identity and the donation settings before distributing a build.
