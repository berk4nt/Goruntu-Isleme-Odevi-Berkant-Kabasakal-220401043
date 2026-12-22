using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using GoruntuIsleme.Arayuz;
using GoruntuIsleme.Cekirdek;

namespace GoruntuIsleme.Odevler.W11
{
    /// <summary>W11 için kodla üretilen sahneler; gerçek doğru/daire parametreleri bilindiği için sonuç ölçülebilir.</summary>
    public static class W11Sahneler
    {
        const int W = 320, H = 240;
        public static readonly Color[] Renk = { Color.FromArgb(255, 23, 68), Color.FromArgb(0, 230, 118), Color.FromArgb(41, 121, 255), Color.FromArgb(255, 234, 0), Color.FromArgb(213, 0, 249), Color.FromArgb(0, 229, 255), Color.FromArgb(255, 145, 0), Color.FromArgb(118, 255, 3) };

        static Resim Gurultu(Resim r, double genlik, int tohum)
        {
            long s = tohum | 1;
            for (int i = 0; i < r.Piksel.Length; i++)
            {
                s = s * 16807 % 2147483647; double n = (s / 2147483647.0 * 2 - 1) * genlik; int p = r.Piksel[i];
                r.Piksel[i] = unchecked((int)0xFF000000) | (Resim.Sinirla(((p >> 16) & 255) + n) << 16) | (Resim.Sinirla(((p >> 8) & 255) + n) << 8) | Resim.Sinirla((p & 255) + n);
            }
            return r;
        }

        static Resim Ciz(Action<Graphics> ciz)
        {
            using (var b = new Bitmap(W, H))
            {
                using (var g = Graphics.FromImage(b)) { g.SmoothingMode = SmoothingMode.AntiAlias; ciz(g); }
                return Resim.Bitmaptan(b);
            }
        }

        /// <summary>Kesik ve gürültülü doğrular (θ derece, ρ piksel, kesik desen).</summary>
        public static readonly double[][] Dogrular = { new double[] { 30, 120 }, new double[] { 90, 60 }, new double[] { 135, -80 }, new double[] { 0, 250 }, new double[] { 75, 210 } };
        static readonly float[][] Desen = { null, new[] { 7f, 5f }, null, new[] { 3f, 4.5f }, null };

        public static Resim Cizgiler()
        {
            var zemin = Color.FromArgb(217, 212, 199);
            return Gurultu(Ciz(g =>
            {
                g.Clear(zemin);
                for (int k = 0; k < Dogrular.Length; k++)
                {
                    var u = Hough.Uclar(Dogrular[k][0], Dogrular[k][1], W, H);
                    using (var kal = new Pen(Color.FromArgb(45, 52, 54), 2)) { if (Desen[k] != null) kal.DashPattern = Desen[k]; g.DrawLine(kal, u[0], u[1]); }
                }
                // kapatan nesne ve lekeler
                using (var br = new SolidBrush(zemin)) g.FillRectangle(br, 150, 150, 60, 50);
                long s = 17;
                Func<double> r = () => (s = s * 16807 % 2147483647) / 2147483647.0;
                using (var br = new SolidBrush(Color.FromArgb(85, 85, 85)))
                    for (int k = 0; k < 40; k++) { double x = r() * W, y = r() * H, rr = 1 + r() * 2.5; g.FillEllipse(br, (float)(x - rr), (float)(y - rr), (float)(2 * rr), (float)(2 * rr)); }
            }), 8, 5);
        }

        /// <summary>Daireler: tam daire, dolu disk, yarısı kapalı yay, iç içe iki daire; ayrıca kare ve gürültü.</summary>
        public static readonly int[][] DaireListesi = { new[] { 70, 70, 40 }, new[] { 200, 60, 28 }, new[] { 260, 170, 45 }, new[] { 100, 175, 35 }, new[] { 140, 160, 22 } };

