using System;
using System.Collections.Generic;
using System.Drawing;

namespace GoruntuIsleme.Cekirdek
{
    public enum CikarmaModu { Sifir, Sar, Mutlak, Normalize }

    /// <summary>
    /// W9 – Aritmetik operatörler: sabit ekleme, çıkarma, çarpma/ölçekleme, normalizasyon, gamma,
    /// hareket algılama (fark maskesi), eşik yöntemleri.
    /// </summary>
    public static class Aritmetik
    {
        static int Pk(int r, int g, int b) { return unchecked((int)0xFF000000) | (Resim.Sinirla(r) << 16) | (Resim.Sinirla(g) << 8) | Resim.Sinirla(b); }
        static int Pk(double r, double g, double b) { return unchecked((int)0xFF000000) | (Resim.Sinirla(r) << 16) | (Resim.Sinirla(g) << 8) | Resim.Sinirla(b); }

        /// <summary>Her kanala sabit ekleme: Q = P + C (aşan değer 255'e kırpılır).</summary>
        public static Resim SabitEkle(Resim r, int c)
        {
            var o = new Resim(r.Genislik, r.Yukseklik);
            for (int i = 0; i < r.Piksel.Length; i++) { int p = r.Piksel[i]; o.Piksel[i] = Pk(((p >> 16) & 255) + c, ((p >> 8) & 255) + c, (p & 255) + c); }
            return o;
        }

        /// <summary>Resmin (üç kanal birlikte) en küçük ve en büyük değeri.</summary>
        public static void EnKucukEnBuyuk(Resim r, out int lo, out int hi)
        {
            lo = 255; hi = 0;
            foreach (int p in r.Piksel)
                for (int k = 0; k < 3; k++) { int v = (p >> (16 - 8 * k)) & 255; if (v < lo) lo = v; if (v > hi) hi = v; }
        }

        /// <summary>Doğrusal normalizasyon: [a, b] → [c, d]  (Pout = (Pin − a)(d − c)/(b − a) + c).</summary>
        public static Resim Normalize(Resim r, double c, double d, int a, int b)
        {
            double k = b > a ? (d - c) / (b - a) : 1;
            var o = new Resim(r.Genislik, r.Yukseklik);
            for (int i = 0; i < r.Piksel.Length; i++) { int p = r.Piksel[i]; o.Piksel[i] = Pk((((p >> 16) & 255) - a) * k + c, (((p >> 8) & 255) - a) * k + c, ((p & 255) - a) * k + c); }
            return o;
        }

        /// <summary>Gamma düzeltme: Q = 255 · (P / 255)^(1/γ)   (γ &gt; 1 karanlık tonları açar).</summary>
        public static Resim Gamma(Resim r, double g)
        {
            var lut = new int[256];
            for (int v = 0; v < 256; v++) lut[v] = Resim.Sinirla(255 * Math.Pow(v / 255.0, 1 / g));
            var o = new Resim(r.Genislik, r.Yukseklik);
            for (int i = 0; i < r.Piksel.Length; i++) { int p = r.Piksel[i]; o.Piksel[i] = Pk(lut[(p >> 16) & 255], lut[(p >> 8) & 255], lut[p & 255]); }
            return o;
        }

        /// <summary>Ondalıklı gri: (R + G + B) / 3</summary>
        public static float[] Gri(Resim r)
        {
            var g = new float[r.Piksel.Length];
            for (int i = 0; i < g.Length; i++) { int p = r.Piksel[i]; g[i] = (((p >> 16) & 255) + ((p >> 8) & 255) + (p & 255)) / 3f; }
            return g;
        }

        public static Resim GriResim(IList<float> g, int W, int H)
        {
            var o = new Resim(W, H);
            for (int i = 0; i < W * H; i++) { int v = Resim.Sinirla(g[i]); o.Piksel[i] = Pk(v, v, v); }
            return o;
        }

