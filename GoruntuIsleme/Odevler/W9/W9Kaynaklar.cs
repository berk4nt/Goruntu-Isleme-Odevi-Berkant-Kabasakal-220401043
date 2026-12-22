using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using GoruntuIsleme.Arayuz;
using GoruntuIsleme.Cekirdek;

namespace GoruntuIsleme.Odevler.W9
{
    /// <summary>
    /// W9 için kodla üretilen canlı sahneler (kamera yokken denemek için). Yalnız girdi üretir.
    /// Her fonksiyon (t saniye, bos) → 320×240 kare; bos = hareketli nesneler yok (boş sahne).
    /// </summary>
    public static class W9Sahneler
    {
        public const int W = 320, H = 240;

        static Color C(string hex, int alfa = 255) { return Color.FromArgb(alfa, ColorTranslator.FromHtml(hex)); }

        /// <summary>Tekrarlanabilir gürültü (kamera gürültüsü taklidi).</summary>
        static Resim Gurultu(Resim r, double genlik, int tohum)
        {
            long s = (tohum * 7919L) | 1;
            for (int i = 0; i < r.Piksel.Length; i++)
            {
                s = s * 16807 % 2147483647;
                double n = (s / 2147483647.0 * 2 - 1) * genlik; int p = r.Piksel[i];
                r.Piksel[i] = unchecked((int)0xFF000000) | (Resim.Sinirla(((p >> 16) & 255) + n) << 16) | (Resim.Sinirla(((p >> 8) & 255) + n) << 8) | Resim.Sinirla((p & 255) + n);
            }
            return r;
        }

        static Bitmap Tuval(out Graphics g)
        {
            var b = new Bitmap(W, H);
            g = Graphics.FromImage(b); g.SmoothingMode = SmoothingMode.AntiAlias;
            return b;
        }

        static Resim Bitir(Bitmap b, Graphics g) { g.Dispose(); var r = Resim.Bitmaptan(b); b.Dispose(); return r; }

        static void Sokak(Graphics g)
        {
            using (var b = new LinearGradientBrush(new Point(0, 0), new Point(0, 150), C("#6fa8dc"), C("#cfe2f3"))) g.FillRectangle(b, 0, 0, W, 150);
            using (var b = new SolidBrush(C("#9e9e9e"))) g.FillRectangle(b, 170, 40, 120, 110);
            using (var b = new SolidBrush(C("#5b7aa0"))) for (int y = 55; y < 140; y += 28) for (int x = 182; x < 280; x += 30) g.FillRectangle(b, x, y, 16, 16);
            using (var b = new SolidBrush(C("#7f8c8d"))) g.FillRectangle(b, 0, 150, W, 90);
            using (var b = new SolidBrush(C("#b7b7b7"))) g.FillRectangle(b, 0, 150, W, 18);
            using (var b = new SolidBrush(C("#ecf0f1"))) for (int x = 0; x < W; x += 40) g.FillRectangle(b, x, 200, 22, 3);
        }

        static void Agac(Graphics g, double t, bool salla)
        {
            using (var b = new SolidBrush(C("#6d4c41"))) g.FillRectangle(b, 56, 90, 12, 70);
            int[][] yap = { new[] { 62, 70, 30 }, new[] { 40, 88, 22 }, new[] { 86, 86, 22 }, new[] { 62, 46, 22 }, new[] { 48, 60, 18 }, new[] { 78, 60, 18 } };
            for (int k = 0; k < yap.Length; k++)
            {
                double dx = salla ? Math.Sin(t * 2.3 + k * 1.7) * 4.5 : 0, dy = salla ? Math.Cos(t * 1.9 + k) * 2.5 : 0; int r = yap[k][2];
                using (var b = new SolidBrush(C(k % 2 == 1 ? "#2e7d32" : "#388e3c"))) g.FillEllipse(b, (float)(yap[k][0] + dx - r), (float)(yap[k][1] + dy - r), 2 * r, 2 * r);
            }
        }

