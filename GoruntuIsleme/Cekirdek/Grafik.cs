using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;

namespace GoruntuIsleme.Cekirdek
{
    /// <summary>Histogram ve eğri gibi grafikleri resim olarak çizer (çıkış listesinde gösterilir).</summary>
    public static class Grafik
    {
        public const int HistGenislik = 512;
        public const int HistYukseklik = 170;
        const int Eksen = 18;

        public static readonly Color Acik = Color.FromArgb(230, 230, 230);
        public static readonly Color Sari = Color.FromArgb(255, 214, 10);
        public static readonly Color Mavi = Color.FromArgb(79, 209, 255);
        public static readonly Color Turuncu = Color.FromArgb(255, 159, 10);
        public static readonly Color Kirmizi = Color.FromArgb(255, 69, 58);
        public static readonly Color Yesil = Color.FromArgb(50, 215, 75);
        public static readonly Color KanalMavi = Color.FromArgb(10, 132, 255);

        /// <summary>Histogram grafiğinde dikey işaret çizgisi.</summary>
        public struct Isaret
        {
            public int Deger; public Color Renk; public string Etiket;
            public Isaret(int deger, Color renk, string etiket = null) { Deger = deger; Renk = renk; Etiket = etiket; }
        }

        /// <summary>
        /// Histogram çubuk grafiği: yatay eksen 0–255 ton, dikey eksen piksel sayısı (en yüksek tepeye göre).
        /// 50'nin katlarında kırmızı kılavuz çizgileri (slayttaki gibi). aralik dışı soluk gösterilir; egri verilirse dönüşüm eğrisi çizilir.
        /// </summary>
        public static Bitmap Histogram(int[][] seriler, Color[] renkler, IList<Isaret> isaretler = null, int[] aralik = null, int[] egri = null)
        {
            int W = HistGenislik, H = HistYukseklik, A = H - Eksen;
            var b = new Bitmap(W, H);
            using (var g = Graphics.FromImage(b))
            {
                g.Clear(Color.FromArgb(17, 20, 24));
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                float bw = W / 256f;
                using (var p = new Pen(Color.FromArgb(140, 255, 70, 70)))
                    for (int v = 0; v <= 255; v += 50) g.DrawLine(p, v * bw + 0.5f, 0, v * bw + 0.5f, A);

                int tepe = 1;
                foreach (var s in seriler) for (int v = 0; v < 256; v++) tepe = Math.Max(tepe, s[v]);
                // Birden çok seri toplamsal karışımla (üst üste binen yerler açılır) çizilir.
                var katman = new int[W * A * 3];
                for (int k = 0; k < seriler.Length; k++)
                    for (int v = 0; v < 256; v++)
                    {
                        int h = (int)Math.Round(seriler[k][v] / (double)tepe * (A - 4));
                        for (int x = (int)(v * bw); x < (int)((v + 1) * bw); x++)
                            for (int y = A - h; y < A; y++)
                            {
                                int i = (y * W + x) * 3;
                                katman[i] += renkler[k].R; katman[i + 1] += renkler[k].G; katman[i + 2] += renkler[k].B;
                            }
                    }
                for (int y = 0; y < A; y++)
                    for (int x = 0; x < W; x++)
                    {
                        int i = (y * W + x) * 3;
                        if (katman[i] + katman[i + 1] + katman[i + 2] > 0)
                            b.SetPixel(x, y, Color.FromArgb(Math.Min(255, katman[i]), Math.Min(255, katman[i + 1]), Math.Min(255, katman[i + 2])));
                    }

                if (aralik != null)
                    using (var f = new SolidBrush(Color.FromArgb(170, 17, 20, 24)))
                    {
                        g.FillRectangle(f, 0, 0, aralik[0] * bw, A);
                        g.FillRectangle(f, (aralik[1] + 1) * bw, 0, W, A);
                    }

                g.SmoothingMode = SmoothingMode.AntiAlias;
                if (egri != null)
                {
                    var noktalar = new PointF[256];
                    for (int v = 0; v < 256; v++) noktalar[v] = new PointF(v * bw + bw / 2, A - 2 - egri[v] / 255f * (A - 4));
                    using (var p = new Pen(Mavi, 2)) g.DrawLines(p, noktalar);
                }
                if (isaretler != null)
                    using (var yazi = new Font("Segoe UI", 9, FontStyle.Bold))
                        foreach (var m in isaretler)
                        {
                            float x = m.Deger * bw + bw / 2;
                            using (var p = new Pen(m.Renk, 2)) g.DrawLine(p, x, 0, x, A);
                            if (m.Etiket != null)
                                using (var f = new SolidBrush(m.Renk))
                                {
                                    float tw = g.MeasureString(m.Etiket, yazi).Width;
                                    g.DrawString(m.Etiket, yazi, f, Math.Min(W - tw - 2, Math.Max(2, x + 3)), 2);
                                }
                        }
                using (var yazi = new Font("Segoe UI", 8))
                using (var f = new SolidBrush(Color.FromArgb(170, 170, 170)))
                    foreach (int v in new[] { 0, 50, 100, 150, 200, 255 })
                    {
                        string t = v.ToString();
                        float tw = g.MeasureString(t, yazi).Width;
                        g.DrawString(t, yazi, f, Math.Max(0, Math.Min(W - tw, v * bw - tw / 2)), A + 2);
                    }
            }
            return b;
        }

