namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        // Form, çeviri işini kendisi yapmaz; bu işi CeviriServisi nesnesine bırakır.
        private readonly CeviriServisi ceviriServisi = new CeviriServisi();

        public Form1()
        {
            InitializeComponent();
            DilleriYukle();
        }

        /// <summary>
        /// Hazır dil listesini iki ComboBox'a doldurur ve varsayılan seçimleri yapar.
        /// </summary>
        private void DilleriYukle()
        {
            foreach (Dil dil in Dil.DesteklenenDiller)
            {
                cmbKaynakDil.Items.Add(dil);
                cmbHedefDil.Items.Add(dil);
            }

            // Varsayılan: İngilizce -> Türkçe
            cmbKaynakDil.SelectedIndex = 1;
            cmbHedefDil.SelectedIndex = 0;
        }

        /// <summary>
        /// Çevir düğmesine (veya Enter'a) basılınca çalışır.
        /// "async void" sadece olay (event) metotlarında kullanılır; await sayesinde
        /// istek sürerken arayüz donmaz, kullanıcı pencereyi taşıyabilir.
        /// </summary>
        private async void btnCevir_Click(object sender, EventArgs e)
        {
            var secim = GirdileriDogrula();
            if (secim == null)
            {
                return;
            }

            ArayuzuMesgulYap(true);

            try
            {
                string ceviri = await ceviriServisi.CevirAsync(
                    txtKaynakMetin.Text.Trim(), secim.Value.Kaynak, secim.Value.Hedef);

                txtSonuc.Text = ceviri;
                DurumGoster("Çeviri tamamlandı.", Color.DarkGreen);
            }
            catch (HttpRequestException)
            {
                HataGoster("İnternet bağlantısı yok veya çeviri servisine ulaşılamıyor.\nBağlantınızı kontrol edip tekrar deneyin.");
            }
            catch (TaskCanceledException)
            {
                HataGoster("Çeviri servisi zamanında cevap vermedi. Lütfen tekrar deneyin.");
            }
            catch (CeviriHatasi ex)
            {
                HataGoster(ex.Message);
            }
            finally
            {
                // Hata olsa da olmasa da arayüz tekrar kullanılabilir hale gelir.
                ArayuzuMesgulYap(false);
            }
        }

        /// <summary>
        /// Kullanıcının girdilerini kontrol eder. Geçerliyse seçilen dilleri, değilse null döndürür.
        /// </summary>
        private (Dil Kaynak, Dil Hedef)? GirdileriDogrula()
        {
            if (cmbKaynakDil.SelectedItem is not Dil kaynak || cmbHedefDil.SelectedItem is not Dil hedef)
            {
                UyariGoster("Lütfen kaynak ve hedef dili seçin.");
                return null;
            }

            if (string.IsNullOrWhiteSpace(txtKaynakMetin.Text))
            {
                UyariGoster("Lütfen çevrilecek bir metin yazın.");
                txtKaynakMetin.Focus();
                return null;
            }

            if (kaynak.Kod == hedef.Kod)
            {
                UyariGoster("Kaynak ve hedef dil aynı olamaz.");
                return null;
            }

            return (kaynak, hedef);
        }

        /// <summary>
        /// İstek sürerken düğmeyi ve seçimleri kilitler; böylece aynı anda iki istek gönderilemez.
        /// </summary>
        private void ArayuzuMesgulYap(bool mesgul)
        {
            btnCevir.Enabled = !mesgul;
            cmbKaynakDil.Enabled = !mesgul;
            cmbHedefDil.Enabled = !mesgul;
            txtKaynakMetin.ReadOnly = mesgul;
            UseWaitCursor = mesgul;

            if (mesgul)
            {
                txtSonuc.Clear();
                DurumGoster("Çevriliyor...", SystemColors.ControlText);
            }
        }

        private void DurumGoster(string mesaj, Color renk)
        {
            lblDurum.Text = mesaj;
            lblDurum.ForeColor = renk;
        }

        private void UyariGoster(string mesaj)
        {
            DurumGoster(mesaj, Color.DarkOrange);
            MessageBox.Show(mesaj, "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void HataGoster(string mesaj)
        {
            DurumGoster("Hata: çeviri yapılamadı.", Color.Firebrick);
            MessageBox.Show(mesaj, "Çeviri yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
