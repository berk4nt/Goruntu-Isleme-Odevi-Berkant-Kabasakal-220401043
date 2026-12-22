using System;
using System.Drawing;

namespace GoruntuIsleme.Cekirdek
{
    /// <summary>
    /// W3 – Geometrik dönüşümler: taşıma, aynalama, eğme, ölçekleme, döndürme, kırpma.
    ///
    /// Koordinatlar resim koordinatlarıdır: x sağa, y AŞAĞI doğru artar. Bu yüzden pozitif açı ekranda
    /// saat yönünde dönme demektir (ders notu s.45).
    ///
    /// İki uygulama yolu vardır:
    ///  - İLERİ eşleme (slaytlardaki kodlar): her KAYNAK piksel hedefe taşınır. Ondalıklı sonuçlar
    ///    yuvarlanınca bazı hedef pikseller hiç dolmaz → alias boşlukları.
    ///  - TERS (geri) eşleme: her HEDEF piksel için kaynaktaki karşılığı ters dönüşümle bulunur.
    ///    Her hedef piksel tam bir kez hesaplandığından boşluk oluşmaz.
    ///
    /// Hiç yazılmayan (boş) pikseller alfa = 0 olarak bırakılır; Duzlestir ile düz renge çevrilir.
    /// </summary>
    public static class Geometri
    {
        // ── Afin matris: x' = a·x + b·y + c,  y' = d·x + e·y + f  →  { a, b, c, d, e, f } ──

        public static double[] Birim() { return new double[] { 1, 0, 0, 0, 1, 0 }; }

        /// <summary>P ∘ Q: önce Q, sonra P uygulanır.</summary>
        public static double[] Carp(double[] p, double[] q)
        {
            return new[]
            {
                p[0] * q[0] + p[1] * q[3], p[0] * q[1] + p[1] * q[4], p[0] * q[2] + p[1] * q[5] + p[2],
                p[3] * q[0] + p[4] * q[3], p[3] * q[1] + p[4] * q[4], p[3] * q[2] + p[4] * q[5] + p[5],
            };
        }

        public static double[] Ters(double[] m)
        {
            double det = m[0] * m[4] - m[1] * m[3];
            if (Math.Abs(det) < 1e-12) throw new InvalidOperationException("Dönüşüm tersinir değil");
            double a = m[4] / det, b = -m[1] / det, d = -m[3] / det, e = m[0] / det;
            return new[] { a, b, -(a * m[2] + b * m[5]), d, e, -(d * m[2] + e * m[5]) };
        }

        public static PointF Uygula(double[] m, double x, double y) { return new PointF((float)(m[0] * x + m[1] * y + m[2]), (float)(m[3] * x + m[4] * y + m[5])); }

        public static double[] Tasima(double tx, double ty) { return new double[] { 1, 0, tx, 0, 1, ty }; }

        /// <summary>(x0, y0) etrafında θ döndürme: x2 = (x1−x0)cosθ − (y1−y0)sinθ + x0,  y2 = (x1−x0)sinθ + (y1−y0)cosθ + y0</summary>
        public static double[] Dondurme(double teta, double x0, double y0)
        {
            double c = Math.Cos(teta), s = Math.Sin(teta);
            return new[] { c, -s, x0 - c * x0 + s * y0, s, c, y0 - s * x0 - c * y0 };
        }

        public static double[] Olcek(double sx, double sy, double x0 = 0, double y0 = 0) { return new[] { sx, 0, x0 - sx * x0, 0, sy, y0 - sy * y0 }; }

        /// <summary>x yönünde eğme: x2 = x1 + k·(y1 − yRef). yRef satırı sabit kalır.</summary>
        public static double[] EgmeX(double k, double yRef = 0) { return new[] { 1, k, -k * yRef, 0, 1, 0 }; }

        /// <summary>y yönünde eğme: y2 = y1 + k·(x1 − xRef). xRef sütunu sabit kalır.</summary>
        public static double[] EgmeY(double k, double xRef = 0) { return new[] { 1, 0, 0, k, 1, -k * xRef }; }