        static void Kisi(Graphics g, double x, double y, double t)
        {
            float X = (float)x, Y = (float)y, bacak = (float)(Math.Sin(t * 8) * 6);
            using (var k = new Pen(C("#263238"), 5) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            { g.DrawLine(k, X, Y + 30, X - bacak, Y + 52); g.DrawLine(k, X, Y + 30, X + bacak, Y + 52); }
            using (var b = new SolidBrush(C("#c0392b"))) g.FillRectangle(b, X - 8, Y + 6, 16, 26);
            using (var k = new Pen(C("#c0392b"), 4) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            { g.DrawLine(k, X - 7, Y + 10, X - 10 + bacak / 2, Y + 28); g.DrawLine(k, X + 7, Y + 10, X + 10 - bacak / 2, Y + 28); }
            using (var b = new SolidBrush(C("#f1c27d"))) g.FillEllipse(b, X - 7, Y - 7, 14, 14);
        }

        static void Araba(Graphics g, double x, double y)
        {
            float X = (float)x, Y = (float)y;
            using (var b = new SolidBrush(C("#1565c0"))) { g.FillRectangle(b, X, Y + 10, 76, 22); g.FillRectangle(b, X + 14, Y, 44, 14); }
            using (var b = new SolidBrush(C("#bbdefb"))) { g.FillRectangle(b, X + 18, Y + 3, 16, 9); g.FillRectangle(b, X + 38, Y + 3, 16, 9); }
            using (var b = new SolidBrush(C("#111111"))) { g.FillEllipse(b, X + 9, Y + 26, 14, 14); g.FillEllipse(b, X + 53, Y + 26, 14, 14); }
        }

        /// <summary>Hareketli kişi ve arabanın konumu (sahne 16 saniyede bir tekrarlar).</summary>
        public static void Aktorler(double t, out PointF? kisi, out PointF? araba)
        {
            double p = t % 16;
            kisi = p < 10 ? new PointF((float)(-20 + p * 36), 150) : (PointF?)null;
            araba = p > 8 && p < 15 ? new PointF((float)(340 - (p - 8) * 62), 178) : (PointF?)null;
        }

        /// <summary>Sokak: sallanan ağaç, uçan sinek, yürüyen kişi, geçen araba.</summary>
        public static Resim Hareket(double t, bool bos)
        {
            Graphics g; var b = Tuval(out g);
            Sokak(g); Agac(g, t, !bos);
            if (!bos)
            {
                PointF? k, a; Aktorler(t, out k, out a);
                if (a.HasValue) Araba(g, a.Value.X, a.Value.Y);
                if (k.HasValue) Kisi(g, k.Value.X, k.Value.Y, t);
                // sinek: küçük, düzensiz hareket
                double fx = 250 + Math.Sin(t * 3.1) * 30 + Math.Sin(t * 7.3) * 8, fy = 30 + Math.Cos(t * 2.7) * 15;
                g.FillEllipse(Brushes.Black, (float)fx - 1.6f, (float)fy - 1.6f, 3.2f, 3.2f);
            }
            return Gurultu(Bitir(b, g), 4, (int)Math.Floor(t * 12));
        }

        /// <summary>Gece: çok karanlık sokak, farları yanan araba.</summary>
        public static Resim Gece(double t, bool bos)
        {
            Graphics g; var b = Tuval(out g);
            Sokak(g); Agac(g, t, false);
            PointF? k, a; Aktorler(t, out k, out a);
            if (!bos && k.HasValue) Kisi(g, k.Value.X, k.Value.Y, t);
            if (!bos && a.HasValue) Araba(g, a.Value.X, a.Value.Y);
            var r = Bitir(b, g);
            // Gece: ışık %10'a iner, sokak lambasının çevresi biraz daha aydınlık
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int i = y * W + x, p = r.Piksel[i]; double lamba = 0.1 + 0.18 * Math.Exp(-((x - 140.0) * (x - 140) + (y - 120.0) * (y - 120)) / 4000);
                    r.Piksel[i] = unchecked((int)0xFF000000) | (Resim.Sinirla(((p >> 16) & 255) * lamba) << 16) | (Resim.Sinirla(((p >> 8) & 255) * lamba) << 8) | Resim.Sinirla((p & 255) * lamba * 1.1);
                }
            if (!bos && a.HasValue)
            {
                // farlar
                var bmp = r.Bitmap();
                using (var gg = Graphics.FromImage(bmp))
                using (var yol = new GraphicsPath())
                {
                    float cx = a.Value.X - 2, cy = a.Value.Y + 20;
                    yol.AddEllipse(cx - 40, cy - 40, 80, 80);
                    using (var br = new PathGradientBrush(yol) { CenterColor = Color.FromArgb(204, 255, 250, 200), SurroundColors = new[] { Color.FromArgb(0, 255, 250, 200) } }) gg.FillPath(br, yol);
                }
                r = Resim.Bitmaptan(bmp); bmp.Dispose();
            }
            return Gurultu(r, 3, (int)Math.Floor(t * 12));
        }

        /// <summary>Bant: ışık seviyesi ve gölge yavaşça değişir, ürünler bant üzerinde akar.</summary>
        public static Resim Isik(double t, bool bos)
        {
            Graphics g; var b = Tuval(out g);
            g.Clear(C("#d7d2c8"));
            using (var br = new SolidBrush(C("#bdb6a8"))) g.FillRectangle(br, 0, 60, W, 120);
            using (var br = new SolidBrush(C("#9c9484"))) for (int x = 10; x < W; x += 40) g.FillRectangle(br, x, 60, 3, 120);
            if (!bos)
            {
                float x = (float)(t * 45 % 440 - 90);
                using (var br = new SolidBrush(C("#4e5d6c"))) g.FillEllipse(br, x + 30 - 34, 120 - 22, 68, 44);
                using (var br = new SolidBrush(C("#3d4a57"))) g.FillRectangle(br, x + 50, 112, 45, 16);
            }
            var r = Bitir(b, g);
            double L = 0.5 + 0.5 * (0.5 + 0.5 * Math.Sin(t * 0.35)), sx = 160 + 130 * Math.Sin(t * 0.12);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int i = y * W + x, p = r.Piksel[i]; double k = L * (1 - 0.45 * Math.Exp(-Math.Pow((x - sx) / 55, 2)));
                    r.Piksel[i] = unchecked((int)0xFF000000) | (Resim.Sinirla(((p >> 16) & 255) * k) << 16) | (Resim.Sinirla(((p >> 8) & 255) * k) << 8) | Resim.Sinirla((p & 255) * k);
                }
            return Gurultu(r, 3, (int)Math.Floor(t * 12));
        }

