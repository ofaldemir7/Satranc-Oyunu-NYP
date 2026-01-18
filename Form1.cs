using System;
using System.Collections.Generic; // Stack için gerekli
using System.Drawing;
using System.Media; // Ses için gerekli
using System.Windows.Forms;

namespace SatrancOyunu
{
    public partial class Form1 : Form
    {
        Tahta tahta;
        Stack<Tahta> hamleGecmisi = new Stack<Tahta>(); // Geri alma hafızası
        Button[,] butonlar;
        Panel panelTahta;
        
        // SÜRE VE SAAT DEĞİŞKENLERİ
        Timer timerBeyaz, timerSiyah;
        int sureBeyaz, sureSiyah;
        int artimSaniye;
        Label lblSureBeyaz, lblSureSiyah;
        GroupBox grpSaatler; // Saatleri içine alacak kutu

        // Geri Al Butonu
        Button btnGeriAl;

        bool siraBeyazda = true;
        int seciliSatir = -1;
        int seciliSutun = -1;

        public Form1(int dakika, int artim)
        {
            InitializeComponent();
            
            sureBeyaz = dakika * 60;
            sureSiyah = dakika * 60;
            artimSaniye = artim;

            ArayuzuHazirla();
            SaatleriKur();
            
            tahta = new Tahta();
            TahtayiCiz();
        }

        public Form1() : this(10, 0) { }

        void ArayuzuHazirla()
        {
            this.Size = new Size(700, 600);
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.Text = "Satranç - NYP Projesi";

            // PANEL (TAHTA)
            panelTahta = new Panel();
            panelTahta.Size = new Size(400, 400);
            panelTahta.Location = new Point(60, 60);
            panelTahta.BackColor = Color.Black;
            this.Controls.Add(panelTahta);

            // KOORDİNATLAR (A-H, 1-8)
            NotasyonlariEkle();

            // SAAT KUTUSU (GROUPBOX) - İsteğin üzerine eklendi
            grpSaatler = new GroupBox();
            grpSaatler.Text = "Zaman Kontrolü";
            grpSaatler.ForeColor = Color.White; // Başlık rengi
            grpSaatler.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grpSaatler.Size = new Size(200, 150);
            grpSaatler.Location = new Point(480, 60);
            this.Controls.Add(grpSaatler);

            // SAAT ETİKETLERİ (GroupBox içine ekliyoruz)
            Label lblSiyahBaslik = new Label() { Text = "SİYAH", Location = new Point(10, 30), ForeColor = Color.LightGray };
            lblSureSiyah = new Label() { Location = new Point(10, 50), Font = new Font("Consolas", 20), ForeColor = Color.LightCoral, AutoSize = true };
            
            Label lblBeyazBaslik = new Label() { Text = "BEYAZ", Location = new Point(10, 90), ForeColor = Color.LightGray };
            lblSureBeyaz = new Label() { Location = new Point(10, 110), Font = new Font("Consolas", 20), ForeColor = Color.LightGreen, AutoSize = true };

            grpSaatler.Controls.Add(lblSiyahBaslik);
            grpSaatler.Controls.Add(lblSureSiyah);
            grpSaatler.Controls.Add(lblBeyazBaslik);
            grpSaatler.Controls.Add(lblSureBeyaz);

            // GERİ AL BUTONU
            btnGeriAl = new Button();
            btnGeriAl.Text = "↩ Hamle Geri Al";
            btnGeriAl.Size = new Size(200, 40);
            btnGeriAl.Location = new Point(480, 230);
            btnGeriAl.BackColor = Color.DarkOrange;
            btnGeriAl.FlatStyle = FlatStyle.Flat;
            btnGeriAl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnGeriAl.Click += BtnGeriAl_Click;
            this.Controls.Add(btnGeriAl);

            SureleriGuncelleUI();
        }

