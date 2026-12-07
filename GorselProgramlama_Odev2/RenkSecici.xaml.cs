namespace GorselProgramlama_Odev2;

public partial class RenkSecici : ContentPage
{
    public RenkSecici()
    {
        InitializeComponent();
        RenkAyarla();
    }

    
    private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        RenkAyarla();
    }

    private void RenkAyarla()
    {
       
        int r = (int)sldKirmizi.Value;
        int g = (int)sldYeşil.Value;
        int b = (int)sldMavi.Value;

      
        lblKirmizi.Text = r.ToString();
        lblYeşil.Text = g.ToString();
        lblMavi.Text = b.ToString();


        this.BackgroundColor = Color.FromRgb(r, g, b);
        lblHex.Text = $"#{r:X2}{g:X2}{b:X2}";
    }

    private async void BtnKopyala_Clicked(object sender, EventArgs e)
    {
        string renk_kodu = lblHex.Text;
        await Clipboard.SetTextAsync(renk_kodu);
        await DisplayAlert("Kopyalandı", $"{renk_kodu}", "OK");
    }

    private void BtnRastgele_Clicked(object sender, EventArgs e)
    {
        Random rnd = new Random();
        sldKirmizi.Value = rnd.Next(0, 256);
        sldYeşil.Value = rnd.Next(0, 256);
        sldMavi.Value = rnd.Next(0, 256);
    }
}