        /// <summary>
        /// (x0, y0)'dan geçen, x ekseniyle θ açısı yapan eksene göre aynalama (ders notu s.14):
        /// Δ = (x1−x0)sinθ − (y1−y0)cosθ,  x2 = x1 − 2Δ·sinθ,  y2 = y1 + 2Δ·cosθ
        /// </summary>
        public static double[] Ayna(double teta, double x0, double y0)
        {
            double s = Math.Sin(teta), c = Math.Cos(teta), k = s * x0 - c * y0;
            return new[] { 1 - 2 * s * s, 2 * s * c, 2 * s * k, 2 * c * s, 1 - 2 * c * c, -2 * c * k };
        }

        public static double[] Ayna(PointF p, PointF q) { return Ayna(Math.Atan2(q.Y - p.Y, q.X - p.X), p.X, p.Y); }

        // ── Ters eşleme ──

        /// <summary>
        /// m (ileri dönüşüm) ile resmi hedef boyuta çizer. Her hedef piksel için kaynak = m⁻¹·hedef.
        /// Piksel merkezleri (x + 0,5) eşlenir; böylece ölçeklemede kayma olmaz. Kaynak dışı alfa 0 kalır.
        /// </summary>
        public static Resim Donustur(Resim src, double[] m, int w, int h, bool interpolasyon)
        {
            var inv = Ters(m);
            var cikis = new Resim(w, h);
            int W = src.Genislik, H = src.Yukseklik;
            var s = src.Piksel; var d = cikis.Piksel;
            for (int i = 0; i < d.Length; i++) d[i] = 0;
            for (int y = 0; y < h; y++)
            {
                double sx = inv[0] * 0.5 + inv[1] * (y + 0.5) + inv[2];
                double sy = inv[3] * 0.5 + inv[4] * (y + 0.5) + inv[5];
                for (int x = 0; x < w; x++, sx += inv[0], sy += inv[3])
                {
                    if (!interpolasyon)
                    {
                        int ix = (int)Math.Floor(sx), iy = (int)Math.Floor(sy);
                        if (ix < 0 || iy < 0 || ix >= W || iy >= H) continue;
                        d[y * w + x] = s[iy * W + ix] | unchecked((int)0xFF000000);
                    }
                    else
                    {
                        // Çift doğrusal: en yakın 4 pikselin, kapladıkları alanla orantılı ağırlıklı ortalaması
                        double fx = sx - 0.5, fy = sy - 0.5;
                        if (fx < -0.5 || fy < -0.5 || fx > W - 0.5 || fy > H - 0.5) continue;
                        int x0 = Math.Max(0, (int)Math.Floor(fx)), y0 = Math.Max(0, (int)Math.Floor(fy));
                        int x1 = Math.Min(W - 1, x0 + 1), y1 = Math.Min(H - 1, y0 + 1);
                        double ax = Math.Min(1, Math.Max(0, fx - x0)), ay = Math.Min(1, Math.Max(0, fy - y0));
                        int p00 = s[y0 * W + x0], p10 = s[y0 * W + x1], p01 = s[y1 * W + x0], p11 = s[y1 * W + x1];
                        double w00 = (1 - ax) * (1 - ay), w10 = ax * (1 - ay), w01 = (1 - ax) * ay, w11 = ax * ay;
                        int r = (int)(((p00 >> 16) & 255) * w00 + ((p10 >> 16) & 255) * w10 + ((p01 >> 16) & 255) * w01 + ((p11 >> 16) & 255) * w11 + 0.5);
                        int g = (int)(((p00 >> 8) & 255) * w00 + ((p10 >> 8) & 255) * w10 + ((p01 >> 8) & 255) * w01 + ((p11 >> 8) & 255) * w11 + 0.5);
                        int b = (int)((p00 & 255) * w00 + (p10 & 255) * w10 + (p01 & 255) * w01 + (p11 & 255) * w11 + 0.5);
                        d[y * w + x] = unchecked((int)0xFF000000) | (r << 16) | (g << 8) | b;
                    }
                }
            }
            return cikis;
        }

