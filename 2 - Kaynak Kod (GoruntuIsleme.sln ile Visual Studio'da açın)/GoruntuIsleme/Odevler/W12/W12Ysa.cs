using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using GoruntuIsleme.Arayuz;
using GoruntuIsleme.Cekirdek;

namespace GoruntuIsleme.Odevler.W12
{
    /// <summary>
    /// W12 – XOR için 2-2-1 ileri beslemeli ağ, sigmoid aktivasyon, momentumlu geri yayılım (slayt s.43–58).
    /// Ağırlık adları slayttaki gibi: A{kaynak}{hedef}. Kaynaklar: 1, 2 = girişler, 3 = eşik 1 (Ç3 = 1),
    /// 4, 5 = ara katman çıkışları, 6 = eşik 2 (Ç6 = 1). Hedefler: 1 = NET1, 2 = NET2 (ara); çıktı için A41, A51, A61.
    /// Ağırlık dizisinin sırası: A11, A12, A21, A22, A31, A32, A41, A51, A61.
    /// </summary>
    public static class Ysa
    {
        public static readonly string[] Ad = { "A11", "A12", "A21", "A22", "A31", "A32", "A41", "A51", "A61" };
        public const int A11 = 0, A12 = 1, A21 = 2, A22 = 3, A31 = 4, A32 = 5, A41 = 6, A51 = 7, A61 = 8;
        public static readonly double[] Slayt = { 0.129952, 0.570345, -0.923123, -0.328932, 0.341232, -0.115223, 0.164732, 0.752621, -0.993423 };
        public static readonly int[][] XOR = { new[] { 0, 0, 0 }, new[] { 0, 1, 1 }, new[] { 1, 0, 1 }, new[] { 1, 1, 0 } };

        public static double Sigmoid(double x) { return 1 / (1 + Math.Exp(-x)); }

        /// <summary>Tekrarlanabilir rastgele ağırlıklar (±aralik).</summary>
        public static double[] Rastgele(int tohum, double aralik)
        {
            long s = Math.Abs(tohum) % 2147483646 + 1; var w = new double[9];
            for (int k = 0; k < 9; k++) { s = s * 16807 % 2147483647; w[k] = (s / 2147483647.0 * 2 - 1) * aralik; }
            return w;
        }

        public sealed class Ileri { public double Net1, Net2, C4, C5, Net3, C7; }

        /// <summary>İleri hesaplama: NET1 = Ç1·A11 + Ç2·A21 + Ç3·A31, Ç4 = F(NET1) … Ç7 = F(NET3).</summary>
        public static Ileri Hesapla(double[] w, double x1, double x2)
        {
            var f = new Ileri { Net1 = x1 * w[A11] + x2 * w[A21] + w[A31], Net2 = x1 * w[A12] + x2 * w[A22] + w[A32] };
            f.C4 = Sigmoid(f.Net1); f.C5 = Sigmoid(f.Net2);
            f.Net3 = f.C4 * w[A41] + f.C5 * w[A51] + w[A61]; f.C7 = Sigmoid(f.Net3);
            return f;
        }

        public sealed class Adim { public int X1, X2, T; public Ileri F; public double E, Dm, Da4, Da5; public double[] Onceki, Delta, Sonraki; }

        /// <summary>
        /// Bir örnek için geri yayılım:
        ///  Em = B − Ç7,  δm = Ç7(1 − Ç7)·Em
        ///  ΔAj1(t) = λ·δm·Çj + α·ΔAj1(t−1)   (j = 4, 5, 6)
        ///  δa_k = Çk(1 − Çk)·δm·Ak1(t−1)       (k = 4, 5: eski çıkış ağırlıklarıyla)
        ///  ΔAik(t) = λ·δa_k·Çi + α·ΔAik(t−1)   (i = 1, 2, 3)
        /// </summary>
        public static Adim Ogret(double[] w, double[] onceki, int x1, int x2, int t, double lr, double mom)
        {
            var f = Hesapla(w, x1, x2); double E = t - f.C7, dm = f.C7 * (1 - f.C7) * E;
            double da4 = f.C4 * (1 - f.C4) * dm * w[A41], da5 = f.C5 * (1 - f.C5) * dm * w[A51];
            double[] kaynak = { x1, x1, x2, x2, 1, 1, f.C4, f.C5, 1 }, delta = { da4, da5, da4, da5, da4, da5, dm, dm, dm };
            var dW = new double[9]; var yeni = new double[9];
            for (int k = 0; k < 9; k++) { dW[k] = lr * delta[k] * kaynak[k] + mom * onceki[k]; yeni[k] = w[k] + dW[k]; }
            return new Adim { X1 = x1, X2 = x2, T = t, F = f, E = E, Dm = dm, Da4 = da4, Da5 = da5, Onceki = w, Delta = dW, Sonraki = yeni };
        }

        /// <summary>Dört örnek üzerinde ortalama karesel hata.</summary>
        public static double Mse(double[] w) { return XOR.Average(d => Math.Pow(d[2] - Hesapla(w, d[0], d[1]).C7, 2)); }
        public static bool Cozuldu(double[] w) { return XOR.All(d => Math.Abs(d[2] - Hesapla(w, d[0], d[1]).C7) < 0.5); }

        /// <summary>MSE &lt; hedef olunca durur; dönüş: hedefe ulaşılan epok (ulaşılamazsa −1).</summary>
        public static int HedefeKadar(double[] w0, double lr, double mom, int enCok, double hedef)
        {
            var w = (double[])w0.Clone(); var p = new double[9];
            for (int e = 1; e <= enCok; e++)
            {
                foreach (var d in XOR) { var a = Ogret(w, p, d[0], d[1], d[2], lr, mom); w = a.Sonraki; p = a.Delta; }
                if (Mse(w) < hedef) return e;
            }
            return -1;
        }
    }

    /// <summary>W12 Ödev 1: XOR problemini YSA ile çözme, adım adım ileri ve geri hesaplama.</summary>
    public sealed class XorYsa : Odev
    {
        Secim baslangic, sira, gosterilen; Sayi tohum; Kaydirici aralik, lr, mom, epok;
        double[] w, onceki; int k, epokSayisi; List<double> hata; Ysa.Adim son;
        string sonBaslangic; List<string> tarama;

        public override bool GirisGerekli { get { return false; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            baslangic = p.Secim("Başlangıç ağırlıkları", "Slayttaki", "Rastgele");
            tohum = p.Sayi("Rastgele tohum (seed)", 1, 99999, 1);
            aralik = p.Kaydirici("Ağırlık aralığı ±", 1, 30, 10, 10);
            lr = p.Kaydirici("Öğrenme katsayısı λ", 1, 40, 10, 20);
            mom = p.Kaydirici("Momentum katsayısı α", 0, 99, 80, 100);
            sira = p.Secim("Örnek sırası", "Sıralı", "Karışık");
            epok = p.Kaydirici("Eğitilecek epok", 1, 200, 20, 1);
            p.Not("Eğitilecek epok × 100.");
            p.Dugmeler(Tuple.Create<string, Action>("Sıfırla", Sifirla), Tuple.Create<string, Action>("1 örnek (adım)", BirOrnek));
            p.Dugmeler(Tuple.Create<string, Action>("1 epok", () => Egit(1)), Tuple.Create<string, Action>("Epokları eğit", () => Egit(epok.Deger * 100)));
            gosterilen = p.Secim("Diyagramda gösterilen giriş", "0, 0", "0, 1", "1, 0", "1, 1");
            p.Dugme("λ ve α karşılaştırmasını çalıştır", Tara);
            Sifirla();
        }

        string BaslangicAnahtari() { return baslangic.Indeks + "|" + tohum.Tam + "|" + aralik.Deger; }

        void Sifirla()
        {
            sonBaslangic = BaslangicAnahtari();
            w = baslangic.Indeks == 0 ? (double[])Ysa.Slayt.Clone() : Ysa.Rastgele(tohum.Tam, aralik.Ondalik);
            onceki = new double[9]; k = 0; epokSayisi = 0; hata = new List<double> { Ysa.Mse(w) }; son = null;
        }

        void BirOrnek()
        {
            var d = Ysa.XOR[k]; son = Ysa.Ogret(w, onceki, d[0], d[1], d[2], lr.Ondalik, mom.Ondalik);
            w = son.Sonraki; onceki = son.Delta; k = (k + 1) % 4;
            if (k == 0) { epokSayisi++; hata.Add(Ysa.Mse(w)); }
        }

        /// <summary>n epok eğitim (her epokta 4 örnek); hata her epok sonunda kaydedilir.</summary>
        void Egit(int n)
        {
            long s = tohum.Tam + epokSayisi + 1;
            for (int e = 0; e < n; e++)
            {
                var idx = new[] { 0, 1, 2, 3 };
                if (sira.Indeks == 1)
                    for (int i = 3; i > 0; i--) { s = s * 16807 % 2147483647; int j = (int)(s % (i + 1)); int t = idx[i]; idx[i] = idx[j]; idx[j] = t; }
                foreach (int i in idx) { var d = Ysa.XOR[i]; var a = Ysa.Ogret(w, onceki, d[0], d[1], d[2], lr.Ondalik, mom.Ondalik); w = a.Sonraki; onceki = a.Delta; }
                epokSayisi++; hata.Add(Ysa.Mse(w));
            }
            k = 0;
        }

        void Tara()
        {
            tarama = new List<string> { "λ ve α karşılaştırması: 20 rastgele başlangıç (±1), en fazla 20 000 epok, hedef MSE < 0,01", "   λ     α    Başarılı   Ortanca epok" };
            foreach (double l in new[] { 0.2, 0.5, 0.9 })
                foreach (double m in new[] { 0, 0.5, 0.8, 0.95 })
                {
                    var ep = Enumerable.Range(1, 20).Select(s => Ysa.HedefeKadar(Ysa.Rastgele(s * 7919, 1), l, m, 20000, 0.01)).Where(e => e > 0).OrderBy(e => e).ToList();
                    tarama.Add(l.ToString("0.0").PadLeft(4) + m.ToString("0.00").PadLeft(7) + (ep.Count + " / 20").PadLeft(11) + (ep.Count > 0 ? ep[ep.Count / 2].ToString() : "–").PadLeft(14));
                }
        }

        static string F6(double v) { return v.ToString("0.000000"); }

        /// <summary>Ağ diyagramı: çizgi kalınlığı |ağırlık|, renk işaret (yeşil +, kırmızı −); düğümlerde seçilen girişteki çıkışlar.</summary>
        static Bitmap Diyagram(double[] w, int x1, int x2)
        {
            var f = Ysa.Hesapla(w, x1, x2); const float S = 1.6f;
            var P = new Dictionary<int, PointF> { { 1, new PointF(60, 60) }, { 2, new PointF(60, 160) }, { 3, new PointF(60, 250) }, { 4, new PointF(250, 80) }, { 5, new PointF(250, 190) }, { 6, new PointF(250, 275) }, { 7, new PointF(440, 135) } };
            var kenar = new[] { new[] { 1, 4, Ysa.A11 }, new[] { 2, 4, Ysa.A21 }, new[] { 3, 4, Ysa.A31 }, new[] { 1, 5, Ysa.A12 }, new[] { 2, 5, Ysa.A22 }, new[] { 3, 5, Ysa.A32 }, new[] { 4, 7, Ysa.A41 }, new[] { 5, 7, Ysa.A51 }, new[] { 6, 7, Ysa.A61 } };
            var oran = new Dictionary<int, float> { { 1, 0.28f }, { 2, 0.5f }, { 3, 0.72f }, { 4, 0.35f }, { 5, 0.55f }, { 6, 0.75f } };
            var deger = new Dictionary<int, string> { { 1, x1.ToString() }, { 2, x2.ToString() }, { 3, "1" }, { 4, f.C4.ToString("0.0000") }, { 5, f.C5.ToString("0.0000") }, { 6, "1" }, { 7, f.C7.ToString("0.0000") } };
            var ad = new Dictionary<int, string> { { 1, "Ç1 (x1)" }, { 2, "Ç2 (x2)" }, { 3, "Eşik 1" }, { 4, "Ç4" }, { 5, "Ç5" }, { 6, "Eşik 2" }, { 7, "Ç7 (çıktı)" } };
            var b = new Bitmap((int)(500 * S), (int)(325 * S));
            using (var g = Graphics.FromImage(b))
            using (var kucuk = new Font("Segoe UI", 9, GraphicsUnit.Pixel))
            using (var orta = new Font("Segoe UI", 10, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                g.Clear(Color.White); g.ScaleTransform(S, S);
                foreach (var e in kenar)
                {
                    PointF a = P[e[0]], z = P[e[1]]; double v = w[e[2]]; float fr = oran[e[0]];
                    using (var k = new Pen(Color.FromArgb(178, v >= 0 ? Color.FromArgb(61, 115, 80) : Color.FromArgb(180, 67, 47)), (float)(1 + Math.Min(8, Math.Abs(v) * 2)))) g.DrawLine(k, a, z);
                    float mx = a.X + (z.X - a.X) * fr, my = a.Y + (z.Y - a.Y) * fr;
                    string t = Ysa.Ad[e[2]] + "=" + v.ToString("0.000");
                    var olc = g.MeasureString(t, kucuk);
                    using (var zemin = new SolidBrush(Color.FromArgb(220, 255, 255, 255))) g.FillRectangle(zemin, mx - olc.Width / 2, my - 4 - olc.Height, olc.Width, olc.Height);
                    g.DrawString(t, kucuk, Brushes.Black, mx, my - 4 - olc.Height / 2, sf);
                }
                foreach (var n in P)
                {
                    bool esik = n.Key == 3 || n.Key == 6;
                    using (var br = new SolidBrush(esik ? Color.FromArgb(236, 230, 244) : Color.FromArgb(244, 241, 234))) g.FillEllipse(br, n.Value.X - 24, n.Value.Y - 24, 48, 48);
                    using (var k = new Pen(Color.FromArgb(91, 63, 140), 1.5f)) g.DrawEllipse(k, n.Value.X - 24, n.Value.Y - 24, 48, 48);
                    g.DrawString(deger[n.Key], orta, Brushes.Black, n.Value.X, n.Value.Y, sf);
                    g.DrawString(ad[n.Key], kucuk, Brushes.DimGray, n.Value.X, n.Value.Y + 34, sf);
                }
            }
            return b;
        }

        /// <summary>Hata grafiği (MSE, log ölçek).</summary>
        static Bitmap HataGrafigi(IList<double> h)
        {
            const int W = 720, H = 270; var b = new Bitmap(W, H);
            using (var g = Graphics.FromImage(b))
            using (var f = new Font("Segoe UI", 12, GraphicsUnit.Pixel))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Color.White);
                int n = h.Count;
                if (n < 2) { g.DrawString("Eğitim başlayınca hata grafiği burada çizilir.", f, Brushes.DimGray, 20, H / 2f); return b; }
                double lo = Math.Log10(Math.Max(1e-6, h.Min())), hi = Math.Log10(Math.Max(1e-6, h.Max())), span = Math.Max(0.5, hi - lo);
                Func<double, float> Y = v => (float)(15 + (1 - (Math.Log10(Math.Max(1e-6, v)) - lo) / span) * (H - 45));
                using (var k = new Pen(Color.FromArgb(230, 225, 214)))
                    foreach (double t in new[] { lo, lo + span / 2, lo + span })
                    {
                        float y = Y(Math.Pow(10, t)); g.DrawLine(k, 60, y, W - 10, y);
                        g.DrawString(Math.Pow(10, t).ToString("0.0E+0"), f, Brushes.DimGray, 2, y - 8);
                    }
                int adim = Math.Max(1, n / 900); var pts = new List<PointF>();
                for (int i = 0; i < n; i += adim) pts.Add(new PointF(60 + i / (float)(n - 1) * (W - 70), Y(h[i])));
                if (pts.Count > 1) using (var k = new Pen(Color.FromArgb(91, 63, 140), 2)) g.DrawLines(k, pts.ToArray());
                g.DrawString("0", f, Brushes.DimGray, 60, H - 22);
                g.DrawString("epok " + (n - 1), f, Brushes.DimGray, W - 90, H - 22);
            }
            return b;
        }

        /// <summary>Karar yüzeyi: (x1, x2) ∈ [0, 1]² için ağın çıktısı (siyah 0, beyaz 1), 0,5 sınırı sarı.</summary>
        static Resim KararYuzeyi(double[] w, int N = 240)
        {
            var o = new Resim(N, N);
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    double v = Ysa.Hesapla(w, x / (N - 1.0), 1 - y / (N - 1.0)).C7; int c = Resim.Sinirla(v * 255);
                    o.Piksel[y * N + x] = Math.Abs(v - 0.5) < 0.01 ? Color.FromArgb(255, 214, 10).ToArgb() : Color.FromArgb(c, c, c).ToArgb();
                }
            return o;
        }

        public override void Calistir(Baglam b)
        {
            if (BaslangicAnahtari() != sonBaslangic) Sifirla();
            var d = Ysa.XOR[gosterilen.Indeks];
            b.Sonuc("Ağ diyagramı (giriş " + d[0] + ", " + d[1] + ")", Diyagram(w, d[0], d[1]));
            b.Sonuc("Hata grafiği (MSE, log ölçek)", HataGrafigi(hata));
            b.Sonuc("Karar yüzeyi: x1 yatay, x2 dikey (sarı: Ç7 = 0,5)", KararYuzeyi(w));
            b.Bilgi("Epok " + epokSayisi + " · MSE " + Ysa.Mse(w).ToString("0.00E+0") + " · " + (Ysa.Cozuldu(w) ? "✓ XOR çözüldü" : "✗ henüz çözülmedi"));
            b.Bilgi("");
            b.Bilgi("Doğruluk tablosu");
            b.Bilgi(" x1  x2  Beklenen  Ağın çıktısı Ç7  Yuvarlanmış");
            foreach (var x in Ysa.XOR)
            {
                double y = Ysa.Hesapla(w, x[0], x[1]).C7; int r = y >= 0.5 ? 1 : 0;
                b.Bilgi("  " + x[0] + "   " + x[1] + "      " + x[2] + "        " + F6(y) + "          " + r + "  " + (r == x[2] ? "✓" : "✗"));
            }
            b.Bilgi("");
            if (son == null)
                b.Bilgi("\"1 örnek (adım)\" düğmesine basın. Slayttaki ağırlıklarla ilk adım (0, 0) girişi için slayttaki hesabı tekrarlar.");
            else
            {
                var s = son; var f = s.F;
                b.Bilgi("Son adımın hesabı (giriş " + s.X1 + ", " + s.X2 + "; beklenen " + s.T + ")");
                b.Bilgi("İleri hesaplama");
                b.Bilgi("  NET1 = Ç1·A11 + Ç2·A21 + 1·A31   = " + F6(f.Net1));
                b.Bilgi("  NET2 = Ç1·A12 + Ç2·A22 + 1·A32   = " + F6(f.Net2));
                b.Bilgi("  Ç4 = 1 / (1 + e^−NET1)          = " + F6(f.C4));
                b.Bilgi("  Ç5 = 1 / (1 + e^−NET2)          = " + F6(f.C5));
                b.Bilgi("  NET3 = Ç4·A41 + Ç5·A51 + 1·A61   = " + F6(f.Net3));
                b.Bilgi("  Ç7 = 1 / (1 + e^−NET3)          = " + F6(f.C7));
                b.Bilgi("Geri hesaplama (λ = " + lr.Ondalik.ToString("0.00") + ", α = " + mom.Ondalik.ToString("0.00") + ")");
                b.Bilgi("  Em = Beklenen − Ç7              = " + F6(s.E));
                b.Bilgi("  δm = Ç7·(1 − Ç7)·Em             = " + F6(s.Dm));
                b.Bilgi("  δa4 = Ç4·(1 − Ç4)·δm·A41        = " + F6(s.Da4));
                b.Bilgi("  δa5 = Ç5·(1 − Ç5)·δm·A51        = " + F6(s.Da5));
                b.Bilgi("Ağırlık  Formül            Eski        ΔA = λ·δ·Ç + α·ΔA(t−1)   Yeni");
                string[] dAd = { "δa4", "δa5", "δa4", "δa5", "δa4", "δa5", "δm", "δm", "δm" }, cAd = { "Ç1", "Ç1", "Ç2", "Ç2", "1", "1", "Ç4", "Ç5", "1" };
                for (int i = 0; i < 9; i++)
                    b.Bilgi("  " + Ysa.Ad[i] + "    " + ("λ·" + dAd[i] + "·" + cAd[i] + " + α·ΔA").PadRight(17) + F6(s.Onceki[i]).PadLeft(11) + F6(s.Delta[i]).PadLeft(16) + F6(s.Sonraki[i]).PadLeft(20));
            }
            if (tarama != null) { b.Bilgi(""); foreach (var t in tarama) b.Bilgi(t); }
        }
    }
}
