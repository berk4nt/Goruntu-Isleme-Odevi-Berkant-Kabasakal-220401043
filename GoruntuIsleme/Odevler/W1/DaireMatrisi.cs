using System;
using GoruntuIsleme.Arayuz;
using GoruntuIsleme.Cekirdek;

namespace GoruntuIsleme.Odevler.W1
{
    /// <summary>W1 Ödev 2: A(i,j) = 1 eğer (i−N/2)² + (j−N/2)² &lt; eşik, değilse 0. N bir değişkene bağlı.</summary>
    public sealed class DaireMatrisi : Odev
    {
        Sayi boyut, esik;

        public override bool GirisGerekli { get { return false; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            boyut = p.Sayi("N (matris boyutu)", 2, 2048, 512);
            esik = p.Sayi("Eşik (yarıçap²)", 0, 1000000, 100);
            p.Not("i, j = 1 … N (slayttaki gibi 1'den başlar). 1 → beyaz, 0 → siyah.");
        }

        public override void Calistir(Baglam b)
        {
            int N = boyut.Tam;
            double esikDeger = esik.Ondalik, merkez = N / 2.0;
            var resim = new Resim(N, N);
            int birler = 0;
            for (int i = 1; i <= N; i++)
                for (int j = 1; j <= N; j++)
                {
                    int A = (i - merkez) * (i - merkez) + (j - merkez) * (j - merkez) < esikDeger ? 1 : 0;
                    birler += A;
                    int v = A * 255;
                    resim.SetPixel(j - 1, i - 1, v, v, v);
                }
            b.Sonuc(N + "×" + N + " matrisin görüntüsü", resim);
            b.Bilgi("Merkez = N/2 = " + merkez);
            b.Bilgi("Yarıçap = √" + esikDeger + " ≈ " + Math.Sqrt(esikDeger).ToString("0.00") + " piksel");
            b.Bilgi("Değeri 1 olan eleman sayısı: " + birler + "   (πr² ≈ " + (Math.PI * esikDeger).ToString("0.0") + ")");
        }
    }
}
