using System;
using System.Diagnostics;
using System.Linq;

namespace GoruntuIsleme.Cekirdek
{
    /// <summary>Konvolüsyon çekirdeği: boyut×boyut değer, bölen = değerlerin toplamı.</summary>
    public sealed class FiltreCekirdegi
    {
        public readonly int Boyut;
        public readonly double[] Deger;
        public readonly double Toplam;

        public FiltreCekirdegi(int boyut, double[] deger) { Boyut = boyut; Deger = deger; Toplam = deger.Sum(); }

        public double this[int i, int j] { get { return Deger[j * Boyut + i]; } }
    }

    /// <summary>
    /// W5 – Yumuşatma (bulanıklaştırma) filtreleri. Hepsi piksel düzeyinde elle yazılmıştır.
    ///
    /// Kenar yönetimi: çekirdek resim dışına taştığında en yakın kenar pikseli kullanılır (kenar tekrarı).
    /// Slayttaki kod kenardan yarım çekirdek kadar içeride başlayıp bitiyor ve kenarları boş bırakıyordu.
    /// </summary>
    public static class Filtre
    {
        static int S(int v, int max) { return v < 0 ? 0 : v > max ? max : v; }

        /// <summary>Genel konvolüsyon: her piksel = Σ çekirdek·komşu / Σ çekirdek. Sonuç AYRI bir resme yazılır.</summary>
        public static Resim Konvolusyon(Resim src, FiltreCekirdegi k)
        {
            int W = src.Genislik, H = src.Yukseklik, r = (k.Boyut - 1) / 2;
            var s = src.Piksel; var c = new Resim(W, H); var d = c.Piksel;
            double bolen = k.Toplam == 0 ? 1 : k.Toplam;
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    double R = 0, G = 0, B = 0; int n = 0;
                    for (int j = -r; j <= r; j++)
                    {
                        int satir = S(y + j, H - 1) * W;
                        for (int i = -r; i <= r; i++, n++)
                        {
                            double w = k.Deger[n];
                            if (w == 0) continue;
                            int p = s[satir + S(x + i, W - 1)];
                            R += ((p >> 16) & 255) * w; G += ((p >> 8) & 255) * w; B += (p & 255) * w;
                        }
                    }
                    d[y * W + x] = Renk(R / bolen, G / bolen, B / bolen);
                }
            return c;
        }

        static int Renk(double r, double g, double b) { return unchecked((int)0xFF000000) | (Resim.Sinirla(r) << 16) | (Resim.Sinirla(g) << 8) | Resim.Sinirla(b); }

        public static FiltreCekirdegi Kutu(int boyut) { return new FiltreCekirdegi(boyut, Enumerable.Repeat(1.0, boyut * boyut).ToArray()); }

        /// <summary>G(x, y) = 1/(2πσ²) · e^(−(x² + y²) / (2σ²))</summary>
        public static FiltreCekirdegi Gauss(int boyut, double sigma)
        {
            int r = (boyut - 1) / 2; var v = new double[boyut * boyut];
            for (int j = -r, n = 0; j <= r; j++)
                for (int i = -r; i <= r; i++, n++) v[n] = Math.Exp(-(i * i + j * j) / (2 * sigma * sigma)) / (2 * Math.PI * sigma * sigma);
            return new FiltreCekirdegi(boyut, v);
        }

        public static double VarsayilanSigma(int boyut) { return boyut / 6.0 + 0.3; }

        /// <summary>Slayttaki tam sayılı 5×5 Gauss çekirdeği (σ ≈ 1, toplam 273).</summary>
        public static readonly FiltreCekirdegi SlaytGauss = new FiltreCekirdegi(5, new double[] { 1, 4, 7, 4, 1, 4, 20, 33, 20, 4, 7, 33, 55, 33, 7, 4, 20, 33, 20, 4, 1, 4, 7, 4, 1 });

