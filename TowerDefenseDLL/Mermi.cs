using System;
using System.Collections.Generic;
using System.Text;

namespace TowerDefense.Motor
{
    public class Mermi
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Dusman Hedef { get; set; }
        public int Hasar { get; set; }
        public int Hiz { get; set; } = 30;
        public float Aci { get; set; }

        public Mermi(int baslangicX, int baslangicY, Dusman hedef, int hasar)
        {
            X = baslangicX;
            Y = baslangicY;
            Hedef = hedef;
            Hasar = hasar;
        }
    }
}
