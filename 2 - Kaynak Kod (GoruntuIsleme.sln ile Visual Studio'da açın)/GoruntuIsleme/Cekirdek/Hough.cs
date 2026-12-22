using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace GoruntuIsleme.Cekirdek
{
    public sealed class DogruAkumulator { public int[] Acc; public int NTheta, NRho, D; public double ThetaAdim; }
    public sealed class HDogru { public double Theta; public int Rho, Oy; }
    public sealed class DaireAkumulator { public ushort[] Acc; public int W, H; public int[] Yaricaplar; }
    public sealed class HDaire { public int A, B, R, Oy; public double Puan; }

    /// <summary>
    /// W11 – Hough dönüşümü. Doğru: x·cosθ + y·sinθ = ρ, her kenar pikseli tüm θ'lar için (θ, ρ) hücresine oy verir.
    /// Daire: (x − a)² + (y − b)² = r², her kenar pikseli olası merkezlere (a, b) her r için oy verir.
    /// </summary>
    public static class Hough
    {
        /// <summary>Kenar noktaları listesi (değer &gt; 0 = kenar).</summary>
        public static List<Point> KenarNoktalari(float[] kenar, int W, int H)
        {
            var p = new List<Point>();
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) if (kenar[y * W + x] > 0) p.Add(new Point(x, y));
            return p;
        }

        /// <summary>Doğru akümülatörü: θ ∈ [0, 180) (adım derece), ρ ∈ [−D, D] tamsayı, D = köşegen.</summary>
        public static DogruAkumulator Dogrular(IList<Point> noktalar, int W, int H, double adim = 1)
        {
            int D = (int)Math.Ceiling(Math.Sqrt(W * W + H * H)), nT = (int)Math.Round(180 / adim), nR = 2 * D + 1;
            var acc = new int[nT * nR]; var cs = new double[nT]; var sn = new double[nT];
            for (int t = 0; t < nT; t++) { double a = t * adim * Math.PI / 180; cs[t] = Math.Cos(a); sn[t] = Math.Sin(a); }
            foreach (var p in noktalar)
                for (int t = 0; t < nT; t++) acc[t * nR + (int)Math.Round(p.X * cs[t] + p.Y * sn[t]) + D]++;
            return new DogruAkumulator { Acc = acc, NTheta = nT, NRho = nR, D = D, ThetaAdim = adim };
        }

        /// <summary>
        /// Tepe noktaları: oy ≥ enAz ve (2·nθ+1)×(2·nρ+1) komşulukta en büyük olan hücreler, oy sırasıyla.
        /// θ ekseni 180°'de ρ işareti değişerek döner (θ = 0 ile θ = 180 aynı doğru, ρ ters).
        /// </summary>
        public static List<HDogru> DogruTepeleri(DogruAkumulator L, int enAz, int nbT, int nbR, int enFazla)
        {
            var o = new List<HDogru>(); int nT = L.NTheta, nR = L.NRho, D = L.D;
            for (int t = 0; t < nT; t++)
                for (int r = 0; r < nR; r++)
                {
                    int v = L.Acc[t * nR + r];
                    if (v < enAz) continue;
                    bool ok = true;
                    for (int dt = -nbT; dt <= nbT && ok; dt++)
                        for (int dr = -nbR; dr <= nbR; dr++)
                        {
                            if (dt == 0 && dr == 0) continue;
                            int tt = t + dt, rr = r + dr;
                            if (tt < 0) { tt += nT; rr = 2 * D - rr; } else if (tt >= nT) { tt -= nT; rr = 2 * D - rr; }
                            if (rr < 0 || rr >= nR) continue;
                            int u = L.Acc[tt * nR + rr];
                            // eşitlikte ilk hücre kazanır
                            if (u > v || (u == v && tt * nR + rr < t * nR + r)) { ok = false; break; }
                        }
                    if (ok) o.Add(new HDogru { Theta = t * L.ThetaAdim, Rho = r - D, Oy = v });
                }
            return o.OrderByDescending(x => x.Oy).Take(enFazla).ToList();
        }

        /// <summary>Doğrunun resim sınırlarıyla kesiştiği iki uç (çizim için); yoksa null.</summary>
        public static PointF[] Uclar(double theta, double rho, int W, int H)
        {
            double a = theta * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a); var p = new List<PointF>();
            Action<double, double> ekle = (x, y) => { if (x >= -0.5 && x <= W - 0.5 && y >= -0.5 && y <= H - 0.5) p.Add(new PointF((float)x, (float)y)); };
            if (Math.Abs(s) > 1e-9) { ekle(0, rho / s); ekle(W - 1, (rho - (W - 1) * c) / s); }
            if (Math.Abs(c) > 1e-9) { ekle(rho / c, 0); ekle((rho - (H - 1) * s) / c, H - 1); }
            if (p.Count < 2) return null;
            PointF[] en = { p[0], p[1] }; double bd = -1;
            for (int i = 0; i < p.Count; i++)
                for (int j = i + 1; j < p.Count; j++)
                {
                    double d = Math.Sqrt((p[i].X - p[j].X) * (p[i].X - p[j].X) + (p[i].Y - p[j].Y) * (p[i].Y - p[j].Y));
                    if (d > bd) { bd = d; en = new[] { p[i], p[j] }; }
                }
            return en;
        }

        /// <summary>Akümülatörü ısı haritası olarak çizer (log ölçek): siyah → mor → turuncu → sarı.</summary>
        public static Resim IsiHaritasi(IList<int> acc, int W, int H, int baslangic = 0)
        {
            int max = 0; for (int i = 0; i < W * H; i++) max = Math.Max(max, acc[baslangic + i]);
            var o = new Resim(W, H); double lm = Math.Log(1 + max);
            for (int p = 0; p < W * H; p++)
            {
                double t = max > 0 ? Math.Log(1 + acc[baslangic + p]) / lm : 0;
                o.Piksel[p] = unchecked((int)0xFF000000) | (Resim.Sinirla(255 * Math.Min(1, t * 1.6)) << 16) | (Resim.Sinirla(255 * Math.Pow(Math.Max(0, t * 1.6 - 0.6), 0.9)) << 8)
                              | Resim.Sinirla(255 * (t < 0.5 ? t * 1.4 : Math.Max(0, 1.4 - t * 1.6)));
            }
            return o;
        }

        /// <summary>Akümülatörü θ yatay, ρ dikey olacak şekilde (nθ × nρ) çizer.</summary>
        public static Resim DogruGorunumu(DogruAkumulator L)
        {
            var a = new int[L.NTheta * L.NRho];
            for (int t = 0; t < L.NTheta; t++) for (int r = 0; r < L.NRho; r++) a[r * L.NTheta + t] = L.Acc[t * L.NRho + r];
            return IsiHaritasi(a, L.NTheta, L.NRho);
        }

        /// <summary>
        /// Daire akümülatörü A[r][b][a].
        /// tam = true (slayttaki yöntem): her kenar pikseli, her r için çevresindeki tüm merkez adaylarına oy verir.
        /// tam = false (gradyan): merkez kenara dik doğrultudadır; yalnız gradyan yönünde ±r uzaklıktaki iki aday oylanır.
        /// </summary>
        public static DaireAkumulator Daireler(IList<Point> noktalar, int W, int H, int[] yaricaplar, bool tam, float[] gx = null, float[] gy = null)
        {
            var acc = new ushort[yaricaplar.Length * W * H];
            const int nA = 360; var cs = new double[nA]; var sn = new double[nA];
            for (int k = 0; k < nA; k++) { cs[k] = Math.Cos(k * 2 * Math.PI / nA); sn[k] = Math.Sin(k * 2 * Math.PI / nA); }
            var gorulen = new int[W * H];
            for (int ri = 0; ri < yaricaplar.Length; ri++)
            {
                int r = yaricaplar[ri], taban = ri * W * H;
                // aynı (a, b) hücresine bir piksel bir r için yalnız bir oy verir
                int adim = tam ? Math.Min(nA, Math.Max(16, (int)Math.Ceiling(2 * Math.PI * r))) : 0;
                for (int i = 0; i < gorulen.Length; i++) gorulen[i] = -1;
                for (int k = 0; k < noktalar.Count; k++)
                {
                    int x = noktalar[k].X, y = noktalar[k].Y, id = k;
                    Action<int, int> oy = (a, b) =>
                    {
                        if (a < 0 || b < 0 || a >= W || b >= H) return;
                        int p = b * W + a;
                        if (gorulen[p] == id) return;
                        gorulen[p] = id; if (acc[taban + p] < ushort.MaxValue) acc[taban + p]++;
                    };
                    if (tam)
                        for (int s = 0; s < adim; s++) { int q = s * nA / adim; oy((int)Math.Round(x - r * cs[q]), (int)Math.Round(y - r * sn[q])); }
                    else
                    {
                        int i = y * W + x; double m = Math.Sqrt(gx[i] * gx[i] + gy[i] * gy[i]);
                        if (m == 0) continue;
                        double ux = gx[i] / m, uy = gy[i] / m;
                        oy((int)Math.Round(x + r * ux), (int)Math.Round(y + r * uy));
                        oy((int)Math.Round(x - r * ux), (int)Math.Round(y - r * uy));
                    }
                }
            }
            return new DaireAkumulator { Acc = acc, W = W, H = H, Yaricaplar = yaricaplar };
        }

        /// <summary>
        /// Daire tepe noktaları. Puan = oy / çevre (2πr): tam dairede ≈ 1. Puanı eşiği geçen en yüksek aday seçilir,
        /// merkezi enAzUzaklik'tan yakın diğer adaylar bastırılır (açgözlü seçim).
        /// </summary>
        public static List<HDaire> DaireTepeleri(DaireAkumulator C, double enAzPuan, double enAzUzaklik, int enFazla, double yayilim = 1)
        {
            int W = C.W, H = C.H; var aday = new List<HDaire>(); var S = new float[W * H];
            for (int ri = 0; ri < C.Yaricaplar.Length; ri++)
            {
                int r = C.Yaricaplar[ri], taban = ri * W * H; double cevre = 2 * Math.PI * r, minV = Math.Max(4, enAzPuan * cevre);
                // yuvarlama yüzünden merkez oyları 3×3 hücreye dağılır: her hücrenin değeri 3×3 toplamı olarak alınır
                Array.Clear(S, 0, S.Length);
                for (int b = 1; b < H - 1; b++)
                    for (int a = 1; a < W - 1; a++)
                    {
                        int s = 0;
                        for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) s += C.Acc[taban + (b + dy) * W + a + dx];
                        S[b * W + a] = (float)(s / yayilim);
                    }
                for (int b = 2; b < H - 2; b++)
                    for (int a = 2; a < W - 2; a++)
                    {
                        float v = S[b * W + a];
                        if (v < minV) continue;
                        bool ok = true;
                        for (int dy = -1; dy <= 1 && ok; dy++) for (int dx = -1; dx <= 1; dx++) if ((dx != 0 || dy != 0) && S[(b + dy) * W + a + dx] > v) { ok = false; break; }
                        if (ok) aday.Add(new HDaire { A = a, B = b, R = r, Oy = (int)Math.Round(v), Puan = v / cevre });
                    }
            }
            var o = new List<HDaire>();
            foreach (var c in aday.OrderByDescending(x => x.Puan).ThenByDescending(x => x.Oy))
            {
                if (o.Any(d => Math.Sqrt((d.A - c.A) * (d.A - c.A) + (d.B - c.B) * (d.B - c.B)) < enAzUzaklik)) continue;
                o.Add(c);
                if (o.Count >= enFazla) break;
            }
            return o;
        }
    }
}
