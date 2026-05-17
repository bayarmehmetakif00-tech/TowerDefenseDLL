namespace TowerDefense.GUI
{
    partial class MenuEkrani
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnBasla = new Button();
            btnCikis = new Button();
            btnSes = new Button();
            SuspendLayout();
            // 
            // btnBasla
            // 
            btnBasla.Location = new Point(349, 105);
            btnBasla.Name = "btnBasla";
            btnBasla.Size = new Size(94, 53);
            btnBasla.TabIndex = 0;
            btnBasla.Text = "OYUNA BAŞLA";
            btnBasla.UseVisualStyleBackColor = true;
            btnBasla.Click += btnBasla_Click_1;
            // 
            // btnCikis
            // 
            btnCikis.Location = new Point(349, 229);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(94, 29);
            btnCikis.TabIndex = 1;
            btnCikis.Text = "ÇIKIŞ";
            btnCikis.UseVisualStyleBackColor = true;
            btnCikis.Click += btnCikis_Click_1;
            // 
            // btnSes
            // 
            btnSes.Location = new Point(349, 164);
            btnSes.Name = "btnSes";
            btnSes.Size = new Size(94, 59);
            btnSes.TabIndex = 2;
            btnSes.Text = "Müzik Aç/Kapa";
            btnSes.UseVisualStyleBackColor = true;
            btnSes.Click += btnSes_Click;
            // 
            // MenuEkrani
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Arkaplan;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSes);
            Controls.Add(btnCikis);
            Controls.Add(btnBasla);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MenuEkrani";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MenuEkrani";
            Paint += MenuEkrani_Paint;
            ResumeLayout(false);
        }

        #endregion

        private Button btnBasla;
        private Button btnCikis;
        private Button btnSes;
    }
}