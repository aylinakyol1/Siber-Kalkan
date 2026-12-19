using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        // Bağlantı artık kodda gömülü değil, App.config'den okunuyor.
        private readonly string connectionString = ReadConnectionString();
        private bool _dbHataGosterildi = false;

        private static readonly Color Cream = Color.FromArgb(255, 245, 230);
        private static readonly Color PanelBg = Color.FromArgb(64, 16, 25);

        private static readonly string[] YetkiliRutbeler = { "Baş Muhafız", "Siber Uzman" };
        private DataRow _aktifKullanici = null;
        private string _aktifRutbe = "";
        private readonly List<Control> _yonetimKontrolleri = new List<Control>();

        private Panel _pnlSenaryo = null;
        private Panel _pnlTest = null;
        private Panel _pnlHatirlatma = null;
        private Panel _pnlRapor = null;
        private Panel _pnlCozum = null;
        private Panel _girisPanel = null;
        private ComboBox _girisKullanici = null;
        private DataTable _girisKullanicilar = null;

        private ComboBox _cozumKullanici = null;
        private ComboBox _cozumSenaryo = null;
        private TextBox _cozumMetin = null;
        private TextBox _cozumBaglanti = null;
        private RadioButton _cozumOltalama = null;
        private RadioButton _cozumGuvenli = null;
        private Label _cozumSonuc = null;
        private DataTable _cozumSenaryolar = null;
        private DataTable _cozumKullanicilar = null;

        private DataGridView _dgvSenaryo = null;
        private DataGridView _dgvTest = null;
        private DataGridView _dgvHatirlatma = null;
        private DataGridView _dgvRapor = null;

        private TextBox _senTurID = null;
        private TextBox _senBaslik = null;
        private TextBox _senMetin = null;
        private TextBox _senBaglanti = null;
        private CheckBox _senOltalama = null;
        private TextBox _senPuan = null;
        private TextBox _senOzet = null;

        private TextBox _testKullaniciID = null;
        private TextBox _testSenaryoID = null;
        private CheckBox _testSecilen = null;
        private CheckBox _testDogru = null;
        private bool _testHesaplaniyor = false;
        private TextBox _testPuan = null;
        private DateTimePicker _testTarih = null;

        private TextBox _hatID = null;
        private TextBox _hatKullaniciID = null;
        private TextBox _hatBaslik = null;
        private TextBox _hatMesaj = null;
        private DateTimePicker _hatTarih = null;
        private CheckBox _hatOkundu = null;

        private TextBox _turAdi = null;
        private TextBox _turRisk = null;
        private TextBox _turOnlem = null;

        private ComboBox _yeniRutbe = null;
        private ComboBox _guncelRutbe = null;
        private ComboBox _raporSecim = null;
        private TextBox _raporTabloAdi = null;
        private readonly Dictionary<string, string> _raporSP = new Dictionary<string, string>
        {
            { "Kullanıcı puan sıralaması", "sp_Rapor_KullaniciPuanSiralamasi" },
            { "Dolandırıcılık türü raporu", "sp_Rapor_DolandiricilikTuruRaporu" },
            { "En çok çözülen senaryolar", "sp_Rapor_EnCokCozulenSenaryolar" },
            { "Risk seviyesi analizi", "sp_Rapor_RiskSeviyesiAnalizi" },
            { "Kullanıcı başarı yüzdesi", "sp_Rapor_KullaniciBasariYuzdesi" },
            { "Oltalama tespit raporu", "sp_Rapor_OltalamaTespitRaporu" },
            { "Kullanıcı istatistikleri", "sp_Rapor_KullaniciIstatistikleri" },
            { "İşlem logları", "sp_IslemLoglariListele" }
        };

        private static string ReadConnectionString()
        {
            ConnectionStringSettings ayar = ConfigurationManager.ConnectionStrings["SiberKalkan"];
            return ayar == null || string.IsNullOrWhiteSpace(ayar.ConnectionString)
                ? "Server=localhost;Database=SiberKalkan;Trusted_Connection=True;TrustServerCertificate=True;"
                : ayar.ConnectionString;
        }

        public Form1()
        {
            InitializeComponent();

            // Tasarim 100% olcekte yapildi. Otomatik olceklenme tasarim
            // kontrollerini kucultup yeni panelleri formun disina tasiyor.
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1182, 703);
            this.StartPosition = FormStartPosition.CenterScreen;

            YeniKullaniciAlanlariniYerlestir();
            DolandiricilikAlanlariniKur();
            SenaryoPaneliniKur();
            TestPaneliniKur();
            HatirlatmaPaneliniKur();
            RaporPaneliniKur();
            CozumPaneliniKur();
            GirisEkraniniKur();
            MenuButonlariniKur();

            btnSenaryolar.Click += btnSenaryolar_Click;
            btnTestKayitlari.Click += btnTestKayitlari_Click;
            btnHatirlatmalar.Click += btnHatirlatmalar_Click;
            btnRaporlar.Click += btnRaporlar_Click;

            DataGridView[] gridler = new DataGridView[]
            {
                dgvKullanicilar, dgvDolandiricilikTurleri,
                _dgvSenaryo, _dgvTest, _dgvHatirlatma, _dgvRapor
            };
            foreach (DataGridView grid in gridler)
                grid.DataBindingComplete += Grid_DataBindingComplete;

            // Tasarımcıdan gelen ve çalışma anında eklenen tüm kutuları koyu temaya uyar.
            TemayaUyar(this);
            BeyazButonlariUyar();
        }

        // Tasarımcıdan gelen üç CRUD butonu da Temizle gibi beyaz olsun.
        private void BeyazButonlariUyar()
        {
            Button[] butonlar = { btnKulllaniciEkle, btnKullaniciGuncelle, btnKullaniciSil };
            foreach (Button b in butonlar)
            {
                b.BackColor = Color.White;
                b.ForeColor = Color.FromArgb(64, 0, 0);
                b.FlatStyle = FlatStyle.Flat;
                b.UseVisualStyleBackColor = false;
                b.FlatAppearance.BorderColor = Color.FromArgb(213, 181, 109);
                b.FlatAppearance.BorderSize = 1;
            }
        }

        private static void TemayaUyar(Control kontrol)
        {
            if (kontrol is TextBox || kontrol is ComboBox || kontrol is ListBox || kontrol is DateTimePicker)
            {
                kontrol.BackColor = PanelBg;
                kontrol.ForeColor = Cream;
            }
            else if (kontrol is CheckBox || kontrol is RadioButton)
            {
                kontrol.BackColor = Color.Transparent;
                kontrol.ForeColor = Cream;
            }
            else if (kontrol is DataGridView)
            {
                DataGridView grid = (DataGridView)kontrol;
                grid.DefaultCellStyle.BackColor = Color.FromArgb(64, 0, 0);
                grid.DefaultCellStyle.ForeColor = Cream;
                grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(128, 64, 64);
                grid.DefaultCellStyle.SelectionForeColor = Cream;
            }

            foreach (Control alt in kontrol.Controls) TemayaUyar(alt);
        }

        // Grid başlıklarını okunur Türkçe yapar, kolon isimlerini değiştirmez.
        private static readonly Dictionary<string, string> KolonAdlari = new Dictionary<string, string>
        {
            { "KullaniciID", "Kullanıcı ID" },
            { "KullaniciAdi", "Kullanıcı Adı" },
            { "Eposta", "E-posta" },
            { "Rutbe", "Rütbe" },
            { "KayitTarihi", "Kayıt Tarihi" },
            { "TurID", "Tür ID" },
            { "TurAdi", "Tür Adı" },
            { "RiskSeviyesi", "Risk Seviyesi" },
            { "GenelOnlem", "Genel Önlem" },
            { "SenaryoID", "Senaryo ID" },
            { "Baslik", "Başlık" },
            { "MesajVeyaVakaMetni", "Vaka Metni" },
            { "SupheliBaglanti", "Şüpheli Bağlantı" },
            { "OltalamaMi", "Oltalama mı?" },
            { "PuanDegeri", "Puan" },
            { "AnonimVakaOzeti", "Vaka Özeti" },
            { "KayitID", "Kayıt ID" },
            { "SecilenOltalamaMi", "Seçilen Oltalama" },
            { "DogruMu", "Doğru mu?" },
            { "KazanilanPuan", "Kazanılan Puan" },
            { "CozumTarihi", "Çözüm Tarihi" },
            { "GunlukHatirlatmalar", "Hatırlatma ID" },
            { "MesajMetni", "Mesaj" },
            { "GonderimTarihi", "Gönderim Tarihi" },
            { "OkunduMu", "Okundu mu?" },
            { "IslemTuru", "İşlem" },
            { "TabloAdi", "Tablo" },
            { "IslemAciklamasi", "Açıklama" },
            { "IslemTarihi", "Tarih" },
            { "ToplamPuan", "Toplam Puan" },
            { "BasariYuzdesi", "Başarı %" }
        };

        private void Grid_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            DataGridView grid = (DataGridView)sender;
            foreach (DataGridViewColumn kolon in grid.Columns)
            {
                string guzelAd;
                if (KolonAdlari.TryGetValue(kolon.Name, out guzelAd)) kolon.HeaderText = guzelAd;
            }
        }

        // Veritabanı tarafı: sadece stored procedure çağrısı. Kodda SQL sorgusu yok.
        private static SqlParameter P(string ad, object deger)
        {
            return new SqlParameter(ad, deger == null ? DBNull.Value : deger);
        }

        // SQL kapalıysa ham exception çıkmasın; kullanıcıya tek bir anlaşılır uyarı.
        private void DbHata(Exception ex)
        {
            if (_dbHataGosterildi) return;
            _dbHataGosterildi = true;
            MessageBox.Show(
                "Veritabanına ulaşılamadı:\n" + ex.Message +
                "\n\nSQL Server'ın açık olduğundan ve SiberKalkan veritabanının bulunduğundan emin ol.",
                "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private DataTable TabloGetir(string spAd, params SqlParameter[] parametreler)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(spAd, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    if (parametreler.Length > 0) command.Parameters.AddRange(parametreler);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);
                        _dbHataGosterildi = false;
                        return tablo;
                    }
                }
            }
            catch (Exception ex)
            {
                DbHata(ex);
                return new DataTable();
            }
        }

        private int Calistir(string spAd, params SqlParameter[] parametreler)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(spAd, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    if (parametreler.Length > 0) command.Parameters.AddRange(parametreler);
                    connection.Open();
                    int sonuc = command.ExecuteNonQuery();
                    // SP'lerde SET NOCOUNT ON olduğu için başarılı çağrı -1 dönebilir.
                    _dbHataGosterildi = false;
                    return sonuc < 0 ? 0 : sonuc;
                }
            }
            catch (Exception ex)
            {
                DbHata(ex);
                return -1;
            }
        }

        // Geçersiz veya negatif sayı sessizce 0'a düşmesin, kullanıcıya haber ver.
        private static bool SayiAl(TextBox kutu, string ad, out int deger, bool sifirIzni = false)
        {
            deger = 0;
            int sonuc;
            int alt = sifirIzni ? 0 : 1;
            if (!int.TryParse(kutu.Text.Trim(), out sonuc) || sonuc < alt)
            {
                MessageBox.Show(ad + " alanına " + (sifirIzni ? "0 veya daha büyük" : "1 veya daha büyük") + " bir sayı gir.");
                kutu.Focus();
                kutu.SelectAll();
                return false;
            }
            deger = sonuc;
            return true;
        }

        private static bool KayitVar(DataTable tablo, string kolon, int id)
        {
            foreach (DataRow satir in tablo.Rows)
                if (satir[kolon] != DBNull.Value && Convert.ToInt32(satir[kolon]) == id) return true;
            return false;
        }

        private static bool BosMu(TextBox kutu, string ad)
        {
            if (!string.IsNullOrWhiteSpace(kutu.Text)) return false;
            MessageBox.Show(ad + " alanını doldur.");
            kutu.Focus();
            return true;
        }

        private static string Deger(DataGridViewRow satir, string kolon)
        {
            object d = satir.Cells[kolon].Value;
            return d == null || d == DBNull.Value ? "" : d.ToString();
        }

        private static string SatirDeger(DataRow satir, string kolon)
        {
            if (satir == null || kolon == null) return "";
            if (!satir.Table.Columns.Contains(kolon) || satir[kolon] == DBNull.Value) return "";
            return satir[kolon].ToString();
        }

        // Yazma butonlarını yetki kontrolü için listeye kaydet (Temizle hariç).
        private Button YonetimButonu(Button buton)
        {
            _yonetimKontrolleri.Add(buton);
            return buton;
        }

        private static bool BayrakOkunur(CheckBox kutu, DataGridViewRow satir, string kolon)
        {
            bool sonuc;
            return bool.TryParse(Deger(satir, kolon), out sonuc) ? sonuc : kutu.Checked;
        }

        private static void TarihAyarla(DateTimePicker kutu, DataGridViewRow satir, string kolon)
        {
            DateTime tarih;
            if (DateTime.TryParse(Deger(satir, kolon), out tarih)) kutu.Value = tarih;
        }

        // Arayüz yardımcıları: mevcut koyu kırmızı temaya uyar.
        private static Label Etiket(string text, int x, int y, int genislik = 120)
        {
            return new Label
            {
                Text = text,
                ForeColor = Cream,
                Location = new Point(x, y),
                AutoSize = true,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9F)
            };
        }

        private static TextBox Kutu(int x, int y, int genislik = 170)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(genislik, 22),
                BackColor = PanelBg,
                ForeColor = Cream,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9F)
            };
        }

        private static Button Buton(string text, int x, int y, int genislik = 115)
        {
            Button b = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(genislik, 30),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(64, 0, 0),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(213, 181, 109);
            b.FlatAppearance.BorderSize = 1;
            return b;
        }

        private static CheckBox BayrakKutu(string text, int x, int y)
        {
            return new CheckBox
            {
                Text = text,
                ForeColor = Cream,
                BackColor = Color.Transparent,
                Location = new Point(x, y),
                Size = new Size(220, 24)
            };
        }

        private static DataGridView GridOlustur(string ad)
        {
            DataGridViewCellStyle baslik = new DataGridViewCellStyle();
            baslik.Alignment = DataGridViewContentAlignment.MiddleCenter;
            baslik.BackColor = Color.FromArgb(80, 0, 0);
            baslik.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            baslik.ForeColor = Color.White;
            baslik.SelectionBackColor = Color.FromArgb(128, 64, 64);
            baslik.SelectionForeColor = Color.White;
            baslik.WrapMode = DataGridViewTriState.True;

            DataGridView grid = new DataGridView();
            grid.Name = ad;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.FromArgb(64, 0, 0);
            grid.BorderStyle = BorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle = baslik;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Color.FromArgb(128, 64, 64);
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 24;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            return grid;
        }

        private Panel SayfaOlustur(string ad, string baslik, out DataGridView grid)
        {
            Panel panel = new Panel
            {
                Name = ad,
                Location = new Point(250, 0),
                Size = new Size(920, 700),
                BackColor = Color.FromArgb(64, 0, 0),
                Visible = false
            };

            Label lbl = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 19.2F, FontStyle.Bold),
                ForeColor = Cream,
                Location = new Point(20, 15),
                AutoSize = true
            };

            grid = GridOlustur(ad + "Grid");
            grid.Location = new Point(20, 70);
            grid.Size = new Size(880, 330);

            panel.Controls.Add(grid);
            panel.Controls.Add(lbl);
            Controls.Add(panel);
            return panel;
        }

        private void SayfaGoster(Panel aktif)
        {
            Panel[] sayfalar = new Panel[]
            {
                pnlKullanicilar, pnlDolandiricilikTurleri, _pnlSenaryo,
                _pnlTest, _pnlHatirlatma, _pnlRapor, _pnlCozum
            };

            foreach (Panel p in sayfalar) p.Visible = (p == aktif);

            bool anaSayfa = (aktif == null);
            pnlKullaniciKart.Visible = anaSayfa;
            pnlSenaryoKart.Visible = anaSayfa;
            pnlTestKart.Visible = anaSayfa;
            pnlBasariKart.Visible = anaSayfa;
            pnlBasariGrafik.Visible = anaSayfa;
            pnlSonIslemler.Visible = anaSayfa;

            // Ana sayfaya ait başlıklar diğer sayfalarda kalmasın, üstüne binmesin.
            lblHosgeldin.Visible = anaSayfa;
            lblAltBaslik.Visible = anaSayfa;
            pnlAyirici.Visible = anaSayfa;

            if (aktif != null) aktif.BringToFront();
            pnlMenu.BringToFront();
        }

        // "Yeni Kullanıcı" butonunun altına kullanıcı adı / e-posta kutuları.
        private void YeniKullaniciAlanlariniYerlestir()
        {
            txtYeniKullaniciAdi.Location = new Point(30, 610);
            txtYeniKullaniciAdi.Size = new Size(85, 22);
            txtYeniKullaniciEposta.Location = new Point(120, 610);
            txtYeniKullaniciEposta.Size = new Size(85, 22);

            pnlKullanicilar.Controls.Add(Etiket("Kullanıcı Adı", 30, 590, 90));
            pnlKullanicilar.Controls.Add(Etiket("E-posta", 120, 590, 80));

            // Rütbe artık elle seçiliyor; SP'deki varsayılan "Çaylak"a mahkum değil.
            string[] rutbeler = { "Çaylak", "Gözcü", "Koruyucu", "Siber Uzman", "Baş Muhafız" };
            _yeniRutbe = new ComboBox
            {
                Location = new Point(510, 610),
                Size = new Size(130, 22),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _guncelRutbe = new ComboBox
            {
                Location = new Point(510, 660),
                Size = new Size(130, 22),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            foreach (string rutbe in rutbeler)
            {
                _yeniRutbe.Items.Add(rutbe);
                _guncelRutbe.Items.Add(rutbe);
            }
            _yeniRutbe.SelectedIndex = 0;
            _guncelRutbe.SelectedIndex = 0;

            pnlKullanicilar.Controls.Add(Etiket("Rütbe (yeni)", 510, 590, 120));
            pnlKullanicilar.Controls.Add(_yeniRutbe);
            pnlKullanicilar.Controls.Add(Etiket("Rütbe (güncel)", 510, 640, 130));
            pnlKullanicilar.Controls.Add(_guncelRutbe);
        }

        // Dolandırıcılık türleri: mevcut tasarım panelinin altına CRUD alanları.
        private void DolandiricilikAlanlariniKur()
        {
            Panel p = pnlDolandiricilikTurleri;

            // Tasarımcıda panel sol kenara (-9,-24) taşmış; sol menünün altında kalıyordu.
            // Paneli menünün sağına alınca tüm alanlar (grid + CRUD) tam görünür.
            p.Location = new Point(250, -24);
            p.Size = new Size(932, 727);

            _turAdi = Kutu(40, 600, 180);
            _turRisk = Kutu(260, 600, 160);
            _turOnlem = Kutu(40, 654, 380);

            p.Controls.Add(Etiket("Tür adı", 40, 576));
            p.Controls.Add(Etiket("Risk seviyesi", 260, 576));
            p.Controls.Add(Etiket("Genel önlem", 40, 630, 200));
            p.Controls.Add(_turAdi);
            p.Controls.Add(_turRisk);
            p.Controls.Add(_turOnlem);

            Button ekle = YonetimButonu(Buton("Yeni Tür", 40, 690));
            Button guncelle = YonetimButonu(Buton("Güncelle", 170, 690));
            Button sil = YonetimButonu(Buton("Sil", 300, 690));
            Button temizle = Buton("Temizle", 430, 690);
            ekle.Click += btnTurEkle_Click;
            guncelle.Click += btnTurGuncelle_Click;
            sil.Click += btnTurSil_Click;
            temizle.Click += btnTurTemizle_Click;
            p.Controls.Add(ekle);
            p.Controls.Add(guncelle);
            p.Controls.Add(sil);
            p.Controls.Add(temizle);

            dgvDolandiricilikTurleri.SelectionChanged += dgvDolandiricilikTurleri_SelectionChanged;
        }

        private void SenaryoPaneliniKur()
        {
            _pnlSenaryo = SayfaOlustur("pnlSenaryolar", "SENARYOLAR / VAKALAR", out _dgvSenaryo);
            _dgvSenaryo.SelectionChanged += dgvSenaryo_SelectionChanged;

            _senTurID = Kutu(20, 442, 110);
            _senBaslik = Kutu(160, 442, 260);
            _senPuan = Kutu(450, 442, 90);
            _senMetin = Kutu(20, 502, 500);
            _senBaglanti = Kutu(550, 502, 330);
            _senOzet = Kutu(20, 567, 830);
            _senOltalama = BayrakKutu("Oltalama mı?", 570, 442);

            _pnlSenaryo.Controls.Add(Etiket("Tür ID", 20, 420));
            _pnlSenaryo.Controls.Add(Etiket("Başlık", 160, 420));
            _pnlSenaryo.Controls.Add(Etiket("Puan", 450, 420, 80));
            _pnlSenaryo.Controls.Add(Etiket("Mesaj / vaka metni", 20, 480, 200));
            _pnlSenaryo.Controls.Add(Etiket("Şüpheli bağlantı", 550, 480, 180));
            _pnlSenaryo.Controls.Add(Etiket("Anonim vaka özeti", 20, 545, 200));
            _pnlSenaryo.Controls.Add(_senTurID);
            _pnlSenaryo.Controls.Add(_senBaslik);
            _pnlSenaryo.Controls.Add(_senPuan);
            _pnlSenaryo.Controls.Add(_senMetin);
            _pnlSenaryo.Controls.Add(_senBaglanti);
            _pnlSenaryo.Controls.Add(_senOzet);
            _pnlSenaryo.Controls.Add(_senOltalama);

            Button ekle = YonetimButonu(Buton("Yeni Senaryo", 20, 610));
            Button guncelle = YonetimButonu(Buton("Güncelle", 150, 610));
            Button sil = YonetimButonu(Buton("Sil", 280, 610));
            Button temizle = Buton("Temizle", 410, 610);
            ekle.Click += btnSenEkle_Click;
            guncelle.Click += btnSenGuncelle_Click;
            sil.Click += btnSenSil_Click;
            temizle.Click += btnSenTemizle_Click;
            _pnlSenaryo.Controls.Add(ekle);
            _pnlSenaryo.Controls.Add(guncelle);
            _pnlSenaryo.Controls.Add(sil);
            _pnlSenaryo.Controls.Add(temizle);
        }

        // Test sonucu senaryonun kendisinden hesaplanır; elle doğru/puan girilmez.
        private DataRow SenaryoBul(int senaryoID)
        {
            DataTable tablo = TabloGetir("sp_SenaryoListele");
            foreach (DataRow satir in tablo.Rows)
                if (satir["SenaryoID"] != DBNull.Value && Convert.ToInt32(satir["SenaryoID"]) == senaryoID)
                    return satir;
            return null;
        }

        private static int PuanHesapla(DataRow senaryo, bool dogru)
        {
            return dogru && senaryo["PuanDegeri"] != DBNull.Value
                ? Convert.ToInt32(senaryo["PuanDegeri"]) : 0;
        }

        private void TestHesapla(object sender, EventArgs e)
        {
            if (_testHesaplaniyor) return;
            int senaryoID;
            if (!int.TryParse(_testSenaryoID.Text.Trim(), out senaryoID)) return;
            DataRow senaryo = SenaryoBul(senaryoID);
            if (senaryo == null) return;

            _testHesaplaniyor = true;
            try
            {
                // Senaryo/seçim değişince varsayılanı doldur; kullanıcı Doğru mu? kutusunu
                // elle değiştirdiyse o değeri koru, sadece puanı ona göre güncelle.
                if (sender != _testDogru)
                {
                    bool oltalama = senaryo["OltalamaMi"] != DBNull.Value && Convert.ToBoolean(senaryo["OltalamaMi"]);
                    _testDogru.Checked = oltalama == _testSecilen.Checked;
                }
                _testPuan.Text = PuanHesapla(senaryo, _testDogru.Checked).ToString();
            }
            finally { _testHesaplaniyor = false; }
        }

        private void TestPaneliniKur()
        {
            _pnlTest = SayfaOlustur("pnlTestKayitlari", "TEST KAYITLARI", out _dgvTest);
            _dgvTest.SelectionChanged += dgvTest_SelectionChanged;

            _testKullaniciID = Kutu(20, 442, 110);
            _testSenaryoID = Kutu(160, 442, 110);
            _testPuan = Kutu(300, 442, 100);
            _testTarih = new DateTimePicker
            {
                Location = new Point(430, 440),
                Size = new Size(200, 22),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm",
                Value = DateTime.Now
            };
            _testSecilen = BayrakKutu("Seçilen oltalama mı?", 20, 490);
            _testDogru = BayrakKutu("Doğru mu?", 260, 490);
            _testPuan.ReadOnly = true;
            _testSenaryoID.TextChanged += TestHesapla;
            _testSecilen.CheckedChanged += TestHesapla;
            _testDogru.CheckedChanged += TestHesapla;

            _pnlTest.Controls.Add(Etiket("Kullanıcı ID", 20, 420));
            _pnlTest.Controls.Add(Etiket("Senaryo ID", 160, 420));
            _pnlTest.Controls.Add(Etiket("Puan (otomatik)", 300, 420, 140));
            _pnlTest.Controls.Add(Etiket("Çözüm tarihi", 430, 418, 140));
            _pnlTest.Controls.Add(_testKullaniciID);
            _pnlTest.Controls.Add(_testSenaryoID);
            _pnlTest.Controls.Add(_testPuan);
            _pnlTest.Controls.Add(_testTarih);
            _pnlTest.Controls.Add(_testSecilen);
            _pnlTest.Controls.Add(_testDogru);

            Button ekle = YonetimButonu(Buton("Yeni Kayıt", 20, 550));
            Button guncelle = YonetimButonu(Buton("Güncelle", 150, 550));
            Button sil = YonetimButonu(Buton("Sil", 280, 550));
            Button temizle = Buton("Temizle", 410, 550);
            ekle.Click += btnTestEkle_Click;
            guncelle.Click += btnTestGuncelle_Click;
            sil.Click += btnTestSil_Click;
            temizle.Click += btnTestTemizle_Click;
            _pnlTest.Controls.Add(ekle);
            _pnlTest.Controls.Add(guncelle);
            _pnlTest.Controls.Add(sil);
            _pnlTest.Controls.Add(temizle);
        }

        private void HatirlatmaPaneliniKur()
        {
            _pnlHatirlatma = SayfaOlustur("pnlHatirlatmalar", "GÜNLÜK HATIRLATMALAR", out _dgvHatirlatma);
            _dgvHatirlatma.SelectionChanged += dgvHatirlatma_SelectionChanged;

            _hatID = Kutu(20, 442, 100);
            _hatKullaniciID = Kutu(150, 442, 110);
            _hatBaslik = Kutu(290, 442, 250);
            _hatMesaj = Kutu(20, 502, 500);
            _hatTarih = new DateTimePicker
            {
                Location = new Point(550, 500),
                Size = new Size(210, 22),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm",
                Value = DateTime.Now
            };
            _hatOkundu = BayrakKutu("Okundu mu?", 550, 540);

            _pnlHatirlatma.Controls.Add(Etiket("Hatırlatma ID", 20, 420, 140));
            _pnlHatirlatma.Controls.Add(Etiket("Kullanıcı ID", 150, 420));
            _pnlHatirlatma.Controls.Add(Etiket("Başlık", 290, 420));
            _pnlHatirlatma.Controls.Add(Etiket("Mesaj metni", 20, 480, 140));
            _pnlHatirlatma.Controls.Add(Etiket("Gönderim tarihi", 550, 478, 160));
            _pnlHatirlatma.Controls.Add(_hatID);
            _pnlHatirlatma.Controls.Add(_hatKullaniciID);
            _pnlHatirlatma.Controls.Add(_hatBaslik);
            _pnlHatirlatma.Controls.Add(_hatMesaj);
            _pnlHatirlatma.Controls.Add(_hatTarih);
            _pnlHatirlatma.Controls.Add(_hatOkundu);

            Button ekle = YonetimButonu(Buton("Yeni Hatırlatma", 20, 585));
            Button guncelle = YonetimButonu(Buton("Güncelle", 155, 585));
            Button sil = YonetimButonu(Buton("Sil", 285, 585));
            Button temizle = Buton("Temizle", 415, 585);
            ekle.Click += btnHatEkle_Click;
            guncelle.Click += btnHatGuncelle_Click;
            sil.Click += btnHatSil_Click;
            temizle.Click += btnHatTemizle_Click;
            _pnlHatirlatma.Controls.Add(ekle);
            _pnlHatirlatma.Controls.Add(guncelle);
            _pnlHatirlatma.Controls.Add(sil);
            _pnlHatirlatma.Controls.Add(temizle);
        }

        private void RaporPaneliniKur()
        {
            _pnlRapor = new Panel
            {
                Name = "pnlRaporlar",
                Location = new Point(250, 0),
                Size = new Size(920, 700),
                BackColor = Color.FromArgb(64, 0, 0),
                Visible = false
            };

            Label baslik = new Label
            {
                Text = "RAPORLAR",
                Font = new Font("Segoe UI", 19.2F, FontStyle.Bold),
                ForeColor = Cream,
                Location = new Point(20, 15),
                AutoSize = true
            };

            _raporSecim = new ComboBox
            {
                Location = new Point(20, 70),
                Size = new Size(350, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            foreach (string ad in _raporSP.Keys) _raporSecim.Items.Add(ad);
            _raporSecim.SelectedIndex = 0;

            _raporTabloAdi = Kutu(510, 73, 170);

            Button calistir = Buton("Çalıştır", 710, 70, 120);
            calistir.Click += btnRaporCalistir_Click;

            _dgvRapor = GridOlustur("dgvRaporlar");
            _dgvRapor.Location = new Point(20, 120);
            _dgvRapor.Size = new Size(880, 520);

            _pnlRapor.Controls.Add(baslik);
            _pnlRapor.Controls.Add(_raporSecim);
            _pnlRapor.Controls.Add(Etiket("Tablo adı (loglar)", 400, 76, 150));
            _pnlRapor.Controls.Add(_raporTabloAdi);
            _pnlRapor.Controls.Add(calistir);
            _pnlRapor.Controls.Add(_dgvRapor);
            Controls.Add(_pnlRapor);
        }

        // ---------- Giriş ve yetki ----------
        private void MenuButonlariniKur()
        {
            Button cozum = MenuButonu("◎   Senaryo Çöz");
            cozum.Click += btnCozum_Click;
            pnlMenu.Controls.Add(cozum);

            Button cikis = MenuButonu("⏻   Çıkış Yap");
            cikis.Click += btnCikis_Click;
            pnlMenu.Controls.Add(cikis);
        }

        private static Button MenuButonu(string text)
        {
            Button b = new Button
            {
                Text = text,
                Size = new Size(220, 48),
                Margin = new Padding(3, 12, 3, 3),
                BackColor = Color.FromArgb(55, 10, 15),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Cream,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void GirisEkraniniKur()
        {
            _girisPanel = new Panel
            {
                Location = Point.Empty,
                Size = new Size(1182, 703),
                BackColor = Color.FromArgb(30, 0, 0)
            };

            Label baslik = new Label
            {
                Text = "SİBERKALKAN",
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = Cream,
                Location = new Point(370, 150),
                AutoSize = true
            };
            Label alt = new Label
            {
                Text = "Siber Güvenlik Farkındalık Otomasyonu",
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.FromArgb(213, 181, 109),
                Location = new Point(372, 208),
                AutoSize = true
            };
            Label aciklama = new Label
            {
                Text = "Kullanıcı seçip giriş yap. (Veritabanında şifre alanı yok)",
                ForeColor = Cream,
                Location = new Point(372, 252),
                AutoSize = true
            };
            _girisKullanici = new ComboBox
            {
                Location = new Point(372, 285),
                Size = new Size(430, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            Button giris = Buton("Giriş Yap", 372, 330, 150);
            giris.Click += btnGiris_Click;

            _girisPanel.Controls.Add(baslik);
            _girisPanel.Controls.Add(alt);
            _girisPanel.Controls.Add(aciklama);
            _girisPanel.Controls.Add(_girisKullanici);
            _girisPanel.Controls.Add(giris);
            Controls.Add(_girisPanel);
            _girisPanel.BringToFront();
        }

        private void GirisKullanicilariniYukle()
        {
            _girisKullanicilar = TabloGetir("sp_KullaniciListele");
            _girisKullanici.Items.Clear();
            foreach (DataRow satir in _girisKullanicilar.Rows)
            {
                _girisKullanici.Items.Add(
                    SatirDeger(satir, "KullaniciAdi") + "  (" + SatirDeger(satir, "Rutbe") + ")");
            }
            if (_girisKullanici.Items.Count > 0) _girisKullanici.SelectedIndex = 0;
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (_girisKullanicilar == null || _girisKullanici.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen bir kullanıcı seç.");
                return;
            }

            _aktifKullanici = _girisKullanicilar.Rows[_girisKullanici.SelectedIndex];
            _aktifRutbe = SatirDeger(_aktifKullanici, "Rutbe");
            lblHosgeldin.Text = "Hoş Geldiniz, " + SatirDeger(_aktifKullanici, "KullaniciAdi");
            _girisPanel.Visible = false;
            YetkiUygula();
            CozumKullaniciSec();

            MessageBox.Show("Hoş geldin " + SatirDeger(_aktifKullanici, "KullaniciAdi") +
                "! Rutben: " + _aktifRutbe +
                (_aktifRutbe == "Baş Muhafız" || _aktifRutbe == "Siber Uzman"
                    ? "\nYönetim yetkin var." : "\nSalt okunur moddasın; senaryo çözebilirsin."));
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            _aktifKullanici = null;
            _aktifRutbe = "";
            lblHosgeldin.Text = "Hoş Geldiniz!";
            YetkiUygula();
            SayfaGoster(null);
            GirisKullanicilariniYukle();
            _girisPanel.Visible = true;
            _girisPanel.BringToFront();
        }

        private void YetkiUygula()
        {
            bool yetki = YetkiliRutbeler.Contains(_aktifRutbe);
            foreach (Control kontrol in _yonetimKontrolleri) kontrol.Enabled = yetki;

            btnKulllaniciEkle.Enabled = yetki;
            btnKullaniciGuncelle.Enabled = yetki;
            btnKullaniciSil.Enabled = yetki;
        }

        // ---------- Senaryo çözme ekranı ----------
        private void CozumPaneliniKur()
        {
            _pnlCozum = new Panel
            {
                Name = "pnlSenaryoCozum",
                Location = new Point(250, 0),
                Size = new Size(920, 700),
                BackColor = Color.FromArgb(64, 0, 0),
                Visible = false
            };

            Label baslik = new Label
            {
                Text = "SENARYO ÇÖZME / FARKINDALIK TESTİ",
                Font = new Font("Segoe UI", 19.2F, FontStyle.Bold),
                ForeColor = Cream,
                Location = new Point(20, 15),
                AutoSize = true
            };

            _cozumKullanici = new ComboBox
            {
                Location = new Point(20, 95),
                Size = new Size(330, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cozumSenaryo = new ComboBox
            {
                Location = new Point(370, 95),
                Size = new Size(510, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            _cozumMetin = new TextBox
            {
                Location = new Point(20, 172),
                Size = new Size(860, 150),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                WordWrap = true,
                Font = new Font("Segoe UI", 10F)
            };
            _cozumBaglanti = new TextBox
            {
                Location = new Point(20, 355),
                Size = new Size(860, 26),
                ReadOnly = true
            };

            _cozumOltalama = new RadioButton
            {
                Text = "Evet, OLTALAMA",
                Location = new Point(20, 425),
                Size = new Size(200, 26)
            };
            _cozumGuvenli = new RadioButton
            {
                Text = "Hayır, GÜVENLİ",
                Location = new Point(240, 425),
                Size = new Size(200, 26)
            };

            Button gonder = Buton("Cevabı Gönder", 20, 470, 160);
            gonder.Click += btnCozumCevap_Click;
            Button sonraki = Buton("Sonraki Senaryo", 200, 470, 160);
            sonraki.Click += btnCozumSonraki_Click;

            _cozumSonuc = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Cream,
                Location = new Point(20, 525),
                Size = new Size(860, 60)
            };
            _cozumSenaryo.SelectedIndexChanged += CozumSenaryoDegisti;

            _pnlCozum.Controls.Add(baslik);
            _pnlCozum.Controls.Add(Etiket("Kullanıcı", 20, 70));
            _pnlCozum.Controls.Add(_cozumKullanici);
            _pnlCozum.Controls.Add(Etiket("Senaryo", 370, 70));
            _pnlCozum.Controls.Add(_cozumSenaryo);
            _pnlCozum.Controls.Add(Etiket("Vaka metni", 20, 147, 120));
            _pnlCozum.Controls.Add(_cozumMetin);
            _pnlCozum.Controls.Add(Etiket("Şüpheli bağlantı", 20, 332, 160));
            _pnlCozum.Controls.Add(_cozumBaglanti);
            _pnlCozum.Controls.Add(Etiket("Bu mesaj oltalama mı?", 20, 398, 220));
            _pnlCozum.Controls.Add(_cozumOltalama);
            _pnlCozum.Controls.Add(_cozumGuvenli);
            _pnlCozum.Controls.Add(gonder);
            _pnlCozum.Controls.Add(sonraki);
            _pnlCozum.Controls.Add(_cozumSonuc);
            Controls.Add(_pnlCozum);
        }

        private void CozumListeleriniYukle()
        {
            _cozumKullanicilar = TabloGetir("sp_KullaniciListele");
            DataTable senaryolar = TabloGetir("sp_SenaryoListele");

            _cozumKullanici.Items.Clear();
            foreach (DataRow satir in _cozumKullanicilar.Rows)
            {
                _cozumKullanici.Items.Add(
                    SatirDeger(satir, "KullaniciAdi") + "  (" + SatirDeger(satir, "Rutbe") + ")");
            }
            if (_cozumKullanici.Items.Count > 0) _cozumKullanici.SelectedIndex = 0;

            _cozumSenaryolar = senaryolar;
            _cozumSenaryo.Items.Clear();
            foreach (DataRow satir in senaryolar.Rows)
                _cozumSenaryo.Items.Add(SatirDeger(satir, "Baslik"));
            if (_cozumSenaryo.Items.Count > 0) _cozumSenaryo.SelectedIndex = 0;

            CozumKullaniciSec();
            CozumSenaryoDegisti(null, EventArgs.Empty);
        }

        private DataRow CozumSeciliSenaryo()
        {
            if (_cozumSenaryolar == null || _cozumSenaryo.SelectedIndex < 0 ||
                _cozumSenaryo.SelectedIndex >= _cozumSenaryolar.Rows.Count) return null;
            return _cozumSenaryolar.Rows[_cozumSenaryo.SelectedIndex];
        }

        private DataRow CozumSeciliKullanici()
        {
            if (_cozumKullanicilar == null || _cozumKullanici.SelectedIndex < 0 ||
                _cozumKullanici.SelectedIndex >= _cozumKullanicilar.Rows.Count) return null;
            return _cozumKullanicilar.Rows[_cozumKullanici.SelectedIndex];
        }

        private void CozumKullaniciSec()
        {
            if (_aktifKullanici == null || _cozumKullanicilar == null) return;
            string id = SatirDeger(_aktifKullanici, "KullaniciID");
            for (int i = 0; i < _cozumKullanicilar.Rows.Count; i++)
            {
                if (SatirDeger(_cozumKullanicilar.Rows[i], "KullaniciID") == id)
                {
                    _cozumKullanici.SelectedIndex = i;
                    return;
                }
            }
        }

        private void CozumSenaryoDegisti(object sender, EventArgs e)
        {
            DataRow senaryo = CozumSeciliSenaryo();
            _cozumMetin.Text = senaryo == null ? "" : SatirDeger(senaryo, "MesajVeyaVakaMetni");
            _cozumBaglanti.Text = senaryo == null ? "" : SatirDeger(senaryo, "SupheliBaglanti");
            _cozumSonuc.Text = "";
            _cozumOltalama.Checked = false;
            _cozumGuvenli.Checked = false;
        }

        private void btnCozum_Click(object sender, EventArgs e)
        {
            SayfaGoster(_pnlCozum);
            CozumListeleriniYukle();
        }

        private void btnCozumCevap_Click(object sender, EventArgs e)
        {
            if (_aktifKullanici == null)
            {
                MessageBox.Show("Önce giriş yap.");
                return;
            }
            DataRow senaryo = CozumSeciliSenaryo();
            DataRow kullanici = CozumSeciliKullanici();
            if (senaryo == null || kullanici == null)
            {
                MessageBox.Show("Kullanıcı veya senaryo seçilmedi.");
                return;
            }
            if (!_cozumOltalama.Checked && !_cozumGuvenli.Checked)
            {
                MessageBox.Show("Lütfen oltalama mı / güvenli mi cevabını seç.");
                return;
            }

            int senaryoID = Convert.ToInt32(senaryo["SenaryoID"]);
            int kullaniciID = Convert.ToInt32(kullanici["KullaniciID"]);
            bool secilen = _cozumOltalama.Checked;
            bool gercek = senaryo["OltalamaMi"] != DBNull.Value && Convert.ToBoolean(senaryo["OltalamaMi"]);
            bool dogru = secilen == gercek;
            int puan = PuanHesapla(senaryo, dogru);

            int sonuc = Calistir("sp_TestKaydiEkle",
                P("@KullaniciID", kullaniciID),
                P("@SenaryoID", senaryoID),
                P("@SecilenOltalamaMi", secilen),
                P("@DogruMu", dogru),
                P("@KazanilanPuan", puan),
                P("@CozumTarihi", DateTime.Now));

            if (sonuc < 0) return;

            _cozumSonuc.Text = (dogru ? "DOĞRU! " : "YANLIŞ! ") +
                "Doğru cevap: " + (gercek ? "OLTALAMA" : "GÜVENLİ") +
                "   |   Kazanılan puan: " + puan;
            _cozumSonuc.ForeColor = dogru
                ? Color.FromArgb(190, 235, 190) : Color.FromArgb(255, 190, 190);

            LoadDashboardStats();
            LoadRecentOperations();
            LoadTestKayitlari();
        }

        private void btnCozumSonraki_Click(object sender, EventArgs e)
        {
            if (_cozumSenaryo.Items.Count == 0) return;
            int yeni = _cozumSenaryo.SelectedIndex + 1;
            _cozumSenaryo.SelectedIndex = yeni < _cozumSenaryo.Items.Count ? yeni : 0;
            if (_cozumSenaryo.SelectedIndex == 0 && yeni == _cozumSenaryo.Items.Count)
                CozumSenaryoDegisti(null, EventArgs.Empty);
        }

        // Menü geçişleri
        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            SayfaGoster(null);
            LoadDashboardStats();
            LoadRecentOperations();
        }

        private void btnKullanicilar_Click(object sender, EventArgs e)
        {
            SayfaGoster(pnlKullanicilar);
            LoadKullanicilar();
        }

        private void btnDolandiricilik_Click(object sender, EventArgs e)
        {
            SayfaGoster(pnlDolandiricilikTurleri);
            LoadDolandiricilikTurleri();
        }

        private void btnSenaryolar_Click(object sender, EventArgs e)
        {
            SayfaGoster(_pnlSenaryo);
            LoadSenaryolar();
        }

        private void btnTestKayitlari_Click(object sender, EventArgs e)
        {
            SayfaGoster(_pnlTest);
            LoadTestKayitlari();
        }

        private void btnHatirlatmalar_Click(object sender, EventArgs e)
        {
            SayfaGoster(_pnlHatirlatma);
            LoadHatirlatmalar();
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            SayfaGoster(_pnlRapor);
        }

        private bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                    connection.Open();
                _dbHataGosterildi = false;
                return true;
            }
            catch (Exception ex)
            {
                DbHata(ex);
                return false;
            }
        }

        private void LoadRecentOperations()
        {
            DataTable tablo = TabloGetir("sp_IslemLoglariListele");
            lstSonIslemler.Items.Clear();

            int sayi = 0;
            foreach (DataRow satir in tablo.Rows)
            {
                if (sayi++ >= 5) break;
                lstSonIslemler.Items.Add(
                    satir["IslemTuru"].ToString() + " - " +
                    satir["TabloAdi"].ToString() + ": " +
                    satir["IslemAciklamasi"].ToString());
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Pencere ekran dışında kalırsa görünür alana taşı.
            Rectangle alan = Screen.PrimaryScreen.WorkingArea;
            if (Left < alan.Left || Top < alan.Top || Right > alan.Right || Bottom > alan.Bottom)
            {
                StartPosition = FormStartPosition.Manual;
                Left = Math.Max(alan.Left, Math.Min(Left, alan.Right - Width));
                Top = Math.Max(alan.Top, Math.Min(Top, alan.Bottom - Height));
            }

            if (!TestConnection()) return;

            GirisKullanicilariniYukle();
            CozumListeleriniYukle();
            LoadRecentOperations();
            LoadDashboardStats();
            LoadKullanicilar();
            LoadDolandiricilikTurleri();
            YetkiUygula();
        }

        private void LoadDashboardStats()
        {
            DataTable kullanicilar = TabloGetir("sp_Rapor_KullaniciIstatistikleri");
            lblToplamKullanici.Text = kullanicilar.Rows.Count.ToString("00");

            DataTable senaryolar = TabloGetir("sp_SenaryoListele");
            lblSenaryoSayisi.Text = senaryolar.Rows.Count.ToString("00");

            DataTable testler = TabloGetir("sp_TestKaydiListele");

            int dogru = 0;
            foreach (DataRow satir in testler.Rows)
            {
                if (satir["DogruMu"] != DBNull.Value && Convert.ToBoolean(satir["DogruMu"])) dogru++;
            }
            // "Çözülen" yanlış cevapları da sayıyordu; artık sadece doğru çözümler.
            lblCozulenTest.Text = dogru.ToString("00");
            label3.Text = "DOĞRU ÇÖZÜLEN";
            int yuzde = testler.Rows.Count == 0 ? 0 : (int)Math.Round(dogru * 100.0 / testler.Rows.Count);
            lblBasariOrani.Text = "%" + yuzde;

            DataTable puanlar = TabloGetir("sp_Rapor_KullaniciPuanSiralamasi");
            chartKullaniciBasari.Series.Clear();
            Series seri = new Series("Toplam Puan");
            seri.ChartType = SeriesChartType.Bar;
            foreach (DataRow satir in puanlar.Rows)
            {
                seri.Points.AddXY(satir["KullaniciAdi"].ToString(), Convert.ToDouble(satir["ToplamPuan"]));
            }
            chartKullaniciBasari.Series.Add(seri);
        }

        private void LoadKullanicilar()
        {
            dgvKullanicilar.DataSource = TabloGetir("sp_KullaniciListele");
        }

        private void LoadDolandiricilikTurleri()
        {
            dgvDolandiricilikTurleri.DataSource = TabloGetir("sp_DolandiricilikTuruListele");
        }

        private void LoadSenaryolar()
        {
            _dgvSenaryo.DataSource = TabloGetir("sp_SenaryoListele");
        }

        private void LoadTestKayitlari()
        {
            _dgvTest.DataSource = TabloGetir("sp_TestKaydiListele");
        }

        private void LoadHatirlatmalar()
        {
            _dgvHatirlatma.DataSource = TabloGetir("sp_GunlukHatirlatmaListele");
        }

        // Kullanıcı işlemleri
        private void btnKKullaniciAra_Click(object sender, EventArgs e)
        {
            DataTable tablo = TabloGetir("sp_KullaniciListele");
            string arama = txtKullaniciAra.Text.Trim();

            if (arama.Length == 0)
            {
                dgvKullanicilar.DataSource = tablo;
                return;
            }

            DataTable sonuc = tablo.Clone();
            foreach (DataRow satir in tablo.Rows)
            {
                string ad = satir["KullaniciAdi"].ToString();
                string posta = satir["Eposta"].ToString();
                if (ad.IndexOf(arama, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    posta.IndexOf(arama, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    sonuc.ImportRow(satir);
                }
            }
            dgvKullanicilar.DataSource = sonuc;
        }

        private void btnKulllaniciEkle_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtYeniKullaniciAdi.Text.Trim();
            string eposta = txtYeniKullaniciEposta.Text.Trim();

            if (BosMu(txtYeniKullaniciAdi, "Kullanıcı adı") || BosMu(txtYeniKullaniciEposta, "E-posta")) return;

            Calistir("sp_KullaniciEkle",
                P("@KullaniciAdi", kullaniciAdi),
                P("@Eposta", eposta),
                P("@Rutbe", _yeniRutbe.SelectedItem == null ? "Çaylak" : _yeniRutbe.SelectedItem.ToString()));

            MessageBox.Show("Kullanıcı başarıyla eklendi!");
            txtYeniKullaniciAdi.Clear();
            txtYeniKullaniciEposta.Clear();
            _yeniRutbe.SelectedIndex = 0;
            LoadKullanicilar();
            LoadDashboardStats();
        }

        private void btnKullaniciGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir kullanıcı seçiniz.");
                return;
            }

            DataGridViewRow satir = dgvKullanicilar.SelectedRows[0];
            int kullaniciID = Convert.ToInt32(satir.Cells["KullaniciID"].Value);

            if (BosMu(txtGuncelKullaniciAdi, "Kullanıcı adı") || BosMu(txtGuncelEposta, "E-posta")) return;

            string rutbe = _guncelRutbe.SelectedItem == null
                ? Deger(satir, "Rutbe")
                : _guncelRutbe.SelectedItem.ToString();

            Calistir("sp_KullaniciGuncelle",
                P("@KullaniciID", kullaniciID),
                P("@KullaniciAdi", txtGuncelKullaniciAdi.Text.Trim()),
                P("@Eposta", txtGuncelEposta.Text.Trim()),
                P("@Rutbe", rutbe));

            MessageBox.Show("Kullanıcı başarıyla güncellendi!");
            LoadKullanicilar();
            dgvKullanicilar.ClearSelection();
            LoadDashboardStats();
        }

        private void dgvKullanicilar_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvKullanicilar.SelectedRows.Count > 0)
            {
                DataGridViewRow satir = dgvKullanicilar.SelectedRows[0];
                txtGuncelKullaniciAdi.Text = Deger(satir, "KullaniciAdi");
                txtGuncelEposta.Text = Deger(satir, "Eposta");

                string rutbe = Deger(satir, "Rutbe");
                if (_guncelRutbe.Items.Contains(rutbe)) _guncelRutbe.SelectedItem = rutbe;
                else if (rutbe.Length > 0)
                {
                    _guncelRutbe.Items.Add(rutbe);
                    _guncelRutbe.SelectedItem = rutbe;
                }
            }
            else
            {
                // Seçim kalkınca eski kullanıcı bilgileri kutuda kalmasın.
                txtGuncelKullaniciAdi.Clear();
                txtGuncelEposta.Clear();
                if (_guncelRutbe.Items.Count > 0) _guncelRutbe.SelectedIndex = 0;
            }
        }

        private void btnKullaniciSil_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek kullanıcıyı seçin.");
                return;
            }

            int kullaniciID = Convert.ToInt32(dgvKullanicilar.SelectedRows[0].Cells["KullaniciID"].Value);

            DialogResult sonuc = MessageBox.Show(
                "Bu kullanıcıyı silmek istediğinize emin misiniz?",
                "Kullanıcı Silme",
                MessageBoxButtons.YesNo);

            if (sonuc == DialogResult.Yes)
            {
                Calistir("sp_KullaniciSil", P("@KullaniciID", kullaniciID));
                MessageBox.Show("Kullanıcı başarıyla silindi!");
                LoadKullanicilar();
                LoadDashboardStats();
            }
        }

        // Dolandırıcılık türleri
        private void dgvDolandiricilikTurleri_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDolandiricilikTurleri.SelectedRows.Count == 0)
            {
                btnTurTemizle_Click(null, EventArgs.Empty);
                return;
            }
            DataGridViewRow satir = dgvDolandiricilikTurleri.SelectedRows[0];
            _turAdi.Text = Deger(satir, "TurAdi");
            _turRisk.Text = Deger(satir, "RiskSeviyesi");
            _turOnlem.Text = Deger(satir, "GenelOnlem");
        }

        private void btnTurEkle_Click(object sender, EventArgs e)
        {
            if (BosMu(_turAdi, "Tür adı") || BosMu(_turRisk, "Risk seviyesi") || BosMu(_turOnlem, "Genel önlem")) return;

            Calistir("sp_DolandiricilikTuruEkle",
                P("@TurAdi", _turAdi.Text.Trim()),
                P("@RiskSeviyesi", _turRisk.Text.Trim()),
                P("@GenelOnlem", _turOnlem.Text.Trim()));

            MessageBox.Show("Tür başarıyla eklendi!");
            LoadDolandiricilikTurleri();
            dgvDolandiricilikTurleri.ClearSelection();
            btnTurTemizle_Click(null, EventArgs.Empty);
        }

        private void btnTurGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvDolandiricilikTurleri.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir tür seçiniz.");
                return;
            }
            if (BosMu(_turAdi, "Tür adı") || BosMu(_turRisk, "Risk seviyesi") || BosMu(_turOnlem, "Genel önlem")) return;

            int turID = Convert.ToInt32(dgvDolandiricilikTurleri.SelectedRows[0].Cells["TurID"].Value);
            Calistir("sp_DolandiricilikTuruGuncelle",
                P("@TurID", turID),
                P("@TurAdi", _turAdi.Text.Trim()),
                P("@RiskSeviyesi", _turRisk.Text.Trim()),
                P("@GenelOnlem", _turOnlem.Text.Trim()));

            MessageBox.Show("Tür başarıyla güncellendi!");
            LoadDolandiricilikTurleri();
            dgvDolandiricilikTurleri.ClearSelection();
            btnTurTemizle_Click(null, EventArgs.Empty);
        }

        private void btnTurSil_Click(object sender, EventArgs e)
        {
            if (dgvDolandiricilikTurleri.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek türü seçiniz.");
                return;
            }

            int turID = Convert.ToInt32(dgvDolandiricilikTurleri.SelectedRows[0].Cells["TurID"].Value);
            DialogResult sonuc = MessageBox.Show("Bu türü silmek istediğinize emin misiniz?",
                "Tür Silme", MessageBoxButtons.YesNo);

            if (sonuc == DialogResult.Yes)
            {
                Calistir("sp_DolandiricilikTuruSil", P("@TurID", turID));
                MessageBox.Show("Tür başarıyla silindi!");
                LoadDolandiricilikTurleri();
                dgvDolandiricilikTurleri.ClearSelection();
                btnTurTemizle_Click(null, EventArgs.Empty);
            }
        }

        private void btnTurTemizle_Click(object sender, EventArgs e)
        {
            _turAdi.Clear();
            _turRisk.Clear();
            _turOnlem.Clear();
        }

        // Senaryolar
        private void dgvSenaryo_SelectionChanged(object sender, EventArgs e)
        {
            if (_dgvSenaryo.SelectedRows.Count == 0)
            {
                btnSenTemizle_Click(null, EventArgs.Empty);
                return;
            }
            DataGridViewRow satir = _dgvSenaryo.SelectedRows[0];
            _senTurID.Text = Deger(satir, "TurID");
            _senBaslik.Text = Deger(satir, "Baslik");
            _senMetin.Text = Deger(satir, "MesajVeyaVakaMetni");
            _senBaglanti.Text = Deger(satir, "SupheliBaglanti");
            _senOzet.Text = Deger(satir, "AnonimVakaOzeti");
            _senPuan.Text = Deger(satir, "PuanDegeri");
            _senOltalama.Checked = BayrakOkunur(_senOltalama, satir, "OltalamaMi");
        }

        private void btnSenEkle_Click(object sender, EventArgs e)
        {
            if (BosMu(_senTurID, "Tür ID") || BosMu(_senBaslik, "Başlık") ||
                BosMu(_senMetin, "Mesaj / vaka metni") || BosMu(_senPuan, "Puan")) return;

            int turID, puan;
            if (!SayiAl(_senTurID, "Tür ID", out turID) || !SayiAl(_senPuan, "Puan", out puan, true)) return;
            if (!KayitVar(TabloGetir("sp_DolandiricilikTuruListele"), "TurID", turID))
            {
                MessageBox.Show("Bu tür ID bulunamadı.");
                return;
            }

            Calistir("sp_SenaryoEkle",
                P("@TurID", turID),
                P("@Baslik", _senBaslik.Text.Trim()),
                P("@MesajVeyaVakaMetni", _senMetin.Text.Trim()),
                P("@SupheliBaglanti", _senBaglanti.Text.Trim()),
                P("@OltalamaMi", _senOltalama.Checked),
                P("@PuanDegeri", puan),
                P("@AnonimVakaOzeti", _senOzet.Text.Trim()));

            MessageBox.Show("Senaryo başarıyla eklendi!");
            LoadSenaryolar();
            _dgvSenaryo.ClearSelection();
            btnSenTemizle_Click(null, EventArgs.Empty);
            LoadDashboardStats();
        }

        private void btnSenGuncelle_Click(object sender, EventArgs e)
        {
            if (_dgvSenaryo.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir senaryo seçiniz.");
                return;
            }
            if (BosMu(_senTurID, "Tür ID") || BosMu(_senBaslik, "Başlık") || BosMu(_senPuan, "Puan")) return;

            int turID, puan;
            if (!SayiAl(_senTurID, "Tür ID", out turID) || !SayiAl(_senPuan, "Puan", out puan, true)) return;
            if (!KayitVar(TabloGetir("sp_DolandiricilikTuruListele"), "TurID", turID))
            {
                MessageBox.Show("Bu tür ID bulunamadı.");
                return;
            }

            int senaryoID = Convert.ToInt32(_dgvSenaryo.SelectedRows[0].Cells["SenaryoID"].Value);
            Calistir("sp_SenaryoGuncelle",
                P("@SenaryoID", senaryoID),
                P("@TurID", turID),
                P("@Baslik", _senBaslik.Text.Trim()),
                P("@MesajVeyaVakaMetni", _senMetin.Text.Trim()),
                P("@SupheliBaglanti", _senBaglanti.Text.Trim()),
                P("@OltalamaMi", _senOltalama.Checked),
                P("@PuanDegeri", puan),
                P("@AnonimVakaOzeti", _senOzet.Text.Trim()));

            MessageBox.Show("Senaryo başarıyla güncellendi!");
            LoadSenaryolar();
            _dgvSenaryo.ClearSelection();
            btnSenTemizle_Click(null, EventArgs.Empty);
        }

        private void btnSenSil_Click(object sender, EventArgs e)
        {
            if (_dgvSenaryo.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek senaryoyu seçiniz.");
                return;
            }

            int senaryoID = Convert.ToInt32(_dgvSenaryo.SelectedRows[0].Cells["SenaryoID"].Value);
            DialogResult sonuc = MessageBox.Show("Bu senaryoyu silmek istediğinize emin misiniz?",
                "Senaryo Silme", MessageBoxButtons.YesNo);

            if (sonuc == DialogResult.Yes)
            {
                Calistir("sp_SenaryoSil", P("@SenaryoID", senaryoID));
                MessageBox.Show("Senaryo başarıyla silindi!");
                LoadSenaryolar();
                _dgvSenaryo.ClearSelection();
                btnSenTemizle_Click(null, EventArgs.Empty);
                LoadDashboardStats();
            }
        }

        private void btnSenTemizle_Click(object sender, EventArgs e)
        {
            _senTurID.Clear();
            _senBaslik.Clear();
            _senMetin.Clear();
            _senBaglanti.Clear();
            _senOzet.Clear();
            _senPuan.Clear();
            _senOltalama.Checked = false;
        }

        // Test kayıtları
        private void dgvTest_SelectionChanged(object sender, EventArgs e)
        {
            if (_dgvTest.SelectedRows.Count == 0)
            {
                btnTestTemizle_Click(null, EventArgs.Empty);
                return;
            }
            DataGridViewRow satir = _dgvTest.SelectedRows[0];
            _testKullaniciID.Text = Deger(satir, "KullaniciID");
            _testSenaryoID.Text = Deger(satir, "SenaryoID");
            _testPuan.Text = Deger(satir, "KazanilanPuan");
            _testSecilen.Checked = BayrakOkunur(_testSecilen, satir, "SecilenOltalamaMi");
            _testDogru.Checked = BayrakOkunur(_testDogru, satir, "DogruMu");
            TarihAyarla(_testTarih, satir, "CozumTarihi");
            // Satırdan gelen eski değerleri senaryo hesabıyla geçersiz kıl.
            TestHesapla(null, EventArgs.Empty);
        }

        private void btnTestEkle_Click(object sender, EventArgs e)
        {
            if (BosMu(_testKullaniciID, "Kullanıcı ID") || BosMu(_testSenaryoID, "Senaryo ID")) return;

            int kullaniciID, senaryoID;
            if (!SayiAl(_testKullaniciID, "Kullanıcı ID", out kullaniciID) ||
                !SayiAl(_testSenaryoID, "Senaryo ID", out senaryoID)) return;
            if (!KayitVar(TabloGetir("sp_KullaniciListele"), "KullaniciID", kullaniciID))
            {
                MessageBox.Show("Bu kullanıcı ID bulunamadı.");
                return;
            }

            DataRow senaryo = SenaryoBul(senaryoID);
            if (senaryo == null)
            {
                MessageBox.Show("Bu senaryo ID bulunamadı.");
                return;
            }

            // Varsayılan senaryodan gelir; kullanıcı Doğru mu? kutusunu elle düzeltebilir.
            bool dogru = _testDogru.Checked;
            int puan = PuanHesapla(senaryo, dogru);
            _testPuan.Text = puan.ToString();

            Calistir("sp_TestKaydiEkle",
                P("@KullaniciID", kullaniciID),
                P("@SenaryoID", senaryoID),
                P("@SecilenOltalamaMi", _testSecilen.Checked),
                P("@DogruMu", dogru),
                P("@KazanilanPuan", puan),
                P("@CozumTarihi", _testTarih.Value));

            MessageBox.Show("Test kaydı başarıyla eklendi!");
            LoadTestKayitlari();
            _dgvTest.ClearSelection();
            btnTestTemizle_Click(null, EventArgs.Empty);
            LoadDashboardStats();
        }

        private void btnTestGuncelle_Click(object sender, EventArgs e)
        {
            if (_dgvTest.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir test kaydı seçiniz.");
                return;
            }
            if (BosMu(_testKullaniciID, "Kullanıcı ID") || BosMu(_testSenaryoID, "Senaryo ID")) return;

            int kullaniciID, senaryoID;
            if (!SayiAl(_testKullaniciID, "Kullanıcı ID", out kullaniciID) ||
                !SayiAl(_testSenaryoID, "Senaryo ID", out senaryoID)) return;
            if (!KayitVar(TabloGetir("sp_KullaniciListele"), "KullaniciID", kullaniciID))
            {
                MessageBox.Show("Bu kullanıcı ID bulunamadı.");
                return;
            }

            DataRow senaryo = SenaryoBul(senaryoID);
            if (senaryo == null)
            {
                MessageBox.Show("Bu senaryo ID bulunamadı.");
                return;
            }

            // Varsayılan senaryodan gelir; kullanıcı Doğru mu? kutusunu elle düzeltebilir.
            bool dogru = _testDogru.Checked;
            int puan = PuanHesapla(senaryo, dogru);
            _testPuan.Text = puan.ToString();

            int kayitID = Convert.ToInt32(_dgvTest.SelectedRows[0].Cells["KayitID"].Value);
            Calistir("sp_TestKaydiGuncelle",
                P("@KayitID", kayitID),
                P("@KullaniciID", kullaniciID),
                P("@SenaryoID", senaryoID),
                P("@SecilenOltalamaMi", _testSecilen.Checked),
                P("@DogruMu", dogru),
                P("@KazanilanPuan", puan),
                P("@CozumTarihi", _testTarih.Value));

            MessageBox.Show("Test kaydı başarıyla güncellendi!");
            LoadTestKayitlari();
            _dgvTest.ClearSelection();
            btnTestTemizle_Click(null, EventArgs.Empty);
            LoadDashboardStats();
        }

        private void btnTestSil_Click(object sender, EventArgs e)
        {
            if (_dgvTest.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek kaydı seçiniz.");
                return;
            }

            int kayitID = Convert.ToInt32(_dgvTest.SelectedRows[0].Cells["KayitID"].Value);
            DialogResult sonuc = MessageBox.Show("Bu test kaydını silmek istediğinize emin misiniz?",
                "Kayıt Silme", MessageBoxButtons.YesNo);

            if (sonuc == DialogResult.Yes)
            {
                Calistir("sp_TestKaydiSil", P("@KayitID", kayitID));
                MessageBox.Show("Test kaydı başarıyla silindi!");
                LoadTestKayitlari();
                _dgvTest.ClearSelection();
                btnTestTemizle_Click(null, EventArgs.Empty);
                LoadDashboardStats();
            }
        }

        private void btnTestTemizle_Click(object sender, EventArgs e)
        {
            _testKullaniciID.Clear();
            _testSenaryoID.Clear();
            _testPuan.Clear();
            _testSecilen.Checked = false;
            _testDogru.Checked = false;
            _testTarih.Value = DateTime.Now;
        }

        // Hatırlatmalar
        private void dgvHatirlatma_SelectionChanged(object sender, EventArgs e)
        {
            if (_dgvHatirlatma.SelectedRows.Count == 0)
            {
                btnHatTemizle_Click(null, EventArgs.Empty);
                return;
            }
            DataGridViewRow satir = _dgvHatirlatma.SelectedRows[0];
            _hatID.Text = Deger(satir, "GunlukHatirlatmalar");
            _hatKullaniciID.Text = Deger(satir, "KullaniciID");
            _hatBaslik.Text = Deger(satir, "Baslik");
            _hatMesaj.Text = Deger(satir, "MesajMetni");
            _hatOkundu.Checked = BayrakOkunur(_hatOkundu, satir, "OkunduMu");
            TarihAyarla(_hatTarih, satir, "GonderimTarihi");
        }

        private void btnHatEkle_Click(object sender, EventArgs e)
        {
            if (BosMu(_hatKullaniciID, "Kullanıcı ID") || BosMu(_hatBaslik, "Başlık") ||
                BosMu(_hatMesaj, "Mesaj metni")) return;

            int kullaniciID;
            if (!SayiAl(_hatKullaniciID, "Kullanıcı ID", out kullaniciID)) return;
            if (!KayitVar(TabloGetir("sp_KullaniciListele"), "KullaniciID", kullaniciID))
            {
                MessageBox.Show("Bu kullanıcı ID bulunamadı.");
                return;
            }

            Calistir("sp_GunlukHatirlatmaEkle",
                P("@KullaniciID", kullaniciID),
                P("@Baslik", _hatBaslik.Text.Trim()),
                P("@MesajMetni", _hatMesaj.Text.Trim()),
                P("@GonderimTarihi", _hatTarih.Value),
                P("@OkunduMu", _hatOkundu.Checked));

            MessageBox.Show("Hatırlatma başarıyla eklendi!");
            LoadHatirlatmalar();
            _dgvHatirlatma.ClearSelection();
            btnHatTemizle_Click(null, EventArgs.Empty);
        }

        private void btnHatGuncelle_Click(object sender, EventArgs e)
        {
            if (_dgvHatirlatma.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir hatırlatma seçiniz.");
                return;
            }
            if (BosMu(_hatKullaniciID, "Kullanıcı ID") || BosMu(_hatBaslik, "Başlık")) return;

            int kullaniciID;
            if (!SayiAl(_hatKullaniciID, "Kullanıcı ID", out kullaniciID)) return;
            if (!KayitVar(TabloGetir("sp_KullaniciListele"), "KullaniciID", kullaniciID))
            {
                MessageBox.Show("Bu kullanıcı ID bulunamadı.");
                return;
            }

            int hatID = Convert.ToInt32(_dgvHatirlatma.SelectedRows[0].Cells["GunlukHatirlatmalar"].Value);
            Calistir("sp_GunlukHatirlatmaGuncelle",
                P("@GunlukHatirlatmalar", hatID),
                P("@KullaniciID", kullaniciID),
                P("@Baslik", _hatBaslik.Text.Trim()),
                P("@MesajMetni", _hatMesaj.Text.Trim()),
                P("@GonderimTarihi", _hatTarih.Value),
                P("@OkunduMu", _hatOkundu.Checked));

            MessageBox.Show("Hatırlatma başarıyla güncellendi!");
            LoadHatirlatmalar();
            _dgvHatirlatma.ClearSelection();
            btnHatTemizle_Click(null, EventArgs.Empty);
        }

        private void btnHatSil_Click(object sender, EventArgs e)
        {
            if (_dgvHatirlatma.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek hatırlatmayı seçiniz.");
                return;
            }

            int hatID = Convert.ToInt32(_dgvHatirlatma.SelectedRows[0].Cells["GunlukHatirlatmalar"].Value);
            DialogResult sonuc = MessageBox.Show("Bu hatırlatmayı silmek istediğinize emin misiniz?",
                "Hatırlatma Silme", MessageBoxButtons.YesNo);

            if (sonuc == DialogResult.Yes)
            {
                Calistir("sp_GunlukHatirlatmaSil", P("@GunlukHatirlatmalar", hatID));
                MessageBox.Show("Hatırlatma başarıyla silindi!");
                LoadHatirlatmalar();
                _dgvHatirlatma.ClearSelection();
                btnHatTemizle_Click(null, EventArgs.Empty);
            }
        }

        private void btnHatTemizle_Click(object sender, EventArgs e)
        {
            _hatID.Clear();
            _hatKullaniciID.Clear();
            _hatBaslik.Clear();
            _hatMesaj.Clear();
            _hatOkundu.Checked = false;
            _hatTarih.Value = DateTime.Now;
        }

        // Raporlar: kullanıcı prosedür tipi seçer, sadece SP çağrılır.
        private void btnRaporCalistir_Click(object sender, EventArgs e)
        {
            string secim = _raporSecim.SelectedItem.ToString();
            string spAd = _raporSP[secim];

            if (spAd == "sp_IslemLoglariListele")
            {
                string tabloAdi = _raporTabloAdi.Text.Trim();
                _dgvRapor.DataSource = tabloAdi.Length == 0
                    ? TabloGetir(spAd)
                    : TabloGetir(spAd, P("@TabloAdi", tabloAdi));
            }
            else
            {
                _dgvRapor.DataSource = TabloGetir(spAd);
            }
        }

        // Designer'dan gelen boş eventler
        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void pnlMenu_Paint(object sender, PaintEventArgs e)
        {
        }

        private void lstSonIslemler_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void pnlDolandiricilikTurleri_Paint(object sender, PaintEventArgs e)
        {
        }

        private void pnlDolandiricilikTurleri_Paint_1(object sender, PaintEventArgs e)
        {
        }

        private void dgvDolandiricilikTurleri_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