        public static Bitmap Histogram(int[] h, Color renk, IList<Isaret> isaretler = null, int[] aralik = null, int[] egri = null)
        {
            return Histogram(new[] { h }, new[] { renk }, isaretler, aralik, egri);
        }

        /// <summary>Yalnız dönüşüm eğrisi (giriş tonu → çıkış tonu).</summary>
        public static Bitmap Egri(int[] egri) { return Histogram(new int[0][], new Color[0], null, null, egri); }

        /// <summary>Resmin bir kopyasına GDI+ ile işaret çizer (çokgen, dikdörtgen, nokta, yazı). Yalnız gösterim içindir.</summary>
        public static Bitmap Isaretle(Resim r, Action<Graphics> ciz)
        {
            var b = r.Bitmap();
            using (var g = Graphics.FromImage(b))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                ciz(g);
            }
            return b;
        }

        /// <summary>Tek renkli dolu kare (renk örneği).</summary>
        public static Bitmap RenkOrnegi(Color c, int w = 160, int h = 100)
        {
            var b = new Bitmap(w, h);
            using (var g = Graphics.FromImage(b)) g.Clear(c);
            return b;
        }

        /// <summary>Histogram resmindeki x koordinatını ton değerine çevirir.</summary>
        /// <summary>
        /// Eşit aralıklı yazıyla metin resmi (adım adım matris gösterimleri, tablolar).
        /// renkler[i] verilirse i. satır o renkle yazılır; zemin[i] verilirse satırın arkası boyanır.
        /// </summary>
        public static Bitmap MetinResmi(IList<string> satirlar, IList<Color> renkler = null, IList<Color> zemin = null, float punto = 15)
        {
            using (var f = new Font("Consolas", punto, GraphicsUnit.Pixel))
            {
                int satirY = (int)Math.Ceiling(punto * 1.35f);
                int enUzun = 1;
                foreach (var s in satirlar) enUzun = Math.Max(enUzun, s.Length);
                float harf;
                using (var olc = new Bitmap(1, 1))
                using (var g0 = Graphics.FromImage(olc))
                    harf = g0.MeasureString(new string('0', 40), f, int.MaxValue, StringFormat.GenericTypographic).Width / 40f;
                int w = (int)Math.Ceiling(enUzun * harf) + 24, h = satirlar.Count * satirY + 20;
                var b = new Bitmap(Math.Max(120, w), Math.Max(40, h));
                using (var g = Graphics.FromImage(b))
                {
                    g.Clear(Color.White);
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                    for (int i = 0; i < satirlar.Count; i++)
                    {
                        if (zemin != null && i < zemin.Count && zemin[i] != Color.Empty)
                            using (var z = new SolidBrush(zemin[i])) g.FillRectangle(z, 0, 10 + i * satirY - 1, b.Width, satirY);
                        var renk = renkler != null && i < renkler.Count && renkler[i] != Color.Empty ? renkler[i] : Color.FromArgb(43, 41, 37);
                        using (var fr = new SolidBrush(renk)) g.DrawString(satirlar[i], f, fr, 12, 10 + i * satirY, StringFormat.GenericTypographic);
                    }
                }
                return b;
            }
        }

