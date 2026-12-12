using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using QRCoder;
using static Voice.Lang;

namespace Voice;

static class Donations {
    public const string PayPal="https://www.paypal.com/donate/?hosted_button_id=UDQWQXFRE3GLE";
    public const string Key="743f58d9-c739-4ca4-87e2-8f626b4c4ea1";
    public const string Name="Alexandre Martins Freitas",Bank="Bradesco",City="ITURAMA";
    public static readonly string Payload=Build();
    static string Field(string tag,string value){
        int n=Encoding.UTF8.GetByteCount(value);
        if(n>99||n==0)throw new InvalidDataException();
        return tag+n.ToString("D2",System.Globalization.CultureInfo.InvariantCulture)+value;
    }
    static string Build(){
        string account=Field("00","br.gov.bcb.pix")+Field("01",Key);
        string body=Field("00","01")+Field("26",account)+Field("52","0000")+Field("53","986")+
            Field("58","BR")+Field("59",Name.ToUpperInvariant())+Field("60",City)+Field("62",Field("05","***"))+"6304";
        // CRC-16/CCITT-FALSE, including the CRC field ID and length.
        int crc=0xffff;
        foreach(byte b in Encoding.UTF8.GetBytes(body)){
            crc^=b<<8;
            for(int bit=0;bit<8;bit++)crc=((crc<<1)^((crc&0x8000)!=0?0x1021:0))&0xffff;
        }
        return body+crc.ToString("X4");
    }
    public static BitmapImage CreateImage(){
        using var data=QRCodeGenerator.GenerateQrCode(Payload,QRCodeGenerator.ECCLevel.M);
        using var qr=new PngByteQRCode(data);
        using var stream=new MemoryStream(qr.GetGraphic(8,true));
        var image=new BitmapImage();
        image.BeginInit();image.CacheOption=BitmapCacheOption.OnLoad;image.StreamSource=stream;
        image.EndInit();image.Freeze();return image;
    }
}

public partial class SupportWindow:Window {
    readonly DispatcherTimer feedbackTimer=new(){Interval=TimeSpan.FromSeconds(3)};
    public SupportWindow(){
        InitializeComponent();Lang.Apply(this);
        MaxHeight=Math.Max(300,SystemParameters.WorkArea.Height-24);
        OwnerName.Text=Donations.Name;BankName.Text=Donations.Bank;PixKey.Text=Donations.Key;
        if(!Pt){Methods.Children.Remove(PayTab);Methods.Children.Insert(0,PayTab);}
        PixTab.Click+=(_,_)=>SelectMethod(true);
        PayTab.Click+=(_,_)=>SelectMethod(false);
        CopyKeyButton.Click+=(_,_)=>Copy(Donations.Key,T("✓ Chave Pix copiada","✓ Pix key copied"));
        CopyCodeButton.Click+=(_,_)=>Copy(Donations.Payload,T("✓ Código Pix copiado","✓ Pix code copied"));
        PayButton.ToolTip=Donations.PayPal;
        PayButton.Click+=(_,_)=>{
            try{Process.Start(new ProcessStartInfo(Donations.PayPal){UseShellExecute=true})?.Dispose();
                Notify(T("PayPal aberto no navegador.","PayPal opened in your browser."));}
            catch{Notify(T("Não foi possível abrir o navegador.","Could not open your browser."),true);}
        };
        feedbackTimer.Tick+=(_,_)=>{feedbackTimer.Stop();Feedback.Text="";};
        Closed+=(_,_)=>feedbackTimer.Stop();
        SelectMethod(Pt);
    }
    void SelectMethod(bool pix){
        feedbackTimer.Stop();Feedback.Text="";
        PixPanel.Visibility=pix?Visibility.Visible:Visibility.Collapsed;
        PayPanel.Visibility=pix?Visibility.Collapsed:Visibility.Visible;
        PixTab.Background=pix?new SolidColorBrush(Color.FromRgb(29,100,91)):Brushes.Transparent;
        PayTab.Background=pix?Brushes.Transparent:new SolidColorBrush(Color.FromRgb(0,67,150));
        if(pix&&Qr.Source==null){
            try{Qr.Source=Donations.CreateImage();}
            catch{Notify(T("QR indisponível. Copie o código Pix.","QR unavailable. Copy the Pix code instead."),true);}
        }
    }
    void Notify(string message,bool failed=false){
        Feedback.Text=message;Feedback.Foreground=failed?Brushes.Salmon:Brushes.MediumSpringGreen;
        feedbackTimer.Stop();feedbackTimer.Start();
    }
    void Copy(string value,string success){
        try{Clipboard.SetText(value);Notify(success);}
        catch{Notify(T("Não foi possível copiar. Tente novamente.","Could not copy. Try again."),true);}
    }
}
