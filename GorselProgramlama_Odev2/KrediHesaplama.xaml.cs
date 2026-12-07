namespace GorselProgramlama_Odev2;

public partial class KrediHesaplama : ContentPage
{
    public KrediHesaplama()
    {
        InitializeComponent();
       
        vadelbl.Text = ((int)sldVade.Value).ToString();
       
    }

    
    private void sldVade_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        int vade = (int)Math.Round(e.NewValue);
        vadelbl.Text = vade.ToString();
    }

    
    private async void HesaplaButton_Clicked(object sender, EventArgs e)
    {
        
        if (picker.SelectedItem == null)
        {
            await DisplayAlert("Uyarı", "Lütfen bir kredi türü seçiniz.", "Tamam");
            return;
        }

        
        if (!double.TryParse(krediTutariEntry.Text, out double tutar) || tutar <= 0)
        {
            await DisplayAlert("Hata", "Lütfen geçerli bir kredi tutarı giriniz.", "Tamam");
            return;
        }

        
        if (!double.TryParse(faizOraniEntry.Text, out double oran) || oran <= 0)
        {
            await DisplayAlert("Hata", "Lütfen geçerli bir faiz oranı giriniz.", "Tamam");
            return;
        }

       
      
        double kkdf = 0;
        double bsmv = 0;

        if(picker.SelectedItem.ToString() == "İhtiyaç Kredisi")
        {
            kkdf = 0.15; 
            bsmv = 0.10; 
        }
        else if(picker.SelectedItem.ToString() == "Konut Kredisi")
        {
            kkdf = 0;    
            bsmv = 0;    
        }
        else if(picker.SelectedItem.ToString() == "Taşıt Kredisi")
        {
            kkdf = 0.15; 
            bsmv = 0.05; 
        }
        else if(picker.SelectedItem.ToString() == "Ticari Kredisi")
        {
            kkdf = 0;    
            bsmv = 0.05; 
        }


        int vade = int.Parse(vadelbl.Text);
        double brutFaiz = ((oran + (oran * bsmv) + (oran * kkdf)) / 100);
        double taksit = ((Math.Pow(1 + brutFaiz, vade) * brutFaiz) / (Math.Pow(1 + brutFaiz, vade) - 1)) * tutar;
        double toplam = taksit * vade;
        double toplamFaiz = toplam - tutar;
    
        aylikTaksitLabel.Text = $"Aylık Taksit: {taksit:N2} ₺";
        toplamOdemeLabel.Text = $"Toplam Ödeme: {toplam:N2} ₺";
        toplamFaizLabel.Text = $"Toplam Faiz: {toplamFaiz:N2} ₺";
    }
}