        public static Resim Daireler()
        {
            var zemin = Color.FromArgb(154, 165, 177);
            return Gurultu(Ciz(g =>
            {
                g.Clear(zemin);
                Action<int[], Color> halka = (c, renk) => { using (var k = new Pen(renk, 3)) g.DrawEllipse(k, c[0] - c[2], c[1] - c[2], 2 * c[2], 2 * c[2]); };
                Action<int[], Color> disk = (c, renk) => { using (var b = new SolidBrush(renk)) g.FillEllipse(b, c[0] - c[2], c[1] - c[2], 2 * c[2], 2 * c[2]); };
                var d = DaireListesi;
                halka(d[0], Color.FromArgb(27, 38, 44));
                disk(d[1], Color.FromArgb(248, 244, 227));
                disk(d[2], Color.FromArgb(123, 45, 38));
                using (var b = new SolidBrush(zemin)) g.FillRectangle(b, d[2][0] - 10, d[2][1] - 60, 70, 120);   // yarısını kapat
                halka(d[3], Color.FromArgb(61, 90, 128));
                halka(d[4], Color.FromArgb(41, 50, 65));
                using (var b = new SolidBrush(Color.FromArgb(224, 251, 252))) g.FillRectangle(b, 170, 110, 34, 34);
            }), 10, 9);
        }
    }

    /// <summary>W11 Uygulama 1: Hough ile doğru tespiti (resim modu) ve parametre uzayı deneyi (nokta modu).</summary>
    public sealed class DogruHough : Odev
    {
        const int PS = 160;
        Secim mod, kaynak; Kaydirici sigma, alt, ust, adim, enAz, komsu, enFazla;
        readonly List<Point> noktalar = new List<Point> { new Point(30, 130), new Point(60, 110), new Point(90, 90), new Point(120, 70), new Point(50, 40) };

