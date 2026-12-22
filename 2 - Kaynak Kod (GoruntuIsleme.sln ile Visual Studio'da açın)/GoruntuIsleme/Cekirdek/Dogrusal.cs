using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace GoruntuIsleme.Cekirdek
{
    /// <summary>W4 – Doğrusal cebir: matris tersi (Gauss–Jordan), LU ayrıştırma, adım adım kesirli çözüm. m[satır, sütun].</summary>
    public static class Dogrusal
    {
        public static double[,] Birim(int n) { var m = new double[n, n]; for (int i = 0; i < n; i++) m[i, i] = 1; return m; }

        public static double[,] Carp(double[,] a, double[,] b)
        {
            int n = a.GetLength(0), k = a.GetLength(1), p = b.GetLength(1);
            var c = new double[n, p];
            for (int i = 0; i < n; i++) for (int j = 0; j < p; j++) { double s = 0; for (int t = 0; t < k; t++) s += a[i, t] * b[t, j]; c[i, j] = s; }
            return c;
        }

        public static double[] VektorCarp(double[,] a, double[] v)
        {
            int n = a.GetLength(0);
            var r = new double[n];
            for (int i = 0; i < n; i++) for (int j = 0; j < v.Length; j++) r[i] += a[i, j] * v[j];
            return r;
        }

        /// <summary>max |A·B − I|: tersin ne kadar doğru olduğunun ölçüsü.</summary>
        public static double TersHatasi(double[,] a, double[,] ters)
        {
            var p = Carp(a, ters);
            double e = 0;
            for (int i = 0; i < p.GetLength(0); i++) for (int j = 0; j < p.GetLength(1); j++) e = Math.Max(e, Math.Abs(p[i, j] - (i == j ? 1 : 0)));
            return e;
        }

        /// <summary>Slayttaki C# kodunun birebir karşılığı (s.26–27): pivot yok, köşegen 0 ise 0,0001 alınır.</summary>
        public static double[,] GaussJordanSlayt(double[,] giris, out int sifirSayisi)
        {
            int n = giris.GetLength(0);
            var A = (double[,])giris.Clone();
            var I = Birim(n);
            sifirSayisi = 0;
            for (int i = 0; i < n; i++)
            {
                double d = A[i, i];
                if (d == 0) { d = 0.0001; sifirSayisi++; }
                for (int j = 0; j < n; j++) { A[i, j] /= d; I[i, j] /= d; }
                for (int x = 0; x < n; x++)
                {
                    if (x == i) continue;
                    double k = A[x, i];
                    for (int j = 0; j < n; j++) { A[x, j] -= A[i, j] * k; I[x, j] -= I[i, j] * k; }
                }
            }
            return I;
        }

        static void SatirDegistir(double[,] m, int a, int b)
        {
            for (int j = 0; j < m.GetLength(1); j++) { double t = m[a, j]; m[a, j] = m[b, j]; m[b, j] = t; }
        }

        /// <summary>Kısmi pivotlamalı Gauss–Jordan: her sütunda mutlak değeri en büyük eleman pivot yapılır.</summary>
        public static double[,] GaussJordanPivot(double[,] giris, out int degisim)
        {
            int n = giris.GetLength(0);
            var A = (double[,])giris.Clone();
            var I = Birim(n);
            degisim = 0;
            for (int i = 0; i < n; i++)
            {
                int p = i;
                for (int r = i + 1; r < n; r++) if (Math.Abs(A[r, i]) > Math.Abs(A[p, i])) p = r;
                if (Math.Abs(A[p, i]) < 1e-14) throw new InvalidOperationException("Matris tekil (tersi yok)");
                if (p != i) { SatirDegistir(A, i, p); SatirDegistir(I, i, p); degisim++; }
                double d = A[i, i];
                for (int j = 0; j < n; j++) { A[i, j] /= d; I[i, j] /= d; }
                for (int x = 0; x < n; x++)
                {
                    if (x == i) continue;
                    double k = A[x, i];
                    if (k == 0) continue;
                    for (int j = 0; j < n; j++) { A[x, j] -= A[i, j] * k; I[x, j] -= I[i, j] * k; }
                }
            }
            return I;
        }

        /// <summary>PA = LU ayrıştırması (kısmi pivotlu Doolittle). Kütüphanelerin (LAPACK getrf) kullandığı yöntem.</summary>
        public static double[,] LU(double[,] giris, out int[] perm)
        {
            int n = giris.GetLength(0);
            var LU = (double[,])giris.Clone();
            perm = Enumerable.Range(0, n).ToArray();
            for (int k = 0; k < n; k++)
            {
                int p = k;
                for (int r = k + 1; r < n; r++) if (Math.Abs(LU[r, k]) > Math.Abs(LU[p, k])) p = r;
                if (Math.Abs(LU[p, k]) < 1e-14) throw new InvalidOperationException("Matris tekil (tersi yok)");
                if (p != k) { SatirDegistir(LU, k, p); int t = perm[k]; perm[k] = perm[p]; perm[p] = t; }
                for (int r = k + 1; r < n; r++)
                {
                    LU[r, k] /= LU[k, k];
                    for (int c = k + 1; c < n; c++) LU[r, c] -= LU[r, k] * LU[k, c];
                }
            }
            return LU;
        }

        /// <summary>LU ile A·x = b: ileri (L·y = Pb) ve geri (U·x = y) yerine koyma. Ters matris hiç hesaplanmaz.</summary>
        public static double[] LUCoz(double[,] LU, int[] perm, double[] b)
        {
            int n = perm.Length;
            var y = perm.Select(p => b[p]).ToArray();
            for (int i = 0; i < n; i++) for (int k = 0; k < i; k++) y[i] -= LU[i, k] * y[k];
            for (int i = n - 1; i >= 0; i--)
            {
                for (int k = i + 1; k < n; k++) y[i] -= LU[i, k] * y[k];
                y[i] /= LU[i, i];
            }
            return y;
        }

        /// <summary>3×3 matris tersi (ek matris / determinant), satır sıralı 9 eleman.</summary>
        public static double[] Ters3(double[] m)
        {
            double a = m[0], b = m[1], c = m[2], d = m[3], e = m[4], f = m[5], g = m[6], h = m[7], i = m[8];
            double A = e * i - f * h, B = -(d * i - f * g), C = d * h - e * g;
            double det = a * A + b * B + c * C;
            if (Math.Abs(det) < 1e-14) throw new InvalidOperationException("Matris tekil");
            return new[] { A / det, -(b * i - c * h) / det, (b * f - c * e) / det, B / det, (a * i - c * g) / det, -(a * f - c * d) / det, C / det, -(a * h - b * g) / det, (a * e - b * d) / det };
        }

        public static double[] Carp3(double[] p, double[] q)
        {
            var r = new double[9];
            for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) r[i * 3 + j] = p[i * 3] * q[j] + p[i * 3 + 1] * q[3 + j] + p[i * 3 + 2] * q[6 + j];
            return r;
        }

        // ── Kesirli aritmetik (Gauss–Jordan adımlarını slayttaki gibi kesirle göstermek için) ──

        public struct Kesir
        {
            public readonly long Pay, Payda;
            public Kesir(long pay, long payda = 1)
            {
                if (payda == 0) throw new DivideByZeroException("Sıfıra bölme");
                if (payda < 0) { pay = -pay; payda = -payda; }
                long g = Ebob(Math.Abs(pay), payda); if (g == 0) g = 1;
                Pay = pay / g; Payda = payda / g;
            }
            static long Ebob(long a, long b) { while (b != 0) { long t = a % b; a = b; b = t; } return a; }
            public static Kesir operator +(Kesir a, Kesir b) { return new Kesir(a.Pay * b.Payda + b.Pay * a.Payda, a.Payda * b.Payda); }
            public static Kesir operator *(Kesir a, Kesir b) { return new Kesir(a.Pay * b.Pay, a.Payda * b.Payda); }
            public static Kesir operator /(Kesir a, Kesir b) { return new Kesir(a.Pay * b.Payda, a.Payda * b.Pay); }
            public static Kesir operator -(Kesir a) { return new Kesir(-a.Pay, a.Payda); }
            public bool Sifir { get { return Pay == 0; } }
            public bool Bir { get { return Pay == 1 && Payda == 1; } }
            public override string ToString() { return (Payda == 1 ? Pay.ToString() : Pay + "/" + Payda).Replace("-", "−"); }
        }

        public sealed class GJAdim
        {
            public string Islem;
            public Kesir[][] Sol, Sag;
            public bool Jordan;
            public int Satir;
        }

        /// <summary>
        /// Slayttaki gösterimle Gauss–Jordan: [sol | A] yan yana, A birim matris olana kadar satır işlemleri ikisine
        /// birden uygulanır. sol = C ise sonuç çözümdür, sol = I ise A⁻¹. Önce köşegenin altı (Gauss), sonra üstü (Jordan).
        /// </summary>
        public static List<GJAdim> GaussJordanAdimlari(int[,] Ag, int[,] solg)
        {
            int n = Ag.GetLength(0), ls = solg.GetLength(1);
            var A = new Kesir[n][]; var L = new Kesir[n][];
            for (int i = 0; i < n; i++)
            {
                A[i] = new Kesir[n]; L[i] = new Kesir[ls];
                for (int j = 0; j < n; j++) A[i][j] = new Kesir(Ag[i, j]);
                for (int j = 0; j < ls; j++) L[i][j] = new Kesir(solg[i, j]);
            }
            var adimlar = new List<GJAdim>();
            Action<string, bool, int> kaydet = (op, jordan, satir) => adimlar.Add(new GJAdim
            {
                Islem = op, Jordan = jordan, Satir = satir,
                Sol = L.Select(r => (Kesir[])r.Clone()).ToArray(), Sag = A.Select(r => (Kesir[])r.Clone()).ToArray(),
            });
            Func<Kesir, string> katsayi = k => k.Bir ? "" : (k.Pay == -1 && k.Payda == 1) ? "−" : k.ToString();
            for (int i = 0; i < n; i++)
            {
                if (A[i][i].Sifir)
                {
                    int p = -1;
                    for (int k = i + 1; k < n; k++) if (!A[k][i].Sifir) { p = k; break; }
                    if (p < 0) throw new InvalidOperationException("Matris tekil (tersi yok)");
                    var t = A[i]; A[i] = A[p]; A[p] = t; t = L[i]; L[i] = L[p]; L[p] = t;
                    kaydet("R" + (i + 1) + " ↔ R" + (p + 1) + "  (köşegen 0 olduğu için satır değiştirildi)", false, i);
                }
                var d = A[i][i];
                if (!d.Bir)
                {
                    A[i] = A[i].Select(v => v / d).ToArray(); L[i] = L[i].Select(v => v / d).ToArray();
                    kaydet("R" + (i + 1) + " = R" + (i + 1) + " / " + d + "   (a" + (i + 1) + (i + 1) + " = 1 yapılır)", false, i);
                }
                for (int r = i + 1; r < n; r++)
                {
                    var k = -A[r][i];
                    if (k.Sifir) continue;
                    for (int j = 0; j < n; j++) A[r][j] = A[r][j] + k * A[i][j];
                    for (int j = 0; j < ls; j++) L[r][j] = L[r][j] + k * L[i][j];
                    kaydet("R" + (r + 1) + " = " + katsayi(k) + "R" + (i + 1) + " + R" + (r + 1) + "   (a" + (r + 1) + (i + 1) + " = 0 yapılır)", false, r);
                }
            }
            for (int i = n - 1; i >= 0; i--)
                for (int r = i - 1; r >= 0; r--)
                {
                    var k = -A[r][i];
                    if (k.Sifir) continue;
                    for (int j = 0; j < n; j++) A[r][j] = A[r][j] + k * A[i][j];
                    for (int j = 0; j < ls; j++) L[r][j] = L[r][j] + k * L[i][j];
                    kaydet("R" + (r + 1) + " = " + katsayi(k) + "R" + (i + 1) + " + R" + (r + 1) + "   (a" + (r + 1) + (i + 1) + " = 0 yapılır)", true, r);
                }
            return adimlar;
        }
    }

    /// <summary>
    /// W4 – Perspektif düzeltme (homografi).
    ///   [X·z]   [a00 a01 a02] [x]
    ///   [Y·z] = [a10 a11 a12] [y]      z = a20·x + a21·y + 1
    ///   [ z ]   [a20 a21  1 ] [1]
    /// 4 kaynak (x, y) ve 4 hedef (X, Y) noktasından 8 bilinmeyen için 8×8 [B]·[A] = [C] sistemi kurulur.
    /// </summary>
    public static class Perspektif
    {
        public enum Cozucu { Slayt, Pivot, LU }

        public sealed class Sonuc
        {
            public double[] H;         // 3×3, satır sıralı, H[8] = 1
            public double[,] B;
            public double[] C;
            public int SifirSayisi;
        }

        /// <summary>Slayttaki 8×8 B matrisi ve C vektörü (s.12).</summary>
        public static void Sistem(IList<PointF> k, IList<PointF> h, out double[,] B, out double[] C)
        {
            B = new double[8, 8]; C = new double[8];
            for (int i = 0; i < 4; i++)
            {
                double x = k[i].X, y = k[i].Y, X = h[i].X, Y = h[i].Y;
                var r1 = new[] { x, y, 1, 0, 0, 0, -x * X, -y * X };
                var r2 = new[] { 0, 0, 0, x, y, 1, -x * Y, -y * Y };
                for (int j = 0; j < 8; j++) { B[2 * i, j] = r1[j]; B[2 * i + 1, j] = r2[j]; }
                C[2 * i] = X; C[2 * i + 1] = Y;
            }
        }

        /// <summary>4 nokta çiftinden homografi. Slayttaki gibi A = B⁻¹·C, ya da LU ile doğrudan çözüm.</summary>
        public static Sonuc Homografi(IList<PointF> kaynak, IList<PointF> hedef, Cozucu cozucu = Cozucu.Pivot)
        {
            var s = new Sonuc();
            double[,] B; double[] C;
            Sistem(kaynak, hedef, out B, out C);
            s.B = B; s.C = C;
            double[] a;
            if (cozucu == Cozucu.LU) { int[] perm; var lu = Dogrusal.LU(B, out perm); a = Dogrusal.LUCoz(lu, perm, C); }
            else
            {
                int z = 0, d;
                var ters = cozucu == Cozucu.Slayt ? Dogrusal.GaussJordanSlayt(B, out z) : Dogrusal.GaussJordanPivot(B, out d);
                s.SifirSayisi = z;
                a = Dogrusal.VektorCarp(ters, C);
            }
            s.H = a.Concat(new[] { 1.0 }).ToArray();
            return s;
        }

        public static PointF Uygula(double[] H, double x, double y)
        {
            double z = H[6] * x + H[7] * y + H[8];
            return new PointF((float)((H[0] * x + H[1] * y + H[2]) / z), (float)((H[3] * x + H[4] * y + H[5]) / z));
        }

        /// <summary>Kontrol: dönüşen kaynak noktalarının hedeflere ortalama uzaklığı (piksel).</summary>
        public static double Hata(double[] H, IList<PointF> k, IList<PointF> h)
        {
            double s = 0;
            for (int i = 0; i < k.Count; i++) { var p = Uygula(H, k[i].X, k[i].Y); s += Math.Sqrt((p.X - h[i].X) * (p.X - h[i].X) + (p.Y - h[i].Y) * (p.Y - h[i].Y)); }
            return s / k.Count;
        }

        /// <summary>Slayttaki PerspektifDuzelt (s.44): her GİRİŞ pikseli dönüştürülür, (int) ile kesilip çıkışa yazılır. Yazılmayanlar alfa 0.</summary>
        public static Resim Ileri(Resim src, double[] H, int w, int h)
        {
            var c = new Resim(w, h);
            for (int i = 0; i < c.Piksel.Length; i++) c.Piksel[i] = 0;
            for (int y = 0; y < src.Yukseklik; y++)
                for (int x = 0; x < src.Genislik; x++)
                {
                    double z = H[6] * x + H[7] * y + 1;
                    double X = (H[0] * x + H[1] * y + H[2]) / z, Y = (H[3] * x + H[4] * y + H[5]) / z;
                    if (X > 0 && X < w && Y > 0 && Y < h) c.Piksel[(int)Y * w + (int)X] = src.Piksel[y * src.Genislik + x] | unchecked((int)0xFF000000);
                }
            return c;
        }

        /// <summary>Ters eşleme: her ÇIKIŞ pikseli için kaynak = H⁻¹·(X, Y, 1). Boşluk oluşmaz. interpolasyon: dört komşunun alan ağırlıklı ortalaması.</summary>
        public static Resim Ters(Resim src, double[] H, int w, int h, bool interpolasyon = true)
        {
            var M = Dogrusal.Ters3(H);
            var c = new Resim(w, h);
            for (int i = 0; i < c.Piksel.Length; i++) c.Piksel[i] = 0;
            int W = src.Genislik, Hh = src.Yukseklik;
            for (int Y = 0; Y < h; Y++)
                for (int X = 0; X < w; X++)
                {
                    double z = M[6] * X + M[7] * Y + M[8];
                    double x = (M[0] * X + M[1] * Y + M[2]) / z, y = (M[3] * X + M[4] * Y + M[5]) / z;
                    if (!(x >= 0 && y >= 0 && x <= W - 1 && y <= Hh - 1)) continue;
                    if (!interpolasyon) { c.Piksel[Y * w + X] = src.Piksel[(int)Math.Round(y) * W + (int)Math.Round(x)] | unchecked((int)0xFF000000); continue; }
                    int x0 = (int)Math.Floor(x), y0 = (int)Math.Floor(y), x1 = Math.Min(W - 1, x0 + 1), y1 = Math.Min(Hh - 1, y0 + 1);
                    double ax = x - x0, ay = y - y0;
                    Func<Func<int, int, int>, int> karis = kanal => (int)Math.Round((kanal(x0, y0) * (1 - ax) + kanal(x1, y0) * ax) * (1 - ay) + (kanal(x0, y1) * (1 - ax) + kanal(x1, y1) * ax) * ay);
                    c.SetPixel(X, Y, karis(src.R), karis(src.G), karis(src.B));
                }
            return c;
        }

        /// <summary>Çıkışta, kaynak resmin dönüşmüş alanı içinde kalıp hiç yazılmamış pikseller (alias boşlukları).</summary>
        public static bool[] BoslukMaskesi(Resim r, int srcW, int srcH, double[] H)
        {
            var M = Dogrusal.Ters3(H);
            var m = new bool[r.Piksel.Length];
            for (int Y = 0; Y < r.Yukseklik; Y++)
                for (int X = 0; X < r.Genislik; X++)
                {
                    if ((r.Piksel[Y * r.Genislik + X] >> 24) != 0) continue;
                    double z = M[6] * X + M[7] * Y + M[8];
                    double x = (M[0] * X + M[1] * Y + M[2]) / z, y = (M[3] * X + M[4] * Y + M[5]) / z;
                    if (z > 0 && x >= 0 && y >= 0 && x < srcW - 1 && y < srcH - 1) m[Y * r.Genislik + X] = true;
                }
            return m;
        }

        /// <summary>
        /// Ödevdeki alias düzeltmesi: boşluk pikseline 3×3 komşuluktaki DOLU piksellerin ortalaması atanır.
        /// Komşularının hepsi boş olan pikseller bir sonraki geçişte dolar; gecis kadar tekrarlanır.
        /// </summary>
        public static Resim Doldur3x3(Resim r, bool[] maske, int gecis, out int dolan, out int kalan)
        {
            var cur = r.Kopya();
            var m = (bool[])maske.Clone();
            int W = r.Genislik, Hh = r.Yukseklik;
            dolan = 0;
            for (int p = 0; p < gecis; p++)
            {
                var sonraki = cur.Kopya();
                var biten = new List<int>();
                for (int q = 0; q < m.Length; q++)
                {
                    if (!m[q]) continue;
                    int x = q % W, y = q / W, rs = 0, gs = 0, bs = 0, n = 0;
                    for (int dy = -1; dy <= 1; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int xx = x + dx, yy = y + dy;
                            if (xx < 0 || yy < 0 || xx >= W || yy >= Hh) continue;
                            int v = cur.Piksel[yy * W + xx];
                            if ((v >> 24) != 0) { rs += (v >> 16) & 255; gs += (v >> 8) & 255; bs += v & 255; n++; }
                        }
                    if (n == 0) continue;
                    sonraki.SetPixel(x, y, rs / n, gs / n, bs / n);
                    biten.Add(q);
                }
                foreach (int q in biten) m[q] = false;
                dolan += biten.Count;
                cur = sonraki;
                if (biten.Count == 0) break;
            }
            kalan = m.Count(v => v);
            return cur;
        }
    }
}
