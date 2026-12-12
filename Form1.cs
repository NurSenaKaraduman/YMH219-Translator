using System.Text.Json;

namespace Translator;

public class Form1 : Form
{
    private readonly CeviriServisi _servis = new();
    private readonly ComboBox _kaynak = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
    private readonly ComboBox _hedef = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
    private readonly TextBox _giris = new() { Multiline = true, Width = 560, Height = 90 };
    private readonly TextBox _sonuc = new() { Multiline = true, ReadOnly = true, Width = 560, Height = 90 };
    private readonly Button _cevir = new() { Text = "Çevir", AutoSize = true };
    private readonly Button _degistir = new() { Text = "⇄", AutoSize = true };
    private readonly Label _durum = new() { Text = "Hazır", AutoSize = true };
    private readonly ListBox _gecmis = new() { Width = 560, Height = 130, HorizontalScrollbar = true };

    private readonly TextBox _anahtar = new()
    {
        Width = 560, UseSystemPasswordChar = true,
        PlaceholderText = "Lecto API anahtarını buraya yapıştırın (kaydedilmez)",
        AccessibleName = "Lecto API anahtarı"
    };

    public Form1()
    {
        Text = "Çok Dilli Çeviri";
        ClientSize = new Size(590, 520);
        StartPosition = FormStartPosition.CenterScreen;

        _kaynak.Items.AddRange(Dil.Liste());
        _hedef.Items.AddRange(Dil.Liste());
        _kaynak.SelectedIndex = 0;
        _hedef.SelectedIndex = 1;

        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(10) };
        panel.Controls.AddRange(new Control[] { _anahtar, _kaynak, _degistir, _hedef, _giris, _cevir, _durum, _sonuc, _gecmis });
        panel.SetFlowBreak(_hedef, true);
        panel.SetFlowBreak(_giris, true);
        panel.SetFlowBreak(_durum, true);
        Controls.Add(panel);

        _cevir.Click += CevirTiklandi;
        _degistir.Click += (s, e) =>
            (_kaynak.SelectedIndex, _hedef.SelectedIndex) = (_hedef.SelectedIndex, _kaynak.SelectedIndex);
    }

    private async void CevirTiklandi(object? sender, EventArgs e)
    {
        var kaynak = (Dil)_kaynak.SelectedItem!;
        var hedef = (Dil)_hedef.SelectedItem!;
        string metin = _giris.Text.Trim();

        _cevir.Enabled = false;
        _sonuc.Clear();
        _durum.Text = "Çevriliyor...";
        try
        {
            _sonuc.Text = await _servis.CevirAsync(metin, kaynak.Kod, hedef.Kod, _anahtar.Text.Trim());
            _gecmis.Items.Insert(0, $"{kaynak.Kod}→{hedef.Kod}: {metin} = {_sonuc.Text}".ReplaceLineEndings(" "));
            _durum.Text = "Tamamlandı";
        }
        catch (ArgumentException ex) { HataGoster(ex.Message); }
        catch (InvalidOperationException ex) { HataGoster(ex.Message); }
        catch (HttpRequestException) { HataGoster("Servise ulaşılamadı. İnternet bağlantınızı kontrol edin."); }
        catch (TaskCanceledException) { HataGoster("İstek zaman aşımına uğradı."); }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException) { HataGoster("Servis cevabı okunamadı."); }
        finally { _cevir.Enabled = true; }
    }

    private void HataGoster(string mesaj)
    {
        _durum.Text = "Hata";
        MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