        public static readonly string[] CikarmaAd = { "Negatif → 0", "Negatif → 255 + değer", "Mutlak değer", "Normalizasyon" };

        /// <summary>Görüntü çıkarma Q = P1 − P2 (her kanal ayrı); negatif değerler seçilen yöntemle işlenir (s.28).</summary>
        public static Resim Cikar(Resim a, Resim b, CikarmaModu mod)
        {
            int n = a.Piksel.Length; var ham = new int[n * 3]; int lo = int.MaxValue, hi = int.MinValue;
            for (int i = 0; i < n; i++)
                for (int k = 0; k < 3; k++)
                {
                    int s = 16 - 8 * k, v = ((a.Piksel[i] >> s) & 255) - ((b.Piksel[i] >> s) & 255);
                    ham[i * 3 + k] = v; if (v < lo) lo = v; if (v > hi) hi = v;
                }
            var o = new Resim(a.Genislik, a.Yukseklik);
            for (int i = 0; i < n; i++)
            {
                var c = new double[3];
                for (int k = 0; k < 3; k++)
                {
                    int v = ham[i * 3 + k];
                    c[k] = mod == CikarmaModu.Sifir ? v : mod == CikarmaModu.Sar ? (v < 0 ? 255 + v : v) : mod == CikarmaModu.Mutlak ? Math.Abs(v) : hi > lo ? (v - lo) * 255.0 / (hi - lo) : 0;
                }
                o.Piksel[i] = Pk(c[0], c[1], c[2]);
            }
            return o;
        }

        public static Resim Negatif(Resim r)
        {
            var o = new Resim(r.Genislik, r.Yukseklik);
            for (int i = 0; i < r.Piksel.Length; i++) o.Piksel[i] = unchecked((int)0xFF000000) | (~r.Piksel[i] & 0xFFFFFF);
            return o;
        }

        /// <summary>Gri eşikleme: gri &gt; t → beyaz (ters ise tersi).</summary>
        public static Resim GriEsik(IList<float> g, int W, int H, double t, bool ters = false)
        {
            var o = new Resim(W, H); int b = Color.White.ToArgb(), s = Color.Black.ToArgb();
            for (int i = 0; i < W * H; i++) o.Piksel[i] = (g[i] > t) != ters ? b : s;
            return o;
        }

        /// <summary>Otsu eşiği: iki sınıf arası varyansı en büyük yapan ton.</summary>
        public static int Otsu(IList<float> g)
        {
            var h = new double[256];
            foreach (var v in g) h[Math.Max(0, Math.Min(255, (int)Math.Round(v)))]++;
            double top = g.Count, sum = 0;
            for (int v = 0; v < 256; v++) sum += v * h[v];
            double wB = 0, sB = 0, enb = 0; int t = 128;
            for (int v = 0; v < 256; v++)
            {
                wB += h[v]; if (wB == 0) continue;
                double wF = top - wB; if (wF == 0) break;
                sB += v * h[v];
                double mB = sB / wB, mF = (sum - sB) / wF, ara = wB * wF * (mB - mF) * (mB - mF);
                if (ara > enb) { enb = ara; t = v; }
            }
            return t;
        }

