using System;
using System.Drawing;
using System.Windows.Forms;

namespace SatrancOyunu
{
    public class TerfiForm : Form
    {
        public TasTipi SecilenTip { get; private set; }
        private bool beyazMi;

        public TerfiForm(bool beyaz)
        {
            beyazMi = beyaz;
            this.Text = "Terfi";
            this.Size = new Size(300, 120);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedToolWindow;
            this.ControlBox = false; // Kapatılamasın

            // Seçenekleri oluştur
            EkleButon(TasTipi.Vezir, 10);
            EkleButon(TasTipi.Kale, 80);
            EkleButon(TasTipi.At, 150);
            EkleButon(TasTipi.Fil, 220);
        }

        private void EkleButon(TasTipi tip, int x)
        {
            Button btn = new Button();
            btn.Size = new Size(60, 60);
            btn.Location = new Point(x, 10);
            btn.Font = new Font("Segoe UI Symbol", 24, FontStyle.Bold);

            // Basit semboller (Resim dosyası yüklemekle uğraşma diye Unicode kullandım)
            string sembol = "";
            if (tip == TasTipi.Vezir) sembol = beyazMi ? "♕" : "♛";
            else if (tip == TasTipi.Kale) sembol = beyazMi ? "♖" : "♜";
            else if (tip == TasTipi.At) sembol = beyazMi ? "♘" : "♞";
            else if (tip == TasTipi.Fil) sembol = beyazMi ? "♗" : "♝";

            btn.Text = sembol;
            btn.Click += (s, e) => { SecilenTip = tip; this.DialogResult = DialogResult.OK; this.Close(); };
            this.Controls.Add(btn);
        }
    }
}