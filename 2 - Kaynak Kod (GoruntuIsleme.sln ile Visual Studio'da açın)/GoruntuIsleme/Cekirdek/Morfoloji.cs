using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace GoruntuIsleme.Cekirdek
{
    public enum Sablon { Kare, Arti }
    public enum MorfIslem { Asindir, Genislet, Ac, Kapa, AcKapa }

    /// <summary>Bir bölgenin alanı, sınır kutusu ve ağırlık merkezi.</summary>
    public sealed class Bolge
    {
        public int Id, Alan, X0, Y0, X1, Y1;
        public double Cx, Cy;
    }

    /// <summary>
    /// W8 – Morfolojik işlemler ve bölgelere ayırma.
    /// Maske: byte[], 1 = nesne (beyaz/ön plan), 0 = zemin. İşlemler her zaman ESKİ değerler üzerinden
    /// yapılır (s.24): sonuç ayrı bir tampona yazılır.
    /// </summary>
    public static class Morfoloji
    {
        public static readonly string[] SablonAd = { "9'luk kare (3×3)", "5'lik artı (+)" };
        public static readonly string[] IslemAd = { "Aşındır", "Genişlet", "Aç", "Kapa", "Aç + kapa" };

        /// <summary>Şablon ofsetleri: kare 3×3 (9 piksel) ya da artı (5 piksel).</summary>
        public static List<Point> Ofsetler(Sablon s, int r = 1)
        {
            var o = new List<Point>();
            for (int j = -r; j <= r; j++)
                for (int i = -r; i <= r; i++) if (s == Sablon.Kare || i == 0 || j == 0) o.Add(new Point(i, j));
            return o;
        }

        /// <summary>Slayttaki gri: 0,3R + 0,6G + 0,1B</summary>
        public static double SlaytGri(int p) { return ((p >> 16) & 255) * 0.3 + ((p >> 8) & 255) * 0.6 + (p & 255) * 0.1; }

        /// <summary>Eşikleme: alti = true ise eşikten koyu pikseller nesne sayılır (beyaz zemindeki cisimler).</summary>
        public static byte[] EsikMaskesi(Resim r, double t, bool alti = true)
        {
            var m = new byte[r.Piksel.Length];
            for (int p = 0; p < m.Length; p++) { double g = SlaytGri(r.Piksel[p]); m[p] = (byte)((alti ? g < t : g > t) ? 1 : 0); }
            return m;
        }

        /// <summary>R, G, B aralıklarının üçüne de uyan pikseller (ör. 50 ≤ R ≤ 120, 0 ≤ G ≤ 200, 150 ≤ B ≤ 180).</summary>
        public static byte[] AralikMaskesi(Resim r, int r0, int r1, int g0, int g1, int b0, int b1)
        {
            var m = new byte[r.Piksel.Length];
            for (int p = 0; p < m.Length; p++)
            {
                int c = r.Piksel[p], R = (c >> 16) & 255, G = (c >> 8) & 255, B = c & 255;
                m[p] = (byte)(R >= r0 && R <= r1 && G >= g0 && G <= g1 && B >= b0 && B <= b1 ? 1 : 0);
            }
            return m;
        }

        /// <summary>
        /// Aşındırma (fit): şablonun TÜM pikselleri nesnenin üzerindeyse merkez nesne kalır.
        /// Genişletme (hit): şablonun HERHANGİ bir pikseli nesneye değerse merkez nesne olur.
        /// Resim dışı zemin sayılır.
        /// </summary>
        static byte[] Morf(byte[] m, int W, int H, List<Point> off, bool fit)
        {
            var c = new byte[W * H];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    bool s = fit;
                    foreach (var o in off)
                    {
                        int xx = x + o.X, yy = y + o.Y;
                        int v = xx >= 0 && yy >= 0 && xx < W && yy < H ? m[yy * W + xx] : 0;
                        if (fit && v == 0) { s = false; break; }
                        if (!fit && v != 0) { s = true; break; }
                    }
                    c[y * W + x] = (byte)(s ? 1 : 0);
                }
            return c;
        }

        public static byte[] Asindir(byte[] m, int W, int H, Sablon s = Sablon.Kare, int n = 1) { var o = Ofsetler(s); for (int k = 0; k < n; k++) m = Morf(m, W, H, o, true); return m; }
        public static byte[] Genislet(byte[] m, int W, int H, Sablon s = Sablon.Kare, int n = 1) { var o = Ofsetler(s); for (int k = 0; k < n; k++) m = Morf(m, W, H, o, false); return m; }
        /// <summary>Açma: aşındır + genişlet (küçük parçaları ve ince bağlantıları siler).</summary>
        public static byte[] Ac(byte[] m, int W, int H, Sablon s = Sablon.Kare, int n = 1) { return Genislet(Asindir(m, W, H, s, n), W, H, s, n); }
        /// <summary>Kapama: genişlet + aşındır (küçük delikleri ve açıklıkları kapatır).</summary>
        public static byte[] Kapa(byte[] m, int W, int H, Sablon s = Sablon.Kare, int n = 1) { return Asindir(Genislet(m, W, H, s, n), W, H, s, n); }

        public static byte[] Uygula(MorfIslem op, byte[] m, int W, int H, Sablon s, int n = 1)
        {
            switch (op)
            {
                case MorfIslem.Asindir: return Asindir(m, W, H, s, n);
                case MorfIslem.Genislet: return Genislet(m, W, H, s, n);
                case MorfIslem.Ac: return Ac(m, W, H, s, n);
                case MorfIslem.Kapa: return Kapa(m, W, H, s, n);
                default: return Kapa(Ac(m, W, H, s, n), W, H, s, n);
            }
        }

        /// <summary>Zeminle bağlantısı olmayan zemin piksellerini (nesne içindeki delikleri) doldurur.</summary>
        public static byte[] DelikDoldur(byte[] m, int W, int H)
        {
            var c = (byte[])m.Clone(); var gor = new bool[W * H]; var st = new Stack<int>();
            Action<int> it = p => { if (m[p] == 0 && !gor[p]) { gor[p] = true; st.Push(p); } };
            for (int x = 0; x < W; x++) { it(x); it((H - 1) * W + x); }
            for (int y = 0; y < H; y++) { it(y * W); it(y * W + W - 1); }
            while (st.Count > 0)
            {
                int p = st.Pop(), x = p % W, y = p / W;
                if (x > 0) it(p - 1); if (x < W - 1) it(p + 1); if (y > 0) it(p - W); if (y < H - 1) it(p + W);
            }
            for (int p = 0; p < W * H; p++) if (m[p] == 0 && !gor[p]) c[p] = 1;
            return c;
        }

        // ── Bağlantılı bileşen etiketleme ──

        /// <summary>
        /// Slayttaki çoklu geçiş yöntemi (s.3–16): resim baştan sona taranır; nesne pikseline komşularının en küçük
        /// etiketi atanır, hiç etiketli komşu yoksa yeni etiket verilir. Hiçbir etiket değişmeyene kadar tekrarlanır.
        /// Sonunda etiketler 1..sayi olarak sıkıştırılır.
        /// </summary>
        public static int[] EtiketleCokGecis(byte[] m, int W, int H, out int sayi, out int gecis, bool sekizli = true, int enCokGecis = 500)
        {
            var L = new int[W * H];
            int[] dx = sekizli ? new[] { -1, 0, 1, -1, 1, -1, 0, 1 } : new[] { 0, -1, 1, 0 };
            int[] dy = sekizli ? new[] { -1, -1, -1, 0, 0, 1, 1, 1 } : new[] { -1, 0, 0, 1 };
            int sonraki = 0; gecis = 0; bool degisti = true;
            while (degisti && gecis < enCokGecis)
            {
                degisti = false; gecis++;
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        int p = y * W + x;
                        if (m[p] == 0) continue;
                        int min = 0;
                        for (int k = 0; k < dx.Length; k++)
                        {
                            int xx = x + dx[k], yy = y + dy[k];
                            if (xx < 0 || yy < 0 || xx >= W || yy >= H) continue;
                            int l = L[yy * W + xx];
                            if (l != 0 && (min == 0 || l < min)) min = l;
                        }
                        int once = L[p];
                        if (once != 0 && once < min) min = once;
                        int v = min != 0 ? min : ++sonraki;
                        if (v != once) { L[p] = v; degisti = true; }
                    }
            }
            sayi = Sikistir(L);
            return L;
        }

        /// <summary>İki geçişli yöntem (birleşim–bul): karşılaştırma için hızlı alternatif.</summary>
        public static int[] EtiketleIkiGecis(byte[] m, int W, int H, out int sayi, bool sekizli = true)
        {
            var L = new int[W * H]; var ata = new List<int> { 0 };
            Func<int, int> bul = a => { while (ata[a] != a) a = ata[a] = ata[ata[a]]; return a; };
            var komsu = new List<int>(4);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int p = y * W + x;
                    if (m[p] == 0) continue;
                    komsu.Clear();
                    if (x > 0 && L[p - 1] != 0) komsu.Add(L[p - 1]);
                    if (y > 0 && L[p - W] != 0) komsu.Add(L[p - W]);
                    if (sekizli && y > 0 && x > 0 && L[p - W - 1] != 0) komsu.Add(L[p - W - 1]);
                    if (sekizli && y > 0 && x < W - 1 && L[p - W + 1] != 0) komsu.Add(L[p - W + 1]);
                    if (komsu.Count == 0) { ata.Add(ata.Count); L[p] = ata.Count - 1; }
                    else
                    {
                        int mn = komsu.Min(); L[p] = mn;
                        foreach (int l in komsu) { int a = bul(mn), b = bul(l); if (a != b) ata[Math.Max(a, b)] = Math.Min(a, b); }
                    }
                }
            for (int p = 0; p < W * H; p++) if (L[p] != 0) L[p] = bul(L[p]);
            sayi = Sikistir(L);
            return L;
        }

        static int Sikistir(int[] L)
        {
            var map = new Dictionary<int, int>();
            for (int p = 0; p < L.Length; p++)
                if (L[p] != 0) { int v; if (!map.TryGetValue(L[p], out v)) { v = map.Count + 1; map[L[p]] = v; } L[p] = v; }
            return map.Count;
        }

        /// <summary>Aşındırılarak ayrılmış etiketleri, nesne maskesi içinde kalarak n adım geri büyütür.</summary>
        public static int[] EtiketBuyut(int[] L, byte[] m, int W, int H, int n)
        {
            var cur = L;
            for (int k = 0; k < n; k++)
            {
                var nx = (int[])cur.Clone();
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        int p = y * W + x;
                        if (cur[p] != 0 || m[p] == 0) continue;
                        int c = 0;
                        for (int dy = -1; dy <= 1 && c == 0; dy++)
                            for (int dx = -1; dx <= 1 && c == 0; dx++)
                            {
                                int xx = x + dx, yy = y + dy;
                                if ((dx != 0 || dy != 0) && xx >= 0 && yy >= 0 && xx < W && yy < H) c = cur[yy * W + xx];
                            }
                        if (c != 0) nx[p] = c;
                    }
                cur = nx;
            }
            return cur;
        }

        /// <summary>Her bölgenin alanı (piksel sayısı), sınır kutusu (en küçük/en büyük koordinat) ve ağırlık merkezi.</summary>
        public static List<Bolge> Bolgeler(int[] L, int W, int H, int sayi)
        {
            var r = Enumerable.Range(0, sayi).Select(i => new Bolge { Id = i + 1, X0 = W, Y0 = H, X1 = -1, Y1 = -1 }).ToArray();
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int l = L[y * W + x];
                    if (l == 0) continue;
                    var g = r[l - 1];
                    g.Alan++; g.Cx += x; g.Cy += y;
                    if (x < g.X0) g.X0 = x; if (x > g.X1) g.X1 = x; if (y < g.Y0) g.Y0 = y; if (y > g.Y1) g.Y1 = y;
                }
            foreach (var g in r) if (g.Alan > 0) { g.Cx /= g.Alan; g.Cy /= g.Alan; }
            return r.Where(g => g.Alan > 0).ToList();
        }

        /// <summary>Slayttaki gibi açık rastgele renkler: her kanal 10'un katı, 50–240 arası.</summary>
        public static Color[] EtiketRenkleri(int sayi, int tohum = 1)
        {
            long s = tohum;
            Func<int> rnd = () => (int)((s = s * 16807 % 2147483647) / 2147483647.0 * 20);
            return Enumerable.Range(0, sayi + 1).Select(_ => Color.FromArgb((5 + rnd()) * 10, (5 + rnd()) * 10, (5 + rnd()) * 10)).ToArray();
        }

        /// <summary>Etiket resmini renklendirir; renk null dönerse zemin rengi kullanılır.</summary>
        public static Resim EtiketBoya(int[] L, int W, int H, Func<int, Color?> renk, Color zemin)
        {
            var r = new Resim(W, H); int z = zemin.ToArgb();
            for (int p = 0; p < W * H; p++) { var c = L[p] != 0 ? renk(L[p]) : null; r.Piksel[p] = c.HasValue ? c.Value.ToArgb() : z; }
            return r;
        }

        public static Resim MaskeResmi(byte[] m, int W, int H, Color? on = null, Color? zemin = null)
        {
            var r = new Resim(W, H); int a = (on ?? Color.White).ToArgb(), b = (zemin ?? Color.Black).ToArgb();
            for (int p = 0; p < W * H; p++) r.Piksel[p] = m[p] != 0 ? a : b;
            return r;
        }

        /// <summary>Bir boyutlu değerleri (ör. alanlar) iki gruba ayıran en iyi eşik: Otsu (sınıflar arası varyans en büyük).</summary>
        public static double IkiyeAyir(IEnumerable<double> degerler)
        {
            var v = degerler.OrderBy(x => x).ToArray();
            if (v.Length < 2) return v.Length == 1 ? v[0] : 0;
            double enb = -1, t = (v[0] + v[v.Length - 1]) / 2;
            for (int k = 1; k < v.Length; k++)
            {
                double ma = v.Take(k).Average(), mb = v.Skip(k).Average();
                double sc = (double)k * (v.Length - k) * (ma - mb) * (ma - mb);
                if (sc > enb) { enb = sc; t = (v[k - 1] + v[k]) / 2; }
            }
            return t;
        }
    }
}