        /// <summary>Tam sayılı Gauss: en küçük (köşe) eleman 1 olacak şekilde ölçeklenip yuvarlanır (slayt s.38).</summary>
        public static FiltreCekirdegi TamSayili(FiltreCekirdegi k)
        {
            double min = k.Deger.Min();
            return new FiltreCekirdegi(k.Boyut, k.Deger.Select(x => Math.Round(x / min)).ToArray());
        }

        /// <summary>Ödev 8: piramit çekirdek. Halka numarası d = max(|i|, |j|); değer = 2·(r − d) + 1 → dıştan içe 1, 3, 5, 7 …</summary>
        public static FiltreCekirdegi Piramit(int boyut)
        {
            int r = (boyut - 1) / 2; var v = new double[boyut * boyut];
            for (int j = -r, n = 0; j <= r; j++) for (int i = -r; i <= r; i++, n++) v[n] = 2 * (r - Math.Max(Math.Abs(i), Math.Abs(j))) + 1;
            return new FiltreCekirdegi(boyut, v);
        }

        /// <summary>Ödev 8 alternatifi: koni (dairesel piramit) – değer merkezden uzaklıkla doğrusal azalır.</summary>
        public static FiltreCekirdegi Koni(int boyut)
        {
            int r = (boyut - 1) / 2; var v = new double[boyut * boyut];
            for (int j = -r, n = 0; j <= r; j++) for (int i = -r; i <= r; i++, n++) v[n] = Math.Max(0, r + 1 - Math.Sqrt(i * i + j * j));
            return new FiltreCekirdegi(boyut, v);
        }

        public static Resim Mean(Resim src, int boyut) { return Konvolusyon(src, Kutu(boyut)); }
        public static Resim GaussFiltre(Resim src, int boyut) { return GaussFiltre(src, boyut, VarsayilanSigma(boyut)); }

        /// <summary>Gauss bulanıklaştırma. 7×7 ve üstünde aynı sonucu veren ayrılabilir (iki geçişli) hesap kullanılır.</summary>
        public static Resim GaussFiltre(Resim src, int boyut, double sigma) { return boyut >= 7 ? GaussAyrik(src, boyut, sigma) : Konvolusyon(src, Gauss(boyut, sigma)); }

