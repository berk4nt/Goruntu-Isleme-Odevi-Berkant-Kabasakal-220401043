using System;

namespace GoruntuIsleme.Cekirdek
{
    /// <summary>Sınırsız değerli RGB resim: Veri[(y·W + x)·3 + kanal]. Ara sonuçlar 0–255 dışına çıkabilir.</summary>
    public sealed class OndalikResim
    {
        public readonly int Genislik, Yukseklik;
        public readonly float[] Veri;
        public OndalikResim(int w, int h) { Genislik = w; Yukseklik = h; Veri = new float[w * h * 3]; }
    }

    /// <summary>Sınır dışı değerlerin 0–255'e getirilme biçimi.</summary>
    public enum Normalizasyon { Kirp, Tam, Odev }

    public struct Aralik
    {
        public double A, B, C, D;   // a: en küçük, b: en büyük, [c, d] hedef aralık
        public int Alti, Ustu;      // 0 altı ve 255 üstü değer sayısı
    }

    /// <summary>W6 – Netleştirme. Ara sonuçlar ondalıklı tamponda tutulur; resme dönüştürürken kırpma ya da normalizasyon seçilir.</summary>
    public static class Netlestirme
    {
        public static readonly string[] NormalizasyonAd = { "Kırpma (0/255 sınırına çek)", "Normalizasyon [a, b] → [0, 255]", "Normalizasyon, aşmayan uç korunur" };

        /// <summary>
        /// Kenar görüntüsü ile netleştirme (unsharp masking):
        ///   g(x, y) = f(x, y) − f_yumuşak(x, y)     (yüksek frekanslar, kenarlar)
        ///   f_net   = f(x, y) + k · g(x, y)
        /// </summary>
        public static OndalikResim Unsharp(Resim src, Resim yumusak, double k)
        {
            var c = new OndalikResim(src.Genislik, src.Yukseklik);
            for (int i = 0; i < src.Piksel.Length; i++)
            {
                int p = src.Piksel[i], q = yumusak.Piksel[i];
                for (int ch = 0; ch < 3; ch++)
                {
                    int kay = 16 - ch * 8, f = (p >> kay) & 255;
                    c.Veri[i * 3 + ch] = (float)(f + k * (f - ((q >> kay) & 255)));
                }
            }
            return c;
        }

        /// <summary>Slayttaki kenar görüntüsü: ölçek · |f − f_yumuşak| (görmek için büyütülmüş).</summary>
        public static Resim KenarGoruntusu(Resim src, Resim yumusak, double olcek = 2)
        {
            var c = new Resim(src.Genislik, src.Yukseklik);
            for (int i = 0; i < src.Piksel.Length; i++)
            {
                int p = src.Piksel[i], q = yumusak.Piksel[i];
                var v = new int[3];
                for (int ch = 0; ch < 3; ch++) { int kay = 16 - ch * 8; v[ch] = Resim.Sinirla(olcek * Math.Abs(((p >> kay) & 255) - ((q >> kay) & 255))); }
                c.Piksel[i] = unchecked((int)0xFF000000) | (v[0] << 16) | (v[1] << 8) | v[2];
            }
            return c;
        }

        /// <summary>Slayttaki netleştirme çekirdeği: [0 −2 0; −2 11 −2; 0 −2 0] / 3</summary>
        public static readonly double[] SlaytCekirdek = { 0, -2, 0, -2, 11, -2, 0, -2, 0 };

        /// <summary>
        /// Çekirdek yönteminin güçlendirilebilir hali: merkez = 1 + 4a, dört komşu = −a (toplam 1).
        /// a = 2/3 iken slayttaki çekirdeğin aynısıdır.
        /// </summary>
        public static double[] GucluCekirdek(double a) { return new[] { 0, -a, 0, -a, 1 + 4 * a, -a, 0, -a, 0 }; }

        /// <summary>3×3 çekirdekle konvolüsyon, sonuç KIRPILMADAN döner. Kenarda en yakın piksel tekrar edilir.</summary>
        public static OndalikResim Konvolusyon3(Resim src, double[] k, double bolen)
        {
            int W = src.Genislik, H = src.Yukseklik;
            var c = new OndalikResim(W, H);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    double R = 0, G = 0, B = 0; int n = 0;
                    for (int j = -1; j <= 1; j++)
                        for (int i = -1; i <= 1; i++, n++)
                        {
                            double w = k[n];
                            if (w == 0) continue;
                            int p = src.Piksel[Math.Min(H - 1, Math.Max(0, y + j)) * W + Math.Min(W - 1, Math.Max(0, x + i))];
                            R += ((p >> 16) & 255) * w; G += ((p >> 8) & 255) * w; B += (p & 255) * w;
                        }
                    int o = (y * W + x) * 3;
                    c.Veri[o] = (float)(R / bolen); c.Veri[o + 1] = (float)(G / bolen); c.Veri[o + 2] = (float)(B / bolen);
                }
            return c;
        }