        // ── İki resimli ödevlerin fotoğrafları ──

        const int PW = 480, PH = 360;

        /// <summary>Yandan mum ışığı + bir cismin yumuşak gölgesi.</summary>
        static double Aydinlatma(int x, int y)
        {
            double mum = 0.12 + 0.95 * Math.Exp(-((x + 40.0) * (x + 40) + (y - 60.0) * (y - 60)) / (2 * 300.0 * 300));
            // gölge: kâğıdın üzerine çapraz düşen bant
            double d = (x * 0.6 + y * 0.8 - 330) / 45;
            double golge = 1 - 0.55 * Math.Exp(-(d * d)) * (y > 120 ? 1 : 0.4);
            return Math.Min(1, mum * golge);
        }

        /// <summary>görüntü = ışık(x, y) × yüzey(x, y) + gürültü.</summary>
        static Resim Isikla(Resim yuzey, int tohum)
        {
            var o = new Resim(PW, PH); long s = tohum;
            for (int y = 0; y < PH; y++)
                for (int x = 0; x < PW; x++)
                {
                    int i = y * PW + x, p = yuzey.Piksel[i]; double L = Aydinlatma(x, y);
                    s = s * 16807 % 2147483647; double n = (s / 2147483647.0 * 2 - 1) * 3;
                    o.Piksel[i] = unchecked((int)0xFF000000) | (Resim.Sinirla(((p >> 16) & 255) * L + n) << 16) | (Resim.Sinirla(((p >> 8) & 255) * L * 0.97 + n) << 8) | Resim.Sinirla((p & 255) * L * 0.88 + n);
                }
            return o;
        }