        /// <summary>
        /// Gauss çekirdeği ayrılabilirdir: önce yatay 1×n, sonra dikey n×1 vektörle iki geçiş (slayt s.39).
        /// Sonuç 2B çekirdekle aynıdır ama n² yerine 2n çarpma yapılır (büyük σ'da çok daha hızlı).
        /// </summary>
        public static Resim GaussAyrik(Resim src, int boyut, double sigma)
        {
            int r = (boyut - 1) / 2; var g = new double[boyut]; double top = 0;
            for (int i = -r; i <= r; i++) top += g[i + r] = Math.Exp(-(i * i) / (2 * sigma * sigma));
            Func<Resim, bool, Resim> gecis = (img, yatay) =>
            {
                int W = img.Genislik, H = img.Yukseklik;
                var c = new Resim(W, H);
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        double R = 0, G = 0, B = 0;
                        for (int i = -r; i <= r; i++)
                        {
                            int p = yatay ? img.Piksel[y * W + S(x + i, W - 1)] : img.Piksel[S(y + i, H - 1) * W + x];
                            double w = g[i + r];
                            R += ((p >> 16) & 255) * w; G += ((p >> 8) & 255) * w; B += (p & 255) * w;
                        }
                        c.Piksel[y * W + x] = Renk(R / top, G / top, B / top);
                    }
                return c;
            };
            return gecis(gecis(src, true), false);
        }

        static double GriDeger(int p) { return (((p >> 16) & 255) * 299 + ((p >> 8) & 255) * 587 + (p & 255) * 114) / 1000.0; }

        /// <summary>Pencere içinden seçici fonksiyonla tek bir KAYNAK piksel seçen filtreler için ortak döngü.</summary>
        static Resim PencereSec(Resim src, int boyut, Func<double[], int, int, int> sec)
        {
            int W = src.Genislik, H = src.Yukseklik, r = (boyut - 1) / 2, N = boyut * boyut;
            var s = src.Piksel; var c = new Resim(W, H);
            var gri = new double[N]; var pik = new int[N];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int n = 0;
                    for (int j = -r; j <= r; j++)
                    {
                        int satir = S(y + j, H - 1) * W;
                        for (int i = -r; i <= r; i++, n++) { pik[n] = s[satir + S(x + i, W - 1)]; gri[n] = GriDeger(pik[n]); }
                    }
                    c.Piksel[y * W + x] = pik[sec(gri, N, (N - 1) / 2)] | unchecked((int)0xFF000000);
                }
            return c;
        }

        /// <summary>k'ıncı küçük elemanın sırası (quickselect).</summary>
        static int KinciSira(double[] a, int n, int k, int[] sira)
        {
            for (int i = 0; i < n; i++) sira[i] = i;
            int lo = 0, hi = n - 1;
            while (lo < hi)
            {
                double pv = a[sira[(lo + hi) >> 1]];
                int i = lo, j = hi;
                while (i <= j)
                {
                    while (a[sira[i]] < pv) i++;
                    while (a[sira[j]] > pv) j--;
                    if (i <= j) { int t = sira[i]; sira[i] = sira[j]; sira[j] = t; i++; j--; }
                }
                if (k <= j) hi = j; else if (k >= i) lo = i; else break;
            }
            return sira[k];
        }

        /// <summary>Medyan: pencere gri tona göre sıralanır, ortadaki pikselin RENGİ (üç kanal birlikte) atanır.</summary>
        public static Resim Median(Resim src, int boyut)
        {
            var sira = new int[boyut * boyut];
            return PencereSec(src, boyut, (g, n, m) => KinciSira(g, n, (n - 1) >> 1, sira));
        }

        /// <summary>
        /// Ödev 7 – Mod filtresi: penceredeki en sık gri değer. Eşitlikte ortadaki piksele gri değeri en yakın olan seçilir.
        /// Gri değerler 'kutu' aralığa bölünerek sayılır (256 tam değer; küçük değer benzer tonları birleştirir).
        /// </summary>
        public static Resim Mod(Resim src, int boyut, int kutu = 256)
        {
            var say = new int[kutu]; double q = kutu / 256.0;
            return PencereSec(src, boyut, (g, n, m) =>
            {
                int en = -1, enSay = 0; double enUz = double.MaxValue;
                for (int i = 0; i < n; i++) say[(int)(g[i] * q)]++;
                for (int i = 0; i < n; i++)
                {
                    int cnt = say[(int)(g[i] * q)]; double uz = Math.Abs(g[i] - g[m]);
                    if (cnt > enSay || (cnt == enSay && uz < enUz)) { en = i; enSay = cnt; enUz = uz; }
                }
                for (int i = 0; i < n; i++) say[(int)(g[i] * q)] = 0;
                return en;
            });
        }

        /// <summary>
        /// Ödev 2 – Conservative smoothing: merkez piksel, komşularının (merkez hariç) min–max aralığı dışındaysa
        /// en yakın sınıra çekilir; içindeyse DEĞİŞMEZ. Her kanal ayrı işlenir.
        /// </summary>
        public static Resim Muhafazakar(Resim src, int boyut = 3)
        {
            int W = src.Genislik, H = src.Yukseklik, r = (boyut - 1) / 2;
            var c = new Resim(W, H);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    var k = new int[3];
                    for (int ch = 0; ch < 3; ch++)
                    {
                        int mn = 255, mx = 0, kay = 16 - ch * 8;
                        for (int j = -r; j <= r; j++)
                            for (int i = -r; i <= r; i++)
                            {
                                if (i == 0 && j == 0) continue;
                                int v = (src.Piksel[S(y + j, H - 1) * W + S(x + i, W - 1)] >> kay) & 255;
                                if (v < mn) mn = v; if (v > mx) mx = v;
                            }
                        int m = (src.Piksel[y * W + x] >> kay) & 255;
                        k[ch] = m > mx ? mx : m < mn ? mn : m;
                    }
                    c.SetPixel(x, y, k[0], k[1], k[2]);
                }
            return c;
        }

        /// <summary>
        /// Ödev 2 – Crimmins benek giderme. Her kanal için 4 yönde (yatay, dikey, iki çapraz) 8 adımlık kurallar:
        ///   karanlık benek: a ≥ b+2 ise b++ ; a &gt; b ve b ≤ c ise b++ ; c &gt; b ve b ≤ a ise b++ ; c ≥ b+2 ise b++
        ///   aydınlık benek: tersi (b−−).  a, b, c: yön boyunca ardışık üç piksel (b ortadaki).
        /// </summary>
        public static Resim Crimmins(Resim src, int iterasyon = 1)
        {
            int W = src.Genislik, H = src.Yukseklik;
            var kanallar = new int[3][];
            for (int ch = 0; ch < 3; ch++) { kanallar[ch] = new int[W * H]; for (int i = 0; i < W * H; i++) kanallar[ch][i] = (src.Piksel[i] >> (16 - ch * 8)) & 255; }
            var yonler = new[] { new[] { 1, 0 }, new[] { 0, 1 }, new[] { 1, 1 }, new[] { 1, -1 } };
            Func<int, int, int, int>[] kurallar =
            {
                (A, B, C) => A >= B + 2 ? B + 1 : B,
                (A, B, C) => A > B && B <= C ? B + 1 : B,
                (A, B, C) => C > B && B <= A ? B + 1 : B,
                (A, B, C) => C >= B + 2 ? B + 1 : B,
                (A, B, C) => A <= B - 2 ? B - 1 : B,
                (A, B, C) => A < B && B >= C ? B - 1 : B,
                (A, B, C) => C < B && B >= A ? B - 1 : B,
                (A, B, C) => C <= B - 2 ? B - 1 : B,
            };
            for (int it = 0; it < iterasyon; it++)
                for (int ch = 0; ch < 3; ch++)
                {
                    var a = kanallar[ch];
                    foreach (var yon in yonler)
                        foreach (var f in kurallar)
                        {
                            var n = new int[W * H];
                            int dx = yon[0], dy = yon[1];
                            for (int y = 0; y < H; y++)
                                for (int x = 0; x < W; x++)
                                    n[y * W + x] = f(a[S(y - dy, H - 1) * W + S(x - dx, W - 1)], a[y * W + x], a[S(y + dy, H - 1) * W + S(x + dx, W - 1)]);
                            a = n;
                        }
                    kanallar[ch] = a;
                }
            var c = new Resim(W, H);
            for (int i = 0; i < W * H; i++) c.Piksel[i] = Renk(kanallar[0][i], kanallar[1][i], kanallar[2][i]);
            return c;
        }

        /// <summary>Araştırma 1 – yerinde (in-place) ortalama: sonuç aynı resme yazılır; pencere sol ve üstteki ZATEN DEĞİŞMİŞ pikselleri okur.</summary>
        public static Resim MeanYerinde(Resim src, int boyut)
        {
            var c = src.Kopya();
            int W = c.Genislik, H = c.Yukseklik, r = (boyut - 1) / 2, N = boyut * boyut;
            var d = c.Piksel;
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int R = 0, G = 0, B = 0;
                    for (int j = -r; j <= r; j++)
                        for (int i = -r; i <= r; i++)
                        {
                            int p = d[S(y + j, H - 1) * W + S(x + i, W - 1)];
                            R += (p >> 16) & 255; G += (p >> 8) & 255; B += p & 255;
                        }
                    d[y * W + x] = Renk(R / (double)N, G / (double)N, B / (double)N);
                }
            return c;
        }

        /// <summary>Tuz-biber gürültüsü: piksellerin oran kadarı rastgele siyah ya da beyaz yapılır (tohumlu, tekrarlanabilir).</summary>
        public static Resim TuzBiber(Resim src, double oran, uint tohum = 7)
        {
            var c = src.Kopya();
            uint st = tohum;
            Func<double> rnd = () => { st = unchecked(st * 1664525 + 1013904223); return st / 4294967296.0; };
            for (int i = 0; i < c.Piksel.Length; i++)
            {
                if (rnd() >= oran) continue;
                c.Piksel[i] = rnd() < 0.5 ? unchecked((int)0xFF000000) : unchecked((int)0xFFFFFFFF);
            }
            return c;
        }

        /// <summary>Ağırlık maskesine göre karıştırma: çıkış = (1−w)·orijinal + w·işlenmiş.</summary>
        public static Resim Karistir(Resim orijinal, Resim islenmis, float[] w)
        {
            var c = new Resim(orijinal.Genislik, orijinal.Yukseklik);
            for (int i = 0; i < w.Length; i++)
            {
                int a = orijinal.Piksel[i], b = islenmis.Piksel[i]; double k = w[i];
                c.Piksel[i] = Renk(((a >> 16) & 255) + ((((b >> 16) & 255) - ((a >> 16) & 255)) * k), ((a >> 8) & 255) + ((((b >> 8) & 255) - ((a >> 8) & 255)) * k), (a & 255) + (((b & 255) - (a & 255)) * k));
            }
            return c;
        }

        public static float[] MaskeAgirlik(bool[] maske, bool ters = false) { return maske.Select(m => (m ^ ters) ? 1f : 0f).ToArray(); }

        /// <summary>İki resmin farkının büyütülmüş gösterimi; ortalama ve en büyük mutlak fark.</summary>
        public static Resim Fark(Resim a, Resim b, double kazanc, out double ortalama, out double enBuyuk)
        {
            var c = new Resim(a.Genislik, a.Yukseklik);
            double top = 0; enBuyuk = 0;
            for (int i = 0; i < a.Piksel.Length; i++)
            {
                int p = a.Piksel[i], q = b.Piksel[i];
                double dv = (Math.Abs(((p >> 16) & 255) - ((q >> 16) & 255)) + Math.Abs(((p >> 8) & 255) - ((q >> 8) & 255)) + Math.Abs((p & 255) - (q & 255))) / 3.0;
                top += dv; if (dv > enBuyuk) enBuyuk = dv;
                int g = Resim.Sinirla(dv * kazanc);
                c.Piksel[i] = Renk(g, g, g);
            }
            ortalama = top / a.Piksel.Length;
            return c;
        }

        /// <summary>Ortalama kare hata kökü (RMSE), 0–255 ölçeğinde.</summary>
        public static double RMSE(Resim a, Resim b)
        {
            double s = 0;
            for (int i = 0; i < a.Piksel.Length; i++)
            {
                int p = a.Piksel[i], q = b.Piksel[i];
                for (int k = 0; k < 24; k += 8) { int d = ((p >> k) & 255) - ((q >> k) & 255); s += d * d; }
            }
            return Math.Sqrt(s / (a.Piksel.Length * 3.0));
        }

        public static readonly string[] AlgoAd = { "Mean", "Median", "Gauss" };

        public static Resim Algo(int a, Resim r, int boyut) { return a == 0 ? Mean(r, boyut) : a == 1 ? Median(r, boyut) : GaussFiltre(r, boyut); }

        public static T Sure<T>(Func<T> f, out double ms)
        {
            var sa = Stopwatch.StartNew();
            var v = f();
            ms = sa.Elapsed.TotalMilliseconds;
            return v;
        }

        /// <summary>Buzlu cam: her piksel yarıçap içindeki RASTGELE bir komşunun rengini alır; ardından hafif Gauss.</summary>
        public static Resim BuzluCam(Resim src, int yaricap, uint tohum = 3)
        {
            int W = src.Genislik, H = src.Yukseklik;
            var c = new Resim(W, H);
            uint st = tohum;
            Func<double> rnd = () => { st = unchecked(st * 1664525 + 1013904223); return st / 4294967296.0; };
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int xx = S((int)Math.Round(x + (rnd() * 2 - 1) * yaricap), W - 1), yy = S((int)Math.Round(y + (rnd() * 2 - 1) * yaricap), H - 1);
                    c.Piksel[y * W + x] = src.Piksel[yy * W + xx];
                }
            return GaussFiltre(c, 5, 1.2);
        }
    }
}