        /// <summary>Dönüşümden sonra resmin dört köşesinin kapladığı dikdörtgen.</summary>
        public static RectangleF Sinirlar(double[] m, int w, int h)
        {
            var p = new[] { Uygula(m, 0, 0), Uygula(m, w, 0), Uygula(m, 0, h), Uygula(m, w, h) };
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            foreach (var q in p) { x0 = Math.Min(x0, q.X); y0 = Math.Min(y0, q.Y); x1 = Math.Max(x1, q.X); y1 = Math.Max(y1, q.Y); }
            return RectangleF.FromLTRB(x0, y0, x1, y1);
        }

        /// <summary>Dönüşüm uygulanır, tuval resmin tamamı sığacak kadar büyütülür (taşan kısım kaybolmaz).</summary>
        public static Resim DonusturGenis(Resim src, double[] m, bool interpolasyon)
        {
            var b = Sinirlar(m, src.Genislik, src.Yukseklik);
            int ox = (int)Math.Floor(b.Left), oy = (int)Math.Floor(b.Top);
            var tam = Carp(Tasima(-ox, -oy), m);
            return Donustur(src, tam, (int)Math.Ceiling(b.Right) - ox, (int)Math.Ceiling(b.Bottom) - oy, interpolasyon);
        }

        // ── İleri eşleme (slaytlardaki yöntem) ──

        /// <summary>C#'taki Convert.ToInt16(double) gibi: ,5 değerleri en yakın ÇİFT sayıya yuvarlanır.</summary>
        public static int BankerYuvarla(double v) { return (int)Math.Round(v, MidpointRounding.ToEven); }

        public static int YukariYuvarla(double v) { return (int)Math.Floor(v + 0.5); }

        /// <summary>Her kaynak pikseli fn ile hedefe taşır (ileri eşleme). Hiç yazılmayan hedef pikseller alfa = 0 kalır.</summary>
        public static Resim IleriEsle(Resim src, Func<int, int, PointF> fn, int w, int h, bool banker)
        {
            var cikis = new Resim(w, h);
            for (int i = 0; i < cikis.Piksel.Length; i++) cikis.Piksel[i] = 0;
            for (int y = 0; y < src.Yukseklik; y++)
                for (int x = 0; x < src.Genislik; x++)
                {
                    var p = fn(x, y);
                    int x2 = banker ? BankerYuvarla(p.X) : YukariYuvarla(p.X), y2 = banker ? BankerYuvarla(p.Y) : YukariYuvarla(p.Y);
                    if (x2 < 0 || y2 < 0 || x2 >= w || y2 >= h) continue;
                    cikis.Piksel[y2 * w + x2] = src.Piksel[y * src.Genislik + x] | unchecked((int)0xFF000000);
                }
            return cikis;
        }

        /// <summary>Slayttaki düz (ileri) döndürme: her kaynak piksel yeni yerine taşınır.</summary>
        public static Resim IleriDondur(Resim src, double teta, bool banker)
        {
            double x0 = src.Genislik / 2.0, y0 = src.Yukseklik / 2.0, c = Math.Cos(teta), s = Math.Sin(teta);
            return IleriEsle(src, (x, y) => new PointF((float)(c * (x - x0) - s * (y - y0) + x0), (float)(s * (x - x0) + c * (y - y0) + y0)), src.Genislik, src.Yukseklik, banker);
        }