        static Resim Ciz(int w, int h, Action<Graphics> ciz)
        {
            var b = new Bitmap(w, h);
            using (var g = Graphics.FromImage(b)) { g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias; ciz(g); }
            var r = Resim.Bitmaptan(b); b.Dispose();
            return r;
        }

        /// <summary>Gölgeli kâğıt: yazılı ve boş; maske: yazı pikselleri (1).</summary>
        public static void Kagit(out Resim yazili, out Resim bos, out byte[] maske)
        {
            var zemin = C("#f2f0ea");
            var bosYuzey = Ciz(PW, PH, g => g.Clear(zemin));
            var yaziYuzey = Ciz(PW, PH, g =>
            {
                g.Clear(zemin);
                using (var br = new SolidBrush(C("#1c1c22")))
                {
                    using (var f = new Font("Times New Roman", 26, FontStyle.Bold, GraphicsUnit.Pixel)) g.DrawString("Görüntü İşleme – Ödev 2", f, br, 36, 28);
                    string[] satirlar =
                    {
                        "Arka plan görüntüsü yazılı sayfadan çıkarıldığında",
                        "gölgenin etkisi büyük ölçüde ortadan kalkar ve",
                        "yazılar okunabilir hale gelir. Işık düzgün olmadığı",
                        "için koyu bölgelerde kontrast düşüktür; açık",
                        "bölgelerde ise harflerin arası dolabilir.",
                        "0123456789  ABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZ",
                    };
                    using (var f = new Font("Times New Roman", 17, GraphicsUnit.Pixel))
                        for (int k = 0; k < satirlar.Length; k++) g.DrawString(satirlar[k], f, br, 36, 84 + k * 30);
                }
                using (var k = new Pen(C("#1c1c22"), 3)) { g.DrawEllipse(k, 368, 268, 64, 64); g.DrawRectangle(k, 300, 270, 60, 60); }
            });
            maske = yaziYuzey.Piksel.Select(p => (byte)(((p >> 16) & 255) < 128 ? 1 : 0)).ToArray();
            yazili = Isikla(yaziYuzey, 11); bos = Isikla(bosYuzey, 23);
        }

        /// <summary>Gölgeli kâğıt üzerinde yassı cisim (kaşık): arka plan ve nesneli resim.</summary>
        public static void Kasik(out Resim nesneli, out Resim arka, out byte[] maske)
        {
            var zemin = C("#efede6");
            var bosYuzey = Ciz(PW, PH, g => g.Clear(zemin));
            var nesneYuzey = Ciz(PW, PH, g =>
            {
                g.Clear(zemin);
                g.TranslateTransform(250, 200); g.RotateTransform((float)(-0.5 * 180 / Math.PI));
                using (var br = new SolidBrush(C("#7d8590"))) { g.FillEllipse(br, -138, -30, 96, 60); g.FillRectangle(br, -45, -7, 190, 14); g.FillEllipse(br, 134, -10, 32, 20); }
                using (var br = new SolidBrush(C("#a3abb5"))) g.FillEllipse(br, -125, -20, 60, 28);
            });
            maske = nesneYuzey.Piksel.Select(p => (byte)(((p >> 16) & 255) < 200 ? 1 : 0)).ToArray();
            arka = Isikla(bosYuzey, 5); nesneli = Isikla(nesneYuzey, 6);
        }

        public static readonly Rectangle Cam = new Rectangle(150, 50, 200, 170);

