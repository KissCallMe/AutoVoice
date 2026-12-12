# AutoVoice 1.3.1 · 12/12/2026

## Português

- Windows 11 Pro x64. A interface passou em 56 verificações com os dois idiomas. A barra vertical teve largura total de 14 unidades WPF. A passagem de página, a chegada ao último ajuste e o retorno ao topo foram verificados nos dois idiomas.
- O GIF mostra o painel WPF da 1.3.0 em modo de teste com uma amostra pública do Silero no lugar do microfone. O receptor independente registrou três pares de pressão e liberação de F24. A animação contém 68 quadros e nenhum áudio.
- Os três anexos da versão 1.3.0 foram baixados e comparados com os hashes locais. Ao recompilar a tag, 296 arquivos coincidiram byte a byte, incluindo os binários. O guia e três textos de licença coincidiram após normalizar quebras de linha e espaços finais. Essa comparação não demonstra reprodutibilidade do empacotador do instalador.
- Na versão 1.3.1, os 300 arquivos do ZIP foram comparados com a pasta de publicação. O fluxo [Windows build and tests](https://github.com/KissCallMe/AutoVoice/actions/workflows/build.yml) compila o aplicativo e executa a suíte offline de atualização. Testes visuais e do receptor são locais.

## English

- Windows 11 Pro x64. The interface passed 56 checks across both languages. The vertical scrollbar measured 14 WPF units. Page down, reaching the last setting and returning to the top worked in both languages.
- The GIF shows the 1.3.0 WPF window in test mode using a public Silero speech sample instead of microphone input. The independent receiver logged three F24 down/up pairs. The animation has 68 frames and no audio.
- All three 1.3.0 assets matched the local checksums. Rebuilding the tag produced 296 identical files including all binaries. The guide and three license files matched after normalizing line endings and trailing whitespace. This does not prove a reproducible installer build.
- All 300 files in the 1.3.1 ZIP matched the publish directory. Windows CI builds the app and runs the offline update suite. Visual and receiver checks run locally.

---

# Validação pública · AutoVoice 1.3.0

## Windows 11 x64

| Área | Evidência |
| --- | --- |
| Atualizações | 16 verificações locais. Versão atual, nova, antiga, rascunho, prévia, origem inválida, hash, tamanho, redirecionamento e cancelamento. |
| Interface | 48 verificações com preferências de teste, PT-BR, EN-US, bandeja, modo manual, guia, apoio voluntário, aviso de atualização, cancelamento e receptor local. |
| Pix | ZXing leu as duas imagens do aplicativo. Os 148 bytes correspondem ao código copiado. CRC16 0067, sem valor predefinido. Não houve pagamento. |

Os ensaios de detecção dos dois executáveis do LoL e de seleção manual foram realizados na versão 1.2. O instalador 1.2 foi exercitado com e sem atalho em uma compilação de teste com identificador de sessão separado. A detecção de voz e o envio foram avaliados em receptor independente, fora de jogos. A validação não garante aceitação da entrada por aplicativos de terceiros.

## Verificação após a publicação

- A página [releases/latest](https://github.com/KissCallMe/AutoVoice/releases/latest) direcionou para a tag v1.3.0. A partir de uma consulta sem autenticação, o verificador reconheceu a versão atual e detectou a atualização ao simular uma versão anterior.
- O teste baixou o instalador público pelo caminho usado pelo aplicativo. O arquivo coincidiu com o SHA-256 da compilação local. Execute os testes de atualização com o argumento adicional `live` e o hash esperado como segundo argumento para repetir a consulta enquanto esta versão for a mais recente.
- O instalador 1.3.0 foi executado em diretório isolado. Os 300 arquivos conferiram com o manifesto. O atalho do menu Iniciar apontou para o destino correto. A desinstalação removeu o registro e o atalho de teste, mantendo um atalho preexistente da Área de Trabalho. A cópia interativa das preferências não foi exercitada no modo silencioso.

## Teste de uso no League of Legends

Em 12/12/2026, o responsável pelo projeto relatou que testou o AutoVoice durante uma partida e no chat de voz do lobby. O aplicativo funcionou nos dois casos. Esse relato é independente dos testes automatizados com o receptor local.

## Limites

Não foram realizados testes de compatibilidade com o Vanguard, testes no Windows 10 ou transações bancárias. A detecção pode ultrapassar 100 ms em fala baixa, além do atraso próprio do chat. O foco não identifica campos de texto. Consulte [o guia](docs/GUIDE.md) e [como reproduzir os testes](CONTRIBUTING.md).
