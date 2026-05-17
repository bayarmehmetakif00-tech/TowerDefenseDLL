using System;
using System.Security.Policy;
using System.Windows.Forms;
using TowerDefense.Motor;
using System.Drawing;
using System.Collections.Generic;
using System.IO;

namespace TowerDefense.GUI
{
    
    public partial class Form1 : Form
    {
        OyunYoneticisi oyun;
        Kule seciliKule = null;
        bool kuleYerlestirmeModu = false;
        bool kuleYikmaModu = false;
        bool kuleYukseltmeModu = false;
        Dictionary<Dusman, Image[]> dusmanGorselleri = new Dictionary<Dusman, Image[]>();

        List<Mermi> havadaUcanMermiler = new List<Mermi>();
        int aktifDalga = 0;
        int uretilecekDusmanSayisi = 0;
        Random rnd = new Random();
        int oyunSayaci = 0;
        
        bool kuleAlmaModu = false;
        System.Media.SoundPlayer okSesiOynatici = new System.Media.SoundPlayer(Properties.Resources.okSesi);
        System.Media.SoundPlayer zaferSesiOynatici = new System.Media.SoundPlayer(Properties.Resources.zaferMuzigi);
        System.Media.SoundPlayer butonSesiOynatici = new System.Media.SoundPlayer(Properties.Resources.butonSesi);
        #region Animasyon_Paketleri

        Image kale1Resim = Properties.Resources.Kale1;
        Image kale2Resim = Properties.Resources.Kale2;
        Image mermiOkResim = Properties.Resources.Arrow;

        Image kuleIdle1 = Properties.Resources.idle1;
        Image kuleIdle2 = Properties.Resources.idle2;
        Image kuleIdle3 = Properties.Resources.idle3;
        Image kuleIdle5 = Properties.Resources.idle5;
        Image okcuSaldiri = Properties.Resources.Attack;
        Image okcuBekleme = Properties.Resources.Idle;

        Image topcuIdle1 = Properties.Resources.Base_Idle;
        Image topcuAttack1 = Properties.Resources.Base_Attack;

        Image topcuIdle2 = Properties.Resources._1_Idle;
        Image topcuAttack2 = Properties.Resources._1_Attack;

        Image topcuIdle3 = Properties.Resources._2_Idle;
        Image topcuAttack3 = Properties.Resources._2_Attack;



        #region Moblar
        Image[] kirmiziTrollKareleri = new Image[]
        {
            Properties.Resources.KTROLL_000,
            Properties.Resources.KTROLL_001,
            Properties.Resources.KTROLL_002,
            Properties.Resources.KTROLL_003,
            Properties.Resources.KTROLL_004,
            Properties.Resources.KTROLL_005,
            Properties.Resources.KTROLL_006,
            Properties.Resources.KTROLL_007,
            Properties.Resources.KTROLL_008,
            Properties.Resources.KTROLL_009
        };

        Image[] beyazTrollKareleri = new Image[]
        {
            Properties.Resources.BTROLL_000,
            Properties.Resources.BTROLL_001,
            Properties.Resources.BTROLL_002,
            Properties.Resources.BTROLL_003,
            Properties.Resources.BTROLL_004,
            Properties.Resources.BTROLL_005,
            Properties.Resources.BTROLL_006,
            Properties.Resources.BTROLL_007,
            Properties.Resources.BTROLL_008,
            Properties.Resources.BTROLL_009
        };

        Image[] trollKareleri = new Image[]
        {
            Properties.Resources.TROLL_YURU_000,
            Properties.Resources.TROLL_YURU_001,
            Properties.Resources.TROLL_YURU_002,
            Properties.Resources.TROLL_YURU_003,
            Properties.Resources.TROLL_YURU_004,
            Properties.Resources.TROLL_YURU_005,
            Properties.Resources.TROLL_YURU_006,
            Properties.Resources.TROLL_YURU_007,
            Properties.Resources.TROLL_YURU_008,
            Properties.Resources.TROLL_YURU_009
        };

        Image[] gorkKareleri = new Image[]
        {
            Properties.Resources.GORK_YURU_001,
            Properties.Resources.GORK_YURU_002,
            Properties.Resources.GORK_YURU_003,
            Properties.Resources.GORK_YURU_004,
            Properties.Resources.GORK_YURU_005,
            Properties.Resources.GORK_YURU_006,
            Properties.Resources.GORK_YURU_007,
            Properties.Resources.GORK_YURU_008,
            Properties.Resources.GORK_YURU_009
        };