        /// <summary>Cam kenarındaki oda: ışık kapalı (dışarısı net) ve açık (camda oda yansıması).</summary>
        public static void Oda(out Resim kapali, out Resim acik)
        {
            var disari = Ciz(PW, PH, g =>
            {
                g.Clear(C("#0f1b2d"));
                using (var br = new SolidBrush(C("#26354d"))) { g.FillRectangle(br, 150, 120, 90, 100); g.FillRectangle(br, 255, 90, 95, 130); }
                using (var br = new SolidBrush(C("#ffd166")))
                {
                    for (int y = 130; y < 210; y += 22) for (int x = 160; x < 230; x += 24) g.FillRectangle(br, x, y, 12, 12);
                    for (int y = 100; y < 210; y += 22) for (int x = 265; x < 340; x += 24) if ((x + y) % 3 != 0) g.FillRectangle(br, x, y, 12, 12);
                }
                using (var br = new SolidBrush(C("#e0e0e0"))) g.FillEllipse(br, 310, 60, 20, 20);
            });
            var oda = Ciz(PW, PH, g =>
            {
                g.Clear(C("#d9c7a8"));
                using (var br = new SolidBrush(C("#8d6e63"))) g.FillRectangle(br, 0, 290, PW, 70);
                using (var br = new SolidBrush(C("#6a8caf"))) { g.FillRectangle(br, 20, 230, 130, 60); g.FillRectangle(br, 20, 205, 25, 85); }
                using (var br = new SolidBrush(C("#4caf50"))) g.FillEllipse(br, 392, 202, 56, 56);
                using (var br = new SolidBrush(C("#795548"))) g.FillRectangle(br, 405, 255, 30, 40);
                using (var br = new SolidBrush(C("#fff3c4"))) g.FillEllipse(br, 68, 18, 44, 44);
                using (var br = new SolidBrush(C("#5d4037"))) g.FillRectangle(br, Cam.X - 10, Cam.Y - 10, Cam.Width + 20, Cam.Height + 20);
            });
            Func<bool, Resim> yap = isik =>
            {
                var o = new Resim(PW, PH);
                for (int y = 0; y < PH; y++)
                    for (int x = 0; x < PW; x++)
                    {
                        int i = y * PW + x; var c = new double[3];
                        bool camda = Cam.Contains(x, y);
                        for (int k = 0; k < 3; k++)
                        {
                            int s = 16 - 8 * k;
                            if (camda)
                            {
                                c[k] = (disari.Piksel[i] >> s) & 255;
                                // camda odanın aynadaki görüntüsü (yatay ters) %40 oranında eklenir
                                if (isik) c[k] += 0.4 * ((oda.Piksel[y * PW + PW - 1 - x] >> s) & 255);
                            }
                            else c[k] = ((oda.Piksel[i] >> s) & 255) * (isik ? 1 : 0.07);
                        }
                        o.Piksel[i] = unchecked((int)0xFF000000) | (Resim.Sinirla(c[0]) << 16) | (Resim.Sinirla(c[1]) << 8) | Resim.Sinirla(c[2]);
                    }
                return o;
            };
            kapali = yap(false); acik = yap(true);
        }
    }

    /// <summary>
    /// Video for Windows (avicap32) ile webcam: her karede sürücüden bir kare istenir ve geçici bir BMP dosyasına
    /// yazdırılıp okunur. Ek kütüphane gerektirmez; çoğu USB/dizüstü kamerası bu arayüzle çalışır.
    /// </summary>
    sealed class Kamera : IDisposable
    {
        [DllImport("avicap32.dll", CharSet = CharSet.Ansi)]
        static extern IntPtr capCreateCaptureWindowA(string ad, int stil, int x, int y, int w, int h, IntPtr ebeveyn, int id);
        [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int msg, IntPtr w, IntPtr l);
        [DllImport("user32.dll", CharSet = CharSet.Ansi)] static extern IntPtr SendMessage(IntPtr h, int msg, IntPtr w, string l);
        [DllImport("user32.dll")] static extern bool DestroyWindow(IntPtr h);

