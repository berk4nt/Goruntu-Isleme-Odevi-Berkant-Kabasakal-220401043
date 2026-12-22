using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;

namespace GoruntuIsleme.Cekirdek
{
    /// <summary>
    /// Kullanıcı kendi resmini yüklemeden de her ödev denenebilsin diye örnek resimler: programa gömülü gerçek
    /// fotoğraflar (kaynak ve lisanslar Resimler\KAYNAKLAR.txt) ve kodla çizilen birkaç test deseni.
    /// Bunlar yalnızca girdi üretir; işleme algoritması değildir.
    /// </summary>
    public static class Ornekler
    {
        public sealed class Tanim
        {
            public string Id { get; private set; }
            public string Ad { get; private set; }
            internal Func<Bitmap> Uret { get; private set; }
            /// <summary>Menüde gösterilmeyen, yalnız bir ödevin kullandığı sahne.</summary>
            public bool Gizli { get; private set; }

            internal Tanim(string id, string ad, Func<Bitmap> uret, bool gizli = false) { Id = id; Ad = ad; Uret = uret; Gizli = gizli; }
        }

        public static readonly Tanim[] Liste =
        {
            new Tanim("manzara", "Manzara (fotoğraf)", () => Gomulu("manzara.jpg")),
            new Tanim("yuz", "Portre (saç, kirpik)", () => Gomulu("yuz.jpg")),
            new Tanim("kamera", "Fotoğrafçı (gri)", () => Gomulu("kamera.png")),
            new Tanim("kahve", "Kahve fincanı", () => Gomulu("kahve.jpg")),
            new Tanim("kedi", "Kedi", () => Gomulu("kedi.jpg")),
            new Tanim("tabela", "Perspektifli satranç tahtası", () => Gomulu("tabela.jpg")),
            new Tanim("levha", "Yol tabelası", () => Gomulu("levha.jpg")),
            new Tanim("karanlik", "Karanlık (az pozlanmış) fotoğraf", () => Gomulu("karanlik.jpg")),
            new Tanim("celik", "Çelik köprü", () => Gomulu("celik.jpg")),
            new Tanim("paralar", "Madeni paralar (gri)", () => Gomulu("paralar.png")),
            new Tanim("tugla", "Tuğla duvar (desen)", () => Gomulu("tugla.png")),
            // Kodla üretilen test desenleri
            new Tanim("sekiller", "Test deseni: şekiller ve yazı", Sekiller),
            new Tanim("izgara", "Test deseni: ızgara", Izgara),
            new Tanim("spektrum", "Test deseni: renk spektrumu", RenkSpektrumu),
            // W8 ödevlerinin sahneleri (menüde görünmez)
            new Tanim("ceviz1", "Fotoğraf 1", () => { int c, f; return GoruntuIsleme.Odevler.W8.W8Sahneler.CevizFindik(1, out c, out f).Bitmap(); }, true),
            new Tanim("para1", "Fotoğraf 1", () => { System.Collections.Generic.List<GoruntuIsleme.Odevler.W8.ParaGercek> g; return GoruntuIsleme.Odevler.W8.W8Sahneler.ParaSahnesi(1, out g).Bitmap(); }, true),
            new Tanim("kisi", "Yeşil perde önünde kişi", () => Gomulu("kisi.jpg"), true),
            new Tanim("mor3a", "Mavi şekiller", () => GoruntuIsleme.Odevler.W8.W8Sahneler.Mor3(false).Bitmap(), true),
            // W9 ödevlerinin sahneleri (menüde görünmez)
            new Tanim("w9sokak", "Sokak (üretilen)", () => GoruntuIsleme.Odevler.W9.W9Sahneler.Hareket(0, false).Bitmap(), true),
            new Tanim("w9gece", "Gece sokağı (üretilen)", () => GoruntuIsleme.Odevler.W9.W9Sahneler.Gece(0, false).Bitmap(), true),
            new Tanim("w9bant", "Bant (üretilen)", () => GoruntuIsleme.Odevler.W9.W9Sahneler.Isik(0, false).Bitmap(), true),
            new Tanim("w9kagit", "Gölgeli yazılı kâğıt", () => { Resim a, b; byte[] m; GoruntuIsleme.Odevler.W9.YaziOkuma.Ornek(out a, out b, out m); return a.Bitmap(); }, true),
            new Tanim("w9kasik", "Gölgeli kâğıtta kaşık", () => { Resim a, b; byte[] m; GoruntuIsleme.Odevler.W9.BantUrunu.Ornek(out a, out b, out m); return a.Bitmap(); }, true),
            new Tanim("w9oda", "Işık açık oda (camda yansıma)", () => GoruntuIsleme.Odevler.W9.Yansima.OrnekAcik().Bitmap(), true),
        };

        static readonly Dictionary<string, Resim> Onbellek = new Dictionary<string, Resim>();

        /// <summary>Örnek resmin bir kopyasını verir (bilinmeyen kimlikte ilk örnek).</summary>
        public static Resim Al(string id)
        {
            Resim r;
            if (!Onbellek.TryGetValue(id, out r))
            {
                var t = Liste.FirstOrDefault(o => o.Id == id) ?? Liste[0];
                using (var b = t.Uret()) r = Resim.Bitmaptan(b);
                Onbellek[id] = r;
            }
            return r.Kopya();
        }

