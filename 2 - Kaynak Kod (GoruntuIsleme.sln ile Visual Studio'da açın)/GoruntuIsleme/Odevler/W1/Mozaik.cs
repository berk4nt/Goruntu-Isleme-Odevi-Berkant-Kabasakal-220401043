using System;
using System.Windows.Forms;
using GoruntuIsleme.Arayuz;
using GoruntuIsleme.Cekirdek;

namespace GoruntuIsleme.Odevler.W1
{
    /// <summary>W1 Ödev 4: renkli resmi griye çevirip s×s mozaiklere bölme; her mozaiğin ortalamasından küçük resim.</summary>
    public sealed class Mozaik : Odev
    {
        static readonly int[] Boyutlar = { 2, 5, 10, 25 };
        Secim boyut;
        int seciliI = -1, seciliJ = -1, oncekiBoyut;

        public override void AyarlariKur(AyarPaneli p)
        {
            boyut = p.Secim("Mozaik boyutu (piksel)", "2", "5", "10", "25");
            boyut.Indeks = 2;
            p.Not("Mozaik resmine tıklayın: tıklanan mozaiğin (i, j) indisi ve gri değeri Sonuç bilgisi kutusunda görünür, gri resimde kırmızıyla çerçevelenir.");
        }

        public override bool CikisTiklandi(int sonuc, int x, int y, MouseButtons tus)
        {
            if (sonuc != 0) return false;
            seciliI = x; seciliJ = y;
            return true;
        }

        public override void Calistir(Baglam b)
        {
            int s = Boyutlar[boyut.Indeks];
            if (s != oncekiBoyut) { seciliI = seciliJ = -1; oncekiBoyut = s; }
            var giris = b.Giris;

            // 1) Ağırlıklı ortalama ile gri resim
            var gri = new Resim(giris.Genislik, giris.Yukseklik);
            for (int y = 0; y < giris.Yukseklik; y++)
                for (int x = 0; x < giris.Genislik; x++)
                {
                    int v = giris.Luma(x, y);
                    gri.SetPixel(x, y, v, v, v);
                }

            // 2) s×s bloklara böl, her bloğun ortalamasını tek piksel yap (kenarda tam dolmayan bloklar içindeki pikselleri ortalar)
            int sutun = (gri.Genislik + s - 1) / s, satir = (gri.Yukseklik + s - 1) / s;
            var mozaik = new Resim(sutun, satir);
            var degerler = new int[sutun, satir];
            for (int j = 0; j < satir; j++)
                for (int i = 0; i < sutun; i++)
                {
                    int toplam = 0, adet = 0;
                    for (int y = j * s; y < Math.Min(gri.Yukseklik, (j + 1) * s); y++)
                        for (int x = i * s; x < Math.Min(gri.Genislik, (i + 1) * s); x++)
                        {
                            toplam += gri.R(x, y);
                            adet++;
                        }
                    int ort = (int)Math.Round(toplam / (double)adet);
                    degerler[i, j] = ort;
                    mozaik.SetPixel(i, j, ort, ort, ort);
                }

            bool secili = seciliI >= 0 && seciliI < sutun && seciliJ >= 0 && seciliJ < satir;
            if (secili) Cerceve(gri, seciliI * s, seciliJ * s, s, Math.Max(2, s / 5));

            b.Sonuc("Mozaik (" + s + "×" + s + " ortalama)", mozaik);
            b.Sonuc("Gri resim", gri);
            b.Bilgi("Mozaik: " + sutun + "×" + satir + "   (gri resim " + gri.Genislik + "×" + gri.Yukseklik + ")");
            if (secili)
            {
                b.Bilgi("(i, j) = (" + seciliI + ", " + seciliJ + ")");
                b.Bilgi("Gri seviye = " + degerler[seciliI, seciliJ]);
                b.Bilgi("Kapsadığı alan: x " + seciliI * s + "…" + Math.Min(gri.Genislik - 1, seciliI * s + s - 1) + ", y " + seciliJ * s + "…" + Math.Min(gri.Yukseklik - 1, seciliJ * s + s - 1));
            }
            else b.Bilgi("Mozaik resmine tıklayın.");
        }

        /// <summary>Seçilen mozaiğin gri resimdeki yerini kırmızı çerçeveyle işaretler.</summary>
        static void Cerceve(Resim r, int x0, int y0, int s, int kalinlik)
        {
            for (int y = y0 - kalinlik; y < y0 + s + kalinlik; y++)
                for (int x = x0 - kalinlik; x < x0 + s + kalinlik; x++)
                {
                    bool kenar = x < x0 || y < y0 || x >= x0 + s || y >= y0 + s;
                    if (kenar && r.Icinde(x, y)) r.SetPixel(x, y, 255, 59, 48);
                }
        }
    }
}
