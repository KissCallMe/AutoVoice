<div align="center">

<img src="docs/brand/voice.svg" width="58" alt="" />

# AutoVoice

**Push-to-talk automático para League of Legends**

Gratuito · Código aberto · Detecção de voz offline

[![Release](https://img.shields.io/github/v/release/KissCallMe/AutoVoice?color=8054db&label=vers%C3%A3o)](https://github.com/KissCallMe/AutoVoice/releases/latest)
[![MIT](https://img.shields.io/badge/licen%C3%A7a-MIT-239865)](LICENSE)
![Windows x64](https://img.shields.io/badge/Windows-x64-2773be)
[![Downloads](https://img.shields.io/github/downloads/KissCallMe/AutoVoice/total?color=8054db)](https://github.com/KissCallMe/AutoVoice/releases)
[![Build](https://github.com/KissCallMe/AutoVoice/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/KissCallMe/AutoVoice/actions/workflows/build.yml)

<a href="https://github.com/KissCallMe/AutoVoice/releases/latest"><img src="docs/brand/download-pt.svg" width="475" alt="Baixar AutoVoice gratuitamente" /></a>

[Português (BR)](README.md) · [English (US)](README.en.md) · [YouTube](https://youtu.be/3XtlnLSC_ss) · [Pix & PayPal](docs/SUPPORT.md)

</div>

---

Fale com sua equipe sem segurar uma tecla. O AutoVoice detecta sua voz no PC, mantém o atalho pressionado durante a fala e solta a tecla quando você faz uma pausa.

<div align="center">

<img src="docs/screenshots/autovoice.gif" width="325" alt="O detector reconhece a fala, pressiona F24 e libera a tecla após a pausa" />

<sub>Teste local com uma amostra de fala. Observe “Voz detectada” e “Tecla pressionada” em verde.</sub>

</div>

## Vídeo oficial

[▶ Assistir ao vídeo oficial do AutoVoice no YouTube](https://youtu.be/3XtlnLSC_ss)

## Instalar

1. Abra a [versão mais recente](https://github.com/KissCallMe/AutoVoice/releases/latest) e procure **Assets**.
2. Baixe o **AutoVoice-Setup-…-x64.exe**. Feche o AutoVoice se ele já estiver aberto.
3. Execute o instalador. Deixe **Criar um atalho na Área de Trabalho** marcado, se quiser. Abra o AutoVoice pelo atalho ou pelo menu Iniciar.

Prefere usar sem instalar? Baixe **AutoVoice-…-win-x64.zip**, extraia tudo em uma pasta gravável e abra `AutoVoice.exe`. Mantenha os arquivos juntos. Os arquivos **Source code** são para desenvolvimento.

**Ambiente testado** · Windows 11 Pro x64 com acesso ao microfone. O Windows 10 ainda não foi testado. O .NET acompanha o aplicativo.

> [!IMPORTANT]
> O instalador não tem assinatura digital de editor. O Windows pode mostrar um aviso de editor desconhecido. Baixe os arquivos da [Release oficial](https://github.com/KissCallMe/AutoVoice/releases/latest) e confira o hash antes de executar. Não desative proteções do Windows.

<details>
<summary>Como verificar o SHA-256 no PowerShell</summary>

Baixe também o arquivo que termina em `-SHA256.txt`. Abra o PowerShell na pasta de download e ajuste o nome do arquivo conforme a versão.

```powershell
Get-FileHash -Algorithm SHA256 .\AutoVoice-Setup-1.3.1-x64.exe
```

Compare os 64 caracteres com a linha do mesmo arquivo no documento de hashes. Se houver diferença, não execute. Um hash correspondente confirma a integridade em relação à publicação, sem autenticar a identidade do editor.

</details>

## Configurar o chat de voz do LoL

1. Clique na tecla roxa e pressione a tecla desejada. O padrão é **X**.
2. No LoL, abra **Opções → Atalhos → Voz** e configure **a mesma tecla** em **Pressione para falar (equipe)**. Clique em **Salvar**.
3. No AutoVoice, clique em **Testar**. Fale com o receptor em primeiro plano e confira os eventos de pressão e liberação. Feche o receptor.
4. Em ambientes que permitam esse tipo de entrada, clique em **Ativar**. O aplicativo procura a partida e o lobby. Quando aparecer **Aguardando foco**, selecione a janela autorizada.

<img src="docs/screenshots/pt-BR-guide.png" width="740" alt="O número 1 indica Atalhos e o 2 circula o X da linha Pressione para falar (equipe)" />

**Para parar, use Desativar ou Ctrl + Alt + F10.** Desative antes de digitar no chat. O AutoVoice não diferencia uma caixa de texto de outras áreas da mesma janela.

<details>
<summary>Ver a tela inicial e as configurações</summary>

<img src="docs/screenshots/pt-BR-home.png" width="335" alt="Tecla para falar" /> <img src="docs/screenshots/pt-BR-options.png" width="335" alt="Configurações do AutoVoice" />

</details>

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
- Aplicativos elevados ou com entrada própria podem ignorar o envio. O detector pode perder o início de uma fala baixa ou reconhecer vozes nos alto-falantes.
- Se o jogo não for localizado, abra **Configurações → Aplicativos autorizados** e use a seleção manual. Se não houver sinal, confira a permissão de microfone do Windows.

## Participar

[Relatar um problema ou sugerir uma melhoria](https://github.com/KissCallMe/AutoVoice/issues/new/choose) · [Compilar e testar](CONTRIBUTING.md) · [Apoiar com Pix ou PayPal](docs/SUPPORT.md)

O código próprio usa a [licença MIT](LICENSE). Modelos, bibliotecas, marcas e captura do jogo mantêm seus respectivos direitos. Consulte os [avisos de terceiros](docs/AVISOS.txt).

[Segurança e relatos privados](SECURITY.md) · [Guia completo](docs/GUIDE.md) · [Testes](TEST_REPORT.md)
