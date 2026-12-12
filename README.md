<div align="center">

# AutoVoice

**Push-to-talk automático para League of Legends e outros aplicativos no Windows**

[**Baixar o AutoVoice para Windows x64**](https://github.com/KissCallMe/AutoVoice/releases/latest) · [English](README.en.md) · [Guia completo](docs/GUIDE.md) · [Suporte](https://github.com/KissCallMe/AutoVoice/issues) · [Apoiar com Pix ou PayPal](docs/SUPPORT.md)

<img src="docs/screenshots/pt-BR-home.png" width="335" alt="AutoVoice com a tecla X para falar" />&nbsp;&nbsp;<img src="docs/screenshots/pt-BR-options.png" width="335" alt="Configurações de microfone e detecção do LoL" />

</div>

O AutoVoice detecta sua voz no próprio computador. Quando você fala, ele segura a tecla do chat de voz. Quando você para, ele solta a tecla. Você pode conversar sem tirar a mão do mouse ou manter um botão pressionado.

Gratuito e de código aberto, com interface em português do Brasil e inglês. A detecção funciona offline, sem cadastro e sem gravar conversas.

## Instalar

1. Abra a [versão mais recente](https://github.com/KissCallMe/AutoVoice/releases/latest) e procure **Assets**.
2. Baixe o **AutoVoice-Setup-…-x64.exe**. Feche o AutoVoice se ele já estiver aberto.
3. Execute o instalador. Deixe **Criar um atalho na Área de Trabalho** marcado, se quiser. Abra o AutoVoice pelo atalho ou pelo menu Iniciar.

Prefere usar sem instalar? Baixe **AutoVoice-…-win-x64.zip**, extraia tudo em uma pasta gravável e abra `AutoVoice.exe`. Mantenha os arquivos juntos. Os arquivos **Source code** são para desenvolvimento.

Requer Windows 10 ou 11 x64 e acesso ao microfone. O pacote já inclui o ambiente .NET. O instalador não possui assinatura digital de editor. Confira a origem do download e o arquivo SHA-256 da Release.

## Configurar o chat de voz do LoL

1. Clique na tecla roxa e pressione a tecla desejada. O padrão é **X**.
2. No LoL, abra **Opções → Atalhos → Voz** e configure **a mesma tecla** em **Pressione para falar (equipe)**. Clique em **Salvar**.
3. No AutoVoice, clique em **Testar**. Fale com o receptor em primeiro plano e confira os eventos de pressão e liberação. Feche o receptor.
4. Em ambientes que permitam esse tipo de entrada, clique em **Ativar**. O aplicativo procura a partida e o lobby. Quando aparecer **Aguardando foco**, selecione a janela autorizada.

<img src="docs/screenshots/pt-BR-guide.png" width="740" alt="O número 1 indica Atalhos e o 2 circula o X da linha Pressione para falar (equipe)" />

**Para parar, use Desativar ou Ctrl + Alt + F10.** Desative antes de digitar no chat. O AutoVoice não diferencia uma caixa de texto de outras áreas da mesma janela.

## Ajustar o microfone

| Modo | Quando usar |
| --- | --- |
| Inteligente | Padrão recomendado. O Silero VAD identifica fala localmente. |
| Por volume | Ativa acima do nível de som escolhido. Ruídos também podem disparar a tecla. |
| Microfone aberto | Mantém a tecla pressionada enquanto a janela está autorizada e a captura está ativa. |
| Desativado | Impede a emissão de teclas. |
| Teste local | Limita a saída ao receptor independente do AutoVoice. |

Na engrenagem, escolha microfone, idioma, sensibilidade e tempo de liberação. Se as palavras ficarem cortadas, aumente o tempo de liberação. Se houver ativações por ruído, use fones e faça a calibração em silêncio. Consulte o [guia completo](docs/GUIDE.md).

## Atualizações e privacidade

Ao abrir, o aplicativo consulta a [última Release estável](https://github.com/KissCallMe/AutoVoice/releases/latest) do GitHub. Você decide se quer baixar e executar o instalador. O aplicativo confere o tamanho e o SHA-256 informado pelo GitHub. Para desativar a consulta automática ou verificar manualmente, abra a engrenagem.

O áudio fica na memória do computador. A consulta envia uma requisição de rede ao GitHub, sem áudio nem preferências. O botão PayPal abre o navegador. O Pix é gerado localmente. Sem internet, a detecção continua funcionando. Atualizações pelo instalador mantêm os ajustes existentes. Para continuar usando o ZIP, preserve `preferencias.json` ao atualizar.

## Problemas conhecidos e Vanguard

- O AutoVoice é um projeto independente, sem vínculo ou aprovação da Riot Games. **Não há garantia de compatibilidade com League of Legends ou Vanguard, nem de ausência de penalidades.** Consulte as regras aplicáveis. Se o destino bloquear a entrada, respeite o bloqueio.
- A localização dos executáveis foi testada. O uso em partida e a comunicação por voz no lobby não foram validados. O AutoVoice não cria canais de voz e depende dos recursos que o jogo disponibiliza.
- Aplicativos elevados ou com entrada própria podem ignorar o envio. O detector pode perder o início de uma fala baixa ou reconhecer vozes nos alto-falantes.
- Se o jogo não for localizado, abra **Configurações → Aplicativos autorizados** e use a seleção manual. Se não houver sinal, confira a permissão de microfone do Windows.

## Participar

[Relatar um problema ou sugerir uma melhoria](https://github.com/KissCallMe/AutoVoice/issues/new/choose) · [Compilar e testar](CONTRIBUTING.md) · [Apoiar com Pix ou PayPal](docs/SUPPORT.md)

O código próprio usa a [licença MIT](LICENSE). Modelos, bibliotecas, marcas e captura do jogo mantêm seus respectivos direitos. Consulte os [avisos de terceiros](docs/AVISOS.txt).