        /// <summary>
        /// Sauvola yerel eşiği: her piksel kendi çevresinin (r yarıçaplı pencere) ortalama ve standart sapmasına göre
        /// eşiklenir: T = m · (1 + k (s / 128 − 1)). Integral görüntü ile her pencere O(1)'de hesaplanır.
        /// </summary>
        public static byte[] Sauvola(float[] g, int W, int H, int r, double k)
        {
            var S = new double[(W + 1) * (H + 1)]; var Q = new double[(W + 1) * (H + 1)];
            for (int y = 0; y < H; y++)
            {
                double rs = 0, rq = 0;
                for (int x = 0; x < W; x++)
                {
                    double v = g[y * W + x]; rs += v; rq += v * v;
                    S[(y + 1) * (W + 1) + x + 1] = S[y * (W + 1) + x + 1] + rs;
                    Q[(y + 1) * (W + 1) + x + 1] = Q[y * (W + 1) + x + 1] + rq;
                }
            }
            var o = new byte[W * H];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int x0 = Math.Max(0, x - r), x1 = Math.Min(W, x + r + 1), y0 = Math.Max(0, y - r), y1 = Math.Min(H, y + r + 1), n = (x1 - x0) * (y1 - y0);
                    double s = S[y1 * (W + 1) + x1] - S[y0 * (W + 1) + x1] - S[y1 * (W + 1) + x0] + S[y0 * (W + 1) + x0];
                    double q = Q[y1 * (W + 1) + x1] - Q[y0 * (W + 1) + x1] - Q[y1 * (W + 1) + x0] + Q[y0 * (W + 1) + x0];
                    double m = s / n, sd = Math.Sqrt(Math.Max(0, q / n - m * m));
                    o[y * W + x] = (byte)(g[y * W + x] < m * (1 + k * (sd / 128 - 1)) ? 1 : 0);
                }
            return o;
        }

        // ── Hareket ──

        /// <summary>Fark maskesi: |gri(a) − gri(b)| &gt; t → 1.</summary>
        public static byte[] FarkMaskesi(Resim a, Resim b, double t)
        {
            var m = new byte[a.Piksel.Length];
            for (int i = 0; i < m.Length; i++)
            {
                int p = a.Piksel[i], q = b.Piksel[i];
                double d = (((p >> 16) & 255) + ((p >> 8) & 255) + (p & 255) - ((q >> 16) & 255) - ((q >> 8) & 255) - (q & 255)) / 3.0;
                m[i] = (byte)(Math.Abs(d) > t ? 1 : 0);
            }
            return m;
        }

        /// <summary>Ortalama parlaklık (R, G, B birlikte).</summary>
        public static double Ortalama(Resim r)
        {
            double s = 0;
            foreach (int p in r.Piksel) s += ((p >> 16) & 255) + ((p >> 8) & 255) + (p & 255);
            return s / (r.Piksel.Length * 3.0);
        }

