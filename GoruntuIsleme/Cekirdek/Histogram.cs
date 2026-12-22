using System;

namespace GoruntuIsleme.Cekirdek
{
    public enum Kanal { Gri, R, G, B }

    /// <summary>Histogram istatistikleri.</summary>
    public sealed class HistIstatistik
    {
        public int Toplam, Min, Max, Medyan, Tepe, TepeAdet;
        public double Ortalama, StdSapma;
    }

    /// <summary>W2 – Histogram hesapları.</summary>
    public static class Histogram
    {
        /// <summary>Her ton (0–255) için piksel sayısı. maske verilirse yalnız maske[p] true olan pikseller sayılır.</summary>
        public static int[] Hesapla(Resim r, Kanal k = Kanal.Gri, bool[] maske = null)
        {
            var h = new int[256];
            for (int y = 0; y < r.Yukseklik; y++)
                for (int x = 0; x < r.Genislik; x++)
                {
                    if (maske != null && !maske[y * r.Genislik + x]) continue;
                    int v = k == Kanal.Gri ? r.Luma(x, y) : k == Kanal.R ? r.R(x, y) : k == Kanal.G ? r.G(x, y) : r.B(x, y);
                    h[v]++;
                }
            return h;
        }

        public static HistIstatistik Istatistik(int[] h)
        {
            var s = new HistIstatistik { Min = -1, Max = -1 };
            double toplam = 0;
            for (int v = 0; v < 256; v++)
            {
                int c = h[v];
                if (c == 0) continue;
                if (s.Min < 0) s.Min = v;
                s.Max = v;
                s.Toplam += c;
                toplam += (double)v * c;
                if (c > s.TepeAdet) { s.TepeAdet = c; s.Tepe = v; }
            }
            s.Ortalama = s.Toplam > 0 ? toplam / s.Toplam : 0;
            double kare = 0; long birikim = 0;
            for (int v = 0; v < 256; v++) kare += h[v] * (v - s.Ortalama) * (v - s.Ortalama);
            for (int v = 0; v < 256; v++)
            {
                birikim += h[v];
                if (birikim * 2 >= s.Toplam) { s.Medyan = v; break; }
            }
            s.StdSapma = s.Toplam > 0 ? Math.Sqrt(kare / s.Toplam) : 0;
            s.Min = Math.Max(0, s.Min); s.Max = Math.Max(0, s.Max);
            return s;
        }

        /// <summary>
        /// Otomatik kontrast sınırları (W2 s.44): en yüksek tepenin oran katından az piksel içeren tonlar atlanır.
        /// X1 = soldan ilk anlamlı ton, X2 = sağdan ilk anlamlı ton.
        /// </summary>
        public static int[] OtomatikSinir(int[] h, double oran = 0.01)
        {
            int tepe = 0;
            for (int v = 0; v < 256; v++) if (h[v] > tepe) tepe = h[v];
            double sinir = tepe * oran;
            int x1 = 0, x2 = 255;
            while (x1 < 255 && h[x1] <= sinir) x1++;
            while (x2 > 0 && h[x2] <= sinir) x2--;
            return x2 <= x1 ? new[] { 0, 255 } : new[] { x1, x2 };
        }
    }

    /// <summary>
    /// W2 – Nokta (piksel) işlemleri. Her işlem bir pikselin yalnız kendi değerine bağlıdır,
    /// bu yüzden 256 elemanlı bir dönüşüm tablosu (LUT) ile uygulanır.
    /// </summary>
    public static class NoktaIslem
    {
        public static int[] Tablo(Func<double, double> f)
        {
            var t = new int[256];
            for (int v = 0; v < 256; v++) t[v] = Resim.Sinirla(f(v));
            return t;
        }

