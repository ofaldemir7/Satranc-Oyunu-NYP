using System;
using System.Drawing;
using System.Windows.Forms;

namespace SatrancOyunu
{
    public class MenuForm : Form
    {
        public MenuForm()
        {
            this.Text = "Satranç - Başlangıç";
            this.Size = new Size(450, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 30); // Koyu Tema
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Başlık
            Label lblBaslik = new Label();
            lblBaslik.Text = "SATRANÇ";
            lblBaslik.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblBaslik.ForeColor = Color.Gold;
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(140, 30);
            this.Controls.Add(lblBaslik);

            Label lblAltBaslik = new Label();
            lblAltBaslik.Text = "Zaman Modunu Seç ve BAŞLA";
            lblAltBaslik.Font = new Font("Segoe UI", 12);
            lblAltBaslik.ForeColor = Color.White;
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.Location = new Point(115, 80);
            this.Controls.Add(lblAltBaslik);

            // Butonları oluştur
            OlusturButon("🚀 Bullet (1 dk + 0 sn)", 1, 0, 130);
            OlusturButon("⚡ Blitz (3 dk + 2 sn)", 3, 2, 190);
            OlusturButon("⏱️ Rapid (10 dk + 0 sn)", 10, 0, 250);
            OlusturButon("🐢 Klasik (15 dk + 10 sn)", 15, 10, 310);
        }

        private void OlusturButon(string text, int dk, int sn, int y)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(300, 50);
            btn.Location = new Point(65, y);
            btn.BackColor = Color.WhiteSmoke;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI Semibold", 11, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            // Tıklayınca oyunu başlat
            btn.Click += (s, e) => Baslat(dk, sn);

            this.Controls.Add(btn);
        }

        private void Baslat(int dakika, int saniye)
        {
            Form1 oyunFormu = new Form1(dakika, saniye);
            this.Hide();
            oyunFormu.ShowDialog();
            this.Close(); // Oyun kapanınca programı kapat
        }
    }
}