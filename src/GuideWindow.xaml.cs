using System;
using System.Windows;
using static Voice.Lang;
namespace Voice;

public partial class GuideWindow:Window {
    public GuideWindow(string key){
        InitializeComponent();Lang.Apply(this);
        Width=Math.Min(Width,SystemParameters.WorkArea.Width-20);
        Height=Math.Min(Height,SystemParameters.WorkArea.Height-20);
        KeyStep.Text=T($"Pressione para falar (equipe)  →  {key}",$"Push to Talk (Team)  →  {key}");
        Footnote.Text=T($"Na imagem, o atalho é X. Selecione o campo marcado, pressione {key} e clique em Salvar.",
            $"The example shows X. Select the highlighted field, press {key}, then click Save.");
    }
}