        /// <summary>Tabloyu resme uygular (tek tablo üç kanala). maske verilirse yalnız maskedeki pikseller değişir.</summary>
        public static Resim Uygula(Resim r, int[] tr, int[] tg = null, int[] tb = null, bool[] maske = null)
        {
            tg = tg ?? tr; tb = tb ?? tr;
            var c = new Resim(r.Genislik, r.Yukseklik);
            for (int y = 0; y < r.Yukseklik; y++)
                for (int x = 0; x < r.Genislik; x++)
                {
                    if (maske != null && !maske[y * r.Genislik + x]) c.SetPixel(x, y, r.GetPixel(x, y));
                    else c.SetPixel(x, y, tr[r.R(x, y)], tg[r.G(x, y)], tb[r.B(x, y)]);
                }
            return c;
        }

        /// <summary>Gri resme çevirip tabloyu uygular.</summary>
        public static Resim GriUygula(Resim r, int[] t)
        {
            var c = new Resim(r.Genislik, r.Yukseklik);
            for (int y = 0; y < r.Yukseklik; y++)
                for (int x = 0; x < r.Genislik; x++)
                {
                    int v = t[r.Luma(x, y)];
                    c.SetPixel(x, y, v, v, v);
                }
            return c;
        }

        /// <summary>Ağırlıklı ortalama ile gri resim: Gri = 0,299R + 0,587G + 0,114B.</summary>
        public static Resim Gri(Resim r)
        {
            var c = new Resim(r.Genislik, r.Yukseklik);
            for (int y = 0; y < r.Yukseklik; y++)
                for (int x = 0; x < r.Genislik; x++)
                {
                    int v = r.Luma(x, y);
                    c.SetPixel(x, y, v, v, v);
                }
            return c;
        }

        /// <summary>Y = (X − X1)(Y2 − Y1)/(X2 − X1) + Y1 (W2 s.46)</summary>
        public static double Dogrusal(double x, double x1, double x2, double y1, double y2)
        {
            if (x2 == x1) return x < x1 ? y1 : y2;
            return (x - x1) * (y2 - y1) / (x2 - x1) + y1;
        }

        public static int[] Parlaklik(int d) { return Tablo(v => v + d); }

        /// <summary>Çift sınırlı (bant) eşikleme: alt ≤ v ≤ üst ise değer aynen, dışı siyah.</summary>
        public static int[] Bant(int alt, int ust) { return Tablo(v => v >= alt && v <= ust ? v : 0); }

        /// <summary>Kontrast germe: [X1, X2] → [Y1, Y2], taşanlar 0/255'te kesilir.</summary>
        public static int[] Germe(int x1, int x2, int y1 = 0, int y2 = 255) { return Tablo(v => Dogrusal(v, x1, x2, y1, y2)); }

        /// <summary>Histogram sıkıştırma: 0–255 aralığı [alt, üst] aralığına ölçeklenir.</summary>
        public static int[] Sikistirma(int alt, int ust) { return Tablo(v => Dogrusal(v, 0, 255, alt, ust)); }

        /// <summary>Çoklu doğrusal germe (W2 s.51): kırılma noktaları arasında doğrusal; ilk noktanın solu ve sonuncunun sağı sabit.</summary>
        public static int[] Parcali(params int[][] noktalar)
        {
            Array.Sort(noktalar, (p, q) => p[0].CompareTo(q[0]));
            return Tablo(x =>
            {
                if (x <= noktalar[0][0]) return noktalar[0][1];
                for (int k = 0; k < noktalar.Length - 1; k++)
                    if (x <= noktalar[k + 1][0]) return Dogrusal(x, noktalar[k][0], noktalar[k + 1][0], noktalar[k][1], noktalar[k + 1][1]);
                return noktalar[noktalar.Length - 1][1];
            });
        }

        /// <summary>F = 259(C + 255) / (255(259 − C)), C ∈ [−255, 255]  (W2 s.53)</summary>
        public static double KontrastKatsayisi(double c) { return 259 * (c + 255) / (255 * (259 - c)); }

        /// <summary>R' = F(R − 128) + 128</summary>
        public static int[] KontrastFormulu(double c)
        {
            double f = KontrastKatsayisi(c);
            return Tablo(v => f * (v - 128) + 128);
        }

        /// <summary>Gamma eğrisi: v' = 255 · (v/255)^(1/γ)</summary>
        public static int[] Gamma(double gamma) { return Tablo(v => 255 * Math.Pow(v / 255, 1 / gamma)); }
    }
}
