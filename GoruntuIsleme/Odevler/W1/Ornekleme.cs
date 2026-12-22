using System;
using System.Collections.Generic;
using GoruntuIsleme.Arayuz;
using GoruntuIsleme.Cekirdek;

namespace GoruntuIsleme.Odevler.W1
{
    /// <summary>W1 Ödev 3: 1000×1000 resmi 2, 5, 10, 25, 50 piksel aralıklarla örnekleme ve 10, 50, 100 katlarına nicemleme.</summary>
    public sealed class Ornekleme : Odev
    {
        static readonly int[] Araliklar = { 2, 5, 10, 25, 50 };
        static readonly int[] Adimlar = { 10, 50, 100 };
        Onay bloklu;

        public override void AyarlariKur(AyarPaneli p)
        {
            bloklu = p.Onay("Örnekleri orijinal boyutta (bloklarla) göster", true);
            p.Not("Giriş 1000×1000 boyutuna getirilir.\nÖrnekleme: her k pikselden yalnız biri alınır, resim k kat küçülür.\nNicemleme: her kanal en yakın katına yuvarlanır (63 → 60).");
        }

        public override void Calistir(Baglam b)
        {
            var giris = b.Giris.Boyutlandir(1000, 1000);
            b.Sonuc("Orijinal (1000×1000)", giris);
            b.Bilgi("Orijinal: " + RenkSayisi(giris) + " farklı renk");
            b.Bilgi("");
            b.Bilgi("Uzamsal örnekleme:");
            foreach (int k in Araliklar)
            {
                var kucuk = Ornekle(giris, k);
                b.Sonuc(k + " piksel aralık", bloklu.Deger ? BlokluAc(kucuk, k, giris.Genislik, giris.Yukseklik) : kucuk);
                b.Bilgi("  k = " + k.ToString().PadRight(3) + " → " + kucuk.Genislik + "×" + kucuk.Yukseklik + " örnek");
            }
            b.Bilgi("");
            b.Bilgi("Renk nicemleme:");
            foreach (int adim in Adimlar)
            {
                var q = Nicemle(giris, adim);
                b.Sonuc(adim + "'un katlarına yuvarlama", q);
                b.Bilgi("  adım " + adim.ToString().PadRight(4) + " → " + RenkSayisi(q) + " farklı renk");
            }
        }

        /// <summary>Her k pikselden birini alarak (uzamsal örnekleme) daha küçük resim oluşturur: Yeni(x, y) = Eski(k·x, k·y).</summary>
        static Resim Ornekle(Resim giris, int k)
        {
            int w = (giris.Genislik + k - 1) / k, h = (giris.Yukseklik + k - 1) / k;
            var cikis = new Resim(w, h);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    cikis.SetPixel(x, y, giris.GetPixel(x * k, y * k));
            return cikis;
        }

        /// <summary>Örneklenmiş resmi her pikseli k×k blok olacak şekilde orijinal boyuta geri açar (karşılaştırma için).</summary>
        static Resim BlokluAc(Resim kucuk, int k, int w, int h)
        {
            var cikis = new Resim(w, h);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    cikis.SetPixel(x, y, kucuk.GetPixel(Math.Min(kucuk.Genislik - 1, x / k), Math.Min(kucuk.Yukseklik - 1, y / k)));
            return cikis;
        }

        /// <summary>Renk nicemleme: her kanal en yakın adım katına yuvarlanır, v' = min(255, round(v / adım) · adım).</summary>
        static Resim Nicemle(Resim giris, int adim)
        {
            var cikis = new Resim(giris.Genislik, giris.Yukseklik);
            for (int y = 0; y < giris.Yukseklik; y++)
                for (int x = 0; x < giris.Genislik; x++)
                    cikis.SetPixel(x, y, Yuvarla(giris.R(x, y), adim), Yuvarla(giris.G(x, y), adim), Yuvarla(giris.B(x, y), adim));
            return cikis;
        }

        static int Yuvarla(int v, int adim) { return Math.Min(255, (int)Math.Round(v / (double)adim, MidpointRounding.AwayFromZero) * adim); }

        static int RenkSayisi(Resim r)
        {
            var kume = new HashSet<int>();
            foreach (int p in r.Piksel) kume.Add(p & 0xFFFFFF);
            return kume.Count;
        }
    }
}
