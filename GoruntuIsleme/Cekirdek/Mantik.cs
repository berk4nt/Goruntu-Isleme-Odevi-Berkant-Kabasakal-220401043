using System;

namespace GoruntuIsleme.Cekirdek
{
    public enum MantikOp { AND, OR, XOR, NAND, NOR, XNOR }
    public enum Tasma { At, Doyur, Dondur }

    /// <summary>
    /// W10 – Mantıksal operatörler: her piksel (ve kanal) 8 bitlik ikili sayı olarak ele alınır, karşılıklı bitler
    /// AND / OR / XOR / NAND / NOR / XNOR ile birleştirilir. Bit dilimleme, maskeleme, kaydırma.
    /// </summary>
    public static class Mantik
    {
        public static readonly string[] OpAd = { "AND", "OR", "XOR", "NAND", "NOR", "XNOR" };
        public static readonly string[] TasmaAd = { "Taşan bitler atılır", "255'te doyur", "Döndür (rotate)" };

        /// <summary>8 bitlik bitsel işlem (NAND/NOR/XNOR: sonucun tersi, 8 bit ile sınırlı).</summary>
        public static int Bit(MantikOp op, int a, int b)
        {
            switch (op)
            {
                case MantikOp.AND: return a & b;
                case MantikOp.OR: return a | b;
                case MantikOp.XOR: return a ^ b;
                case MantikOp.NAND: return ~(a & b) & 255;
                case MantikOp.NOR: return ~(a | b) & 255;
                default: return ~(a ^ b) & 255;
            }
        }

        public static string Ikili(int v) { return Convert.ToString(v & 255, 2).PadLeft(8, '0'); }

        static int Pk(int r, int g, int b) { return unchecked((int)0xFF000000) | ((r & 255) << 16) | ((g & 255) << 8) | (b & 255); }

        /// <summary>İki resim arasında her kanalda bitsel işlem.</summary>
        public static Resim Resimler(Resim a, Resim b, MantikOp op)
        {
            var o = new Resim(a.Genislik, a.Yukseklik);
            for (int i = 0; i < a.Piksel.Length; i++)
            {
                int p = a.Piksel[i], q = b.Piksel[i];
                o.Piksel[i] = Pk(Bit(op, (p >> 16) & 255, (q >> 16) & 255), Bit(op, (p >> 8) & 255, (q >> 8) & 255), Bit(op, p & 255, q & 255));
            }
            return o;
        }

        /// <summary>NOT: bitlerin tersi (255 − P).</summary>
        public static Resim Not(Resim r)
        {
            var o = new Resim(r.Genislik, r.Yukseklik);
            for (int i = 0; i < r.Piksel.Length; i++) o.Piksel[i] = unchecked((int)0xFF000000) | (~r.Piksel[i] & 0xFFFFFF);
            return o;
        }

        static int Luma(int p) { return (int)Math.Round(0.299 * ((p >> 16) & 255) + 0.587 * ((p >> 8) & 255) + 0.114 * (p & 255)); }

        public static Resim Gri(Resim r)
        {
            var o = new Resim(r.Genislik, r.Yukseklik);
            for (int i = 0; i < r.Piksel.Length; i++) { int v = Luma(r.Piksel[i]); o.Piksel[i] = Pk(v, v, v); }
            return o;
        }

        /// <summary>Siyah-beyaz: gri &gt; t → 255 (1), değilse 0.</summary>
        public static Resim Ikilestir(Resim r, int t)
        {
            var o = new Resim(r.Genislik, r.Yukseklik);
            for (int i = 0; i < r.Piksel.Length; i++) { int v = Luma(r.Piksel[i]) > t ? 255 : 0; o.Piksel[i] = Pk(v, v, v); }
            return o;
        }

        /// <summary>Her kanalı sabit sayı ile işleyip ölçekler: Q = min(255, (P op C) · k).</summary>
        public static Resim Sabit(Resim r, int c, MantikOp op, int k = 1)
        {
            var o = new Resim(r.Genislik, r.Yukseklik);
            for (int i = 0; i < r.Piksel.Length; i++)
            {
                int p = r.Piksel[i];
                o.Piksel[i] = Pk(Math.Min(255, Bit(op, (p >> 16) & 255, c) * k), Math.Min(255, Bit(op, (p >> 8) & 255, c) * k), Math.Min(255, Bit(op, p & 255, c) * k));
            }
            return o;
        }

        /// <summary>k. bit düzlemi: duzlem = true → bit 1 ise 255; false → bitin gerçek değeri (2^k).</summary>
        public static Resim BitDuzlemi(Resim r, int k, bool duzlem = true)
        {
            int m = 1 << k; var o = new Resim(r.Genislik, r.Yukseklik);
            Func<int, int> f = v => duzlem ? ((v & m) != 0 ? 255 : 0) : v & m;
            for (int i = 0; i < r.Piksel.Length; i++) { int p = r.Piksel[i]; o.Piksel[i] = Pk(f((p >> 16) & 255), f((p >> 8) & 255), f(p & 255)); }
            return o;
        }

        /// <summary>Tek değer için bit kaydırma: n &gt; 0 sola, n &lt; 0 sağa.</summary>
        public static int Kaydir(int v, int n, Tasma t = Tasma.At)
        {
            if (n == 0) return v;
            if (t == Tasma.Dondur) { int s = ((n % 8) + 8) % 8; return ((v << s) | (v >> (8 - s))) & 255; }
            if (n < 0) return v >> -n;
            return t == Tasma.Doyur ? Math.Min(255, v << n) : (v << n) & 255;
        }

        public static Resim Kaydir(Resim r, int n, Tasma t = Tasma.At)
        {
            var lut = new int[256];
            for (int v = 0; v < 256; v++) lut[v] = Kaydir(v, n, t);
            var o = new Resim(r.Genislik, r.Yukseklik);
            for (int i = 0; i < r.Piksel.Length; i++) { int p = r.Piksel[i]; o.Piksel[i] = Pk(lut[(p >> 16) & 255], lut[(p >> 8) & 255], lut[p & 255]); }
            return o;
        }

        /// <summary>İki resim arasındaki ortalama mutlak fark, en büyük fark ve PSNR (dB).</summary>
        public static void Karsilastir(Resim a, Resim b, out double ort, out int enBuyuk, out double psnr)
        {
            double s = 0, q = 0; enBuyuk = 0; int n = 0;
            for (int i = 0; i < a.Piksel.Length; i++)
                for (int k = 0; k < 3; k++)
                {
                    int sh = 16 - 8 * k, d = Math.Abs(((a.Piksel[i] >> sh) & 255) - ((b.Piksel[i] >> sh) & 255));
                    s += d; q += d * d; if (d > enBuyuk) enBuyuk = d; n++;
                }
            ort = s / n; double mse = q / n;
            psnr = mse > 0 ? 10 * Math.Log10(255.0 * 255 / mse) : double.PositiveInfinity;
        }
    }
}
