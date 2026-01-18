using System;

namespace SatrancOyunu
{
    // Arayüz (Interface) - NYP Prensibi
    public interface IKopyalanabilir
    {
        Tas Kopyala();
    }

    public enum TasTipi { Bos, Piyon, Kale, At, Fil, Vezir, Sah }

    // Soyut Sınıf (Abstract Class) - Inheritance & Polymorphism
    public abstract class Tas : IKopyalanabilir
    {
        public TasTipi Tip { get; set; }
        public bool BeyazMi { get; set; }
        public bool OynadiMi { get; set; } = false;

        // Polimorfik Metot: Her taş nasıl hareket edeceğini kendi bilir.
        public abstract bool HareketEdebilirMi(Tahta t, int r1, int c1, int r2, int c2);

        // Interface implementasyonu (Abstract olarak bırakıyoruz, çocuklar dolduracak)
        public abstract Tas Kopyala();
    }

    // --- ALT SINIFLAR ---

    public class Piyon : Tas
    {
        public Piyon(bool beyaz) { Tip = TasTipi.Piyon; BeyazMi = beyaz; }

        public override bool HareketEdebilirMi(Tahta t, int r1, int c1, int r2, int c2)
        {
            int dr = r2 - r1;
            int dc = c2 - c1;
            int yon = BeyazMi ? -1 : 1;
            int startRow = BeyazMi ? 6 : 1;

            if (dc == 0) // Düz gitme
            {
                if (dr == yon) return t.Kareler[r2, c2] == null;
                if (dr == 2 * yon) return r1 == startRow && t.Kareler[r2, c2] == null && t.Kareler[r1 + yon, c1] == null;
            }
            else if (Math.Abs(dc) == 1 && dr == yon) // Çapraz yeme
            {
                return t.Kareler[r2, c2] != null;
            }
            return false;
        }
        public override Tas Kopyala() { return new Piyon(BeyazMi) { OynadiMi = this.OynadiMi }; }
    }

    public class Kale : Tas
    {
        public Kale(bool beyaz) { Tip = TasTipi.Kale; BeyazMi = beyaz; }
        public override bool HareketEdebilirMi(Tahta t, int r1, int c1, int r2, int c2)
        {
            if (r1 != r2 && c1 != c2) return false;
            return t.YolAcikMi(r1, c1, r2, c2);
        }
        public override Tas Kopyala() { return new Kale(BeyazMi) { OynadiMi = this.OynadiMi }; }
    }

    public class At : Tas
    {
        public At(bool beyaz) { Tip = TasTipi.At; BeyazMi = beyaz; }
        public override bool HareketEdebilirMi(Tahta t, int r1, int c1, int r2, int c2)
        {
            int absDr = Math.Abs(r2 - r1);
            int absDc = Math.Abs(c2 - c1);
            return (absDr == 2 && absDc == 1) || (absDr == 1 && absDc == 2);
        }
        public override Tas Kopyala() { return new At(BeyazMi) { OynadiMi = this.OynadiMi }; }
    }

    public class Fil : Tas
    {
        public Fil(bool beyaz) { Tip = TasTipi.Fil; BeyazMi = beyaz; }
        public override bool HareketEdebilirMi(Tahta t, int r1, int c1, int r2, int c2)
        {
            if (Math.Abs(r2 - r1) != Math.Abs(c2 - c1)) return false;
            return t.YolAcikMi(r1, c1, r2, c2);
        }
        public override Tas Kopyala() { return new Fil(BeyazMi) { OynadiMi = this.OynadiMi }; }
    }

    public class Vezir : Tas
    {
        public Vezir(bool beyaz) { Tip = TasTipi.Vezir; BeyazMi = beyaz; }
        public override bool HareketEdebilirMi(Tahta t, int r1, int c1, int r2, int c2)
        {
            int dr = Math.Abs(r2 - r1);
            int dc = Math.Abs(c2 - c1);
            if (dr != 0 && dc != 0 && dr != dc) return false;
            return t.YolAcikMi(r1, c1, r2, c2);
        }
        public override Tas Kopyala() { return new Vezir(BeyazMi) { OynadiMi = this.OynadiMi }; }
    }

    public class Sah : Tas
    {
        public Sah(bool beyaz) { Tip = TasTipi.Sah; BeyazMi = beyaz; }
        public override bool HareketEdebilirMi(Tahta t, int r1, int c1, int r2, int c2)
        {
            int absDr = Math.Abs(r2 - r1);
            int absDc = Math.Abs(c2 - c1);
            if (absDr <= 1 && absDc <= 1) return true;
            // Rok izni matematiksel olarak burada verilir, güvenlik kontrolü Form1'de yapılır.
            if (absDr == 0 && absDc == 2 && !OynadiMi) return true;
            return false;
        }
        public override Tas Kopyala() { return new Sah(BeyazMi) { OynadiMi = this.OynadiMi }; }
    }
}