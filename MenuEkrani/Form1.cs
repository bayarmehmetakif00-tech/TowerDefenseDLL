using System;
using System.Drawing;
using System.Windows.Forms;
// DİKKAT: Diğer projedeki Form1'e ulaşabilmek için burayı ekliyoruz:
using TowerDefense.GUI;

namespace MenuEkrani
{
    public partial class MenuEkrani : Form
    {
        public MenuEkrani()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;

            // DİKKAT: Resim diğer projede olduğu için tam yolunu belirtiyoruz:
            this.BackgroundImage = TowerDefense.GUI.Properties.Resources.Arkaplan;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            StilizeEt(btnBasla, "OYUNA BAŞLA", Color.FromArgb(255, 200, 50));
            StilizeEt(btnCikis, "ÇIKIŞ", Color.FromArgb(255, 200, 50));
        }

        private void StilizeEt(Button btn, string metin, Color cerceveRengi)
        {
            btn.Text = metin;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = cerceveRengi;
            btn.BackColor = Color.FromArgb(120, 0, 0, 0);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Verdana", 12, FontStyle.Bold);
        }

        private void btnBasla_Click(object sender, EventArgs e)
        {
            // Diğer projedeki Form1'i çağırıyoruz
            Form1 oyunEkrani = new Form1();
            oyunEkrani.Show();
            this.Hide();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
