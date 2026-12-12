using System;
using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using System.Collections.Generic;

namespace Voice;

static class Lang {
    internal const string Portuguese="pt-BR", English="en-US";
    internal static string Detect(CultureInfo culture) =>
        culture.TwoLetterISOLanguageName=="pt" ? Portuguese : English;
    internal static readonly string Default=Detect(CultureInfo.CurrentUICulture);
    internal static string Current {get; private set;}=Default;
    internal static bool Pt=>Current==Portuguese;
    internal static string T(string pt,string en)=>Pt?pt:en;

    internal static void Set(string locale){
        Current=locale==Portuguese?Portuguese:English;
        CultureInfo.CurrentUICulture=CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo(Current);
        if(Application.Current is not null)
            foreach(var pair in Labels)Application.Current.Resources[pair.Key]=T(pair.Value.Pt,pair.Value.En);
    }
    internal static void Apply(Window window) =>
        window.Language=XmlLanguage.GetLanguage(Current);

    internal static readonly Dictionary<string,(string Pt,string En)> Labels=new(){
        ["GuideTitle"]=("Onde configurar no LoL","Where to set the key in LoL"),
        ["GuideStep"]=("Opções  ›  Atalhos  ›  Voz","Options  ›  Hotkeys  ›  Voice"),
        ["SeeGuide"]=("Ver onde configurar no LoL","Show me where in LoL"),
        ["KeyHeading"]=("Tecla para falar","Push-to-talk key"),
        ["KeyMatch"]=("No LoL, use a mesma tecla em “Pressione para falar (equipe)”.","In LoL, use this same key for “Push to Talk (Team)”."),
        ["ChangeKey"]=("Clique na tecla para trocar","Click the key to change it"),
        ["ChooseApp"]=("Escolher aplicativo","Choose app"),
        ["General"]=("Configurações","Settings"),
        ["AudioSettings"]=("Detecção de voz","Voice detection"),
        ["Performance"]=("Diagnóstico","Diagnostics"),
        ["SettingsTip"]=("Configurações e diagnóstico","Settings and diagnostics"),
        ["TestButton"]=("Testar","Test"),
        ["Activate"]=("Ativar","Enable"),
        ["Microphone"]=("Microfone","Microphone"),
        ["RefreshTip"]=("Atualizar dispositivos","Refresh devices"),
        ["ModeTitle"]=("Modo de operação","Operating mode"),
        ["KeyTitle"]=("Tecla PTT","PTT key"),
        ["KeyTip"]=("Clique e pressione uma tecla ou botão lateral","Click, then press a key or a side mouse button"),
        ["KeyState"]=("Estado da tecla","Key state"),
        ["Sensitivity"]=("Sensibilidade","Sensitivity"),
        ["ReleaseTime"]=("Tempo de liberação","Release delay"),
        ["CalibrateButton"]=("Calibrar","Calibrate"),
        ["Silence"]=("Fique em silêncio por 3 segundos.","Stay silent for 3 seconds."),
        ["AutoCheckText"]=("Verificar atualizações ao abrir","Check for updates at startup"),
        ["CheckNowText"]=("Verificar atualizações","Check for updates"),
        ["AutoLeagueText"]=("Detectar LoL ao ativar (partida e lobby)","Detect LoL on enable (match and lobby)"),
        ["Allowed"]=("Aplicativos autorizados","Allowed apps"),
        ["FocusHint"]=("Ao sair da janela permitida, a tecla é liberada.","The key is released when the allowed window loses focus."),
        ["AddAppText"]=("Adicionar .exe","Add .exe"),
        ["RemoveText"]=("Remover","Remove"),
        ["AnyText"]=("Qualquer aplicativo externo nesta sessão","Any external app for this session"),
        ["Emergency"]=("Emergência  ·  Ctrl + Alt +","Emergency stop  ·  Ctrl + Alt +"),
        ["Confirmation"]=("Confirmação da fala","Speech confirmation"),
        ["FilterText"]=("Atenuar ruído grave do microfone","Reduce low-frequency microphone noise"),
        ["TrayText"]=("Minimizar para a bandeja","Minimize to the system tray"),
        ["StartupText"]=("Iniciar com o Windows, sempre desativado","Start with Windows, always disabled"),
        ["QuietText"]=("Abrir na bandeja","Start in the system tray"),
        ["MotionText"]=("Suavizar animação do medidor","Smooth the meter animation"),
        ["LanguageTitle"]=("Idioma","Language"),
        ["SupportTitle"]=("Apoie o projeto","Support the project"),
        ["SupportIntro"]=("O AutoVoice é 100% gratuito e sempre será! Se você gosta do aplicativo, considere apoiar seu desenvolvimento com uma doação voluntária.",
                           "AutoVoice is 100% free and always will be! If you enjoy using the app, consider supporting its development with a voluntary donation."),
        ["Scan"]=("Escaneie com o app do seu banco e escolha o valor.","Scan with your banking app and choose an amount."),
        ["Recipient"]=("Beneficiário","Recipient"),
        ["Bank"]=("Banco","Bank"),
        ["CopyKey"]=("Copiar chave Pix","Copy Pix key"),
        ["CopyCode"]=("Copiar Pix Copia e Cola","Copy Pix payment code"),
        ["PayPalText"]=("Doar com PayPal","Donate with PayPal"),
        ["Browser"]=("Abre o PayPal no navegador padrão.","Opens PayPal in your default browser."),
        ["PayPalIntro"]=("Escolha o valor da doação no site seguro do PayPal.","Choose your donation amount on PayPal’s secure website."),
        ["CloseText"]=("Fechar","Close"),
        ["PixHeading"]=("Pix  ·  Brasil","Pix  ·  Brazil"),
        ["PayPalHeading"]=("PayPal  ·  Internacional","PayPal  ·  International"),
        ["QrLabel"]=("QR Code Pix sem valor fixo","Pix QR code with no preset amount")
    };

