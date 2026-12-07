namespace GorselProgramlama_Odev2;

public partial class Vki_Hesaplama : ContentPage
{
    public Vki_Hesaplama()
    {
        InitializeComponent();
        Hesapla();
    }

    private void kiloSlider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        Hesapla();
    }

    private void boySlider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        Hesapla();
    }

    
    private void Hesapla()
    {
        double kilo = Math.Round(kiloSlider.Value, 1);
        double boyCm = Math.Round(boySlider.Value, 1);

        kiloLabel.Text = $"{kilo} kg";
        boyLabel.Text = $"{boyCm} cm";

        
        double boyMetre = boyCm / 100.0;
        double vki = kilo / (boyMetre * boyMetre);

        
        string durum;
        if (vki < 16)
            durum = "İleri Düzeyde Zayıf";
        else if (vki <= 16.99)
            durum = "Orta Düzeyde Zayıf";
        else if (vki <= 18.49)
            durum = "Hafif Düzeyde Zayıf";
        else if (vki <= 24.99)
            durum = "Normal Kilolu";
        else if (vki <= 29.99)
            durum = "Hafif Şişman / Fazla Kilolu";
        else if (vki <= 34.99)
            durum = "1. Derecede Obez";
        else if (vki <= 39.99)
            durum = "2. Derecede Obez";
        else
            durum = "3. Derecede Obez / Morbid Obez";

        vkiLabel.Text = $"VKİ: {vki:F2}";
        durumLabel.Text = $"Durum: {durum}";
    }
}