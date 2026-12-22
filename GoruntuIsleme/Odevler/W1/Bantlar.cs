using System;
using System.Linq;
using GoruntuIsleme.Arayuz;
using GoruntuIsleme.Cekirdek;

namespace GoruntuIsleme.Odevler.W1
{
    /// <summary>W1 Ödev 5: diğer iki bant sıfırlanarak yapay renkli bantlar (R00, 0G0, 00B).</summary>
    public sealed class YapayBantlar : Odev
    {
        public override void Calistir(Baglam b)
        {
            var g = b.Giris;
            var r00 = new Resim(g.Genislik, g.Yukseklik);
            var g0 = new Resim(g.Genislik, g.Yukseklik);
            var b00 = new Resim(g.Genislik, g.Yukseklik);
            for (int y = 0; y < g.Yukseklik; y++)
                for (int x = 0; x < g.Genislik; x++)
                {
                    r00.SetPixel(x, y, g.R(x, y), 0, 0);
                    g0.SetPixel(x, y, 0, g.G(x, y), 0);
                    b00.SetPixel(x, y, 0, 0, g.B(x, y));
                }
            b.Sonuc("Orijinal (RGB)", g);
            b.Sonuc("R00 – Kırmızı bant", r00);
            b.Sonuc("0G0 – Yeşil bant", g0);
            b.Sonuc("00B – Mavi bant", b00);
            b.Bilgi("Küçük resimlere tıklayarak bantlar arasında geçiş yapın.");
        }
    }

    /// <summary>W1 Ödev 6: her bandın gri tonda gösterimi (RRR, GGG, BBB).</summary>
    public sealed class BantGri : Odev
    {
        public override void Calistir(Baglam b)
        {
            var g = b.Giris;
            var rrr = new Resim(g.Genislik, g.Yukseklik);
            var ggg = new Resim(g.Genislik, g.Yukseklik);
            var bbb = new Resim(g.Genislik, g.Yukseklik);
            for (int y = 0; y < g.Yukseklik; y++)
                for (int x = 0; x < g.Genislik; x++)
                {
                    int R = g.R(x, y), G = g.G(x, y), B = g.B(x, y);
                    rrr.SetPixel(x, y, R, R, R);
                    ggg.SetPixel(x, y, G, G, G);
                    bbb.SetPixel(x, y, B, B, B);
                }
            b.Sonuc("Orijinal (RGB)", g);
            b.Sonuc("RRR – Kırmızı bant", rrr);
            b.Sonuc("GGG – Yeşil bant", ggg);
            b.Sonuc("BBB – Mavi bant", bbb);
            b.Bilgi("Küçük resimlere tıklayarak bantlar arasında geçiş yapın.");
        }
    }

    /// <summary>W1 Ödev 7: RGB bantlarının yerini değiştirerek yapay renkli görüntü.</summary>
    public sealed class BantYerDegistirme : Odev
    {
        static readonly string[] Siralar = { "RGB", "RBG", "GRB", "GBR", "BRG", "BGR" };
        static readonly string[] Adlar = { "kırmızı", "yeşil", "mavi" };
        Secim sira;

        public override void AyarlariKur(AyarPaneli p)
        {
            sira = p.Secim("Yeni bant sırası", Siralar);
            sira.Indeks = 2;
            p.Not("Sıranın k. harfi, yeni resmin k. kanalına hangi eski bandın yazılacağını söyler. GRB: yeni R ← eski G, yeni G ← eski R, yeni B ← eski B.");
        }

        public override void Calistir(Baglam b)
        {
            string secili = Siralar[sira.Indeks];
            b.Sonuc("Yapay renkli (" + secili + ")", Degistir(b.Giris, secili));
            b.Sonuc("Orijinal (RGB)", b.Giris);
            foreach (var s in Siralar.Where(s => s != secili && s != "RGB")) b.Sonuc(s, Degistir(b.Giris, s));
            for (int k = 0; k < 3; k++) b.Bilgi("Yeni " + Adlar[k] + " ← eski " + Adlar["RGB".IndexOf(secili[k])]);
        }

        static Resim Degistir(Resim g, string sira)
        {
            int[] kaynak = sira.Select(c => "RGB".IndexOf(c)).ToArray();
            var cikis = new Resim(g.Genislik, g.Yukseklik);
            var v = new int[3];
            for (int y = 0; y < g.Yukseklik; y++)
                for (int x = 0; x < g.Genislik; x++)
                {
                    v[0] = g.R(x, y); v[1] = g.G(x, y); v[2] = g.B(x, y);
                    cikis.SetPixel(x, y, v[kaynak[0]], v[kaynak[1]], v[kaynak[2]]);
                }
            return cikis;
        }
    }

    /// <summary>W1 Ödev 8: 8'den 1 bite kadar gri ve renkli görüntüler.</summary>
    public sealed class BitDerinligi : Odev
    {
        Secim mod;
        Kaydirici bit;

        public override void AyarlariKur(AyarPaneli p)
        {
            mod = p.Secim("Görüntü", "Gri ton", "RGB");
            bit = p.Kaydirici("Bit sayısı", 1, 8, 3);
            p.Not("Giriş 256×256 boyutuna getirilir.\nseviye = v >> (8 − m), gösterim = seviye · 255 / (2^m − 1)");
        }

        public override void Calistir(Baglam b)
        {
            var giris = b.Giris.Boyutlandir(256, 256);
            bool gri = mod.Indeks == 0;
            int m = bit.Deger;
            b.Sonuc(m + " bit " + (gri ? "gri" : "RGB"), Indirge(giris, m, gri));
            for (int k = 8; k >= 1; k--)
                if (k != m) b.Sonuc(k + " bit", Indirge(giris, k, gri));
            b.Bilgi(m + " bit: " + (1 << m) + (gri ? " gri seviye" : " seviye/kanal, " + Math.Pow(1 << m, 3).ToString("N0") + " renk"));
            b.Bilgi("");
            for (int k = 8; k >= 1; k--)
                b.Bilgi(k + " bit → " + (gri ? (1 << k) + " gri seviye" : Math.Pow(1 << k, 3).ToString("N0") + " renk"));
        }

        static Resim Indirge(Resim g, int bitSayisi, bool gri)
        {
            var cikis = new Resim(g.Genislik, g.Yukseklik);
            for (int y = 0; y < g.Yukseklik; y++)
                for (int x = 0; x < g.Genislik; x++)
                {
                    if (gri)
                    {
                        int v = Azalt(g.Luma(x, y), bitSayisi);
                        cikis.SetPixel(x, y, v, v, v);
                    }
                    else cikis.SetPixel(x, y, Azalt(g.R(x, y), bitSayisi), Azalt(g.G(x, y), bitSayisi), Azalt(g.B(x, y), bitSayisi));
                }
            return cikis;
        }

        /// <summary>Değeri m bitle temsil eder: 2^m seviyeye indirger, gösterim için 0–255'e geri ölçekler.</summary>
        static int Azalt(int v, int m)
        {
            if (m >= 8) return v;
            int seviyeSayisi = (1 << m) - 1;
            int seviye = v >> (8 - m);
            return (int)Math.Round(seviye * 255.0 / seviyeSayisi);
        }
    }
}