        /// <summary>Tüm kanallardaki en küçük (a) ve en büyük (b) değerler; c, d hedef aralık.</summary>
        public static Aralik AralikBul(OndalikResim f, Normalizasyon mod)
        {
            var r = new Aralik { A = double.MaxValue, B = double.MinValue };
            foreach (float v in f.Veri)
            {
                if (v < r.A) r.A = v; if (v > r.B) r.B = v;
                if (v < 0) r.Alti++; else if (v > 255) r.Ustu++;
            }
            // Ödev kuralı (slayt s.8): sınırı aşmayan uç olduğu gibi kalır; böylece olmayan siyah/beyaz üretilmez
            r.C = mod == Normalizasyon.Odev && r.A >= 0 ? r.A : 0;
            r.D = mod == Normalizasyon.Odev && r.B <= 255 ? r.B : 255;
            return r;
        }

        /// <summary>Pout = (Pin − a)·(d − c)/(b − a) + c   – tüm kanallar aynı oranla gerilir.</summary>
        public static Resim Resme(OndalikResim f, Normalizasyon mod, out Aralik aralik)
        {
            aralik = AralikBul(f, mod);
            var c = new Resim(f.Genislik, f.Yukseklik);
            bool gerek = mod != Normalizasyon.Kirp && (aralik.A < 0 || aralik.B > 255);
            double s = gerek && aralik.B > aralik.A ? (aralik.D - aralik.C) / (aralik.B - aralik.A) : 1;
            for (int i = 0; i < c.Piksel.Length; i++)
            {
                var v = new int[3];
                for (int ch = 0; ch < 3; ch++)
                {
                    double x = f.Veri[i * 3 + ch];
                    v[ch] = Resim.Sinirla(gerek ? (x - aralik.A) * s + aralik.C : x);
                }
                c.Piksel[i] = unchecked((int)0xFF000000) | (v[0] << 16) | (v[1] << 8) | v[2];
            }
            return c;
        }

        public static Resim Resme(OndalikResim f, Normalizasyon mod) { Aralik a; return Resme(f, mod, out a); }

        /// <summary>
        /// Netlik ölçüsü: Laplace operatörü yanıtının varyansı (odak ölçümünde yaygın bir yöntem).
        /// Kenarlar keskinleştikçe Laplace yanıtı büyür, varyans artar.
        /// </summary>
        public static double Netlik(Resim r)
        {
            int W = r.Genislik, H = r.Yukseklik;
            var g = new double[W * H];
            for (int i = 0; i < g.Length; i++) { int p = r.Piksel[i]; g[i] = 0.299 * ((p >> 16) & 255) + 0.587 * ((p >> 8) & 255) + 0.114 * (p & 255); }
            double top = 0, top2 = 0; int n = 0;
            for (int y = 1; y < H - 1; y++)
                for (int x = 1; x < W - 1; x++)
                {
                    int i = y * W + x;
                    double l = g[i - 1] + g[i + 1] + g[i - W] + g[i + W] - 4 * g[i];
                    top += l; top2 += l * l; n++;
                }
            double m = top / n;
            return top2 / n - m * m;
        }

        public static readonly string[] NetAd = { "Kenar görüntüsü (Mean)", "Kenar görüntüsü (Median)", "Kenar görüntüsü (Gauss)", "Çekirdek matris" };

        /// <summary>Tek çağrıda netleştirme: 0–2 kenar görüntüsü (Mean/Median/Gauss, boyut, k), 3 çekirdek (güç a).</summary>
        public static Resim Netlestir(int algo, Resim src, int boyut, double miktar, Normalizasyon mod = Normalizasyon.Kirp)
        {
            if (algo == 3) return Resme(Konvolusyon3(src, GucluCekirdek(miktar), 1), mod);
            return Resme(Unsharp(src, Filtre.Algo(algo, src, boyut), miktar), mod);
        }

        /// <summary>Maske 1 olan yerde 'ic', 0 olan yerde 'dis' resmi; ara değerler doğrusal karıştırılır.</summary>
        public static Resim MaskeyleBirlestir(Resim ic, Resim dis, float[] maske) { return Filtre.Karistir(dis, ic, maske); }

        /// <summary>0/1 maskeyi ondalıklı maskeye çevirir; yaricap &gt; 0 ise kenar, iki geçişli kutu ortalamasıyla yumuşatılır.</summary>
        public static float[] YumusakMaske(bool[] maske, int W, int H, int yaricap)
        {
            var m = new float[maske.Length];
            for (int i = 0; i < m.Length; i++) m[i] = maske[i] ? 1 : 0;
            if (yaricap < 1) return m;
            Func<float[], bool, float[]> gecis = (a, yatay) =>
            {
                var c = new float[a.Length]; int n = 2 * yaricap + 1;
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        float s = 0;
                        for (int k = -yaricap; k <= yaricap; k++)
                        {
                            int xx = yatay ? Math.Min(W - 1, Math.Max(0, x + k)) : x, yy = yatay ? y : Math.Min(H - 1, Math.Max(0, y + k));
                            s += a[yy * W + xx];
                        }
                        c[y * W + x] = s / n;
                    }
                return c;
            };
            return gecis(gecis(m, true), false);
        }
    }
}
