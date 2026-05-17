using System;
namespace TowerDefense.Motor
{
    public abstract class Dusman
    {
        public string Isim { get; private set; }
        public int Can { get; set; }
        public int Hiz { get; private set; }
        public int OdulParasi { get; set; }

        public int KonumX { get; set; }
        public int KonumY { get; set; }

        public Dusman(string isim, int can, int hiz, int odulParasi)
        {
            Isim = isim;
            Can = can;
            Hiz = hiz;
            OdulParasi = odulParasi;
            KonumX = 0;
            KonumY = 0;
        }

        public virtual void HasarAl(int miktar)
        {
            Can -= miktar;
            if (Can < 0)
            {
                Can = 0;
            }
        }
        public virtual void HareketEt()
        {
            KonumX += Hiz;
        }
    }
}