        /// <summary>
        /// Üç kaydırma (shear) ile döndürme, ders notu s.53:
        ///   1) sağa:   x' = (x−x0) − tan(θ/2)(y−y0) + x0
        ///   2) aşağı:  y' = sinθ·(x'−x0) + (y−y0) + y0
        ///   3) sağa:   x'' = (x'−x0) − tan(θ/2)(y'−y0) + x0
        /// Her adımdan sonra tam sayıya yuvarlanır (slayttaki Convert.ToInt16 gibi). adim &lt; 3 ise ara sonuç döner.
        /// </summary>
        public static Resim KaydirmaIleDondur(Resim src, double teta, double x0, double y0, int w, int h, bool banker, int ox = 0, int oy = 0, int adim = 3)
        {
            Func<double, int> yuv = v => banker ? BankerYuvarla(v) : YukariYuvarla(v);
            double t = Math.Tan(teta / 2), s = Math.Sin(teta);
            return IleriEsle(src, (x, y) =>
            {
                int x2 = yuv(x - x0 - t * (y - y0) + x0), y2 = y;
                if (adim >= 2) y2 = yuv(s * (x2 - x0) + (y2 - y0) + y0);
                if (adim >= 3) x2 = yuv(x2 - x0 - t * (y2 - y0) + x0);
                return new PointF(x2 + ox, y2 + oy);
            }, w, h, banker);
        }

        static bool Dolu(Resim r, int x, int y) { return (r.Piksel[y * r.Genislik + x] >> 24) != 0; }

        /// <summary>Dönmüş resmin içinde kalıp hiç yazılmamış (boşluk) pikseller: alfa 0 ve 8 komşusundan en az 5'i dolu.</summary>
        public static bool[] BoslukMaskesi(Resim r)
        {
            int W = r.Genislik, H = r.Yukseklik;
            var m = new bool[W * H];
            for (int y = 1; y < H - 1; y++)
                for (int x = 1; x < W - 1; x++)
                {
                    if (Dolu(r, x, y)) continue;
                    int n = 0;
                    for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) if ((dx != 0 || dy != 0) && Dolu(r, x + dx, y + dy)) n++;
                    if (n >= 5) m[y * W + x] = true;
                }
            return m;
        }

        /// <summary>W3 Ödev 12a: her boşluk pikseline dolu komşularının ortalama rengi atanır.</summary>
        public static Resim BosluklariDoldur(Resim r, out int doldurulan)
        {
            var m = BoslukMaskesi(r);
            var cikis = r.Kopya();
            int W = r.Genislik;
            doldurulan = 0;
            for (int p = 0; p < m.Length; p++)
            {
                if (!m[p]) continue;
                int x = p % W, y = p / W, rs = 0, gs = 0, bs = 0, n = 0;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                        if (Dolu(r, x + dx, y + dy)) { rs += r.R(x + dx, y + dy); gs += r.G(x + dx, y + dy); bs += r.B(x + dx, y + dy); n++; }
                cikis.SetPixel(x, y, (int)Math.Round(rs / (double)n), (int)Math.Round(gs / (double)n), (int)Math.Round(bs / (double)n));
                doldurulan++;
            }
            return cikis;
        }

        /// <summary>Boşlukları belirgin renkle (eflatun) boyar; boşluk sayısını döndürür.</summary>
        public static Resim BosluklariBoya(Resim r, out int sayi)
        {
            var m = BoslukMaskesi(r);
            var cikis = r.Kopya();
            sayi = 0;
            for (int p = 0; p < m.Length; p++) if (m[p]) { cikis.Piksel[p] = unchecked((int)0xFFFF00FF); sayi++; }
            return cikis;
        }

        public static int BoslukSayisi(Resim r) { int n = 0; foreach (var b in BoslukMaskesi(r)) if (b) n++; return n; }

        /// <summary>Saydam (boş) pikselleri düz renge çevirir (slaytlardaki siyah zemin).</summary>
        public static Resim Duzlestir(Resim r, Color zemin)
        {
            var cikis = r.Kopya();
            int z = zemin.ToArgb();
            for (int i = 0; i < cikis.Piksel.Length; i++) if ((cikis.Piksel[i] >> 24) == 0) cikis.Piksel[i] = z;
            return cikis;
        }

        public static Resim Duzlestir(Resim r) { return Duzlestir(r, Color.Black); }

        public static int BosPiksel(Resim r) { int n = 0; foreach (var p in r.Piksel) if ((p >> 24) == 0) n++; return n; }