        /// <summary>Çekirdeğin 3B çubuk görünümü (eş ölçekli izdüşüm): her eleman, yüksekliği değeriyle orantılı bir sütun.</summary>
        public static Bitmap Cekirdek3B(FiltreCekirdegi k, int w = 360, int h = 260)
        {
            var b = new Bitmap(w, h);
            int n = k.Boyut; double max = k.Deger.Max(); if (max <= 0) max = 1;
            float hucre = Math.Min((w - 40) / (float)(2 * n), (h * 0.45f) / n);
            float ox = w / 2f, oy = h - 18 - n * hucre;
            float yuk = h * 0.5f;
            Func<float, float, float, PointF> izd = (i, j, z) => new PointF(ox + (i - j) * hucre, oy + (i + j) * hucre * 0.5f - z);
            using (var g = Graphics.FromImage(b))
            {
                g.Clear(Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                // Arkadan öne çiz (ressam algoritması)
                for (int s = 0; s <= 2 * (n - 1); s++)
                    for (int j = 0; j < n; j++)
                    {
                        int i = s - j;
                        if (i < 0 || i >= n) continue;
                        float z = (float)(k[i, j] / max * yuk);
                        double t = k[i, j] / max;
                        var renk = Color.FromArgb((int)(236 - 145 * t), (int)(230 - 167 * t), (int)(244 - 104 * t));
                        PointF a = izd(i, j, z), bb = izd(i + 1, j, z), c = izd(i + 1, j + 1, z), d = izd(i, j + 1, z);
                        PointF b0 = izd(i + 1, j, 0), c0 = izd(i + 1, j + 1, 0), d0 = izd(i, j + 1, 0);
                        using (var f1 = new SolidBrush(Koyulas(renk, 0.75))) g.FillPolygon(f1, new[] { bb, c, c0, b0 });
                        using (var f2 = new SolidBrush(Koyulas(renk, 0.6))) g.FillPolygon(f2, new[] { d, c, c0, d0 });
                        using (var f3 = new SolidBrush(renk)) g.FillPolygon(f3, new[] { a, bb, c, d });
                        using (var kalem = new Pen(Color.FromArgb(90, 40, 30, 60), 0.6f)) { g.DrawPolygon(kalem, new[] { a, bb, c, d }); g.DrawPolygon(kalem, new[] { bb, c, c0, b0 }); g.DrawPolygon(kalem, new[] { d, c, c0, d0 }); }
                    }
            }
            return b;
        }

        static Color Koyulas(Color c, double k) { return Color.FromArgb((int)(c.R * k), (int)(c.G * k), (int)(c.B * k)); }

        /// <summary>Çekirdek değerlerinin tablo resmi.</summary>
        public static Bitmap CekirdekTablosu(FiltreCekirdegi k, int ondalik = 0, string baslik = null)
        {
            string bicim = ondalik == 0 ? "0" : "0." + new string('0', ondalik);
            int gen = Math.Max(4, k.Deger.Max(v => v.ToString(bicim).Length) + 2);
            var satirlar = new List<string>();
            var renk = new List<Color>();
            if (baslik != null) { satirlar.Add(baslik); renk.Add(Color.FromArgb(91, 63, 140)); }
            for (int j = 0; j < k.Boyut; j++)
            {
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < k.Boyut; i++) sb.Append(k[i, j].ToString(bicim).PadLeft(gen));
                satirlar.Add(sb.ToString()); renk.Add(Color.Empty);
            }
            satirlar.Add("Toplam (bölen): " + k.Toplam.ToString(ondalik == 0 ? "0" : "0.####")); renk.Add(Color.FromArgb(119, 115, 107));
            return MetinResmi(satirlar, renk);
        }

        public static int TonDegeri(int x) { return Math.Max(0, Math.Min(255, x * 256 / HistGenislik)); }
    }
}
