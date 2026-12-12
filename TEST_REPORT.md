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
