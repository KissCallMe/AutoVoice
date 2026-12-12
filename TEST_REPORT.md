# Validação pública · AutoVoice 1.3.0

## Windows 11 x64

| Área | Evidência |
| --- | --- |
| Atualizações | 16 verificações locais. Versão atual, nova, antiga, rascunho, prévia, origem inválida, hash, tamanho, redirecionamento e cancelamento. |
| Interface | 48 verificações com preferências de teste, PT-BR, EN-US, bandeja, modo manual, guia, apoio voluntário, aviso de atualização, cancelamento e receptor local. |
| Pix | ZXing leu as duas imagens do aplicativo. Os 148 bytes correspondem ao código copiado. CRC16 0067, sem valor predefinido. Não houve pagamento. |

Os ensaios de detecção dos dois executáveis do LoL e de seleção manual foram realizados na versão 1.2. O instalador 1.2 foi exercitado com e sem atalho em uma compilação de teste com identificador de sessão separado. A detecção de voz e o envio foram avaliados em receptor independente, fora de jogos. A validação não garante aceitação da entrada por aplicativos de terceiros.

## Limites

Sem teste em partida, validação do Vanguard, máquina com Windows 10 ou teste bancário. A detecção pode ultrapassar 100 ms em fala baixa, além do atraso próprio do chat. O foco não identifica campos de texto. Consulte [o guia](docs/GUIDE.md) e [como reproduzir os testes](CONTRIBUTING.md).
