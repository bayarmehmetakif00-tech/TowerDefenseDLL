namespace TowerDefense.GUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblAltin = new Label();
            progressBarCan = new ProgressBar();
            btnKuleAl = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            kutuUs = new Panel();
            panelYol = new Panel();
            timerUretici = new System.Windows.Forms.Timer(components);
            btnDalgaBaslat = new Button();
            lblDalga = new Label();
            btnUgrade = new Button();
            pictureBox1 = new PictureBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblAltin
            // 
            lblAltin.Anchor = AnchorStyles.None;
            lblAltin.AutoSize = true;
            lblAltin.BackColor = Color.Transparent;
            lblAltin.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAltin.ForeColor = Color.WhiteSmoke;
            lblAltin.Location = new Point(13, 8);
            lblAltin.Margin = new Padding(5, 0, 0, 0);
            lblAltin.Name = "lblAltin";
            lblAltin.Size = new Size(85, 20);
            lblAltin.TabIndex = 0;
            lblAltin.Text = "Altin= 300";
            lblAltin.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // progressBarCan
            // 
            progressBarCan.Location = new Point(246, 12);
            progressBarCan.Name = "progressBarCan";
            progressBarCan.Size = new Size(505, 29);
            progressBarCan.TabIndex = 1;
            // 
            // btnKuleAl
            // 
            btnKuleAl.Location = new Point(12, 512);
            btnKuleAl.Name = "btnKuleAl";
            btnKuleAl.Size = new Size(137, 29);
            btnKuleAl.TabIndex = 2;
            btnKuleAl.Text = "Okçu Kulesi(100)";
            btnKuleAl.UseVisualStyleBackColor = true;
            btnKuleAl.Click += btnKuleAl_Click;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // kutuUs
            // 
            kutuUs.BackColor = Color.Transparent;
            kutuUs.BackgroundImageLayout = ImageLayout.Zoom;
            kutuUs.Location = new Point(724, 169);
            kutuUs.Name = "kutuUs";
            kutuUs.Size = new Size(250, 250);
            kutuUs.TabIndex = 6;
            kutuUs.Visible = false;
            // 
            // panelYol
            // 
            panelYol.BackColor = Color.Transparent;
            panelYol.Location = new Point(0, 328);
            panelYol.Name = "panelYol";
            panelYol.Size = new Size(718, 43);
            panelYol.TabIndex = 7;
            panelYol.Visible = false;
            // 
            // timerUretici
            // 
            timerUretici.Interval = 2000;
            timerUretici.Tick += timerUretici_Tick;
            // 
            // btnDalgaBaslat
            // 
            btnDalgaBaslat.BackColor = Color.DeepSkyBlue;
            btnDalgaBaslat.Location = new Point(12, 12);
            btnDalgaBaslat.Name = "btnDalgaBaslat";
            btnDalgaBaslat.Size = new Size(150, 54);
            btnDalgaBaslat.TabIndex = 8;
            btnDalgaBaslat.Text = "Sonraki Dalgaya Geç";
            btnDalgaBaslat.UseVisualStyleBackColor = false;
            btnDalgaBaslat.Click += btnDalgaBaslat_Click;
            // 
            // lblDalga
            // 
            lblDalga.AutoSize = true;
            lblDalga.BackColor = Color.Transparent;
            lblDalga.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblDalga.Location = new Point(12, 105);
            lblDalga.Name = "lblDalga";
            lblDalga.Size = new Size(75, 20);
            lblDalga.TabIndex = 9;
            lblDalga.Text = "Dalga= 0";
            // 
            // btnUgrade
            // 
            btnUgrade.Location = new Point(155, 512);
            btnUgrade.Name = "btnUgrade";
            btnUgrade.Size = new Size(114, 29);
            btnUgrade.TabIndex = 10;
            btnUgrade.Text = "Kule Yükselt";
            btnUgrade.UseVisualStyleBackColor = true;
            btnUgrade.Click += btnUgrade_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = Properties.Resources.altin;
            pictureBox1.Location = new Point(101, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(24, 24);
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel1.BackColor = Color.FromArgb(150, 0, 0, 0);
            flowLayoutPanel1.BorderStyle = BorderStyle.FixedSingle;
            flowLayoutPanel1.Controls.Add(pictureBox1);
            flowLayoutPanel1.Controls.Add(lblAltin);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanel1.Location = new Point(2, 2);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(3);
            flowLayoutPanel1.Size = new Size(136, 38);
            flowLayoutPanel1.TabIndex = 12;
            flowLayoutPanel1.WrapContents = false;
            // 
            // panel1
            // 
            panel1.AutoSize = true;
            panel1.BackColor = Color.Gold;
            panel1.Controls.Add(flowLayoutPanel1);
            panel1.Location = new Point(834, 12);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(2);
            panel1.Size = new Size(140, 42);
            panel1.TabIndex = 13;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Green;
            BackgroundImage = Properties.Resources.cimarkaplan;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1000, 553);
            Controls.Add(panel1);
            Controls.Add(lblDalga);
            Controls.Add(btnUgrade);
            Controls.Add(btnDalgaBaslat);
            Controls.Add(panelYol);
            Controls.Add(kutuUs);
            Controls.Add(btnKuleAl);
            Controls.Add(progressBarCan);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            FormClosed += Form1_FormClosed;
            Paint += Form1_Paint;
            MouseClick += Form1_MouseClick;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAltin;
        private ProgressBar progressBarCan;
        private Button btnKuleAl;
        private System.Windows.Forms.Timer timer1;
        private Panel kutuUs;
        private Panel panelYol;
        private System.Windows.Forms.Timer timerUretici;
        private Button btnDalgaBaslat;
        private Label lblDalga;
        private Button btnUgrade;
        private PictureBox pictureBox1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel1;
    }
}
