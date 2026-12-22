using System;

namespace GoruntuIsleme.Cekirdek
{
    /// <summary>
    /// W7 Araştırma – İçerik tabanlı ölçekleme (seam carving, Avidan &amp; Shamir 2007).
    /// Enerji: Sobel |Gx| + |Gy|. Dikiş: her satırdan bir piksel alan, komşu satırlarda en fazla 1 piksel kayan,
    /// toplam enerjisi en küçük yol. Dinamik programlama ile bulunur:
    ///   M(x, y) = e(x, y) + min(M(x−1, y−1), M(x, y−1), M(x+1, y−1))
    /// </summary>
    public static class Dikis
    {
        /// <summary>Çalışma resmi: piksel, gri ve her pikselin orijinal resimdeki indeksi.</summary>
        sealed class Is
        {
            public int W, H;
            public int[] Piksel, Orijinal;
            public float[] Gri;
        }

        public static float[] Enerji(float[] gri, int W, int H)
        {
            var e = new float[W * H];
            for (int y = 0; y < H; y++)
            {
                int ym = y > 0 ? y - 1 : 0, yp = y < H - 1 ? y + 1 : H - 1;
                for (int x = 0; x < W; x++)
                {
                    int xm = x > 0 ? x - 1 : 0, xp = x < W - 1 ? x + 1 : W - 1;
                    float P1 = gri[ym * W + xm], P2 = gri[ym * W + x], P3 = gri[ym * W + xp], P4 = gri[y * W + xm], P6 = gri[y * W + xp];
                    float P7 = gri[yp * W + xm], P8 = gri[yp * W + x], P9 = gri[yp * W + xp];
                    float gx = -P1 + P3 - 2 * P4 + 2 * P6 - P7 + P9, gy = P1 + 2 * P2 + P3 - P7 - 2 * P8 - P9;
                    e[y * W + x] = Math.Abs(gx) + Math.Abs(gy);
                }
            }
            return e;
        }

        /// <summary>Birikimli enerji haritası M ve en küçük dikişin her satırdaki x konumu.</summary>
        public static int[] DikisBul(float[] e, int W, int H, out float[] M)
        {
            M = new float[W * H];
            Array.Copy(e, M, W);
            for (int y = 1; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int r = (y - 1) * W; float m = M[r + x];
                    if (x > 0 && M[r + x - 1] < m) m = M[r + x - 1];
                    if (x < W - 1 && M[r + x + 1] < m) m = M[r + x + 1];
                    M[y * W + x] = e[y * W + x] + m;
                }
            // Son satırdaki en küçükten geriye doğru izle
            var dikis = new int[H]; int bx = 0;
            for (int x = 1; x < W; x++) if (M[(H - 1) * W + x] < M[(H - 1) * W + bx]) bx = x;
            dikis[H - 1] = bx;
            for (int y = H - 2; y >= 0; y--)
            {
                int px = dikis[y + 1], r = y * W, best = px;
                if (px > 0 && M[r + px - 1] < M[r + best]) best = px - 1;
                if (px < W - 1 && M[r + px + 1] < M[r + best]) best = px + 1;
                dikis[y] = best;
            }
            return dikis;
        }

        static Is Kaldir(Is w, int[] dikis)
        {
            int nW = w.W - 1;
            var c = new Is { W = nW, H = w.H, Piksel = new int[nW * w.H], Orijinal = new int[nW * w.H], Gri = new float[nW * w.H] };
            for (int y = 0; y < w.H; y++)
                for (int x = 0, nx = 0; x < w.W; x++)
                {
                    if (x == dikis[y]) continue;
                    int i = y * w.W + x, j = y * nW + nx++;
                    c.Piksel[j] = w.Piksel[i]; c.Orijinal[j] = w.Orijinal[i]; c.Gri[j] = w.Gri[i];
                }
            return c;
        }

        static Is Cevir(Is w)
        {
            var c = new Is { W = w.H, H = w.W, Piksel = new int[w.Piksel.Length], Orijinal = new int[w.Piksel.Length], Gri = new float[w.Piksel.Length] };
            for (int y = 0; y < w.H; y++)
                for (int x = 0; x < w.W; x++)
                {
                    int i = y * w.W + x, j = x * w.H + y;
                    c.Piksel[j] = w.Piksel[i]; c.Orijinal[j] = w.Orijinal[i]; c.Gri[j] = w.Gri[i];
                }
            return c;
        }

        /// <summary>Dikey dikişleri kaldırır; kaldırılan her pikselin orijinal indeksi isaret dizisinde işaretlenir.</summary>
        static Is DikeyOy(Is w, int n, bool[] isaret)
        {
            for (int k = 0; k < n && w.W > 2; k++)
            {
                float[] M;
                var d = DikisBul(Enerji(w.Gri, w.W, w.H), w.W, w.H, out M);
                for (int y = 0; y < w.H; y++) isaret[w.Orijinal[y * w.W + d[y]]] = true;
                w = Kaldir(w, d);
            }
            return w;
        }

        public static Resim Oy(Resim src, int nDikey, int nYatay, out Resim dikisler, out Resim enerji, out Resim birikimli)
        {
            int W = src.Genislik, H = src.Yukseklik;
            var w = new Is { W = W, H = H, Piksel = (int[])src.Piksel.Clone(), Orijinal = new int[W * H], Gri = new float[W * H] };
            for (int i = 0; i < W * H; i++)
            {
                int p = src.Piksel[i];
                w.Orijinal[i] = i; w.Gri[i] = (((p >> 16) & 255) + ((p >> 8) & 255) + (p & 255)) / 3f;
            }
            // Enerji haritası ve birikimli harita (orijinal resim için)
            var e = Enerji(w.Gri, W, H); float[] M; DikisBul(e, W, H, out M);
            float eMax = 1, mMax = 1;
            foreach (var v in e) eMax = Math.Max(eMax, v);
            foreach (var v in M) mMax = Math.Max(mMax, v);
            enerji = Kenar.Resme(new GriResim(W, H, e), 255.0 / eMax * 2);
            birikimli = Kenar.Resme(new GriResim(W, H, M), 255.0 / mMax);

            bool[] dikey = new bool[W * H], yatay = new bool[W * H];
            w = DikeyOy(w, nDikey, dikey);
            // Yatay dikişler: resim çevrilir, dikey dikiş kaldırılır, geri çevrilir (orijinal indeks birlikte taşınır)
            if (nYatay > 0) w = Cevir(DikeyOy(Cevir(w), nYatay, yatay));

            dikisler = src.Kopya();
            for (int i = 0; i < W * H; i++)
                if (dikey[i]) dikisler.Piksel[i] = unchecked((int)0xFFFF0000);
                else if (yatay[i]) dikisler.Piksel[i] = unchecked((int)0xFF0050FF);
            var c = new Resim(w.W, w.H);
            Array.Copy(w.Piksel, c.Piksel, c.Piksel.Length);
            return c;
        }
    }
}