        /// <summary>Resmi köşegeni kadar büyük bir tuvalin ortasına yerleştirir: döndükçe hiçbir yer dışarı taşmaz.</summary>
        public static Resim KosegeneYerlestir(Resim src)
        {
            int D = (int)Math.Ceiling(Math.Sqrt(src.Genislik * (double)src.Genislik + src.Yukseklik * (double)src.Yukseklik));
            var c = new Resim(D, D);
            for (int i = 0; i < c.Piksel.Length; i++) c.Piksel[i] = 0;
            int ox = (D - src.Genislik) / 2, oy = (D - src.Yukseklik) / 2;
            for (int y = 0; y < src.Yukseklik; y++) Array.Copy(src.Piksel, y * src.Genislik, c.Piksel, (y + oy) * D + ox, src.Genislik);
            return c;
        }

        // ── Ölçekleme ──

        /// <summary>Piksel değiştirme ile büyütme (tam sayı kat): her piksel k×k blok olur (ders notu s.40).</summary>
        public static Resim Cogalt(Resim src, int k)
        {
            int W = src.Genislik * k, H = src.Yukseklik * k;
            var c = new Resim(W, H);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++) c.Piksel[y * W + x] = src.Piksel[(y / k) * src.Genislik + x / k];
            return c;
        }

        /// <summary>İleri eşlemeyle büyütme: x2 = x1·k. k &gt; 1 ise aradaki pikseller boş kalır (alias).</summary>
        public static Resim IleriOlcekle(Resim src, double k)
        {
            return IleriEsle(src, (x, y) => new PointF((float)(x * k), (float)(y * k)), (int)Math.Round(src.Genislik * k), (int)Math.Round(src.Yukseklik * k), false);
        }

        /// <summary>Ters eşlemeyle herhangi bir oranda ölçekleme.</summary>
        public static Resim Boyutla(Resim src, int w, int h, bool interpolasyon)
        {
            return Donustur(src, Olcek(w / (double)src.Genislik, h / (double)src.Yukseklik), w, h, interpolasyon);
        }

        /// <summary>Küçültme, piksel değiştirme: her hedef pikselin kapladığı kaynak bloğundan tek (sol üst) piksel seçilir.</summary>
        public static Resim KucultSec(Resim src, double oran)
        {
            int W = Math.Max(1, (int)Math.Round(src.Genislik * oran)), H = Math.Max(1, (int)Math.Round(src.Yukseklik * oran));
            var c = new Resim(W, H);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int sx = Math.Min(src.Genislik - 1, (int)Math.Floor(x / oran)), sy = Math.Min(src.Yukseklik - 1, (int)Math.Floor(y / oran));
                    c.Piksel[y * W + x] = src.Piksel[sy * src.Genislik + sx];
                }
            return c;
        }

        /// <summary>
        /// Küçültme, piksel interpolasyonu: her hedef piksel kaynakta 1/oran × 1/oran'lık alanı kaplar.
        /// Bu alandaki piksellerin, alana giren kısımlarıyla ağırlıklı ortalaması alınır.
        /// Oran 0,5 iken slayttaki "4 pikselin ortalaması" ile aynıdır; %70 gibi kesirli oranlarda da çalışır.
        /// </summary>
        public static Resim KucultAlan(Resim src, double oran)
        {
            int W = Math.Max(1, (int)Math.Round(src.Genislik * oran)), H = Math.Max(1, (int)Math.Round(src.Yukseklik * oran));
            var c = new Resim(W, H);
            double fx = src.Genislik / (double)W, fy = src.Yukseklik / (double)H;
            for (int y = 0; y < H; y++)
            {
                double ya = y * fy, yb = ya + fy;
                for (int x = 0; x < W; x++)
                {
                    double xa = x * fx, xb = xa + fx, r = 0, g = 0, b = 0, ws = 0;
                    for (int sy = (int)Math.Floor(ya); sy < Math.Min(src.Yukseklik, (int)Math.Ceiling(yb)); sy++)
                    {
                        double wy = Math.Min(yb, sy + 1) - Math.Max(ya, sy);
                        for (int sx = (int)Math.Floor(xa); sx < Math.Min(src.Genislik, (int)Math.Ceiling(xb)); sx++)
                        {
                            double w = wy * (Math.Min(xb, sx + 1) - Math.Max(xa, sx));
                            r += src.R(sx, sy) * w; g += src.G(sx, sy) * w; b += src.B(sx, sy) * w; ws += w;
                        }
                    }
                    c.SetPixel(x, y, Resim.Sinirla(r / ws), Resim.Sinirla(g / ws), Resim.Sinirla(b / ws));
                }
            }
            return c;
        }

        // ── Kırpma ──

        /// <summary>İki köşesi verilen dikdörtgenin içini yeni resim olarak alır; dışı atılır.</summary>
        public static Resim Kirp(Resim src, int ax, int ay, int bx, int by)
        {
            int x0 = Math.Max(0, Math.Min(ax, bx)), y0 = Math.Max(0, Math.Min(ay, by));
            int x1 = Math.Min(src.Genislik - 1, Math.Max(ax, bx)), y1 = Math.Min(src.Yukseklik - 1, Math.Max(ay, by));
            int W = x1 - x0 + 1, H = y1 - y0 + 1;
            var c = new Resim(W, H);
            for (int y = 0; y < H; y++) Array.Copy(src.Piksel, (y + y0) * src.Genislik + x0, c.Piksel, y * W, W);
            return c;
        }

        // ── Çizim yardımcıları (Grafik.Isaretle içinde kullanılır) ──

        public static float Kalinlik(int genislik) { return Math.Max(1.5f, genislik / 400f); }

        /// <summary>Siyah-beyaz çift kesikli dikdörtgen: her zeminde görünür.</summary>
        public static void KesikliDikdortgen(Graphics g, float kalin, float ax, float ay, float bx, float by)
        {
            float x = Math.Min(ax, bx), y = Math.Min(ay, by), w = Math.Abs(bx - ax), h = Math.Abs(by - ay);
            using (var k1 = new Pen(Color.Black, kalin)) g.DrawRectangle(k1, x, y, w, h);
            using (var k2 = new Pen(Color.White, kalin) { DashPattern = new[] { 4f, 3f } }) g.DrawRectangle(k2, x, y, w, h);
        }

        /// <summary>İki noktadan geçen ve resmin kenarlarına kadar uzanan doğru.</summary>
        public static void SonsuzDogru(Graphics g, float kalin, int w, int h, PointF a, PointF b, Color renk)
        {
            double dx = b.X - a.X, dy = b.Y - a.Y, L = Math.Sqrt(dx * dx + dy * dy);
            if (L < 1e-9) return;
            double k = (w + h) * 2 / L;
            using (var kalem = new Pen(renk, kalin))
                g.DrawLine(kalem, (float)(a.X - dx * k), (float)(a.Y - dy * k), (float)(a.X + dx * k), (float)(a.Y + dy * k));
        }

        public static void Kare(Graphics g, int genislik, float x, float y, Color renk, string etiket = null)
        {
            float s = Math.Max(6, genislik / 60f), kalin = Kalinlik(genislik);
            using (var k1 = new Pen(Color.Black, kalin)) g.DrawRectangle(k1, x - s / 2 - 1, y - s / 2 - 1, s + 2, s + 2);
            using (var k2 = new Pen(renk, kalin)) g.DrawRectangle(k2, x - s / 2, y - s / 2, s, s);
            if (etiket != null)
                using (var f = new Font("Segoe UI", s * 1.4f, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var fr = new SolidBrush(renk)) g.DrawString(etiket, f, fr, x + s * 0.7f, y - s * 2);
        }

        public static void Arti(Graphics g, int genislik, float x, float y, Color renk)
        {
            float s = Math.Max(8, genislik / 40f), kalin = Kalinlik(genislik);
            using (var k1 = new Pen(Color.Black, kalin + 2)) { g.DrawLine(k1, x - s, y, x + s, y); g.DrawLine(k1, x, y - s, x, y + s); }
            using (var k2 = new Pen(renk, kalin)) { g.DrawLine(k2, x - s, y, x + s, y); g.DrawLine(k2, x, y - s, x, y + s); }
        }
    }
}
