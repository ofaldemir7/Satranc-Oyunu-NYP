using System;

namespace SatrancOyunu
{
    public class Tahta
    {
        public Tas[,] Kareler;

        public Tahta()
        {
            Kareler = new Tas[8, 8];
            BaslangicDizilimi();
        }

        public Tahta TahtaKopyala()
        {
            Tahta kopya = new Tahta();
            // Diziyi temizle (Constructor varsayılan dizilim yapıyor, onu silelim)
            Array.Clear(kopya.Kareler, 0, kopya.Kareler.Length);

            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (this.Kareler[i, j] != null)
                    {
                        // Interface üzerinden kopyalama
                        kopya.Kareler[i, j] = this.Kareler[i, j].Kopyala();
                    }
                }
            }
            return kopya;
        }

        public bool YolAcikMi(int r1, int c1, int r2, int c2)
        {
            int rDir = Math.Sign(r2 - r1);
            int cDir = Math.Sign(c2 - c1);
            int r = r1 + rDir;
            int c = c1 + cDir;

            while (r != r2 || c != c2)
            {
                if (Kareler[r, c] != null) return false;
                r += rDir;
                c += cDir;
            }
            return true;
        }

        private void BaslangicDizilimi()
        {
            // Siyahlar
            Kareler[0, 0] = new Kale(false); Kareler[0, 7] = new Kale(false);
            Kareler[0, 1] = new At(false); Kareler[0, 6] = new At(false);
            Kareler[0, 2] = new Fil(false); Kareler[0, 5] = new Fil(false);
            Kareler[0, 3] = new Vezir(false);
            Kareler[0, 4] = new Sah(false);
            for (int j = 0; j < 8; j++) Kareler[1, j] = new Piyon(false);

            // Beyazlar
            Kareler[7, 0] = new Kale(true); Kareler[7, 7] = new Kale(true);
            Kareler[7, 1] = new At(true); Kareler[7, 6] = new At(true);
            Kareler[7, 2] = new Fil(true); Kareler[7, 5] = new Fil(true);
            Kareler[7, 3] = new Vezir(true);
            Kareler[7, 4] = new Sah(true);
            for (int j = 0; j < 8; j++) Kareler[6, j] = new Piyon(true);
        }
    }
}