        /// <summary>Artı işareti (artikel).</summary>
        public static void Arti(Graphics g, float x, float y, float r = 10, Color? renk = null, string etiket = null)
        {
            var c = renk ?? Color.FromArgb(255, 23, 68);
            using (var k = new Pen(Color.Black, 4)) { g.DrawLine(k, x - r, y, x + r, y); g.DrawLine(k, x, y - r, x, y + r); }
            using (var k = new Pen(c, 2)) { g.DrawLine(k, x - r, y, x + r, y); g.DrawLine(k, x, y - r, x, y + r); }
            if (etiket != null)
                using (var f = new Font("Segoe UI", 11, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var b = new SolidBrush(c))
                { g.DrawString(etiket, f, Brushes.Black, x + r + 3, y - 14); g.DrawString(etiket, f, b, x + r + 2, y - 15); }
        }

        // ── Fourier (W9 Araştırma 2) ──

        /// <summary>Yerinde 1B FFT (Cooley–Tukey; ters = ters dönüşüm, 1/N ölçeği dahil). Uzunluk 2'nin kuvveti olmalı.</summary>
        public static void FFT1(double[] re, double[] im, bool ters = false)
        {
            int n = re.Length;
            for (int i = 1, j = 0; i < n; i++)
            {
                int bit = n >> 1;
                for (; (j & bit) != 0; bit >>= 1) j ^= bit;
                j ^= bit;
                if (i < j) { double t = re[i]; re[i] = re[j]; re[j] = t; t = im[i]; im[i] = im[j]; im[j] = t; }
            }
            for (int len = 2; len <= n; len <<= 1)
            {
                double aci = (ters ? 2 : -2) * Math.PI / len, wr = Math.Cos(aci), wi = Math.Sin(aci);
                for (int i = 0; i < n; i += len)
                {
                    double cr = 1, ci = 0;
                    for (int k = 0; k < len / 2; k++)
                    {
                        int a = i + k, b = a + len / 2;
                        double tr = re[b] * cr - im[b] * ci, ti = re[b] * ci + im[b] * cr;
                        re[b] = re[a] - tr; im[b] = im[a] - ti; re[a] += tr; im[a] += ti;
                        double nr = cr * wr - ci * wi; ci = cr * wi + ci * wr; cr = nr;
                    }
                }
            }
            if (ters) for (int i = 0; i < n; i++) { re[i] /= n; im[i] /= n; }
        }

        /// <summary>2B FFT: önce satırlara sonra sütunlara 1B dönüşüm.</summary>
        public static void FFT2(double[] re, double[] im, int N, bool ters = false)
        {
            var r = new double[N]; var i = new double[N];
            for (int y = 0; y < N; y++)
            {
                for (int x = 0; x < N; x++) { r[x] = re[y * N + x]; i[x] = im[y * N + x]; }
                FFT1(r, i, ters);
                for (int x = 0; x < N; x++) { re[y * N + x] = r[x]; im[y * N + x] = i[x]; }
            }
            for (int x = 0; x < N; x++)
            {
                for (int y = 0; y < N; y++) { r[y] = re[y * N + x]; i[y] = im[y * N + x]; }
                FFT1(r, i, ters);
                for (int y = 0; y < N; y++) { re[y * N + x] = r[y]; im[y * N + x] = i[y]; }
            }
        }

        /// <summary>Resmi N×N gri diziye getirir (küçültüp ortalar, kalan yer orta griyle dolar).</summary>
        public static double[] KareGri(Resim r, int N, out Resim gorunum)
        {
            double k = (double)N / Math.Max(r.Genislik, r.Yukseklik);
            int w = Math.Max(1, (int)Math.Round(r.Genislik * k)), h = Math.Max(1, (int)Math.Round(r.Yukseklik * k)), ox = (N - w) / 2, oy = (N - h) / 2;
            var kucuk = r.Boyutlandir(w, h);
            gorunum = new Resim(N, N);
            var g = new double[N * N];
            for (int i = 0; i < N * N; i++) { gorunum.Piksel[i] = Pk(128, 128, 128); g[i] = 128; }
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int p = kucuk.Piksel[y * w + x], j = (y + oy) * N + x + ox;
                    gorunum.Piksel[j] = p; g[j] = (((p >> 16) & 255) + ((p >> 8) & 255) + (p & 255)) / 3.0;
                }
            return g;
        }