        /// <summary>Programa gömülü (EmbeddedResource) bir fotoğrafı 32 bit Bitmap olarak açar.</summary>
        public static Bitmap Gomulu(string dosya)
        {
            using (var st = typeof(Ornekler).Assembly.GetManifestResourceStream("GoruntuIsleme.Resimler." + dosya))
            {
                if (st == null) throw new InvalidOperationException("Gömülü resim bulunamadı: " + dosya);
                using (var ham = Image.FromStream(st))
                {
                    var b = new Bitmap(ham.Width, ham.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                    using (var g = Graphics.FromImage(b)) { g.DrawImage(ham, 0, 0, ham.Width, ham.Height); }
                    return b;
                }
            }
        }

        /// <summary>Yol tabelası örneğinde tabelanın köşeleri (sol üst, sağ üst, sol alt, sağ alt).</summary>
        public static PointF[] LevhaKoseleri()
        {
            return new[] { new PointF(60, 118), new PointF(742, 118), new PointF(60, 345), new PointF(742, 345) };
        }

        /// <summary>Satranç tahtası örneğinin köşeleri resimde (1 sol üst, 2 sağ üst, 3 sol alt, 4 sağ alt; tahtanın sol, üst, alt ve sağ köşesi).</summary>
        public static PointF[] TabelaKoseleri()
        {
            return new[] { new PointF(60, 347), new PointF(400, 150), new PointF(410, 548), new PointF(748, 317) };
        }

        static Color Hex(string h, int alfa = 255)
        {
            return Color.FromArgb(alfa, Convert.ToInt32(h.Substring(1, 2), 16), Convert.ToInt32(h.Substring(3, 2), 16), Convert.ToInt32(h.Substring(5, 2), 16));
        }

        static Graphics Tuval(Bitmap b)
        {
            var g = Graphics.FromImage(b);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            return g;
        }

        static void Daire(Graphics g, Brush f, float x, float y, float r) { g.FillEllipse(f, x - r, y - r, 2 * r, 2 * r); }

        static Bitmap RenkSpektrumu()
        {
            const int W = 512, H = 384;
            var r = new Resim(W, H);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    double ton = x * 360.0 / W, t = y / (double)(H - 1);
                    // üst yarı: tam doygun renkler, alt yarı: gri tonlara geçiş
                    int[] c = Hsv(ton, t < 0.5 ? 1 : 1 - (t - 0.5) * 2, t < 0.5 ? 1 : 1 - (t - 0.5) * 0.9);
                    r.SetPixel(x, y, c[0], c[1], c[2]);
                }
            return r.Bitmap();
        }

        static int[] Hsv(double h, double s, double v)
        {
            double c = v * s, hp = h / 60, x = c * (1 - Math.Abs(hp % 2 - 1)), r, g, b;
            if (hp < 1) { r = c; g = x; b = 0; }
            else if (hp < 2) { r = x; g = c; b = 0; }
            else if (hp < 3) { r = 0; g = c; b = x; }
            else if (hp < 4) { r = 0; g = x; b = c; }
            else if (hp < 5) { r = x; g = 0; b = c; }
            else { r = c; g = 0; b = x; }
            double m = v - c;
            return new[] { (int)Math.Round((r + m) * 255), (int)Math.Round((g + m) * 255), (int)Math.Round((b + m) * 255) };
        }

        static Bitmap Sekiller()
        {
            const int W = 512, H = 512;
            var bmp = new Bitmap(W, H);
            using (var g = Tuval(bmp))
            {
                using (var zemin = new LinearGradientBrush(new Point(0, 0), new Point(W, H), Hex("#202020"), Hex("#d8d8d8")))
                    g.FillRectangle(zemin, 0, 0, W, H);
                using (var f = new SolidBrush(Hex("#e74c3c"))) Daire(g, f, 140, 140, 80);
                using (var f = new SolidBrush(Hex("#27ae60"))) g.FillRectangle(f, 280, 70, 160, 140);
                using (var f = new SolidBrush(Hex("#2980b9"))) g.FillPolygon(f, new[] { new PointF(130, 290), new PointF(230, 460), new PointF(30, 460) });
                var durum = g.Save();
                g.TranslateTransform(370, 370);
                g.RotateTransform((float)(-0.5 * 180 / Math.PI));
                using (var f = new SolidBrush(Hex("#f1c40f"))) g.FillEllipse(f, -100, -60, 200, 120);
                g.Restore(durum);
                using (var p = new Pen(Color.White, 3)) g.DrawLine(p, 20, 250, 490, 250);
                using (var yazi = new Font("Segoe UI", 36, FontStyle.Bold, GraphicsUnit.Pixel))
                    g.DrawString("GÖRÜNTÜ", yazi, Brushes.White, 264, 241);
            }
            return bmp;
        }

        static Bitmap Izgara()
        {
            const int W = 512, H = 512;
            var bmp = new Bitmap(W, H);
            using (var g = Tuval(bmp))
            {
                g.Clear(Hex("#f4f1ea"));
                using (var p = new Pen(Hex("#333333"), 2))
                    for (int k = 0; k <= W; k += 24) { g.DrawLine(p, k, 0, k, H); g.DrawLine(p, 0, k, W, k); }
                using (var p = new Pen(Hex("#b03a2e"), 1))
                    for (int k = -H; k < W; k += 12) g.DrawLine(p, k, 0, k + H, H);
            }
            return bmp;
        }

    }
}