        void NotasyonlariEkle()
        {
            string[] harfler = { "A", "B", "C", "D", "E", "F", "G", "H" };
            for (int i = 0; i < 8; i++)
            {
                Label lblHarf = new Label() { Text = harfler[i], Location = new Point(60 + (i * 50) + 18, 465), ForeColor = Color.Gray, AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) };
                this.Controls.Add(lblHarf);

                Label lblSayi = new Label() { Text = (8 - i).ToString(), Location = new Point(35, 60 + (i * 50) + 15), ForeColor = Color.Gray, AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) };
                this.Controls.Add(lblSayi);
            }
        }

        void SaatleriKur()
        {
            timerBeyaz = new Timer() { Interval = 1000 };
            timerSiyah = new Timer() { Interval = 1000 };
            timerBeyaz.Tick += (s, e) => { sureBeyaz--; SureleriGuncelleUI(); SureKontrol(); };
            timerSiyah.Tick += (s, e) => { sureSiyah--; SureleriGuncelleUI(); SureKontrol(); };
            timerBeyaz.Start(); // Beyaz başlar
        }

        void SureleriGuncelleUI()
        {
            lblSureBeyaz.Text = TimeSpan.FromSeconds(sureBeyaz).ToString(@"mm\:ss");
            lblSureSiyah.Text = TimeSpan.FromSeconds(sureSiyah).ToString(@"mm\:ss");
        }

        void SureKontrol()
        {
            if (sureBeyaz <= 0 || sureSiyah <= 0)
            {
                timerBeyaz.Stop(); timerSiyah.Stop();
                MessageBox.Show("SÜRE BİTTİ! Kazanan: " + (sureBeyaz <= 0 ? "Siyah" : "Beyaz"));
                panelTahta.Enabled = false; // Oyunu kilitle
            }
        }

        void BtnGeriAl_Click(object sender, EventArgs e)
        {
            if (hamleGecmisi.Count > 0)
            {
                // Stack'ten en son durumu çek
                tahta = hamleGecmisi.Pop();
                
                // Sırayı tersine çevir
                siraBeyazda = !siraBeyazda;

                // Saatleri de durdur/başlat mantığını tersine çevir
                if (siraBeyazda) { timerSiyah.Stop(); timerBeyaz.Start(); }
                else { timerBeyaz.Stop(); timerSiyah.Start(); }

                seciliSatir = -1;
                seciliSutun = -1;
                TahtayiGuncelle(); // Tahtayı yeniden çiz
            }
            else
            {
                MessageBox.Show("Geri alınacak hamle yok!");
            }
        }

        void TahtayiCiz()
        {
            panelTahta.Controls.Clear();
            butonlar = new Button[8, 8];

            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Button btn = new Button();
                    btn.Size = new Size(50, 50);
                    btn.Location = new Point(j * 50, i * 50);
                    btn.Tag = new Point(i, j);
                    btn.Click += Btn_Click;
                    btn.Font = new Font("Segoe UI Symbol", 24, FontStyle.Bold);
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    butonlar[i, j] = btn;
                    panelTahta.Controls.Add(btn);
                }
            }
            TahtayiGuncelle();
        }

        void TahtayiGuncelle()
        {
            bool sahCekildi = false;
            Point sahKonumu = new Point(-1, -1);

            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Tas tas = tahta.Kareler[i, j];
                    butonlar[i, j].BackColor = (i + j) % 2 == 0 ? Color.Beige : Color.Peru;
                    butonlar[i, j].Text = tas != null ? TasSembolu(tas) : "";
                }
            }

            // ŞAH KONTROLÜ VE EFEKTLER (İstediğin Özellik)
            if (SahTehditAltindaMi(tahta, siraBeyazda))
            {
                // Şahı bul ve rengini değiştir
                for (int i = 0; i < 8; i++)
                    for (int j = 0; j < 8; j++)
                    {
                        Tas t = tahta.Kareler[i, j];
                        if (t != null && t.Tip == TasTipi.Sah && t.BeyazMi == siraBeyazda)
                        {
                            butonlar[i, j].BackColor = Color.Red; // Görsel Uyarı
                            SystemSounds.Exclamation.Play();      // Sesli Uyarı
                            
                            this.Text = "ŞAH ÇEKİLDİ!";
                            sahCekildi = true;
                        }
                    }
                
                if (MatVarMi(siraBeyazda))
                {
                    timerBeyaz.Stop(); timerSiyah.Stop();
                    MessageBox.Show("ŞAH MAT! Oyun Bitti.");
                    panelTahta.Enabled = false;
                }
            }
            else
            {
                this.Text = "Satranç - Sıra: " + (siraBeyazda ? "Beyaz" : "Siyah");
            }
        }

        string TasSembolu(Tas tas)
        {
             switch (tas.Tip)
            {
                case TasTipi.Piyon: return tas.BeyazMi ? "♙" : "♟";
                case TasTipi.Kale: return tas.BeyazMi ? "♖" : "♜";
                case TasTipi.At: return tas.BeyazMi ? "♘" : "♞";
                case TasTipi.Fil: return tas.BeyazMi ? "♗" : "♝";
                case TasTipi.Vezir: return tas.BeyazMi ? "♕" : "♛";
                case TasTipi.Sah: return tas.BeyazMi ? "♔" : "♚";
                default: return "";
            }
        }

        void Btn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            Point p = (Point)btn.Tag;
            int satir = p.X;
            int sutun = p.Y;
            Tas tiklananTas = tahta.Kareler[satir, sutun];

            // 1. Taş Seçme (Kendi taşınsa)
            if (tiklananTas != null && tiklananTas.BeyazMi == siraBeyazda)
            {
                // Farklı bir kendi taşına tıklarsan seçimi değiştir
                TahtayiGuncelle(); // Önceki renkleri temizle
                seciliSatir = satir;
                seciliSutun = sutun;
                btn.BackColor = Color.Yellow; // Seçili taş rengi
                
                // Gidilebilecek yerleri yak (Highlight)
                OlasiliklariBoya(satir, sutun);
                return;
            }

            // 2. Hamle Yapma (Seçili taş varsa ve boş yere veya rakibe tıklandıysa)
            if (seciliSatir != -1)
            {
                if (HamleGecerliMi(tahta, seciliSatir, seciliSutun, satir, sutun))
                {
                    if (HamleSahBirakiyorMu(seciliSatir, seciliSutun, satir, sutun))
                    {
                        MessageBox.Show("Şah tehdidi varken bu hamleyi yapamazsın!");
                        return;
                    }

                    // --- HAMLE GERİ ALMA İÇİN KAYIT (UNDO) ---
                    // Mevcut tahtanın kopyasını alıp Stack'e atıyoruz
                    hamleGecmisi.Push(tahta.TahtaKopyala());

                    Tas oynayanTas = tahta.Kareler[seciliSatir, seciliSutun];

                    // ROK
                    if (oynayanTas.Tip == TasTipi.Sah && Math.Abs(sutun - seciliSutun) == 2)
                    {
                        if (sutun > seciliSutun) // Kısa
                        {
                            tahta.Kareler[satir, 5] = tahta.Kareler[satir, 7];
                            tahta.Kareler[satir, 7] = null;
                            tahta.Kareler[satir, 5].OynadiMi = true;
                        }
                        else // Uzun
                        {
                            tahta.Kareler[satir, 3] = tahta.Kareler[satir, 0];
                            tahta.Kareler[satir, 0] = null;
                            tahta.Kareler[satir, 3].OynadiMi = true;
                        }
                    }

                    // HAREKET
                    tahta.Kareler[satir, sutun] = oynayanTas;
                    tahta.Kareler[seciliSatir, seciliSutun] = null;
                    oynayanTas.OynadiMi = true;

                    // TERFİ
                    if (oynayanTas.Tip == TasTipi.Piyon)
                    {
                        if ((oynayanTas.BeyazMi && satir == 0) || (!oynayanTas.BeyazMi && satir == 7))
                        {
                            TerfiForm terfi = new TerfiForm(oynayanTas.BeyazMi);
                            if (terfi.ShowDialog() == DialogResult.OK)
                            {
                                switch (terfi.SecilenTip)
                                {
                                    case TasTipi.Vezir: tahta.Kareler[satir, sutun] = new Vezir(oynayanTas.BeyazMi); break;
                                    case TasTipi.Kale: tahta.Kareler[satir, sutun] = new Kale(oynayanTas.BeyazMi); break;
                                    case TasTipi.At: tahta.Kareler[satir, sutun] = new At(oynayanTas.BeyazMi); break;
                                    case TasTipi.Fil: tahta.Kareler[satir, sutun] = new Fil(oynayanTas.BeyazMi); break;
                                }
                            }
                        }
                    }

                    // SIRA DEĞİŞTİR & SAATLER
                    if (siraBeyazda) { sureBeyaz += artimSaniye; timerBeyaz.Stop(); timerSiyah.Start(); }
                    else { sureSiyah += artimSaniye; timerSiyah.Stop(); timerBeyaz.Start(); }

                    siraBeyazda = !siraBeyazda;
                    seciliSatir = -1;
                    seciliSutun = -1;
                    TahtayiGuncelle();
                }
            }
        }
        
        // Gidilebilecek kareleri gösteren metot
        void OlasiliklariBoya(int r, int c)
        {
            Tas tas = tahta.Kareler[r, c];
            for(int i=0; i<8; i++)
            {
                for(int j=0; j<8; j++)
                {
                    if(HamleGecerliMi(tahta, r, c, i, j) && !HamleSahBirakiyorMu(r, c, i, j))
                    {
                        if(tahta.Kareler[i, j] == null) butonlar[i, j].BackColor = Color.LightGreen; // Boş kare
                        else butonlar[i, j].BackColor = Color.Crimson; // Rakip taş (Tehdit)
                    }
                }
            }
        }

        // --- MANTIK METOTLARI (Aynı kaldı) ---
        bool HamleGecerliMi(Tahta t, int r1, int c1, int r2, int c2)
        {
            Tas tas = t.Kareler[r1, c1];
            if (tas == null) return false;
            if (t.Kareler[r2, c2] != null && t.Kareler[r2, c2].BeyazMi == tas.BeyazMi) return false;

            bool uygun = tas.HareketEdebilirMi(t, r1, c1, r2, c2);
            if (!uygun) return false;

            if (tas.Tip == TasTipi.Sah && Math.Abs(c2 - c1) == 2)
            {
                int kaleSutun = (c2 > c1) ? 7 : 0;
                if (!t.YolAcikMi(r1, c1, r1, kaleSutun)) return false;
                if (SahTehditAltindaMi(t, tas.BeyazMi)) return false;
            }
            return true;
        }

        bool HamleSahBirakiyorMu(int r1, int c1, int r2, int c2)
        {
            // HATA BURADAYDI: 't' yerine 'tahta' yazıyoruz.
            Tahta kopya = tahta.TahtaKopyala();

            Tas hareketEden = kopya.Kareler[r1, c1];
            kopya.Kareler[r2, c2] = hareketEden;
            kopya.Kareler[r1, c1] = null;
            return SahTehditAltindaMi(kopya, hareketEden.BeyazMi);
        }

        bool SahTehditAltindaMi(Tahta t, bool beyazMi)
        {
            int sahR = -1, sahC = -1;
            for (int i = 0; i < 8; i++) for (int j = 0; j < 8; j++)
            {
                if (t.Kareler[i, j] != null && t.Kareler[i, j].Tip == TasTipi.Sah && t.Kareler[i, j].BeyazMi == beyazMi)
                { sahR = i; sahC = j; break; }
            }

            for (int i = 0; i < 8; i++) for (int j = 0; j < 8; j++)
            {
                Tas tas = t.Kareler[i, j];
                if (tas != null && tas.BeyazMi != beyazMi)
                    if (tas.HareketEdebilirMi(t, i, j, sahR, sahC)) return true;
            }
            return false;
        }
        
        bool MatVarMi(bool beyazMi)
        {
            for (int r1 = 0; r1 < 8; r1++) for (int c1 = 0; c1 < 8; c1++)
            {
                Tas tas = tahta.Kareler[r1, c1];
                if (tas != null && tas.BeyazMi == beyazMi)
                {
                    for (int r2 = 0; r2 < 8; r2++) for (int c2 = 0; c2 < 8; c2++)
                    {
                        if (HamleGecerliMi(tahta, r1, c1, r2, c2))
                            if (!HamleSahBirakiyorMu(r1, c1, r2, c2)) return false;
                    }
                }
            }
            return true;
        }
    }
}