        const int WM_CAP = 0x400, CONNECT = WM_CAP + 10, DISCONNECT = WM_CAP + 11, SAVEDIB = WM_CAP + 25, GRAB_NOSTOP = WM_CAP + 61;
        IntPtr pencere;
        readonly string dosya = Path.Combine(Path.GetTempPath(), "goruntuisleme_kamera.bmp");

        public static Kamera Ac(IntPtr ebeveyn, out string hata)
        {
            hata = null;
            try
            {
                var k = new Kamera { pencere = capCreateCaptureWindowA("kamera", 0x40000000, 0, 0, 320, 240, ebeveyn, 0) };
                if (k.pencere == IntPtr.Zero || SendMessage(k.pencere, CONNECT, IntPtr.Zero, IntPtr.Zero) == IntPtr.Zero)
                {
                    k.Dispose(); hata = "Kamera bulunamadı ya da başka bir program kullanıyor."; return null;
                }
                return k;
            }
            catch (Exception e) when (e is DllNotFoundException || e is EntryPointNotFoundException) { hata = "Bu Windows'ta kamera arayüzü (avicap32) yok."; return null; }
        }

        public Resim Kare(int w, int h)
        {
            if (pencere == IntPtr.Zero) return null;
            SendMessage(pencere, GRAB_NOSTOP, IntPtr.Zero, IntPtr.Zero);
            SendMessage(pencere, SAVEDIB, IntPtr.Zero, dosya);
            try
            {
                using (var ms = new MemoryStream(File.ReadAllBytes(dosya)))
                using (var b = new Bitmap(ms))
                    return Resim.Bitmaptan(b).Boyutlandir(w, h);
            }
            catch (Exception e) when (e is IOException || e is ArgumentException) { return null; }
        }

        public void Dispose()
        {
            if (pencere == IntPtr.Zero) return;
            SendMessage(pencere, DISCONNECT, IntPtr.Zero, IntPtr.Zero);
            DestroyWindow(pencere);
            pencere = IntPtr.Zero;
            try { File.Delete(dosya); } catch (IOException) { }
        }
    }

    /// <summary>
    /// Canlı kare kaynağı: kodla üretilen sahne, webcam ya da sabit giriş resmi. Her karede kare, ödevin giriş
    /// resmi yapılır (giriş kutusunda görünür) ve ödev yeniden çalışır. Boş sahne (arka plan) "Boş sahneyi al" ile
    /// yakalanır; üretilen sahnede nesnesiz kare çizilir.
    /// </summary>
    sealed class CanliKaynak
    {
        public delegate Resim SahneUret(double t, bool bos);
        readonly SahneUret sahne; readonly string sahneAdi; readonly bool resimSecenegi;
        readonly Timer zaman = new Timer { Interval = 1000 / 12 };
        Odev odev; Secim kaynak; Kaydirici hiz; Label durum;
        Kamera kamera; int sonKaynak = -1;
        bool calisiyor = true;

        public double T { get; private set; }
        public Resim Arka { get; private set; }
        public Resim SonKare { get; private set; }
        public bool Uretilen { get { return kaynak.Indeks == 0; } }
        public bool SabitResim { get { return resimSecenegi && kaynak.Indeks == 2; } }
        /// <summary>Her yeni karede, kare giriş resmi yapılmadan önce çağrılır (kareler arası durum tutan işlemler için).</summary>
        public Action<Resim, Resim, double> KareGeldi;

        public CanliKaynak(SahneUret sahne, string sahneAdi, bool resimSecenegi = false)
        {
            this.sahne = sahne; this.sahneAdi = sahneAdi; this.resimSecenegi = resimSecenegi;
            zaman.Tick += (s, e) => Tik();
        }