        Image[] orkKareleri = new Image[]
        {
            Properties.Resources.ORK_YURU_001,
            Properties.Resources.ORK_YURU_002,
            Properties.Resources.ORK_YURU_003,
            Properties.Resources.ORK_YURU_004,
            Properties.Resources.ORK_YURU_005,
            Properties.Resources.ORK_YURU_006,
            Properties.Resources.ORK_YURU_007,
            Properties.Resources.ORK_YURU_008
        };
        #endregion
        #endregion


        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            oyun = new OyunYoneticisi();
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;

            progressBarCan.Maximum = 100;

            // ÇOK ÖNEMLİ: Zamanlayıcıyı başlatıyoruz ki oyun aksın!
            timer1.Start();


            ArayuzuGuncelle();
        }

        // Timer her 100 ms'de bir bu metodu OTOMATİK çalıştıracak
        private void timer1_Tick(object sender, EventArgs e)
        {
            oyun.Guncelle(100);
            oyunSayaci++;

            // 1. Ekrandaki tüm kutuları yürüt ve çarpışmayı kontrol et
            foreach (var dusman in oyun.Dusmanlar)
            {
                if (dusmanGorselleri.ContainsKey(dusman))
                {
                    if (dusman.KonumX + 100 >= kutuUs.Left)
                    {
                        oyun.UseHasarVer(20);
                        dusman.Can = 0;
                        dusman.OdulParasi = 0;
                    }
                }
            }

            // 2. TEMİZLİK: Ölen düşmanların kutularını ekrandan sil
            List<Dusman> silinecekler = new List<Dusman>();
            foreach (var d in dusmanGorselleri.Keys)
            {
                if (!oyun.Dusmanlar.Contains(d))
                {
                    silinecekler.Add(d);
                }
            }
            foreach (var d in silinecekler)
            {
                dusmanGorselleri.Remove(d);
            }

            // 3. KULELERİN RADARI VE ATEŞ ETMESİ (Dışındaki hatalı % 30 kilidini sildik!)
            foreach (var kule in oyun.Kuleler)
            {
                kule.SaldiriyorMu = false; // Başlangıçta sakin
                kule.AtisSayaci++; // Kulenin kendi mermi sayacı doluyor...

                Dusman enYakinDusman = null;

                foreach (var dusman in oyun.Dusmanlar)
                {
                    int dusmanGercekX = panelYol.Left + dusman.KonumX;
                    int dusmanGercekY = panelYol.Top;

                    double mesafe = Math.Sqrt(Math.Pow(kule.KonumX - dusmanGercekX, 2) + Math.Pow(kule.KonumY - dusmanGercekY, 2));

                    if (mesafe < 200)
                    {
                        kule.SaldiriyorMu = true;
                        enYakinDusman = dusman; // Hedefi belirle
                        break; // İlk gördüğüne kilitlen
                    }
                }

                // ATEŞ ETME KARARI: Eğer hedef varsa VE kule hazırsa ateş et!
                if (enYakinDusman != null && kule.AtisSayaci >= 30)
                {
                    int okCikisY = kule.Seviye > 2 ? kule.KonumY - 45 : kule.KonumY - 65;


                    Mermi yeniMermi;
                    yeniMermi = new Mermi(kule.KonumX, okCikisY, enYakinDusman, kule.Hasar);
                  

                    havadaUcanMermiler.Add(yeniMermi);
                    okSesiOynatici.Play();
                    kule.AtisSayaci = 0;
                }
            }

            //MERMİLERİN HAVADA UÇUŞU VE ÇARPIŞMASI
            for (int i = havadaUcanMermiler.Count - 1; i >= 0; i--)
            {
                Mermi m = havadaUcanMermiler[i];

                if (m.Hedef.Can <= 0)
                {
                    havadaUcanMermiler.RemoveAt(i);
                    continue;
                }

                int hedefMerkezX = panelYol.Left + m.Hedef.KonumX + 60; // 120 genişliğin yarısı
                int hedefMerkezY = panelYol.Top - 55 + 60; // Çizim yüksekliği (-55) + resim yüksekliği/2

                int farkX = hedefMerkezX - m.X;
                int farkY = hedefMerkezY - m.Y;
                double uzaklik = Math.Sqrt(farkX * farkX + farkY * farkY);

                if (uzaklik <= m.Hiz)
                {
                    // BOOM! Mermi hedefe tam olarak çarptı.
                    m.Hedef.Can -= m.Hasar;

                    if (m.Hedef.Can < 0) m.Hedef.Can = 0;

                    havadaUcanMermiler.RemoveAt(i);
                }
                else
                {
                    // MATEMATİK HATASI DÜZELTİLDİ: Math.Round kullanarak küsurat silinmesini (okun havada takılmasını) engelledik!
                    m.X += (int)Math.Round((farkX / uzaklik) * m.Hiz);
                    m.Y += (int)Math.Round((farkY / uzaklik) * m.Hiz);
                }
            }

            this.Invalidate();

            if (uretilecekDusmanSayisi == 0 && oyun.Dusmanlar.Count == 0 && btnDalgaBaslat.Enabled == false)
            {
                btnDalgaBaslat.Enabled = true;
                zaferSesiOynatici.Play();
                MessageBox.Show($"Dalga {aktifDalga} Temizlendi! Yeni kuleler dik ve hazır olduğunda başla.", "Tebrikler");
            }

            ArayuzuGuncelle();

            if (oyun.UsCani <= 0)
            {
                timer1.Stop();
                timerUretici.Stop();
                try
                {
                    string dosyaYolu = "EnYuksekSkor.txt";
                    int eskiSkor = 0;
                    if (File.Exists(dosyaYolu))
                    {
                        string okunan = File.ReadAllText(dosyaYolu);
                        int.TryParse(okunan, out eskiSkor);
                    }
                    if(aktifDalga> eskiSkor)
                    {
                        File.WriteAllText(dosyaYolu, aktifDalga.ToString());
                        MessageBox.Show($"Üs Yıkıldı! OYUN BİTTİ.\n\nYENİ REKOR! Ulaştığın Dalga: {aktifDalga} (Skor dosyaya kaydedildi.)", "Game Over");
                    }
                    else
                    {
                        MessageBox.Show($"Üs Yıkıldı! OYUN BİTTİ.\nUlaştığın Dalga: {aktifDalga}\n(En Yüksek Rekor: {eskiSkor})", "Game Over");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Oyun bitti ama skor kaydedilirken hata oluştu: " + ex.Message);
                }
            }
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                ModlariSifirla();
            }
            else if (e.KeyCode == Keys.B)
            {
                kuleYerlestirmeModu = true;
                kuleYikmaModu = false;
                kuleYukseltmeModu = false;
                this.Cursor = Cursors.Cross;
            }
            else if (e.KeyCode == Keys.S)
            {
                kuleYerlestirmeModu = false;
                kuleYukseltmeModu = false;
                kuleYikmaModu = true;
                this.Cursor = Cursors.No;
            }
            else if (e.KeyCode == Keys.U)
            {
                kuleYerlestirmeModu = false;
                kuleYikmaModu = false;
                kuleYukseltmeModu = true;
                this.Cursor = Cursors.Hand;
            }
        }
        private void ModlariSifirla()
        {
            kuleYerlestirmeModu = false;
            kuleYikmaModu = false;
            kuleYukseltmeModu = false;
            seciliKule = null;
            this.Cursor = Cursors.Default;

        }

