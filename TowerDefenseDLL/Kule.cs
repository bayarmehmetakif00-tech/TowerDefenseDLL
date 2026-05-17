using System;
using TowerDefense.Motor;

namespace TowerDefense.Motor
{
    public abstract class Kule
    {
        public string Isim { get; private set; }
        public int Hasar { get; protected set; }
        public int Fiyat { get; private set; }
        public int AtisHizi { get; private set; }
        public int Menzil { get; protected set; }
        public int KonumX { get; set; }
        public int KonumY { get; set; }
        public bool SaldiriyorMu { get; set; } = false;
        public int Seviye { get; set; } = 1;
        public int AtisSayaci { get; set; } = 0; // Her kulenin kendi mermi bekleme süresi

        //Kulenin ateş etmesi için dolması gereken iç sayaç
        private int gecenSure = 0;
        public Kule(string isim, int hasar, int fiyat, int atisHizi,int menzil)
        {
            Isim = isim;
            Hasar = hasar;
            Fiyat = fiyat;
            AtisHizi = atisHizi;
            Menzil = menzil;
        }
        public void ZamanGecir(int deltaZaman, Dusman hedef)
        {
            gecenSure += deltaZaman; // Zamanı biriktir

            // Eğer geçen süre, kulenin atış hızına ulaştıysa veya geçtiyse...
            if (gecenSure >= AtisHizi)
            {
                Saldir(hedef);  // Ateş et!
                gecenSure = 0;  // Sayacı tekrar sıfırla ki bir sonraki atışı beklesin
            }
        }
        public abstract void Saldir(Dusman hedef);

        public virtual void SeviyeAtlat()
        {
            if(Seviye < 4)
            {
                Seviye++;
                Hasar += 10;
                Menzil += 15;
            }
        }



    }
}
