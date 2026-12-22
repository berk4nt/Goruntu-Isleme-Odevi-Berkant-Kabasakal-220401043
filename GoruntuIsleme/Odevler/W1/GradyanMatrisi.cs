using System;
using System.Linq;
using System.Text;
using GoruntuIsleme.Arayuz;
using GoruntuIsleme.Cekirdek;

namespace GoruntuIsleme.Odevler.W1
{
    /// <summary>W1 Ödev 1: satırları 0…Max arasında artan A matrisinin görüntüsü (Max bir değişkene bağlı).</summary>
    public sealed class GradyanMatrisi : Odev
    {
        Sayi max, satir, sutun;

        public override bool GirisGerekli { get { return false; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            max = p.Sayi("Maksimum değer (Max)", 0, 100000, 255);
            satir = p.Sayi("Satır sayısı (m)", 1, 2000, 256);
            sutun = p.Sayi("Sütun sayısı (n)", 2, 2000, 256);
            p.Not("A(i, j) = round((j − 1) · Max / (n − 1)). Max 255'ten büyükse görüntüde 0…Max aralığı 0…255'e ölçeklenir; matrisin kendisi değişmez.");
        }

        public override void Calistir(Baglam b)
        {
            int Max = max.Tam, m = satir.Tam, n = sutun.Tam;

            // Matrisin kendisi
            var A = new int[m, n];
            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                    A[i, j] = (int)Math.Round(j * (double)Max / (n - 1));

            // Görüntüsü: sütun j = x, satır i = y
            var resim = new Resim(n, m);
            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                {
                    int g = Max == 0 ? 0 : (int)Math.Round(A[i, j] * 255.0 / Max);
                    resim.SetPixel(j, i, g, g, g);
                }
            b.Sonuc("A matrisinin görüntüsü", resim);

            // Matris önizlemesi (ilk, orta ve son sütunlar)
            int[] sutunlar = new[] { 0, 1, 2, n / 2, n - 2, n - 1 }.Where(v => v >= 0).Distinct().ToArray();
            int[] satirlar = new[] { 0, 1, m - 1 }.Where(v => v >= 0).Distinct().ToArray();
            b.Bilgi("A matrisi (" + m + "×" + n + "), Max = " + Max);
            var s = new StringBuilder("       ");
            for (int k = 0; k < sutunlar.Length; k++) s.Append(((k > 0 && sutunlar[k] - sutunlar[k - 1] > 1 ? "⋯ " : "") + "j=" + (sutunlar[k] + 1)).PadLeft(8));
            b.Bilgi(s.ToString());
            for (int k = 0; k < satirlar.Length; k++)
            {
                s.Clear();
                s.Append(("i=" + (satirlar[k] + 1)).PadRight(7));
                foreach (int j in sutunlar) s.Append(A[satirlar[k], j].ToString().PadLeft(8));
                b.Bilgi(s.ToString());
            }
            if (Max > 255) b.Bilgi("Max > 255: görüntüde değerler v · 255 / " + Max + " ile ölçeklendi.");
        }
    }
}
