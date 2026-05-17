using System;
using System.Drawing;
using System.Windows.Forms;

namespace TowerDefense.GUI
{
    public partial class MenuEkrani : Form
    {
        bool muzikAcik = true;
        System.Media.SoundPlayer menuMuzigiOynatici = new System.Media.SoundPlayer(Properties.Resources.menuMuzigi);
        System.Media.SoundPlayer butonSesiOynatici = new System.Media.SoundPlayer(Properties.Resources.butonSesi);
        public MenuEkrani()
        {
            InitializeComponent();


            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackgroundImage = Properties.Resources.Arkaplan;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            StilizeEt(btnBasla, "OYUNA BAŞLA", Color.FromArgb(255, 200, 50));
            StilizeEt(btnCikis, "ÇIKIŞ", Color.FromArgb(255, 200, 50));
            StilizeEt(btnSes, "MÜZİK AÇIK", Color.FromArgb(255, 200, 50));
            menuMuzigiOynatici.PlayLooping();
        }

        private void StilizeEt(Button btn, string metin, Color cerceveRengi)
        {
            btn.Text = metin;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = cerceveRengi;
            btn.BackColor = Color.FromArgb(120, 0, 0, 0);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Verdana", 10, FontStyle.Bold);
        }


        private void btnBasla_Click_1(object sender, EventArgs e)
        {
            butonSesiOynatici.Play();
            Form1 oyun = new Form1();
            oyun.Show();
            this.Hide();

        }

        private void btnCikis_Click_1(object sender, EventArgs e)
        {
            butonSesiOynatici.Play();
            Application.Exit();
        }

        private void btnSes_Click(object sender, EventArgs e)
        {
            butonSesiOynatici.Play();
            if (muzikAcik == true)
            {
                menuMuzigiOynatici.Stop();
                btnSes.Text = "MÜZİK KAPALI";
                muzikAcik = false;
            }
            else
            {
                menuMuzigiOynatici.PlayLooping();
                btnSes.Text = "MÜZİK AÇIK";
                muzikAcik = true;
            }
        }

        private void MenuEkrani_Paint(object sender, PaintEventArgs e)
        {
            string oyunIsmi = "TOWER DEFENSE";
            using (Font baslikFontu = new Font("Impact", 50, FontStyle.Bold))
            {
                SizeF metinBoyutu = e.Graphics.MeasureString(oyunIsmi, baslikFontu);
                int x = (this.ClientSize.Width - (int)metinBoyutu.Width) / 2;
                int y = 15;
                e.Graphics.DrawString(oyunIsmi, baslikFontu, Brushes.Black, x + 5, y + 5);
                using (SolidBrush baslikFircasi = new SolidBrush(Color.FromArgb(255, 200, 50)))
                {
                    e.Graphics.DrawString(oyunIsmi, baslikFontu, baslikFircasi, x, y);
                }
            }
            
        }
    }
}
