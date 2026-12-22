using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace GoruntuIsleme.Cekirdek
{
    /// <summary>
    /// Çokgen işlemleri – W2 Ödev 6b: bir nokta kapalı bir çokgenin içinde mi?
    /// Işın atma (ray casting): noktadan sağa yatay bir ışın gönderilir ve çokgenin kaç kenarını kestiği sayılır.
    /// Tek sayıda kesişme → içeride, çift sayıda → dışarıda.
    /// </summary>
    public static class Cokgen
    {
        public static bool Icinde(double px, double py, IList<PointF> c)
        {
            bool icinde = false;
            for (int i = 0, j = c.Count - 1; i < c.Count; j = i++)
            {
                PointF a = c[i], b = c[j];
                // Kenar, noktanın y seviyesini kesiyor mu? (bir uç üstte, diğeri altta olmalı)
                if ((a.Y > py) != (b.Y > py))
                {
                    // Kesişme noktasının x koordinatı (doğru denkleminden)
                    double xKesisim = a.X + (py - a.Y) * (b.X - a.X) / (b.Y - a.Y);
                    if (px < xKesisim) icinde = !icinde;
                }
            }
            return icinde;
        }

        /// <summary>Resim boyutunda maske: çokgen içindeki pikseller true (piksel merkezi test edilir).</summary>
        public static bool[] Maske(int w, int h, IList<PointF> c)
        {
            var m = new bool[w * h];
            if (c.Count < 3) return m;
            int x0 = Math.Max(0, (int)Math.Floor(c.Min(p => p.X))), x1 = Math.Min(w - 1, (int)Math.Ceiling(c.Max(p => p.X)));
            int y0 = Math.Max(0, (int)Math.Floor(c.Min(p => p.Y))), y1 = Math.Min(h - 1, (int)Math.Ceiling(c.Max(p => p.Y)));
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                    if (Icinde(x + 0.5, y + 0.5, c)) m[y * w + x] = true;
            return m;
        }
    }
}
