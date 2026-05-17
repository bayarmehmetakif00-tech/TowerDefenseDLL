using System;
using TowerDefense.Motor;

namespace TowerDefense.Motor
{
    public class TopcuKulesi : Kule
    {
        public TopcuKulesi(int x, int y) : base("Topçu Kulesi", 50, 250, 3000, 100)
        {
            KonumX = x;
            KonumY = y;
        }
        public override void Saldir(Dusman hedef)
        {
            // Top kulesi çok yüksek hasar verir
            hedef.HasarAl(Hasar); 

            // Eğer istersen buraya sonradan "Alan Hasarı" mantığı da eklenebilir
            // Şimdilik sadece hedefe vuruyor.
        }
    }
}