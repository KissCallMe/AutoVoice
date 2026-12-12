# AutoVoice 1.3.1 • Windows x64

Português (Brasil) · English below

Gratuito. O AutoVoice detecta sua voz localmente e mantém uma tecla de comunicação pressionada enquanto você fala. Use apenas onde a automação de entrada é permitida.

## Instalação e atualizações

Baixe a versão mais recente em https://github.com/KissCallMe/AutoVoice/releases/latest. Feche o AutoVoice antes de instalar. O instalador não tem assinatura de editor. Compare seu SHA-256 com o arquivo da mesma Release antes de executar. Se houver divergência, não instale. O instalador inclui o menu Iniciar e oferece um atalho na Área de Trabalho. O ZIP é opcional e independente. Na primeira instalação, o assistente pode importar as preferências da pasta AutoVoice na Área de Trabalho, se encontradas. Desinstale pelas Configurações do Windows. O arquivo de preferências permanece para uma reinstalação.

Ao abrir, o AutoVoice consulta a versão estável mais recente no GitHub. A consulta é opcional na engrenagem e não transmite som ou preferências. Sem internet, use normalmente. Quando aparecer Atualizar, confirme para baixar e verificar o instalador antes de abri-lo. A versão portátil continua separada. Para permanecer portátil, extraia o novo ZIP preservando preferencias.json.

## Comece aqui

1. Extraia todo o ZIP em uma pasta gravável e abra AutoVoice.exe. Mantenha os demais arquivos juntos. Não é preciso instalar o .NET ou executar como administrador. Se estiver atualizando, feche a versão anterior e preserve o arquivo preferencias.json ao lado do novo executável.
2. Veja a tecla roxa. O padrão é X. Para mudar, clique nela e pressione a nova tecla ou um botão lateral do mouse. Esc cancela. Escolha um atalho sem outra função.
3. Configure a MESMA tecla no aplicativo de destino. No LoL, abra Opções → Atalhos → Voz → Pressione para falar (equipe). Clique no campo, pressione a tecla e clique em Salvar. Evite a linha de grupo. Em “Ver onde configurar no LoL”, o número 1 indica ATALHOS e o 2 circula o X de exemplo. O guia acompanha a tecla escolhida. O AutoVoice não muda o jogo.
4. Para conferir, clique em Testar e fale com o receptor em foco. Verifique PRESSIONADA ao falar e LIBERADA após a pausa. Para Mouse 4 ou 5, mantenha o ponteiro sobre o receptor. Feche o receptor para retornar ao modo anterior.
5. Clique em Ativar. O AutoVoice procura a partida e o lobby do LoL, mesmo com o cliente fechado. Quando aparecer “Aguardando foco”, abra ou selecione a janela autorizada. Para parar ao digitar no chat, use Desativar. O filtro identifica o aplicativo, inclusive seus campos de texto.
6. Para parar, clique em Desativar ou pressione Ctrl + Alt + F10. Para encerrar a captura, feche o AutoVoice ou use Encerrar na bandeja. Um clique duplo no ícone reabre a janela.

## Configurações e idioma

Na primeira abertura sem idioma salvo, o AutoVoice usa português se a interface do Windows estiver em português e inglês nos demais casos. Engrenagem → Idioma troca imediatamente entre Português (Brasil) e English (US). Os nomes dos dispositivos e as janelas nativas de arquivos dependem do Windows.

O microfone padrão e o modo Inteligente já vêm selecionados em instalações novas. O medidor funciona mesmo com a tecla desativada. Na engrenagem, você pode escolher outro microfone, ver o diagnóstico ou clicar em Calibrar e ficar em silêncio por três segundos. Se o atalho de emergência estiver ocupado, altere a tecla de função antes de ativar.

## Detecção automática do LoL

Ativar, inclusive pela bandeja, procura Game\League of Legends.exe e LeagueClientUx.exe na mesma instalação. Se apenas um existir, o AutoVoice habilita o encontrado. Após instalar ou mover o jogo, desative e ative de novo. Confira os nomes em Configurações → Aplicativos autorizados. Passe o mouse sobre um nome para ver o caminho completo.

Os caminhos automáticos são verificados novamente a cada ativação. Aplicativos adicionados manualmente continuam autorizados até a remoção. Para usar somente a lista manual, desmarque Detectar LoL ao ativar. Remover uma entrada detectada também desmarca a opção e mantém a outra entrada na lista manual. Se não houver destino disponível nem caminho salvo, a seleção manual será aberta. Use Procurar .exe se necessário. O modo Teste continua restrito ao receptor.

A ativação não abre o jogo nem altera suas configurações. A tecla só é enviada quando uma janela permitida tem foco.

## Apoio voluntário

O coração abre Apoie o projeto. A tela prioriza Pix em português e PayPal em inglês. Os dois métodos estão sempre disponíveis. O QR Pix é gerado localmente para Iturama, sem valor fixo. Escaneie ou copie a chave ou o Pix Copia e Cola. Confira Alexandre Martins Freitas e Bradesco no seu banco antes de confirmar. O botão do PayPal abre o navegador e exige internet para acessar o site. A detecção funciona offline, sem conta, anúncios ou telemetria do AutoVoice. Todas as funções são gratuitas. Abrir o guia ou o apoio desativa o envio por segurança. Use Ativar para retomar.

