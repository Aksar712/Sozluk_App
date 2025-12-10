using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
using Newtonsoft.Json; 
using Newtonsoft.Json.Linq;

namespace Sozluk_App
{
   
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private async void btnCevir_Click(object sender, EventArgs e)
        {
            // 1. Diller seçili mi kontrol et
            if (cmbKaynakDil.SelectedValue == null || cmbHedefDil.SelectedValue == null)
            {
                MessageBox.Show("Lütfen hem kaynak hem de hedef dili seçiniz!");
                return;
            }

            try
            {
                // Butonu geçici olarak donduralım ki üst üste basılmasın
                btnCevir.Text = "Çevriliyor...";
                btnCevir.Enabled = false;

                // 2. Verileri Al
                string kelime = txtKaynak.Text;
                string kaynakDil = cmbKaynakDil.SelectedValue.ToString();
                string hedefDil = cmbHedefDil.SelectedValue.ToString();

                // API formatı: tr|en
                string dilCifti = $"{kaynakDil}|{hedefDil}";
                string url = $"https://api.mymemory.translated.net/get?q={kelime}&langpair={dilCifti}";

                // 3. API'ye Gönder
                using (HttpClient client = new HttpClient())
                {
                    string jsonCevap = await client.GetStringAsync(url);

                    // Gelen cevabı işle
                    JObject veri = JObject.Parse(jsonCevap);

                    // Eğer cevap geldiyse yaz
                    if (veri["responseData"] != null && veri["responseData"]["translatedText"] != null)
                    {
                        string cevirilmisMetin = veri["responseData"]["translatedText"].ToString();
                        txtSonuc.Text = cevirilmisMetin;
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Bir hata oluştu. İnternet bağlantını kontrol et.\nDetay: " + hata.Message);
            }
            finally
            {
                // İşlem bitince (başarılı olsa da olmasa da) butonu eski haline getir
                btnCevir.Text = "Çevir";
                btnCevir.Enabled = true;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 1. Dil listesini oluşturuyoruz
            List<DilSecenegi> diller = new List<DilSecenegi>
    {
        new DilSecenegi { GorumemIsim = "Türkçe", GizliKod = "tr" },
        new DilSecenegi { GorumemIsim = "İngilizce", GizliKod = "en" },
        new DilSecenegi { GorumemIsim = "Almanca", GizliKod = "de" },
        new DilSecenegi { GorumemIsim = "Fransızca", GizliKod = "fr" },
        new DilSecenegi { GorumemIsim = "İspanyolca", GizliKod = "es" },
        new DilSecenegi { GorumemIsim = "İtalyanca", GizliKod = "it" }
    };

            // 2. Kaynak Dil Kutusunu (Sol Kutu) Ayarlıyoruz
            // Listeyi kopyalıyoruz (ToList diyerek) yoksa iki kutu birbirine karışır
            cmbKaynakDil.DataSource = diller.ToList();
            cmbKaynakDil.DisplayMember = "GorumemIsim"; // Kullanıcı bunu görecek
            cmbKaynakDil.ValueMember = "GizliKod";      // Program bunu kullanacak

            // 3. Hedef Dil Kutusunu (Sağ Kutu) Ayarlıyoruz
            cmbHedefDil.DataSource = diller.ToList();
            cmbHedefDil.DisplayMember = "GorumemIsim";
            cmbHedefDil.ValueMember = "GizliKod";

            // İstersen varsayılan olarak bir şeyler seçili gelsin:
            cmbKaynakDil.SelectedIndex = 0; // Türkçe seçili gelsin
            cmbHedefDil.SelectedIndex = 1;  // İngilizce seçili gelsin
        }
    }

    public class DilSecenegi
    {
        public string GorumemIsim { get; set; }
        public string GizliKod { get; set; }
    }
}