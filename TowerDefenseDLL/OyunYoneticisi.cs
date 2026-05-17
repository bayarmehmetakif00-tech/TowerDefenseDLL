using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using TowerDefense.Motor;

namespace TowerDefense.Motor
{
    public class OyunYoneticisi
    {
        public int Altin {  get; set; }
        public int UsCani { get; private set; }

        public List<Kule> Kuleler { get; private set; }
        public List<Dusman> Dusmanlar { get; private set; }
        
        public OyunYoneticisi()
        {
            Altin = 300;
            UsCani = 100;
            Kuleler = new List<Kule>();
            Dusmanlar = new List<Dusman>();

        }

        public void DusmanYarat(Dusman d)
        {
            Dusmanlar.Add(d);
        }
        public void KuleInsaEt(Kule k)
        {
            {
                if (Altin >= k.Fiyat)
                {
                    Altin -= k.Fiyat;
                    Kuleler.Add(k);
                }
                else
                {
                    throw new InvalidOperationException("Yetersiz altın! Gerekli: " + k.Fiyat + ", Mevcut: " + Altin);
                }
            }
        }
        public void Guncelle(int deltaZaman)
            {
            // 1. Kuleler Saldırır
            foreach (var dusman in Dusmanlar)
            {
                dusman.HareketEt();
            }
            foreach (var kule in Kuleler)
            {
                Dusman? hedef = null;
                foreach (var dusman in Dusmanlar)
                {
                    // Pisagor teoremi ile aradaki mesafeyi ölçüyoruz
                    double mesafe = Math.Sqrt(Math.Pow(kule.KonumX - dusman.KonumX, 2) + Math.Pow(kule.KonumY - dusman.KonumY, 2));

                    if (mesafe <= kule.Menzil)
                    {
                        hedef = dusman;
                        break;
                    }
                }

                // Eğer hedef bulunduysa ateş et
                if (hedef != null)
                {
                    kule.ZamanGecir(deltaZaman, hedef);
                }
            }



           //Ölen Düşmanları Tespit Et ve Sil (CRUD: DELETE)
            for (int i = Dusmanlar.Count - 1; i >= 0; i--)
            {
                if (Dusmanlar[i].Can <= 0)
                {
                    Altin += Dusmanlar[i].OdulParasi; 
                    Dusmanlar.RemoveAt(i);            
                }
            }
            

        }
        public void UseHasarVer(int miktar)
        {
            UsCani -= miktar;
            if (UsCani < 0)
            {
                UsCani = 0;
            }
        }
    }
}