## Ajustes

- Inteligente usa Silero VAD. Aumentar a sensibilidade reduz o limiar de confiança. O padrão é 50%. O detector aceita uma confiança menor para manter fala já iniciada.
- Por volume usa dBFS com histerese de 5 dB. Um limiar mais negativo aceita sons mais fracos, inclusive ruídos.
- Microfone aberto mantém PTT pressionado enquanto ativo, com áudio saudável e foco permitido. Desative antes de escrever.
- Desativado impede a emissão de entradas. Teste local limita a emissão ao processo receptor e utiliza VAD.
- A confirmação exige de 32 a 320 ms de blocos positivos consecutivos. A liberação vai de 100 a 2.000 ms após o último bloco confirmado. Comece com 32 e 500 ms. Aumente a liberação se a tecla soltar entre palavras. Para falsos positivos, reduza a sensibilidade ou experimente 64 ms de confirmação.
- A atenuação de graves aplica um filtro passa-altas. Não elimina outras vozes. Use fones de ouvido, pois o detector pode reconhecer fala reproduzida em alto-falantes.
- A opção Qualquer aplicativo vale apenas na sessão atual e exige confirmação. Ela pode inserir letras em chats, documentos e senhas. O painel principal fica excluído. O filtro identifica o executável, sem distinguir campos de texto, abas ou conversas dentro dele.
- Preferências locais ficam em preferencias.json ao lado do executável. A permissão ampla e o estado ativo não são restaurados. Para redefinir, feche o programa e renomeie o JSON. Se optar pela inicialização com o Windows, desmarque a opção antes de mover ou remover a pasta. Essa opção usa a chave Run do usuário atual.
- Cinza indica desativação, roxo indica escuta ou espera por foco, verde indica transmissão e vermelho indica erro. Um clique duplo na bandeja restaura a janela.

## Compatibilidade e diagnóstico

Testado no Windows 11 Pro x64 com WASAPI compartilhado. Windows 10 não foi testado. Em caso de falha, confira a permissão de microfone para aplicativos da área de trabalho e se outro programa usa o dispositivo em modo exclusivo. Atualize a lista e selecione o dispositivo novamente. Após falha, o aplicativo tenta reabrir a captura e exige nova ativação. Se o padrão do Windows mudar, atualize a lista para reabrir o padrão.

Durante a ativação, o AutoVoice usa SetWindowsHookExW para distinguir a tecla ou o botão físico configurado dos eventos simulados. A verificação ocorre no processo do AutoVoice, sem injetar DLL, bloquear ou registrar a digitação. Ao segurar a mesma tecla, você assume o controle até soltá-la. Ctrl, Alt ou a tecla Windows pausam a emissão para evitar atalhos involuntários. Se o controlador parar de responder com a tecla pressionada, o processo auxiliar tenta soltá-la após cerca de 1,5 segundo. Em caso de erro, confira o estado da tecla antes de reativar.

O áudio passa por buffers em memória. Não há gravação permanente. O Windows pode exibir o indicador de uso do microfone enquanto o painel estiver aberto. Ao ativar, um segundo processo AutoVoice monitora somente a recuperação da tecla. O receptor de teste é outro processo e mostra os eventos recebidos na sua própria janela.

SendInput depende de foco, nível de integridade e aceitação pelo destino. Um envio aceito pelo Windows não confirma que o aplicativo recebeu ou utilizou o evento. Programas elevados, jogos com entrada direta, proteções e políticas de terceiros podem ignorá-lo. Respeite bloqueios. Não há garantia de autorização pela Riot, compatibilidade com League of Legends ou segurança perante o Vanguard. Verifique as regras aplicáveis antes de usar.

A detecção precisa de amostras de voz. A primeira sílaba pode ser cortada. O AutoVoice não recupera áudio anterior ao pressionamento nem controla o atraso do chat. A troca de foco pode coincidir com a emissão de um evento. Evite pressionar fisicamente a mesma tecla. Em falha de liberação, pare a transmissão, pressione e solte a tecla manualmente no ambiente seguro. O processo de proteção não cobre encerramento simultâneo de todos os processos, falha do sistema ou bloqueio de entrada pelo Windows.

## Código e compilação

Fontes em src, verificações em tests, documentos e publicação em docs. Consulte CONTRIBUTING.md no repositório. Para reproduzir em PowerShell 7 com .NET SDK 10, pacotes NuGet e Visual C++ 2022 Redistributable x64 disponíveis, execute `./docs/publicar.ps1 -Restaurar` na raiz do projeto. O script usa o arquivo de versões travadas e aceita -CRT para indicar a pasta Microsoft.VC143.CRT. A primeira restauração pode usar internet. A detecção funciona offline. A verificação de atualizações consulta o GitHub. Consulte docs/AVISOS.txt e Licencas na distribuição.