        // Kule satın alma butonunun kodu (Senin butonun adı farklıysa ona göre ayarla)
        private void btnKuleAl_Click(object sender, EventArgs e)
        {
            butonSesiOynatici.Play();
            
            if (oyun.Altin >= 100) // Okçu kulesi parası
            {
                kuleYerlestirmeModu = true;
                this.Cursor = Cursors.Cross; // Farenin şeklini artı (nişangah) yap
            }
            else
            {
                MessageBox.Show("Yetersiz Altın!");
            }
        }
        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                ModlariSifirla();
                return;
            }
            if (kuleYerlestirmeModu)
            {

                if (panelYol.Bounds.Contains(e.Location))
                {
                    MessageBox.Show("Kuleler yolun üzerine inşa edilemez!");
                    return;
                }
                foreach (var kule in oyun.Kuleler)
                {
                    // Pisagor ile iki kule merkezi arası mesafeyi ölçüyoruz
                    double mesafe = Math.Sqrt(Math.Pow(kule.KonumX - e.X, 2) + Math.Pow(kule.KonumY - e.Y, 2));

                    if (mesafe < 70) // 70 pikselden yakınsa izin verme (Boyutun 80x80 olduğunu hatırla)
                    {
                        MessageBox.Show("Burada zaten bir kule var veya kuleler birbirine çok yakın!");
                        return;
                    }
                }
                Kule yeniKule = new OkcuKulesi(e.X, e.Y);
                oyun.KuleInsaEt(yeniKule);

                kuleYerlestirmeModu = false;
                this.Cursor = Cursors.Default; 
                
            }
            else if (kuleYikmaModu)
            {
                for (int i = 0; i < oyun.Kuleler.Count; i++)
                {
                    Kule kule = oyun.Kuleler[i];
                    Rectangle kuleAlani = new Rectangle(kule.KonumX - 40, kule.KonumY - 60, 80, 80);
                    if (kuleAlani.Contains(e.Location))
                    {
                        int iadeAltin = 50 + ((kule.Seviye - 1) * 75);
                        oyun.Altin += iadeAltin;
                        oyun.Kuleler.RemoveAt(i);
                        ModlariSifirla();
                        break;
                    }
                }
            }
            else if (kuleYukseltmeModu)
            {
                foreach (var kule in oyun.Kuleler)
                {
                    Rectangle kuleAlani = new Rectangle(kule.KonumX - 40, kule.KonumY - 60, 80, 80);
                    this.Cursor = Cursors.Cross;
                    if (kuleAlani.Contains(e.Location))
                    {
                        int maliyet = kule.Seviye * 150;
                        if (oyun.Altin >= maliyet)
                        {
                            if (kule.Seviye < 4)
                            {
                                oyun.Altin -= maliyet;
                                kule.SeviyeAtlat();
                                this.Cursor = Cursors.Default;
                                ArayuzuGuncelle();

                            }
                            else
                            {
                                MessageBox.Show("Bu Kule Maksimum Seviyeye Ulaştı!");
                                this.Cursor = Cursors.Default;
                            }
                        }
                        else
                        {
                            MessageBox.Show($"Upgrade için {maliyet} altın gerekiyor");
                            this.Cursor = Cursors.Default;
                        }
                        break;

                    }
                    this.Cursor = Cursors.Default;
                }
                ArayuzuGuncelle();
            }
            else
            {
                seciliKule = null;
                foreach(var kule in oyun.Kuleler)
                {
                    Rectangle kuleAlani = new Rectangle(kule.KonumX - 40, kule.KonumY - 60, 80, 80);
                    if (kuleAlani.Contains(e.Location))
                    {
                        seciliKule = kule; // Kuleyi seç
                        break; // Kuleyi bulduk, diğerlerine bakmaya gerek yok
                    }
                }
            }
        }

        private void ArayuzuGuncelle()
        {
            lblAltin.Text = "Altın: " + oyun.Altin;
            progressBarCan.Value = oyun.UsCani;


            if (flowLayoutPanel1 != null)
            {
                this.Invalidate(flowLayoutPanel1.Bounds);
            }


        }


        private void timerUretici_Tick(object sender, EventArgs e)
        {
            // Eğer üretilecek düşman hakkımız varsa üret
            if (uretilecekDusmanSayisi > 0)
            {
                Dusman yeniDusman;
                Image[] kareler;
                int zar = rnd.Next(0, 100);
                if (aktifDalga >= 5 && zar < 15)
                {
                    yeniDusman = new KırmızıTroll();
                    kareler = kirmiziTrollKareleri;
                }
                else if (aktifDalga >= 5 && zar < 30)
                {
                    yeniDusman = new BeyazTroll();
                    kareler = beyazTrollKareleri;

                }
                else if (aktifDalga >= 3 && zar < 50)
                {
                    yeniDusman = new Troll();
                    kareler = trollKareleri;
                }

                else if (aktifDalga >= 3 && zar < 70)
                {
                    yeniDusman = new GucluOrk();
                    kareler = gorkKareleri;
                }
                else
                {
                    yeniDusman = new HizliDusman();
                    kareler = orkKareleri;
                }
                yeniDusman.KonumY = panelYol.Top + 10;
                oyun.DusmanYarat(yeniDusman);
                dusmanGorselleri.Add(yeniDusman, kareler);
                // Ürettiğimiz için sayacı 1 düşür
                uretilecekDusmanSayisi--;
            }
            else
            {
                
                timerUretici.Stop();
            }

        }

        private void btnDalgaBaslat_Click(object sender, EventArgs e)
        {
            butonSesiOynatici.Play();
            aktifDalga++;
            uretilecekDusmanSayisi = aktifDalga * 2;

            lblDalga.Text = "Dalga: " + aktifDalga; 

            btnDalgaBaslat.Enabled = false; 

            timerUretici.Start(); 
        }

        private void lblDalga_Click(object sender, EventArgs e)
        {
            lblDalga.Text = "Dalga: " + aktifDalga;

        }



        private void Form1_Paint(object sender, PaintEventArgs e)
        {


            using (SolidBrush yolFircasi = new SolidBrush(Color.Gray))
            {
                e.Graphics.FillRectangle(yolFircasi, panelYol.Left, panelYol.Top, panelYol.Width, panelYol.Height);
            }

            foreach (var kule in oyun.Kuleler)
            {
                if (kule.KonumY < panelYol.Top)
                {
                    KuleyiCiz(e.Graphics, kule);
                }
            }

            foreach (var item in dusmanGorselleri)
            {
                Dusman d = item.Key;
                Image[] animasyonPaketi = item.Value;

                // ÖNEMLİ MATEMATİK:
                // Çizimi Form'a yaptığımız için, düşmanların form üzerindeki gerçek yerini bulmalıyız.
                // X koordinatı: Yolun formdaki başlangıç noktası + Düşmanın yoldaki adımı
                int gercekX = panelYol.Left + d.KonumX;

                // Y koordinatı: Yolun formdaki yüksekliği - İstediğin taşma payı (-35 gibi)
                int gercekY = panelYol.Top - 55;
                int kare = (d.KonumX / 2) % animasyonPaketi.Length;

                // Ve çiziyoruz (İlerde Boss gelirse 80, 80 yerine 150, 150 yaparsın ve taşar!)
                e.Graphics.DrawImage(animasyonPaketi[kare], gercekX, gercekY, 120, 120);
                int barGenislik = 60;
                int barYukseklik = 6; // Biraz daha ince yaparak zarif durmasını sağlayabiliriz
                int barX = gercekX + 30;
                int barY = gercekY + 15;

                // 1. Arka Plan (Boş Kısım - Koyu Gri/Siyah yaparak kırmızı canın öne çıkmasını sağlıyoruz)
                e.Graphics.FillRectangle(Brushes.DimGray, barX, barY, barGenislik, barYukseklik);

                float maksCan = 50f;
                if (d is GucluOrk) maksCan = 80f;
                else if (d is Troll) maksCan = 120f;
                else if (d is BeyazTroll) maksCan = 150f;
                else if (d is KırmızıTroll) maksCan = 200f;
                float canOrani = (float)d.Can / maksCan;
                if (canOrani < 0) canOrani = 0;
                int doluGenislik = (int)(barGenislik * canOrani);

                e.Graphics.FillRectangle(Brushes.Red, barX, barY, doluGenislik, barYukseklik);

                // 3. Çerçeve (Siyah - Barın sınırlarını netleştirir)
                e.Graphics.DrawRectangle(Pens.Black, barX, barY, barGenislik, barYukseklik);
            }

            foreach (var kule in oyun.Kuleler)
            {
                if (kule.KonumY >= panelYol.Top) // Eğer kule yolun altındaysa
                {
                    KuleyiCiz(e.Graphics, kule);
                }
            }
            SolidBrush mermiFircasi = new SolidBrush(Color.Yellow);
            foreach (var mermi in havadaUcanMermiler)
            {

                // Atan2 fonksiyonu ile düşman ve mermi arasındaki açıyı radyan olarak bulup dereceye çeviriyoruz
                float farkX = (panelYol.Left + mermi.Hedef.KonumX + 60) - mermi.X;
                float farkY = (panelYol.Top - 55 + 60) - mermi.Y;
                mermi.Aci = (float)(Math.Atan2(farkY, farkX) * (180 / Math.PI));
                var state = e.Graphics.Save();

                // Dönme merkezini okun olduğu yere taşı
                e.Graphics.TranslateTransform(mermi.X, mermi.Y);
                e.Graphics.RotateTransform(mermi.Aci);
                // Okun tam merkezden dönmesi için -15, -5 gibi değerlerle ortalıyoruz
                e.Graphics.DrawImage(Properties.Resources.Arrow, -12, -1, 15, 2);

                // 6. Koordinat sistemini eski haline getir
                e.Graphics.Restore(state);
            }
            string aktifModMetni = "";
            Color cerceveRengi = Color.Transparent;
            if (kuleYerlestirmeModu)
            {
                aktifModMetni = "İNŞA MODU(B)";
                cerceveRengi = Color.LimeGreen;
            }
            if (kuleYikmaModu)
            {
                aktifModMetni = "YIKMA MODU(S)";
                cerceveRengi = Color.Red;
            }
            if (kuleYukseltmeModu)
            {
                aktifModMetni = "YÜKSELTME MODU(U)";
                cerceveRengi = Color.DeepSkyBlue;
            }
            if (cerceveRengi != Color.Transparent)
            {
                using (Pen kalem = new Pen(cerceveRengi, 10))
                using (Font font = new Font("Impact", 14, FontStyle.Bold))
                using (SolidBrush yaziFircasi = new SolidBrush(cerceveRengi))
                {
                    e.Graphics.DrawRectangle(kalem, 5, 5, this.ClientSize.Width - 10, this.ClientSize.Height - 10);
                    e.Graphics.DrawString(aktifModMetni, font, Brushes.Black, 12, 72);
                    e.Graphics.DrawString(aktifModMetni, font, yaziFircasi, 10, 70);
                }

            }
            Image aktifKaleResmi;
            if (oyun.UsCani > 50)
            {
                aktifKaleResmi = kale1Resim;
            }
            else
            {
                aktifKaleResmi = kale2Resim;
            }

            e.Graphics.DrawImage(aktifKaleResmi, kutuUs.Left, kutuUs.Top, kutuUs.Width, kutuUs.Height);

        }

        private void KuleyiCiz(Graphics g, Kule kule)
        {
            Image kuleResmi;
            int kuleKareSayisi;
            if (kule.Seviye == 1) { kuleResmi = kuleIdle1; kuleKareSayisi = 4; }
            else if (kule.Seviye == 2) { kuleResmi = kuleIdle2; kuleKareSayisi = 4; }
            else if (kule.Seviye == 3) { kuleResmi = kuleIdle3; kuleKareSayisi = 6; }
            else { kuleResmi = kuleIdle5; kuleKareSayisi = 6; }


            int kuleKareGenislik = kuleResmi.Width / kuleKareSayisi;
            int kuleKare = (oyunSayaci / 2) % kuleKareSayisi;

            Rectangle kuleKaynak = new Rectangle(kuleKare * kuleKareGenislik, 0, kuleKareGenislik, kuleResmi.Height);
            Rectangle kuleHedef = new Rectangle(kule.KonumX - 40, kule.KonumY - 60, 80, 80);

            g.DrawImage(kuleResmi, kuleHedef, kuleKaynak, GraphicsUnit.Pixel);

            if (kule.Seviye <= 2)
            {
                Image okcuResmi = kule.SaldiriyorMu ? okcuSaldiri : okcuBekleme;
                int okcuKareSayisi = kule.SaldiriyorMu ? 6 : 4;
                int okcuKareGenislik = okcuResmi.Width / okcuKareSayisi;
                int okcuKare = (oyunSayaci / 2) % okcuKareSayisi;

                Rectangle okcuKaynak = new Rectangle(okcuKare * okcuKareGenislik, 0, okcuKareGenislik, okcuResmi.Height);

                // Seviyeye göre okçuyu kule tepesine oturtan kayma
                int yukseklikKaymasi = kule.Seviye * 10;
                Rectangle okcuHedef = new Rectangle(kule.KonumX - 20, kule.KonumY - 30 - yukseklikKaymasi, 40, 40);

                g.DrawImage(okcuResmi, okcuHedef, okcuKaynak, GraphicsUnit.Pixel);
            }
            if (kule == seciliKule)
            {
                using (Pen menzilKalemi = new Pen(Color.Red, 2))
                {
                    menzilKalemi.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                    g.DrawEllipse(menzilKalemi, kule.KonumX - 200, kule.KonumY - 200, 400, 400);
                }
            }
        }

        private void btnUgrade_Click(object sender, EventArgs e)
        {
            butonSesiOynatici.Play();
            kuleYukseltmeModu = true;
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
