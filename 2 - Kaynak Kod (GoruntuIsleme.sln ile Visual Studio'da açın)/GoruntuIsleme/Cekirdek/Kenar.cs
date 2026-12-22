using System;
using System.Collections.Generic;
using System.Drawing;

namespace GoruntuIsleme.Cekirdek
{
    /// <summary>Ondalıklı gri tampon: Veri[y·W + x].</summary>
    public sealed class GriResim
    {
        public readonly int Genislik, Yukseklik;
        public readonly float[] Veri;
        public GriResim(int w, int h) { Genislik = w; Yukseklik = h; Veri = new float[w * h]; }
        public GriResim(int w, int h, float[] v) { Genislik = w; Yukseklik = h; Veri = v; }

        /// <summary>Kenarda en yakın piksel tekrar edilir.</summary>
        public float this[int x, int y] { get { return Veri[Math.Min(Yukseklik - 1, Math.Max(0, y)) * Genislik + Math.Min(Genislik - 1, Math.Max(0, x))]; } }

        public float EnBuyuk() { float m = 0; foreach (var v in Veri) if (v > m) m = v; return m; }
    }

    public enum GradyanOp { Sobel, Prewitt, Roberts }

    /// <summary>
    /// W7 – Kenar bulma: Sobel, Prewitt, Robert Cross, Compass (Kirsch, Robinson), Canny, açı hesabı.
    /// Açı kuralı (ders notu s.5): Gy yukarı doğru pozitiftir (üst satır − alt satır). Kenar açısı
    /// θ = atan2(Gy, Gx) − 90°: üstü beyaz, altı siyah yatay kenar 0°, ters durumda 180°; açılar saat tersi yönde artar.
    /// </summary>
    public static class Kenar
    {
        /// <summary>Slayttaki gri: (R + G + B) / 3. agirlikli ise 0,299R + 0,587G + 0,114B.</summary>
        public static GriResim Gri(Resim r, bool agirlikli = false)
        {
            var g = new GriResim(r.Genislik, r.Yukseklik);
            for (int i = 0; i < g.Veri.Length; i++)
            {
                int p = r.Piksel[i], R = (p >> 16) & 255, G = (p >> 8) & 255, B = p & 255;
                g.Veri[i] = agirlikli ? 0.299f * R + 0.587f * G + 0.114f * B : (R + G + B) / 3f;
            }
            return g;
        }

        /// <summary>Gri tamponu resme çevirir (olcek ile çarpılır, 0–255 arası kırpılır).</summary>
        public static Resim Resme(GriResim g, double olcek = 1)
        {
            var r = new Resim(g.Genislik, g.Yukseklik);
            for (int i = 0; i < g.Veri.Length; i++) { int v = Resim.Sinirla(g.Veri[i] * olcek); r.Piksel[i] = unchecked((int)0xFF000000) | (v << 16) | (v << 8) | v; }
            return r;
        }

        /// <summary>Eşikleme: değer &gt; eşik ise beyaz (ya da verilen renk), değilse siyah.</summary>
        public static Resim Esikle(GriResim g, double t, Color? renk = null)
        {
            var r = new Resim(g.Genislik, g.Yukseklik);
            int on = (renk ?? Color.White).ToArgb();
            for (int i = 0; i < g.Veri.Length; i++) if (g.Veri[i] > t) r.Piksel[i] = on;
            return r;
        }

        public static readonly string[] GradyanAd = { "Sobel", "Prewitt", "Robert Cross" };

        /// <summary>
        /// Gx, Gy (işaretli). Komşular slayttaki gibi P1..P9 (sol üstten satır satır):
        ///   Sobel:   Gx = −P1 + P3 − 2P4 + 2P6 − P7 + P9,   Gy = P1 + 2P2 + P3 − P7 − 2P8 − P9
        ///   Prewitt: Gx = −P1 + P3 − P4 + P6 − P7 + P9,     Gy = P1 + P2 + P3 − P7 − P8 − P9
        ///   Roberts: Gx = P1 − P4 (45°),  Gy = P2 − P3 (135°)   (2×2, P1 P2 / P3 P4)
        /// </summary>
        public static void Gradyan(GriResim g, GradyanOp op, out float[] gx, out float[] gy)
        {
            int W = g.Genislik, H = g.Yukseklik, c = op == GradyanOp.Sobel ? 2 : 1;
            gx = new float[W * H]; gy = new float[W * H];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int i = y * W + x;
                    if (op == GradyanOp.Roberts)
                    {
                        gx[i] = g[x, y] - g[x + 1, y + 1];
                        gy[i] = g[x + 1, y] - g[x, y + 1];
                        continue;
                    }
                    float P1 = g[x - 1, y - 1], P2 = g[x, y - 1], P3 = g[x + 1, y - 1], P4 = g[x - 1, y], P6 = g[x + 1, y];
                    float P7 = g[x - 1, y + 1], P8 = g[x, y + 1], P9 = g[x + 1, y + 1];
                    gx[i] = -P1 + P3 - c * P4 + c * P6 - P7 + P9;
                    gy[i] = P1 + c * P2 + P3 - P7 - c * P8 - P9;
                }
        }

        /// <summary>|G| = |Gx| + |Gy| (hızlı) ya da √(Gx² + Gy²).</summary>
        public static GriResim Buyukluk(float[] gx, float[] gy, int W, int H, bool karekok = false)
        {
            var m = new GriResim(W, H);
            for (int i = 0; i < gx.Length; i++) m.Veri[i] = karekok ? (float)Math.Sqrt(gx[i] * gx[i] + gy[i] * gy[i]) : Math.Abs(gx[i]) + Math.Abs(gy[i]);
            return m;
        }

        /// <summary>Kenar açısı (derece, 0–360): slayttaki kural.</summary>
        public static double KenarAcisi(double gx, double gy) { return ((Math.Atan2(gy, gx) * 180 / Math.PI - 90) % 360 + 360) % 360; }

        public static float[] AciHaritasi(float[] gx, float[] gy)
        {
            var a = new float[gx.Length];
            for (int i = 0; i < a.Length; i++) a[i] = (float)KenarAcisi(gx[i], gy[i]);
            return a;
        }

        // ── Compass ──

        /// <summary>3×3 matrisin dış halkası saat yönünde: 0 1 2 5 8 7 6 3.</summary>
        static readonly int[] Halka = { 0, 1, 2, 5, 8, 7, 6, 3 };

        /// <summary>Temel matrisin dış halkası bir adım (45°) döndürülerek 8 yönlü set üretilir.</summary>
        public static int[][] Donusler(int[] taban)
        {
            var c = new int[8][]; var k = (int[])taban.Clone();
            for (int r = 0; r < 8; r++)
            {
                c[r] = k;
                var n = (int[])k.Clone();
                for (int j = 0; j < 8; j++) n[Halka[(j + 1) % 8]] = k[Halka[j]];
                k = n;
            }
            return c;
        }

        public static readonly string[] CompassAd = { "Compass (Prewitt pusula)", "Kirsch", "Robinson", "Sobel (8 yön)" };

        /// <summary>Temel matrisler: slayttaki 0° matrisleri (s.31–32, 46–47).</summary>
        public static readonly int[][] CompassTaban =
        {
            new[] { -1, -1, -1, 1, -2, 1, 1, 1, 1 },
            new[] { 5, 5, 5, -3, 0, -3, -3, -3, -3 },
            new[] { 1, 1, 1, 0, 0, 0, -1, -1, -1 },
            new[] { 1, 2, 1, 0, 0, 0, -1, -2, -1 },
        };

        public static int[][] CompassMatrisleri(int set) { return Donusler(CompassTaban[set]); }

        /// <summary>Bir matrisin işaret ettiği gradyan yönü (ağırlıkların konum vektörlerine göre toplamı, y yukarı); kenar açısı bundan 90° çıkarılarak bulunur.</summary>
        public static int MatrisKenarAcisi(int[] k)
        {
            double sx = 0, sy = 0;
            for (int j = 0; j < 3; j++) for (int i = 0; i < 3; i++) { sx += k[j * 3 + i] * (i - 1); sy += k[j * 3 + i] * (1 - j); }
            return (int)Math.Round(KenarAcisi(sx, sy)) % 360;
        }

        /// <summary>
        /// G = max Gi, i = 1..8. Hangi matrisin en büyük yanıt verdiği (idx) kenarın yönünü verir.
        /// isaretli: mutlak değer yerine işaretli yanıtın en büyüğü (yön 360°'de tek anlamlı olur).
        /// </summary>
        public static GriResim Compass(GriResim g, int[][] matrisler, out byte[] idx, bool isaretli = true)
        {
            int W = g.Genislik, H = g.Yukseklik;
            var m = new GriResim(W, H); idx = new byte[W * H];
            var P = new float[9];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    for (int j = 0; j < 3; j++) for (int i = 0; i < 3; i++) P[j * 3 + i] = g[x + i - 1, y + j - 1];
                    float enb = float.MinValue; int bi = 0;
                    for (int k = 0; k < matrisler.Length; k++)
                    {
                        var mk = matrisler[k]; float s = 0;
                        for (int q = 0; q < 9; q++) s += P[q] * mk[q];
                        float v = isaretli ? s : Math.Abs(s);
                        if (v > enb) { enb = v; bi = k; }
                    }
                    m.Veri[y * W + x] = Math.Max(0, enb); idx[y * W + x] = (byte)bi;
                }
            return m;
        }

        // ── Diğer yöntemler ──

        /// <summary>Ondalıklı gri tamponda ayrılabilir Gauss.</summary>
        public static GriResim GaussGri(GriResim g, double sigma)
        {
            if (sigma <= 0) return g;
            int r = (int)Math.Ceiling(3 * sigma), W = g.Genislik, H = g.Yukseklik;
            var k = new float[2 * r + 1]; float s = 0;
            for (int i = -r; i <= r; i++) s += k[i + r] = (float)Math.Exp(-(i * i) / (2 * sigma * sigma));
            for (int i = 0; i < k.Length; i++) k[i] /= s;
            var tmp = new float[W * H]; var c = new GriResim(W, H);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++) { float v = 0; for (int i = -r; i <= r; i++) v += g[x + i, y] * k[i + r]; tmp[y * W + x] = v; }
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++) { float v = 0; for (int i = -r; i <= r; i++) v += tmp[Math.Min(H - 1, Math.Max(0, y + i)) * W + x] * k[i + r]; c.Veri[y * W + x] = v; }
            return c;
        }

        /// <summary>Bulanıklık farkıyla kenar: |f − Mean(f)| (W6).</summary>
        public static GriResim BulaniklikFarki(GriResim g, int boyut = 3)
        {
            int W = g.Genislik, H = g.Yukseklik, r = (boyut - 1) / 2;
            var c = new GriResim(W, H);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float s = 0;
                    for (int j = -r; j <= r; j++) for (int i = -r; i <= r; i++) s += g[x + i, y + j];
                    c.Veri[y * W + x] = Math.Abs(g.Veri[y * W + x] - s / (boyut * boyut));
                }
            return c;
        }

        /// <summary>Aşındırma ile kenar (W8): f − aşındırılmış(f). Gri aşındırma = 3×3 komşuluğun en küçüğü.</summary>
        public static GriResim AsindirmaKenari(GriResim g, int boyut = 3)
        {
            int W = g.Genislik, H = g.Yukseklik, r = (boyut - 1) / 2;
            var c = new GriResim(W, H);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float m = float.MaxValue;
                    for (int j = -r; j <= r; j++) for (int i = -r; i <= r; i++) m = Math.Min(m, g[x + i, y + j]);
                    c.Veri[y * W + x] = g.Veri[y * W + x] - m;
                }
            return c;
        }

        /// <summary>
        /// Canny (s.49–61): 1) Gauss ile yumuşatma, 2) Sobel gradyanı, 3) maksimum olmayanları bastırma
        /// (kenar boyunca yalnız tepe pikseller kalır), 4) çift eşik ve histerezis ile kenar takibi.
        /// </summary>
        public static GriResim Canny(GriResim g, double sigma, double alt, double ust, out GriResim nmsCikis, out GriResim buyukluk)
        {
            var s = GaussGri(g, sigma);
            float[] gx, gy; Gradyan(s, GradyanOp.Sobel, out gx, out gy);
            int W = g.Genislik, H = g.Yukseklik;
            buyukluk = Buyukluk(gx, gy, W, H, true);
            var mag = buyukluk.Veri; var nms = new float[W * H];
            for (int y = 1; y < H - 1; y++)
                for (int x = 1; x < W - 1; x++)
                {
                    int i = y * W + x; float m = mag[i];
                    if (m == 0) continue;
                    // gradyan yönü (y aşağı koordinatına çevrilmiş) 4 sektöre yuvarlanır
                    double a = Math.Atan2(-gy[i], gx[i]) * 180 / Math.PI;
                    if (a < 0) a += 180;
                    float n1, n2;
                    if (a < 22.5 || a >= 157.5) { n1 = mag[i - 1]; n2 = mag[i + 1]; }
                    else if (a < 67.5) { n1 = mag[i - W + 1]; n2 = mag[i + W - 1]; }
                    else if (a < 112.5) { n1 = mag[i - W]; n2 = mag[i + W]; }
                    else { n1 = mag[i - W - 1]; n2 = mag[i + W + 1]; }
                    if (m >= n1 && m >= n2) nms[i] = m;
                }
            // Histerezis: güçlü (> üst) piksellerden başlayıp zayıf (> alt) komşular üzerinden ilerle
            var kenar = new bool[W * H]; var yigin = new Stack<int>();
            for (int i = 0; i < W * H; i++) if (nms[i] > ust) { kenar[i] = true; yigin.Push(i); }
            while (yigin.Count > 0)
            {
                int i = yigin.Pop(), x = i % W, y = i / W;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int xx = x + dx, yy = y + dy;
                        if (xx < 0 || yy < 0 || xx >= W || yy >= H) continue;
                        int j = yy * W + xx;
                        if (!kenar[j] && nms[j] > alt) { kenar[j] = true; yigin.Push(j); }
                    }
            }
            nmsCikis = new GriResim(W, H, nms);
            var c = new GriResim(W, H);
            for (int i = 0; i < W * H; i++) c.Veri[i] = kenar[i] ? 255 : 0;
            return c;
        }

        // ── Renklendirme ve açı ölçümü ──

        /// <summary>Açıya göre renk (HSV tonu = açı). adim &gt; 0 ise açı o adıma yuvarlanır (10°'lik skala).</summary>
        public static Color AciRengi(double derece, double adim = 0)
        {
            double a = adim > 0 ? Math.Round(derece / adim) * adim % 360 : derece;
            double h = a / 60, x = 1 - Math.Abs(h % 2 - 1);
            double r, g, b;
            if (h < 1) { r = 1; g = x; b = 0; } else if (h < 2) { r = x; g = 1; b = 0; } else if (h < 3) { r = 0; g = 1; b = x; }
            else if (h < 4) { r = 0; g = x; b = 1; } else if (h < 5) { r = x; g = 0; b = 1; } else { r = 1; g = 0; b = x; }
            return Color.FromArgb((int)(r * 255), (int)(g * 255), (int)(b * 255));
        }

        /// <summary>Eşiği geçen pikselleri açılarına göre renklendirir; parlaklık kenar gücüyle orantılıdır (golge ise).</summary>
        public static Resim AciylaRenklendir(GriResim m, Func<int, double> aci, double t, double adim = 10, bool golge = false)
        {
            var r = new Resim(m.Genislik, m.Yukseklik);
            float enb = Math.Max(1e-6f, m.EnBuyuk());
            for (int i = 0; i < m.Veri.Length; i++)
            {
                float v = m.Veri[i];
                if (v <= t) continue;
                var c = AciRengi(aci(i), adim);
                double k = golge ? Math.Min(1, 0.35 + v / enb * 1.5) : 1;
                r.Piksel[i] = Color.FromArgb((int)(c.R * k), (int)(c.G * k), (int)(c.B * k)).ToArgb();
            }
            return r;
        }

        /// <summary>
        /// Çizgi doğrultusu (0–180°): açılar 2θ ile ortalanır. Bir çizginin iki kenarı ters işaretli gradyan verir
        /// (θ ve θ + 180°); açıyı ikiyle çarpmak ikisini aynı yöne getirir. Ağırlık kenar gücüdür.
        /// </summary>
        public static double OrtalamaCizgiAcisi(IList<double> acilar, IList<double> agirlik)
        {
            double c = 0, s = 0;
            for (int i = 0; i < acilar.Count; i++) { double a = acilar[i] * Math.PI / 90; c += Math.Cos(a) * agirlik[i]; s += Math.Sin(a) * agirlik[i]; }
            return ((Math.Atan2(s, c) * 90 / Math.PI) % 180 + 180) % 180;
        }

        /// <summary>İki doğrultu (0–180) arasındaki en küçük fark.</summary>
        public static double CizgiFarki(double a, double b) { double d = Math.Abs(a - b) % 180; return Math.Min(d, 180 - d); }

        /// <summary>İnceltme: kenar açısına dik yöndeki (gradyan yönü) iki komşudan küçük olan pikseller silinir.</summary>
        public static GriResim Incelt(GriResim m, Func<int, double> aci)
        {
            int W = m.Genislik, H = m.Yukseklik;
            var c = new GriResim(W, H);
            for (int y = 1; y < H - 1; y++)
                for (int x = 1; x < W - 1; x++)
                {
                    int i = y * W + x; float v = m.Veri[i];
                    if (v == 0) continue;
                    double g = (aci(i) + 90) * Math.PI / 180;
                    int dx = (int)Math.Round(Math.Cos(g)), dy = -(int)Math.Round(Math.Sin(g));
                    if (v >= m.Veri[i + dy * W + dx] && v >= m.Veri[i - dy * W - dx]) c.Veri[i] = v;
                }
            return c;
        }

        /// <summary>Renk–açı skalası resmi.</summary>
        public static Bitmap AciSkalasi(IList<int> acilar, string baslik)
        {
            int sut = Math.Min(12, acilar.Count), sat = (acilar.Count + sut - 1) / sut, hw = 56, hh = 22;
            var b = new Bitmap(sut * hw + 12, sat * (hh + 18) + 30);
            using (var g = Graphics.FromImage(b))
            using (var f = new Font("Segoe UI", 11, GraphicsUnit.Pixel))
            using (var fb = new Font("Segoe UI", 12, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                g.Clear(Color.White);
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                g.DrawString(baslik, fb, Brushes.Black, 6, 6);
                for (int i = 0; i < acilar.Count; i++)
                {
                    int x = 6 + i % sut * hw, y = 28 + i / sut * (hh + 18);
                    using (var fr = new SolidBrush(AciRengi(acilar[i]))) g.FillRectangle(fr, x, y, hw - 8, hh);
                    g.DrawString(acilar[i] + "°", f, Brushes.DimGray, x, y + hh + 1);
                }
            }
            return b;
        }
    }
}