---

# English • AutoVoice 1.3.1

AutoVoice holds a push-to-talk key when you speak and releases it after a pause. Use it only in apps where simulated input is allowed.

## Installation and updates

Visit https://github.com/KissCallMe/AutoVoice/releases/latest. The installer has no publisher signature. Compare its SHA-256 with the checksum file from the same release before running it. Stop if they differ. Quit AutoVoice and run setup for a Start menu entry and an optional desktop shortcut. You can import portable settings from the AutoVoice folder on your desktop if detected. Uninstall through Windows Settings. Your preferences remain for reinstallation.

At launch AutoVoice checks GitHub for stable releases. You can disable this in Settings. No audio or preferences are uploaded. Detection works offline. Confirm the update to download, verify and start setup. To stay portable, extract the new ZIP and keep preferencias.json.

## Quick start

1. Extract the entire ZIP to a writable folder and run AutoVoice.exe as a standard user. Keep all files together. No .NET installation is required. To upgrade, quit the previous version and keep preferencias.json beside the new executable.
2. The purple key defaults to X. Click it and press another key or a side mouse button to change it. Esc cancels. Choose a key with no conflicting action.
3. Bind the same key in the target app. In LoL, open Options → Hotkeys → Voice → Push to Talk (Team), select the field, press the same key and save. The guide shows a Portuguese screenshot. Marker 1 identifies Hotkeys and marker 2 circles the example X on the team row. Follow the current binding shown in the guide. AutoVoice does not configure the game.
4. Click Test, keep the receiver focused and speak. Check for DOWN and UP after a pause. For side buttons, keep the pointer over the receiver. Closing it restores the previous mode.
5. Click Enable. AutoVoice looks for the LoL match and lobby even when the game is closed. When it says “Waiting for focus”, switch to the allowed window. Disable before typing in chat.
6. Click Disable or press Ctrl + Alt + F10 to stop. Double-click the tray icon to restore the main window. Close the app or choose Quit to stop microphone capture.

## Settings and troubleshooting

- Portuguese Windows display languages default to PT-BR. All other languages default to EN-US. Change Settings → Language at any time. The device names and system file picker follow Windows.
- New installs use the Windows default input and Smart mode. The local meter stays active while transmission is off. To calibrate, click Calibrate and stay silent for three seconds. If there is no signal, check desktop microphone access, shared mode and device selection. Refresh after changing the default device. Recovery after device failure requires enabling transmission again.
- Smart uses Silero VAD. Higher sensitivity accepts weaker speech. Volume mode uses a dBFS threshold with 5 dB hysteresis and may trigger on noise. Open mic continuously holds the key while allowed and audio is healthy. Disabled blocks input. Local test uses VAD only with the independent receiver. Start with 32 ms confirmation and 500 ms release. Increase confirmation up to 320 ms to reduce false triggers. Increase release toward 2,000 ms for longer pauses. Minimum release is 100 ms. The low-frequency filter cannot remove other voices. Headphones help.
- Keep the emergency shortcut available or change its function key in settings. Broad access applies only to the current session. It can type into documents, chats and passwords. Even an allowed app may contain text fields. Disable before typing. Holding the physical key takes priority. Ctrl, Alt or the Windows key pauses output. A helper process attempts release after a stall. If necessary, stop and manually press and release the key in a safe window.
- The activation state and broad permission are never restored. Local preferences live beside the executable. To reset them, quit and rename preferencias.json. Turn off optional Windows startup before moving the folder. Startup uses the current user's Run key.
- Tested on Windows 11 Pro x64. Windows 10 is untested. Audio is processed in memory without recording. WASAPI, local input hooks and SendInput depend on Windows permissions and focus. Low-volume speech can lose its first syllable. Focus changes can race input. Simultaneous process failures, OS failures or blocked events may prevent recovery. Elevated apps and games may ignore events. Respect restrictions. Riot does not endorse this project. Compatibility with Vanguard is not guaranteed.

## Automatic LoL detection

Enable from the main window or tray looks for Game\League of Legends.exe and LeagueClientUx.exe in the same installation. A partial installation enables only the file found. After moving the game, disable and enable again. Review Allowed apps in Settings and hover over a name for the full path. Automatic paths are checked on every enable. Manually added paths remain until removed.

Clear Detect LoL on enable to use the manual list only. Removing an automatically detected entry also turns detection off and keeps the remaining entry in the manual list. If no targets are found or saved, choose an app or browse for its .exe. Test mode stays restricted to the receiver. Detection does not start or modify the game.

## Optional support

All features are free. The heart opens Support the project with PayPal first in English and Pix first in Portuguese. Both are available. The static Pix QR is generated offline without a preset amount. You can copy the key or payment code. Verify Alexandre Martins Freitas and Bradesco in your banking app. PayPal opens your browser. Updates and PayPal require internet. The guide and support window stop transmission. Enable again to resume. Voice detection works offline without an account, advertising or app telemetry.