        public void AyarlariKur(AyarPaneli p, Odev o)
        {
            odev = o;
            kaynak = resimSecenegi ? p.Secim("Kaynak", sahneAdi, "Webcam", "Giriş resmi (sabit)") : p.Secim("Kaynak", sahneAdi, "Webcam");
            p.Dugmeler(Tuple.Create<string, Action>("❚❚ Durdur / ▶ Oynat", () => calisiyor = !calisiyor), Tuple.Create<string, Action>("Boş sahneyi al", BosSahneyiAl));
            hiz = p.Kaydirici("Sahne hızı (üretilen sahnede)", 1, 12, 4, 4);
            durum = p.Not("");
            Arka = sahne(0, true); T = 0;
            zaman.Start();
        }

        void BosSahneyiAl()
        {
            if (Uretilen) Arka = sahne(T, true);
            else if (SonKare != null) Arka = SonKare.Kopya();
        }

        void Yaz(string s) { if (durum != null && durum.Text != s) { durum.Text = s; AyarPaneli.NotYuksekligi(durum); } }

        void Tik()
        {
            if (odev == null || odev.GirisIstegi == null) return;
            if (kaynak.Indeks != sonKaynak)
            {
                sonKaynak = kaynak.Indeks; T = 0;
                if (kamera != null) { kamera.Dispose(); kamera = null; }
                Arka = Uretilen ? sahne(0, true) : null;
                if (kaynak.Indeks == 1)
                {
                    string hata;
                    kamera = Kamera.Ac(Form.ActiveForm != null ? Form.ActiveForm.Handle : IntPtr.Zero, out hata);
                    Yaz(hata ?? "Görüntü yalnız bu bilgisayarda işlenir. Önce sahne boşken \"Boş sahneyi al\" düğmesine basın.");
                }
                else Yaz(SabitResim ? "Resim Aç ile kendi resminizi seçin." : "");
            }
            if (!calisiyor || SabitResim) return;
            Resim kare;
            if (Uretilen) { T += hiz.Ondalik / 12.0; kare = sahne(T, false); }
            else { kare = kamera != null ? kamera.Kare(W9Sahneler.W, W9Sahneler.H) : null; if (kare == null) return; }
            SonKare = kare;
            if (KareGeldi != null && Arka != null) KareGeldi(kare, Arka, T);
            odev.GirisIstegi(kare, Uretilen ? sahneAdi + " · " + T.ToString("0.0") + " sn" : "Webcam");
        }

        public void Kapat()
        {
            zaman.Stop(); zaman.Dispose();
            if (kamera != null) { kamera.Dispose(); kamera = null; }
        }
    }

    /// <summary>İki resimli ödevler için ortak giriş: kodla üretilen örnek çift (doğruluk maskesiyle) ya da giriş + ikinci resim.</summary>
    sealed class IkiResim
    {
        Secim tur; Resim ikinci; Label ad;
        public bool Ornek { get { return tur.Indeks == 0; } }

        public void AyarlariKur(AyarPaneli p, string ikinciAd)
        {
            tur = p.Secim("Resimler", "Örnek çift", "Giriş resmi + ikinci resim");
            p.Dugme(ikinciAd + " aç…", () =>
            {
                using (var d = new OpenFileDialog { Filter = "Resimler|*.bmp;*.png;*.jpg;*.jpeg;*.gif;*.tif;*.tiff|Tüm dosyalar|*.*", Title = ikinciAd })
                    if (d.ShowDialog() == DialogResult.OK)
                        try
                        {
                            using (var b = new Bitmap(d.FileName)) ikinci = Resim.Bitmaptan(b);
                            ad.Text = ikinciAd + ": " + Path.GetFileName(d.FileName);
                            tur.Indeks = 1;
                        }
                        catch (ArgumentException) { ad.Text = "Resim açılamadı."; }
            });
            ad = p.Not(ikinciAd + ": seçilmedi (örnek çift kullanılır)");
        }

        /// <summary>Kendi resimlerde ikinci resim birincinin boyutuna getirilir; seçilmemişse null.</summary>
        public Resim Ikinci(Resim a) { return ikinci == null ? null : ikinci.Boyutlandir(a.Genislik, a.Yukseklik); }
    }
}
