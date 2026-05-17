using System;
using TowerDefense.Motor;

namespace TowerDefense.Motor
{
    public class OkcuKulesi : Kule
    {
        public OkcuKulesi(int x,int y) : base("Okçu Kulesi", 15, 100,150, 150)
        {
            KonumX = x;
            KonumY = y;
        }

        // Kule sınıfındaki abstract metodu eziyoruz (override)
        public override void Saldir(Dusman hedef)
        {
            
        }
    }
}