        /// <summary>Genlik spektrumu: log(1 + |F|), sıfır frekans merkeze kaydırılmış, 0–255 ölçekli. Maske verilirse filtre dışı kırmızımsı kararır.</summary>
        public static Resim Spektrum(double[] re, double[] im, int N, double[] maske = null)
        {
            var L = new double[N * N]; var M = new double[N * N]; double max = 0;
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    // gösterimde (x, y) noktası kaydırılmamış düzende ((x + N/2) mod N, (y + N/2) mod N) frekansıdır
                    int p = ((y + N / 2) % N) * N + ((x + N / 2) % N);
                    double v = Math.Log(1 + Math.Sqrt(re[p] * re[p] + im[p] * im[p]));
                    L[y * N + x] = v; M[y * N + x] = maske != null ? maske[p] : 1;
                    if (v > max) max = v;
                }
            var o = new Resim(N, N);
            for (int q = 0; q < N * N; q++) { double v = L[q] / max * 255, m = M[q]; o.Piksel[q] = Pk(v * (0.35 + 0.65 * m), v * m, v * m); }
            return o;
        }

        public static readonly string[] FiltreAd = { "İdeal", "Butterworth (n=2)", "Gauss" };

        /// <summary>Frekans filtresi maskesi H(u, v) (kaydırılmamış düzende); D: merkeze uzaklık, D0: kesim yarıçapı.</summary>
        public static double[] FiltreMaskesi(int N, int tur, double d0, bool yuksek)
        {
            var H = new double[N * N];
            for (int v = 0; v < N; v++)
                for (int u = 0; u < N; u++)
                {
                    int du = u < N / 2 ? u : u - N, dv = v < N / 2 ? v : v - N; double D = Math.Sqrt(du * du + dv * dv);
                    double h = tur == 0 ? (D <= d0 ? 1 : 0) : tur == 1 ? 1 / (1 + Math.Pow(D / d0, 4)) : Math.Exp(-(D * D) / (2 * d0 * d0));
                    H[v * N + u] = yuksek ? 1 - h : h;
                }
            return H;
        }

        public static Resim OndaliktanResim(double[] g, int N, bool ger = false)
        {
            double lo = 0, hi = 255;
            if (ger) { lo = double.MaxValue; hi = double.MinValue; foreach (var v in g) { if (v < lo) lo = v; if (v > hi) hi = v; } }
            double k = hi > lo ? 255 / (hi - lo) : 1;
            var o = new Resim(N, N);
            for (int p = 0; p < N * N; p++) { double v = (g[p] - lo) * k; o.Piksel[p] = Pk(v, v, v); }
            return o;
        }

        /// <summary>Logaritma operatörü: Q = c · log(1 + P),  c = 255 / log(1 + max).</summary>
        public static Resim Logaritma(Resim r)
        {
            int lo, hi; EnKucukEnBuyuk(r, out lo, out hi);
            double c = 255 / Math.Log(1 + Math.Max(1, hi));
            var o = new Resim(r.Genislik, r.Yukseklik);
            for (int i = 0; i < r.Piksel.Length; i++) { int p = r.Piksel[i]; o.Piksel[i] = Pk(c * Math.Log(1 + ((p >> 16) & 255)), c * Math.Log(1 + ((p >> 8) & 255)), c * Math.Log(1 + (p & 255))); }
            return o;
        }

        /// <summary>
        /// Histogram eşitleme: birikimli dağılım fonksiyonu (CDF) dönüşüm tablosu olur:
        /// Q = round((CDF(P) − CDFmin) / (N − CDFmin) · 255). Renkli resimde parlaklığa uygulanıp kanallar aynı oranda ölçeklenir.
        /// </summary>
        public static Resim Esitle(Resim r, out int[] lut)
        {
            int n = r.Piksel.Length; var Y = new int[n]; var h = new double[256];
            for (int i = 0; i < n; i++) { int p = r.Piksel[i]; int v = (int)Math.Round(0.299 * ((p >> 16) & 255) + 0.587 * ((p >> 8) & 255) + 0.114 * (p & 255)); Y[i] = v; h[v]++; }
            var cdf = new double[256]; double acc = 0;
            for (int v = 0; v < 256; v++) { acc += h[v]; cdf[v] = acc; }
            double cmin = 0; foreach (var c in cdf) if (c > 0) { cmin = c; break; }
            lut = new int[256];
            for (int v = 0; v < 256; v++) lut[v] = Resim.Sinirla((cdf[v] - cmin) / Math.Max(1, n - cmin) * 255);
            var o = new Resim(r.Genislik, r.Yukseklik);
            for (int i = 0; i < n; i++)
            {
                int p = r.Piksel[i];
                if (Y[i] == 0) { o.Piksel[i] = Pk(lut[0], lut[0], lut[0]); continue; }
                double k = lut[Y[i]] / (double)Y[i];
                o.Piksel[i] = Pk(((p >> 16) & 255) * k, ((p >> 8) & 255) * k, (p & 255) * k);
            }
            return o;
        }
    }
}
