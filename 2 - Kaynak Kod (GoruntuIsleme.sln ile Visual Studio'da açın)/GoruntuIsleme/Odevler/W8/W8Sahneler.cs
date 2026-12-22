using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using GoruntuIsleme.Cekirdek;

namespace GoruntuIsleme.Odevler.W8
{
    /// <summary>Gerçek paranın türü ve yüzü (sonucu doğrulamak için).</summary>
    public struct ParaGercek { public int Tur; public bool Tura; public double X, Y; }

    public sealed class ParaTanim
    {
        public string Ad, Yazi, Birim; public double Mm, Deger; public Color Yuz; public Color? Halka;
    }

    /// <summary>
    /// W8 ödevleri için test sahneleri: gerçek ceviz, fındık ve madeni para fotoğraflarından kesilen nesneler
    /// kâğıt zemine rastgele yerleştirilir (yalnızca girdi üretir; işleme algoritması değildir).
    /// Her sahne gerçek sayıları da döndürür, böylece programın sonucu doğrulanabilir.
    /// </summary>
    public static class W8Sahneler
    {
        sealed class Rastgele
        {
            long s;
            public Rastgele(int tohum) { s = tohum * 9973L + 1; }
            public double Al() { s = s * 16807 % 2147483647; return s / 2147483647.0; }
        }

        static Color C(string hex, double alfa = 1)
        {
            var c = ColorTranslator.FromHtml(hex);
            return Color.FromArgb((int)(alfa * 255), c);
        }

        /// <summary>Beyaz kâğıt zemini: hafif ışık farkı ve küçük kir noktaları.</summary>
        static void Kagit(Graphics g, int W, int H, Rastgele rnd, int kir = 60)
        {
            using (var b = new LinearGradientBrush(new Point(0, 0), new Point(W, H), C("#fbfbf8"), C("#e9e9e4"))) g.FillRectangle(b, 0, 0, W, H);
            for (int k = 0; k < kir; k++)
            {
                using (var b = new SolidBrush(Color.FromArgb((int)((0.3 + rnd.Al() * 0.5) * 255), 90, 80, 70)))
                {
                    double x = rnd.Al() * W, y = rnd.Al() * H, r = 0.6 + rnd.Al() * 1.6;
                    g.FillEllipse(b, (float)(x - r), (float)(y - r), (float)(2 * r), (float)(2 * r));
                }
            }
        }

        /// <summary>Birbirinin üzerine binmeyen konumlar.</summary>
        static List<double[]> Yerlestir(Rastgele rnd, int W, int H, IList<double> rs, double ara)
        {
            var pos = new List<double[]>();
            foreach (var r in rs)
                for (int t = 0; t < 400; t++)
                {
                    double x = r + 10 + rnd.Al() * (W - 2 * r - 20), y = r + 10 + rnd.Al() * (H - 2 * r - 20);
                    if (pos.All(p => Math.Sqrt((p[0] - x) * (p[0] - x) + (p[1] - y) * (p[1] - y)) > p[2] + r + ara)) { pos.Add(new[] { x, y, r }); break; }
                }
            return pos;
        }

        // ── Gerçek fotoğraflardan kesilmiş nesneler (Resimler klasörü; kaynaklar KAYNAKLAR.txt) ──
        static Bitmap cevizR, findikR;
        static readonly Bitmap[,] paraR = new Bitmap[3, 2];

        /// <summary>Saydam kenarları kırpılmış gömülü PNG.</summary>
        static Bitmap Kirpik(string dosya)
        {
            var b = Ornekler.Gomulu(dosya);
            int x0 = b.Width, y0 = b.Height, x1 = -1, y1 = -1;
            for (int y = 0; y < b.Height; y++)
                for (int x = 0; x < b.Width; x++)
                    if (b.GetPixel(x, y).A > 40) { if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; }
            if (x1 < 0) return b;
            var k = b.Clone(Rectangle.FromLTRB(x0, y0, x1 + 1, y1 + 1), b.PixelFormat); b.Dispose();
            return k;
        }

        static Bitmap Para(int tur, bool tura)
        {
            int t = tura ? 1 : 0;
            if (paraR[tur, t] == null) paraR[tur, t] = Kirpik(new[] { "kr25", "kr50", "tl1" }[tur] + (tura ? "r" : "o") + ".png");
            return paraR[tur, t];
        }

        /// <summary>
        /// Kesilmiş fotoğrafı (cx, cy) merkezli, açısı derece, genişliği gen piksel olacak şekilde çizer.
        /// Önce yumuşak bir gölge (siyaha boyanmış, kaydırılmış ve birkaç kez yayılmış kopya), sonra nesnenin kendisi.
        /// </summary>
        static void NesneCiz(Graphics g, Bitmap b, double cx, double cy, double gen, double aci, bool ayna, float parlaklik = 1f)
        {
            float w = (float)gen, h = (float)(gen * b.Height / b.Width);
            var st = g.Save();
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            var hedef = new RectangleF(-w / 2, -h / 2, w, h);
            using (var ia = new System.Drawing.Imaging.ImageAttributes())
            {
                var siyah = new System.Drawing.Imaging.ColorMatrix(new[]
                {
                    new float[] { 0, 0, 0, 0, 0 }, new float[] { 0, 0, 0, 0, 0 }, new float[] { 0, 0, 0, 0, 0 },
                    new float[] { 0, 0, 0, 0.07f, 0 }, new float[] { 0, 0, 0, 0, 1 }
                });
                ia.SetColorMatrix(siyah);
                for (int k = 0; k < 5; k++)
                {
                    var s2 = g.Save();
                    g.TranslateTransform((float)cx + 3 + k * 0.8f, (float)cy + 4 + k * 0.8f); g.RotateTransform((float)aci);
                    if (ayna) g.ScaleTransform(-1, 1);
                    float e = 1 + k * 0.012f;
                    g.DrawImage(b, new[] { new PointF(hedef.Left * e, hedef.Top * e), new PointF(hedef.Right * e, hedef.Top * e), new PointF(hedef.Left * e, hedef.Bottom * e) },
                        new RectangleF(0, 0, b.Width, b.Height), GraphicsUnit.Pixel, ia);
                    g.Restore(s2);
                }
            }
            g.TranslateTransform((float)cx, (float)cy); g.RotateTransform((float)aci);
            if (ayna) g.ScaleTransform(-1, 1);
            using (var ia = new System.Drawing.Imaging.ImageAttributes())
            {
                float p = parlaklik;
                ia.SetColorMatrix(new System.Drawing.Imaging.ColorMatrix(new[]
                {
                    new float[] { p, 0, 0, 0, 0 }, new float[] { 0, p, 0, 0, 0 }, new float[] { 0, 0, p, 0, 0 },
                    new float[] { 0, 0, 0, 1, 0 }, new float[] { 0, 0, 0, 0, 1 }
                }));
                g.DrawImage(b, new[] { new PointF(hedef.Left, hedef.Top), new PointF(hedef.Right, hedef.Top), new PointF(hedef.Left, hedef.Bottom) },
                    new RectangleF(0, 0, b.Width, b.Height), GraphicsUnit.Pixel, ia);
            }
            g.Restore(st);
        }

        /// <summary>Fotoğraf görünümü: hafif bulanıklık (3×3) ve sensör gürültüsü (±5).</summary>
        static Resim Fotograflastir(Bitmap bmp, Rastgele rnd)
        {
            var r = Resim.Bitmaptan(bmp); int W = r.Genislik, H = r.Yukseklik;
            var c = r.Kopya();
            for (int y = 1; y < H - 1; y++)
                for (int x = 1; x < W - 1; x++)
                {
                    int sr = 0, sg = 0, sb = 0;
                    for (int j = -1; j <= 1; j++)
                        for (int i = -1; i <= 1; i++)
                        {
                            int a = (i == 0 && j == 0) ? 4 : (i == 0 || j == 0) ? 2 : 1;
                            sr += c.R(x + i, y + j) * a; sg += c.G(x + i, y + j) * a; sb += c.B(x + i, y + j) * a;
                        }
                    int n = (int)((rnd.Al() - 0.5) * 10);
                    r.SetPixel(x, y, Sinir(sr / 16 + n), Sinir(sg / 16 + n), Sinir(sb / 16 + n));
                }
            return r;
        }

        static int Sinir(int v) { return v < 0 ? 0 : v > 255 ? 255 : v; }

        /// <summary>Ceviz ve fındık sahnesi: gerçek ceviz ve fındık fotoğraflarından kesilen nesneler kâğıda rastgele yerleştirilir.</summary>
        public static Resim CevizFindik(int tohum, out int ceviz, out int findik)
        {
            int W = 720, H = 540; var rnd = new Rastgele(tohum);
            if (cevizR == null) { cevizR = Kirpik("ceviz.png"); findikR = Kirpik("findik.png"); }
            var bmp = new Bitmap(W, H);
            ceviz = findik = 0;
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Kagit(g, W, H, rnd);
                int nC = 3 + (int)(rnd.Al() * 5), nF = 5 + (int)(rnd.Al() * 8);
                var rs = Enumerable.Range(0, nC).Select(_ => 40 + rnd.Al() * 8).Concat(Enumerable.Range(0, nF).Select(_ => 17 + rnd.Al() * 4)).ToList();
                foreach (var p in Yerlestir(rnd, W, H, rs, tohum % 2 == 1 ? 4 : 10))
                {
                    double r = p[2]; bool buyuk = r > 30;
                    if (buyuk) ceviz++; else findik++;
                    NesneCiz(g, buyuk ? cevizR : findikR, p[0], p[1], 2 * r * (buyuk ? 1.0 : 1.05), rnd.Al() * 360, rnd.Al() < 0.5, (float)(0.9 + rnd.Al() * 0.2));
                }
            }
            var res = Fotograflastir(bmp, rnd); bmp.Dispose();
            return res;
        }

        public static readonly ParaTanim[] Paralar =
        {
            new ParaTanim { Ad = "25 Kuruş", Mm = 20.5, Deger = 0.25, Yazi = "25", Birim = "KURUŞ", Yuz = C("#c9c2a5") },
            new ParaTanim { Ad = "50 Kuruş", Mm = 23.85, Deger = 0.5, Yazi = "50", Birim = "KURUŞ", Yuz = C("#cfd2d4") },
            new ParaTanim { Ad = "1 Lira", Mm = 26.15, Deger = 1, Yazi = "1", Birim = "LİRA", Yuz = C("#d4d6d8"), Halka = C("#c9a44a") },
        };

        /// <summary>Paranın gerçek fotoğrafını (T.C. Merkez Bankası görselleri) gerçek çapına ölçekleyip çizer.</summary>
        static void ParaCiz(Graphics g, int tur, bool tura, double x, double y, double pxMm, double donus)
        {
            NesneCiz(g, Para(tur, tura), x, y, Paralar[tur].Mm * pxMm, donus * 180 / Math.PI, false);
        }

        /// <summary>Kâğıt üzerinde madeni paralar; her biri yazı ya da tura yüzüyle.</summary>
        public static Resim ParaSahnesi(int tohum, out List<ParaGercek> gercek, double pxMm = 4.2)
        {
            int W = 800, H = 600; var rnd = new Rastgele(tohum + 100);
            var bmp = new Bitmap(W, H);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                Kagit(g, W, H, rnd, 30);
                int n = 6 + (int)(rnd.Al() * 6);
                var turler = Enumerable.Range(0, n).Select(_ => (int)(rnd.Al() * 3)).ToArray();
                var pos = Yerlestir(rnd, W, H, turler.Select(k => Paralar[k].Mm * pxMm / 2).ToList(), 12);
                gercek = pos.Select((p, i) => new ParaGercek { Tur = turler[i], Tura = rnd.Al() < 0.5, X = p[0], Y = p[1] }).ToList();
                foreach (var t in gercek) ParaCiz(g, t.Tur, t.Tura, t.X, t.Y, pxMm, rnd.Al() * Math.PI * 2);
            }
            var res = Fotograflastir(bmp, rnd); bmp.Dispose();
            return res;
        }

        /// <summary>Tek bir paranın kâğıt üzerindeki resmi (yazı/tura karşılaştırması için şablon).</summary>
        public static Resim ParaResmi(int tur, bool tura, double pxMm, double donus = 0)
        {
            double r = Paralar[tur].Mm * pxMm / 2; int S = (int)Math.Ceiling(2 * r + 24);
            var bmp = new Bitmap(S, S);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                g.Clear(C("#f4f4f0"));
                ParaCiz(g, tur, tura, S / 2.0, S / 2.0, pxMm, donus);
            }
            var res = Resim.Bitmaptan(bmp); bmp.Dispose();
            return res;
        }

        /// <summary>Ödev 3 için: mavi şekiller (temiz) ve kenarları kesik şekiller.</summary>
        public static Resim Mor3(bool kesik)
        {
            int W = 480, H = 360;
            var bmp = new Bitmap(W, H); var mavi = C("#2350c8");
            using (var g = Graphics.FromImage(bmp))
            using (var b = new SolidBrush(mavi))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                g.Clear(Color.White);
                var ucgen = new[] { new PointF(60, 320), new PointF(160, 180), new PointF(240, 320) };
                if (!kesik)
                {
                    g.FillRectangle(b, 40, 40, 140, 100);
                    g.FillEllipse(b, 265, 35, 130, 130);
                    g.FillPolygon(b, ucgen);
                    using (var f = new Font("Arial", 70, FontStyle.Bold, GraphicsUnit.Pixel)) g.DrawString("IP", f, b, 296, 236);
                }
                else
                {
                    // DashPattern kalem genişliğiyle çarpılır: 3 piksellik kalemde [14, 3] → [14/3, 1]
                    Func<float[], Pen> kalem = d => new Pen(mavi, 3) { DashPattern = d.Select(v => v / 3).ToArray() };
                    using (var k = kalem(new float[] { 14, 3 })) g.DrawRectangle(k, 40, 40, 140, 100);
                    using (var k = kalem(new float[] { 18, 2 })) g.DrawEllipse(k, 265, 35, 130, 130);
                    using (var k = kalem(new float[] { 10, 3, 6, 2 })) g.DrawPolygon(k, ucgen);
                    using (var k = kalem(new float[] { 22, 2 })) g.DrawRectangle(k, 290, 220, 150, 100);
                }
            }
            var r = Resim.Bitmaptan(bmp); bmp.Dispose();
            // Kenar yumuşatmasının ürettiği ara tonlar kaldırılır: her piksel ya tam mavi ya beyaz (ikili resim)
            int on = mavi.ToArgb(), off = Color.White.ToArgb();
            for (int i = 0; i < r.Piksel.Length; i++) r.Piksel[i] = ((r.Piksel[i] >> 16) & 255) < 150 ? on : off;
            return r;
        }
    }
}