        public override string VarsayilanOrnek { get { return "celik"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            mod = p.Secim("Mod", "Resimde doğru bulma", "Nokta deneyi (parametre uzayı)");
            p.Baslik("Resimde doğru bulma");
            kaynak = p.Secim("Resim", "Kesik doğrular (örnek)", "Giriş resmi");
            kaynak.Indeks = 1;
            sigma = p.Kaydirici("Gauss σ", 5, 40, 14, 10);
            alt = p.Kaydirici("Canny alt eşik", 5, 200, 30);
            ust = p.Kaydirici("Canny üst eşik", 10, 300, 80);
            adim = p.Kaydirici("θ adımı (°)", 1, 10, 2, 2);
            enAz = p.Kaydirici("Oy eşiği", 5, 400, 60);
            komsu = p.Kaydirici("Tepe komşuluğu (ρ piksel)", 1, 30, 6);
            enFazla = p.Kaydirici("En fazla doğru", 1, 20, 8);
            p.Baslik("Nokta deneyi");
            p.Not("Resim uzayı çıkışına tıklayarak nokta ekleyin; bir noktaya yeniden tıklamak onu siler.");
            p.Dugmeler(
                Tuple.Create<string, Action>("Temizle", () => noktalar.Clear()),
                Tuple.Create<string, Action>("Köşegen", () => { noktalar.Clear(); for (int k = 20; k <= 140; k += 30) noktalar.Add(new Point(k, k)); }),
                Tuple.Create<string, Action>("Dikey doğru", () => { noktalar.Clear(); for (int k = 10; k <= 130; k += 40) noktalar.Add(new Point(80, k)); }));
        }

        public override bool CikisTiklandi(int sonuc, int x, int y, MouseButtons t)
        {
            if (mod.Indeks != 1 || sonuc != 0) return false;
            int i = noktalar.FindIndex(q => Math.Sqrt((q.X - x) * (q.X - x) + (q.Y - y) * (q.Y - y)) < 5);
            if (i >= 0) noktalar.RemoveAt(i); else noktalar.Add(new Point(x, y));
            return true;
        }

        /// <summary>Bulunan doğrunun bilinen doğrulardan en yakınına göre θ ve ρ hatası.</summary>
        static void EnYakin(HDogru l, out double dt, out double dr)
        {
            dt = 999; dr = 999;
            foreach (var g in W11Sahneler.Dogrular)
                foreach (var c in new[] { new[] { g[0], g[1] }, new[] { g[0] + 180, -g[1] }, new[] { g[0] - 180, -g[1] } })
                {
                    double a = Math.Abs(l.Theta - c[0]), b = Math.Abs(l.Rho - c[1]);
                    if (a + b / 3 < dt + dr / 3) { dt = a; dr = b; }
                }
        }

        public override void Calistir(Baglam b)
        {
            if (mod.Indeks == 1) { Nokta(b); return; }
            bool ornek = kaynak.Indeks == 0;
            var img = ornek ? W11Sahneler.Cizgiler() : b.Giris.Genislik > 400 ? b.Giris.Boyutlandir(400, (int)Math.Round(b.Giris.Yukseklik * 400.0 / b.Giris.Genislik)) : b.Giris;
            int W = img.Genislik, H = img.Yukseklik;
            GriResim nms, mag; var kenar = Kenar.Canny(Kenar.Gri(img), sigma.Ondalik, alt.Deger, ust.Deger, out nms, out mag);
            var pts = Hough.KenarNoktalari(kenar.Veri, W, H);
            double ms; double st = adim.Ondalik;
            var L = Filtre.Sure(() => Hough.Dogrular(pts, W, H, st), out ms);
            var dogrular = Hough.DogruTepeleri(L, enAz.Deger, Math.Max(1, (int)Math.Round(komsu.Deger / st)), komsu.Deger, enFazla.Deger);
            b.Sonuc("Bulunan doğrular", Grafik.Isaretle(img, g =>
            {
                for (int k = 0; k < dogrular.Count; k++)
                {
                    var u = Hough.Uclar(dogrular[k].Theta, dogrular[k].Rho, W, H);
                    if (u != null) using (var kal = new Pen(W11Sahneler.Renk[k % 8], 2)) g.DrawLine(kal, u[0], u[1]);
                }
            }));
            b.Sonuc("Canny kenarları", Kenar.Resme(kenar));
            b.Sonuc("Hough uzayı (yatay θ 0–180°, dikey ρ)", Grafik.Isaretle(Hough.DogruGorunumu(L), g =>
            {
                for (int k = 0; k < dogrular.Count; k++)
                    using (var kal = new Pen(W11Sahneler.Renk[k % 8], 1.5f)) g.DrawEllipse(kal, (float)(dogrular[k].Theta / st) - 6, dogrular[k].Rho + L.D - 6, 12, 12);
            }));
            b.Bilgi("Kenar pikseli " + pts.Count + " · akümülatör " + L.NTheta + "×" + L.NRho + " · oylama " + ms.ToString("0") + " ms · bulunan " + dogrular.Count + (ornek ? " / " + W11Sahneler.Dogrular.Length : ""));
            b.Bilgi("");
            b.Bilgi(" #      θ       ρ     Oy" + (ornek ? "   θ hatası  ρ hatası" : ""));
            for (int k = 0; k < dogrular.Count; k++)
            {
                var l = dogrular[k]; string s = (k + 1).ToString().PadLeft(2) + (l.Theta.ToString("0.#") + "°").PadLeft(8) + l.Rho.ToString().PadLeft(8) + l.Oy.ToString().PadLeft(7);
                if (ornek) { double dt, dr; EnYakin(l, out dt, out dr); s += (dt.ToString("0.#") + "°").PadLeft(11) + dr.ToString("0").PadLeft(10); }
                b.Bilgi(s);
            }
        }

        /// <summary>Nokta deneyi: tıklanan her nokta (θ, ρ) uzayında bir sinüs, (m, c) uzayında bir doğru oluşturur.</summary>
        void Nokta(Baglam b)
        {
            var L = Hough.Dogrular(noktalar, PS, PS, 1);
            var en = Hough.DogruTepeleri(L, 2, 3, 3, 1).FirstOrDefault();
            var bos = new Resim(PS, PS); for (int i = 0; i < bos.Piksel.Length; i++) bos.Piksel[i] = Color.White.ToArgb();
            b.Sonuc("Resim uzayı (x, y): tıklanabilir", Grafik.Isaretle(bos, g =>
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                if (en != null) { var u = Hough.Uclar(en.Theta, en.Rho, PS, PS); if (u != null) using (var k = new Pen(Color.FromArgb(255, 23, 68))) g.DrawLine(k, u[0], u[1]); }
                foreach (var p in noktalar) g.FillEllipse(Brushes.Black, p.X - 3, p.Y - 3, 6, 6);
            }));
            b.Sonuc("Hough uzayı (θ, ρ): her nokta bir sinüs", Grafik.Isaretle(Hough.DogruGorunumu(L), g =>
            {
                if (en != null) using (var k = new Pen(Color.FromArgb(0, 230, 118), 1.5f)) g.DrawEllipse(k, (float)en.Theta - 6, en.Rho + L.D - 6, 12, 12);
            }));
            // (m, c) uzayı (slayttaki kod): c = −m·x + y;  m ∈ [−2, 2], c ∈ [−200, 400]
            var mc = new Resim(240, 240); for (int i = 0; i < mc.Piksel.Length; i++) mc.Piksel[i] = Color.White.ToArgb();
            b.Sonuc("(m, c) uzayı: her nokta bir doğru", Grafik.Isaretle(mc, g =>
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Func<double, float> X = m => (float)((m + 2) / 4 * 240); Func<double, float> Y = c => (float)(240 - (c + 200) / 600 * 240);
                using (var k = new Pen(Color.FromArgb(173, 181, 189))) { g.DrawLine(k, X(0), 0, X(0), 240); g.DrawLine(k, 0, Y(0), 240, Y(0)); }
                for (int i = 0; i < noktalar.Count; i++)
                    using (var k = new Pen(W11Sahneler.Renk[i % 8])) g.DrawLine(k, X(-2), Y(2 * noktalar[i].X + noktalar[i].Y), X(2), Y(-2 * noktalar[i].X + noktalar[i].Y));
                using (var f = new Font("Segoe UI", 10, GraphicsUnit.Pixel)) { g.DrawString("m →", f, Brushes.DimGray, 214, Y(0) - 14); g.DrawString("c ↑", f, Brushes.DimGray, X(0) + 4, 2); }
            }));
            if (en != null) b.Bilgi("En çok oy: θ = " + en.Theta + "°, ρ = " + en.Rho + ", " + en.Oy + " oy (" + noktalar.Count + " noktadan)");
            b.Bilgi("Dikey doğruda eğim m sonsuz olur ve (m, c) uzayında gösterilemez; (θ, ρ) uzayında sorun yoktur (θ = 0°).");
        }
    }

    /// <summary>W11 Uygulama 2: gri → Gauss → Canny → A[a, b, r] akümülatörü → en çok oy alan daireler.</summary>
    public sealed class DaireHough : Odev
    {
        Secim kaynak, yontem; Kaydirici sigma, alt, ust, rMin, rMax, puan, uzaklik, enFazla, katman;

        public override string VarsayilanOrnek { get { return "paralar"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            kaynak = p.Secim("Resim", "Daireler (örnek)", "Giriş resmi");
            kaynak.Indeks = 1;
            sigma = p.Kaydirici("Gauss σ", 5, 40, 15, 10);
            alt = p.Kaydirici("Canny alt eşik", 5, 200, 30);
            ust = p.Kaydirici("Canny üst eşik", 10, 300, 80);
            rMin = p.Kaydirici("En küçük yarıçap", 4, 150, 15);
            rMax = p.Kaydirici("En büyük yarıçap", 4, 150, 50);
            yontem = p.Secim("Oylama", "Gradyan yönünde (hızlı)", "Tüm açılar (slayttaki)");
            puan = p.Kaydirici("Oy eşiği (oy / çevre, %)", 10, 100, 15);
            p.Not("Tüm açılar yönteminde oy eşiğini %55 civarına çıkarın.");
            uzaklik = p.Kaydirici("Merkezler arası en az uzaklık", 2, 80, 12);
            enFazla = p.Kaydirici("En fazla daire", 1, 30, 24);
            katman = p.Kaydirici("Gösterilen akümülatör katmanı r (0 = otomatik)", 0, 150, 0);
        }

        /// <summary>Bulunan dairenin bilinen bir daireyle eşleşmesi (merkez ve yarıçap farkı 4 pikselden küçük).</summary>
        static int Eslesme(HDaire c)
        {
            var d = W11Sahneler.DaireListesi;
            for (int i = 0; i < d.Length; i++) if (Math.Sqrt((d[i][0] - c.A) * (d[i][0] - c.A) + (d[i][1] - c.B) * (d[i][1] - c.B)) <= 4 && Math.Abs(d[i][2] - c.R) <= 4) return i;
            return -1;
        }

        public override void Calistir(Baglam b)
        {
            bool ornek = kaynak.Indeks == 0;
            var img = ornek ? W11Sahneler.Daireler() : b.Giris.Genislik > 320 ? b.Giris.Boyutlandir(320, (int)Math.Round(b.Giris.Yukseklik * 320.0 / b.Giris.Genislik)) : b.Giris;
            int W = img.Genislik, H = img.Yukseklik;
            var gri = Kenar.Gri(img); GriResim nms, mag;
            var kenar = Kenar.Canny(gri, sigma.Ondalik, alt.Deger, ust.Deger, out nms, out mag);
            float[] gx, gy; Kenar.Gradyan(Kenar.GaussGri(gri, sigma.Ondalik), GradyanOp.Sobel, out gx, out gy);
            // Gradyan'da Gy = üst − alt (y yukarı); resim koordinatında (y aşağı) yön vektörü (Gx, −Gy)
            var gyAsagi = gy.Select(v => -v).ToArray();
            var pts = Hough.KenarNoktalari(kenar.Veri, W, H);
            int r0 = rMin.Deger, r1 = Math.Max(r0, rMax.Deger); var yar = Enumerable.Range(r0, r1 - r0 + 1).ToArray();
            bool tam = yontem.Indeks == 1; double ms;
            var acc = Filtre.Sure(() => Hough.Daireler(pts, W, H, yar, tam, gx, gyAsagi), out ms);
            var bulunan = Hough.DaireTepeleri(acc, puan.Deger / 100.0, uzaklik.Deger, enFazla.Deger, tam ? 3 : 1);
            int rGoster = katman.Deger > 0 ? katman.Deger : bulunan.Count > 0 ? bulunan[0].R : yar[0];
            int ri = Math.Max(0, Array.IndexOf(yar, rGoster));
            b.Sonuc("Bulunan daireler", Grafik.Isaretle(img, g =>
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                for (int k = 0; k < bulunan.Count; k++)
                {
                    var c = bulunan[k]; var renk = W11Sahneler.Renk[k % 8];
                    using (var kal = new Pen(renk, 2)) g.DrawEllipse(kal, c.A - c.R, c.B - c.R, 2 * c.R, 2 * c.R);
                    using (var br = new SolidBrush(renk)) g.FillRectangle(br, c.A - 2, c.B - 2, 4, 4);
                }
            }));
            b.Sonuc("Canny kenarları", Kenar.Resme(kenar));
            var katmanAcc = new int[W * H]; for (int i = 0; i < W * H; i++) katmanAcc[i] = acc.Acc[ri * W * H + i];
            b.Sonuc("A[a, b, r = " + yar[ri] + "] katmanı", Grafik.Isaretle(Hough.IsiHaritasi(katmanAcc, W, H), g =>
            {
                foreach (var c in bulunan.Where(c => c.R == yar[ri])) using (var kal = new Pen(Color.FromArgb(0, 230, 118), 1.5f)) g.DrawEllipse(kal, c.A - 6, c.B - 6, 12, 12);
            }));
            string ozet = "Kenar pikseli " + pts.Count + " · akümülatör " + W + "×" + H + "×" + yar.Length + " · oylama " + ms.ToString("0") + " ms";
            if (ornek)
            {
                int dogru = bulunan.Select(Eslesme).Where(i => i >= 0).Distinct().Count(), yanlis = bulunan.Count(c => Eslesme(c) < 0);
                ozet += " · doğru bulunan " + dogru + " / " + W11Sahneler.DaireListesi.Length + ", yanlış " + yanlis;
            }
            b.Bilgi(ozet);
            b.Bilgi("");
            b.Bilgi(" #  Merkez (a, b)    r    Oy  Oy/çevre" + (ornek ? "  Eşleşme" : ""));
            for (int k = 0; k < bulunan.Count; k++)
            {
                var c = bulunan[k]; int m = Eslesme(c);
                b.Bilgi((k + 1).ToString().PadLeft(2) + ("(" + c.A + ", " + c.B + ")").PadLeft(15) + c.R.ToString().PadLeft(5) + c.Oy.ToString().PadLeft(6) + ("%" + Math.Round(c.Puan * 100)).PadLeft(10)
                        + (ornek ? (m >= 0 ? "  ✓ daire " + (m + 1) : "  ✗") : ""));
            }
        }
    }
}
