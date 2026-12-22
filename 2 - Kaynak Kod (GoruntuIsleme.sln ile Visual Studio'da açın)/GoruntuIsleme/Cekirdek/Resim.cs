using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace GoruntuIsleme.Cekirdek
{
    /// <summary>
    /// Piksellerine hızlı erişilen resim. Hocanın slaytlarındaki Bitmap.GetPixel / SetPixel kalıbıyla
    /// aynı adlı yöntemleri vardır; fark, piksellerin bellekte bir dizide tutulmasıdır
    /// (Bitmap.GetPixel her çağrıda kilitleme yaptığından büyük resimlerde çok yavaştır).
    /// Hazır görüntü işleme kütüphanesi kullanılmaz; bütün algoritmalar bu dizi üzerinde elle yazılır.
    /// </summary>
    public sealed class Resim
    {
        public readonly int Genislik;
        public readonly int Yukseklik;
        /// <summary>Satır satır pikseller, her biri 0xAARRGGBB biçiminde.</summary>
        public readonly int[] Piksel;

        public Resim(int genislik, int yukseklik)
        {
            Genislik = genislik;
            Yukseklik = yukseklik;
            Piksel = new int[genislik * yukseklik];
            for (int i = 0; i < Piksel.Length; i++) Piksel[i] = unchecked((int)0xFF000000);
        }

        public static Resim Bitmaptan(Bitmap kaynak)
        {
            var r = new Resim(kaynak.Width, kaynak.Height);
            using (var b32 = new Bitmap(kaynak.Width, kaynak.Height, PixelFormat.Format32bppArgb))
            {
                using (var g = Graphics.FromImage(b32)) g.DrawImage(kaynak, 0, 0, kaynak.Width, kaynak.Height);
                var veri = b32.LockBits(new Rectangle(0, 0, r.Genislik, r.Yukseklik), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                for (int y = 0; y < r.Yukseklik; y++)
                    Marshal.Copy(veri.Scan0 + y * veri.Stride, r.Piksel, y * r.Genislik, r.Genislik);
                b32.UnlockBits(veri);
            }
            return r;
        }

        public Bitmap Bitmap()
        {
            var b = new Bitmap(Genislik, Yukseklik, PixelFormat.Format32bppArgb);
            var veri = b.LockBits(new Rectangle(0, 0, Genislik, Yukseklik), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            for (int y = 0; y < Yukseklik; y++)
                Marshal.Copy(Piksel, y * Genislik, veri.Scan0 + y * veri.Stride, Genislik);
            b.UnlockBits(veri);
            return b;
        }

        public Resim Kopya()
        {
            var r = new Resim(Genislik, Yukseklik);
            Array.Copy(Piksel, r.Piksel, Piksel.Length);
            return r;
        }

        /// <summary>
        /// Resmi verilen boyuta getirir (GDI+ ile). Yalnızca ödevin istediği giriş boyutunu sağlamak içindir
        /// (ör. W1 Ödev 3'teki 1000×1000 resim); ödev algoritmalarında kullanılmaz.
        /// </summary>
        public Resim Boyutlandir(int genislik, int yukseklik)
        {
            if (genislik == Genislik && yukseklik == Yukseklik) return Kopya();
            using (var kaynak = Bitmap())
            using (var hedef = new Bitmap(genislik, yukseklik, PixelFormat.Format32bppArgb))
            {
                using (var g = Graphics.FromImage(hedef))
                {
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                    g.DrawImage(kaynak, 0, 0, genislik, yukseklik);
                }
                return Bitmaptan(hedef);
            }
        }

        /// <summary>Ağırlıklı gri değer: 0,299·R + 0,587·G + 0,114·B (gözün renklere duyarlılığına göre).</summary>
        public int Luma(int x, int y)
        {
            int p = Piksel[y * Genislik + x];
            return (int)Math.Round(0.299 * ((p >> 16) & 255) + 0.587 * ((p >> 8) & 255) + 0.114 * (p & 255));
        }

        public bool Icinde(int x, int y) { return x >= 0 && y >= 0 && x < Genislik && y < Yukseklik; }

        // ── Hocanın kodlarındaki adlarla piksel okuma/yazma ──

        public Color GetPixel(int x, int y) { return Color.FromArgb(Piksel[y * Genislik + x]); }

        public void SetPixel(int x, int y, Color renk) { Piksel[y * Genislik + x] = renk.ToArgb(); }

        public void SetPixel(int x, int y, int r, int g, int b)
        {
            Piksel[y * Genislik + x] = unchecked((int)0xFF000000) | (Sinirla(r) << 16) | (Sinirla(g) << 8) | Sinirla(b);
        }

        public int R(int x, int y) { return (Piksel[y * Genislik + x] >> 16) & 255; }
        public int G(int x, int y) { return (Piksel[y * Genislik + x] >> 8) & 255; }
        public int B(int x, int y) { return Piksel[y * Genislik + x] & 255; }

        /// <summary>Gri değer: hocanın kullandığı (R+G+B)/3 ortalaması.</summary>
        public int Gri(int x, int y)
        {
            int p = Piksel[y * Genislik + x];
            return (((p >> 16) & 255) + ((p >> 8) & 255) + (p & 255)) / 3;
        }

        public static int Sinirla(int v) { return v < 0 ? 0 : v > 255 ? 255 : v; }
        public static int Sinirla(double v) { return v < 0 ? 0 : v > 255 ? 255 : (int)Math.Round(v); }
    }
}