    // Stored messages are translated at display time so existing warnings switch too.
    internal static string Message(string value) => Pt ? value : value switch {
        "Preferências inválidas. Padrões restaurados."=>"Invalid preferences. Defaults restored.",
        "Windows recusou a liberação. Solte a tecla manualmente."=>"Windows blocked key release. Release the key manually.",
        "Entrada recusada pelo Windows. Transmissão interrompida."=>"Windows blocked input. Transmission stopped.",
        "Escolha um atalho diferente da tecla PTT."=>"Choose a shortcut different from the PTT key.",
        "Calibrando o ambiente…"=>"Calibrating ambient noise…",
        "Tecla indisponível ou reservada para emergência."=>"Unavailable key or reserved emergency shortcut.",
        "Emergência acionada. Transmissão desativada."=>"Emergency stop triggered. Transmission disabled.",
        "Sessão bloqueada ou desconectada."=>"Session locked or disconnected.",
        "Suspensão detectada."=>"System sleep detected.",
        "Não foi possível salvar. Use uma pasta com permissão de escrita."=>"Could not save. Use a writable folder.",
        "Calibração interrompida. Repita em silêncio."=>"Calibration stopped. Try again in silence.",
        "Falha ao liberar a tecla anterior."=>"Could not release the previous key.",
        "Escolha um modo de transmissão."=>"Select a transmission mode.",
        "Atalho de emergência indisponível. Confira as configurações."=>"Emergency shortcut unavailable. Check settings.",
        "Selecione um microfone disponível."=>"Select an available microphone.",
        "Adicione um aplicativo autorizado antes de ativar."=>"Add an allowed app before enabling transmission.",
        "Monitor da tecla indisponível. Ativação bloqueada."=>"Key monitor unavailable. Activation blocked.",
        "Proteção encerrada. Ative novamente."=>"Recovery process stopped. Enable again.",
        "Sem dados do microfone."=>"No microphone data.",
        "Falha na captura. Tentando reconectar…"=>"Capture failed. Reconnecting…",
        "Microfone indisponível. Verifique as permissões e o dispositivo."=>"Microphone unavailable. Check the device and its permissions.",
        "Não foi possível listar os microfones."=>"Could not list microphones.",
        "Não foi possível alterar a inicialização."=>"Could not change startup settings.",
        "Falha inesperada. Transmissão interrompida."=>"Unexpected error. Transmission stopped.",
        _=>value
    };
}
