using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GoruntuIsleme.Arayuz;
using GoruntuIsleme.Cekirdek;
using H = GoruntuIsleme.Cekirdek.Histogram;
using N = GoruntuIsleme.Cekirdek.NoktaIslem;

namespace GoruntuIsleme.Odevler.W2
{
    /// <summary>W2 Araştırma 1: gri resmi 24 bit ve 8 bit (paletli) BMP olarak saklama.</summary>
    public sealed class GriSaklama : Odev
    {
        Resim gri;

        public override void AyarlariKur(AyarPaneli p)
        {
            p.Dugme("24 bit BMP olarak kaydet...", () => Kaydet(24));
            p.Dugme("8 bit (paletli) BMP olarak kaydet...", () => Kaydet(8));
            p.Not("BMP dosyaları hazır kaydedici kullanılmadan, başlık, palet ve piksel baytları elle yazılarak üretilir.");
        }

        public override void Calistir(Baglam b)
        {
            gri = N.Gri(b.Giris);
            b.Sonuc("Gri resim", gri);
            int w = gri.Genislik, h = gri.Yukseklik;
            long t24 = BmpBoyut(w, h, 24), t8 = BmpBoyut(w, h, 8);
            b.Bilgi("Bölüm                     24 bit (R=G=B)       8 bit (paletli)");
            b.Bilgi("Dosya + bilgi başlığı     54 B                 54 B");
            b.Bilgi("Renk paleti (256 × 4 B)   —                    1024 B");
            b.Bilgi("Piksel verisi             " + Kb(SatirBoyu(3, w) * h).PadRight(21) + Kb(SatirBoyu(1, w) * h));
            b.Bilgi("Toplam                    " + Kb(t24).PadRight(21) + Kb(t8));
            b.Bilgi("");
            b.Bilgi("8 bit dosya, 24 bit dosyanın %" + (t8 * 100.0 / t24).ToString("0.0") + "'i kadar yer kaplıyor.");
            b.Bilgi("İki dosya açıldığında görüntü birebir aynıdır.");
        }

        static string Kb(long n) { return (n / 1024.0).ToString("0.0") + " KB"; }

        /// <summary>Her satır 4 baytın katına tamamlanır (padding).</summary>
        static int SatirBoyu(int baytPiksel, int w) { return (w * baytPiksel + 3) / 4 * 4; }

        static long BmpBoyut(int w, int h, int bit) { return 54 + (bit == 8 ? 1024 : 0) + (long)SatirBoyu(bit / 8, w) * h; }

        /// <summary>BMP kodlayıcı: 24 bitte her piksel 3 bayt (B, G, R); 8 bitte 1 bayt = paletteki indis (gri için i → (i, i, i)). Satırlar alttan üste yazılır.</summary>
        byte[] Kodla(int bit)
        {
            int w = gri.Genislik, h = gri.Yukseklik, satir = SatirBoyu(bit / 8, w);
            int palet = bit == 8 ? 1024 : 0, baslik = 54;
            var d = new byte[BmpBoyut(w, h, bit)];
            d[0] = (byte)'B'; d[1] = (byte)'M';
            Yaz(d, 2, d.Length);
            Yaz(d, 10, baslik + palet);       // piksel verisinin başladığı yer
            Yaz(d, 14, 40);                   // BITMAPINFOHEADER boyutu
            Yaz(d, 18, w); Yaz(d, 22, h);
            d[26] = 1;                        // düzlem
            d[28] = (byte)bit;
            Yaz(d, 34, satir * h);
            Yaz(d, 38, 2835); Yaz(d, 42, 2835); // 72 DPI
            Yaz(d, 46, bit == 8 ? 256 : 0);   // paletteki renk sayısı
            if (bit == 8) for (int i = 0; i < 256; i++) { d[54 + i * 4] = (byte)i; d[55 + i * 4] = (byte)i; d[56 + i * 4] = (byte)i; }
            for (int y = 0; y < h; y++)
            {
                int o = baslik + palet + (h - 1 - y) * satir;
                for (int x = 0; x < w; x++)
                {
                    byte v = (byte)gri.R(x, y);
                    if (bit == 8) d[o++] = v;
                    else { d[o++] = v; d[o++] = v; d[o++] = v; }
                }
            }
            return d;
        }

        static void Yaz(byte[] d, int i, long v) { d[i] = (byte)v; d[i + 1] = (byte)(v >> 8); d[i + 2] = (byte)(v >> 16); d[i + 3] = (byte)(v >> 24); }

        void Kaydet(int bit)
        {
            if (gri == null) return;
            using (var d = new SaveFileDialog { Filter = "Bitmap Resmi|*.bmp", FileName = "gri_" + bit + "bit.bmp" })
                if (d.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllBytes(d.FileName, Kodla(bit));
                    MessageBox.Show(bit + " bit BMP kaydedildi (" + new FileInfo(d.FileName).Length.ToString("N0") + " bayt).", "Kaydet");
                }
        }
    }

    /// <summary>W2 Araştırma 2: gri resmi renk tablosuyla renkli resme dönüştürme (sahte renk).</summary>
    public sealed class GriRenklendirme : Odev
    {
        static readonly string[] Adlar = { "Isı", "Jet", "Sepya", "Okyanus" };
        static readonly double[][][] Duraklar =
        {
            new[] { new double[] { 0, 0, 0, 0 }, new double[] { 0.35, 180, 0, 0 }, new double[] { 0.65, 255, 160, 0 }, new double[] { 0.85, 255, 240, 80 }, new double[] { 1, 255, 255, 255 } },
            new[] { new double[] { 0, 0, 0, 130 }, new double[] { 0.125, 0, 0, 255 }, new double[] { 0.375, 0, 255, 255 }, new double[] { 0.625, 255, 255, 0 }, new double[] { 0.875, 255, 0, 0 }, new double[] { 1, 130, 0, 0 } },
            new[] { new double[] { 0, 20, 12, 5 }, new double[] { 0.5, 150, 110, 70 }, new double[] { 1, 255, 240, 210 } },
            new[] { new double[] { 0, 0, 10, 30 }, new double[] { 0.5, 0, 110, 160 }, new double[] { 1, 210, 255, 250 } },
        };
        Secim palet;

        public override void AyarlariKur(AyarPaneli p)
        {
            palet = p.Secim("Renk tablosu", Adlar);
            p.Not("Her gri tona (0–255) tablodan bir renk atanır. Tablo, durak renkleri arasında doğrusal ara değerle 256 renge açılır.");
        }

        /// <summary>256 renklik tablo: duraklar arasında doğrusal ara değer.</summary>
        public static int[][] Tablo(int k)
        {
            var d = Duraklar[k];
            var t = new int[256][];
            for (int v = 0; v < 256; v++)
            {
                double u = v / 255.0;
                int i = 0;
                while (i < d.Length - 2 && u > d[i + 1][0]) i++;
                double f = (u - d[i][0]) / (d[i + 1][0] - d[i][0]);
                t[v] = new int[3];
                for (int c = 0; c < 3; c++) t[v][c] = (int)Math.Round(d[i][c + 1] + (d[i + 1][c + 1] - d[i][c + 1]) * f);
            }
            return t;
        }

        public override void Calistir(Baglam b)
        {
            var t = Tablo(palet.Indeks);
            var gri = N.Gri(b.Giris);
            var renkli = new Resim(gri.Genislik, gri.Yukseklik);
            for (int y = 0; y < gri.Yukseklik; y++)
                for (int x = 0; x < gri.Genislik; x++)
                {
                    var c = t[gri.R(x, y)];
                    renkli.SetPixel(x, y, c[0], c[1], c[2]);
                }
            var serit = new Resim(256, 24);
            for (int y = 0; y < 24; y++) for (int x = 0; x < 256; x++) serit.SetPixel(x, y, t[x][0], t[x][1], t[x][2]);
            b.Sonuc("Sahte renkli (" + Adlar[palet.Indeks] + ")", renkli);
            b.Sonuc("Gri (renk bilgisi kayıp)", gri);
            b.Sonuc("Orijinal renkli", b.Giris);
            b.Sonuc("Tablo: gri 0 → 255", serit);
        }
    }

    /// <summary>W2 Ödev 1: sürgü ile dinamik parlaklık.</summary>
    public sealed class Parlaklik : Odev
    {
        Kaydirici deger;

        public override void AyarlariKur(AyarPaneli p)
        {
            deger = p.Kaydirici("Parlaklık", -255, 255, 50);
            p.Dugme("Sıfırla", () => deger.Deger = 0);
            p.Not("Çıkış = giriş + değer; 0–255 dışına taşan değerler sınırda kesilir.");
        }

        public override void Calistir(Baglam b)
        {
            int d = deger.Deger;
            var t = N.Parlaklik(d);
            var cikis = N.Uygula(b.Giris, t);
            b.Sonuc("Parlaklık " + (d > 0 ? "+" : "") + d, cikis);
            b.Sonuc("Orijinal", b.Giris);
            b.Sonuc("Orijinal histogram", Grafik.Histogram(H.Hesapla(b.Giris), Grafik.Acik));
            b.Sonuc("Sonuç histogramı", Grafik.Histogram(H.Hesapla(cikis), Grafik.Sari));
            b.Sonuc("Dönüşüm: çıkış = giriş + değer", Grafik.Egri(t));
        }
    }

    /// <summary>W2 Ödev 2: iki sürgü arasındaki değerler aynen, dışındakiler siyah (gri ve RGB).</summary>
    public sealed class CiftEsikleme : Odev
    {
        Secim mod;
        Kaydirici gAlt, gUst;
        readonly Kaydirici[] alt = new Kaydirici[3], ust = new Kaydirici[3];
        static readonly string[] KanalAd = { "Kırmızı", "Yeşil", "Mavi" };
        static readonly Color[] KanalRenk = { Grafik.Kirmizi, Grafik.Yesil, Grafik.KanalMavi };

        public override void AyarlariKur(AyarPaneli p)
        {
            mod = p.Secim("Resim türü", "Gri", "Renkli (R, G, B)");
            p.Baslik("Gri");
            gAlt = p.Kaydirici("Alt sınır", 0, 255, 50);
            gUst = p.Kaydirici("Üst sınır", 0, 255, 200);
            p.Baslik("Renkli");
            for (int k = 0; k < 3; k++)
            {
                alt[k] = p.Kaydirici(KanalAd[k] + " alt", 0, 255, 50);
                ust[k] = p.Kaydirici(KanalAd[k] + " üst", 0, 255, 200);
            }
            p.Not("Sürgüler arasındaki değerler aynen gösterilir, dışındakiler siyah (0) yapılır.");
        }

        public override void Calistir(Baglam b)
        {
            if (mod.Indeks == 0)
            {
                b.Sonuc("Eşiklenmiş (gri)", N.GriUygula(b.Giris, N.Bant(gAlt.Deger, gUst.Deger)));
                b.Sonuc("Orijinal", b.Giris);
                b.Sonuc("Gri histogram", Grafik.Histogram(H.Hesapla(b.Giris), Grafik.Acik, null, new[] { gAlt.Deger, gUst.Deger }));
            }
            else
            {
                b.Sonuc("Eşiklenmiş (RGB)", N.Uygula(b.Giris, N.Bant(alt[0].Deger, ust[0].Deger), N.Bant(alt[1].Deger, ust[1].Deger), N.Bant(alt[2].Deger, ust[2].Deger)));
                b.Sonuc("Orijinal", b.Giris);
                var kanallar = new[] { Kanal.R, Kanal.G, Kanal.B };
                for (int k = 0; k < 3; k++)
                    b.Sonuc(KanalAd[k] + " kanal", Grafik.Histogram(H.Hesapla(b.Giris, kanallar[k]), KanalRenk[k], null, new[] { alt[k].Deger, ust[k].Deger }));
            }
        }
    }

    /// <summary>W2 Ödev 3: histogram sıkıştırma (a: tek sürgü, b: çift sürgü, c: sonuç resminde piksel okuma).</summary>
    public sealed class HistogramSikistirma : Odev
    {
        Secim mod;
        Kaydirici alt, ust;
        int px = -1, py = -1;

        public override void AyarlariKur(AyarPaneli p)
        {
            mod = p.Secim("Sürgü", "a) Tek sürgü (üst sınır)", "b) Çift sürgü (alt ve üst)");
            alt = p.Kaydirici("Alt sınır (yalnız çift sürgüde)", 0, 255, 60);
            ust = p.Kaydirici("Üst sınır", 0, 255, 180);
            p.Not("c) Sonuç resmine tıklayın: X, Y ve R, G, B değerleri Sonuç bilgisi kutusunda görünür.");
        }

        public override bool CikisTiklandi(int sonuc, int x, int y, MouseButtons tus)
        {
            if (sonuc != 0) return false;
            px = x; py = y;
            return true;
        }

        public override bool CikisSurukle(int sonuc, int x, int y, MouseButtons tus) { return CikisTiklandi(sonuc, x, y, tus); }

        public override void Calistir(Baglam b)
        {
            int lo = mod.Indeks == 0 ? 0 : alt.Deger, hi = ust.Deger;
            var gri = N.Gri(b.Giris);
            var cikis = N.GriUygula(gri, N.Sikistirma(lo, hi));
            bool secili = px >= 0 && px < cikis.Genislik && py < cikis.Yukseklik;
            if (secili)
            {
                float s = Math.Max(6, cikis.Genislik / 60f);
                b.Sonuc("Sıkıştırılmış: 0–255 → " + lo + "–" + hi, Grafik.Isaretle(cikis, g =>
                {
                    using (var kalem = new Pen(Color.FromArgb(255, 59, 48), Math.Max(1.5f, cikis.Genislik / 300f))) g.DrawRectangle(kalem, px - s / 2, py - s / 2, s, s);
                }));
            }
            else b.Sonuc("Sıkıştırılmış: 0–255 → " + lo + "–" + hi, cikis);
            b.Sonuc("Siyah-beyaz giriş", gri);
            var isaret = mod.Indeks == 0 ? new[] { new Grafik.Isaret(hi, Grafik.Sari, hi.ToString()) }
                                         : new[] { new Grafik.Isaret(lo, Grafik.Mavi, lo.ToString()), new Grafik.Isaret(hi, Grafik.Sari, hi.ToString()) };
            b.Sonuc("Giriş histogramı", Grafik.Histogram(H.Hesapla(gri), Grafik.Acik, isaret));
            b.Sonuc("Yenilenen histogram (sonuç)", Grafik.Histogram(H.Hesapla(cikis), Grafik.Sari));
            b.Bilgi("c) Sonuç resmine tıklayın");
            if (secili)
            {
                b.Bilgi("X: " + px + "  Y: " + py);
                b.Bilgi("R: " + cikis.R(px, py) + "  G: " + cikis.G(px, py) + "  B: " + cikis.B(px, py));
                b.Bilgi("Önceki değer: " + gri.R(px, py));
            }
        }
    }

    /// <summary>W2 Ödev 4: histogramda sol tık X1, sağ tık X2; düğmeyle doğrusal kontrast germe.</summary>
    public sealed class HistogramKontrast : Odev
    {
        Sayi x1, x2;
        int[] uygulanan, hist;

        public override string VarsayilanOrnek { get { return "karanlik"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            p.Not("Histogram grafiğine sol tık → X1, sağ tık → X2.");
            x1 = p.Sayi("X1 (TextBox1)", 0, 255, 0);
            x2 = p.Sayi("X2 (TextBox2)", 0, 255, 255);
            p.Dugme("Otomatik sınır (tepenin 1/100'ü)", () => { if (hist == null) return; var s = H.OtomatikSinir(hist); x1.Deger = s[0]; x2.Deger = s[1]; });
            p.Dugme("Kontrast uygula", () => { if (x2.Tam > x1.Tam) uygulanan = new[] { x1.Tam, x2.Tam }; });
        }

        public override void GirisDegisti(Resim giris) { uygulanan = null; }

        public override bool CikisTiklandi(int sonuc, int x, int y, MouseButtons tus)
        {
            if (sonuc != 0) return false;
            int v = Grafik.TonDegeri(x);
            if (tus == MouseButtons.Right) x2.Deger = v; else x1.Deger = v;
            return false; // Sayı kutusu değişince ödev zaten yeniden çalışır
        }

        public override void Calistir(Baglam b)
        {
            var gri = N.Gri(b.Giris);
            hist = H.Hesapla(gri);
            b.Sonuc("Giriş histogramı – tıklayın", Grafik.Histogram(hist, Grafik.Acik, new[] { new Grafik.Isaret(x1.Tam, Grafik.Mavi, "X1=" + x1.Tam), new Grafik.Isaret(x2.Tam, Grafik.Sari, "X2=" + x2.Tam) }));
            if (uygulanan != null)
            {
                var cikis = N.GriUygula(gri, N.Germe(uygulanan[0], uygulanan[1]));
                b.Sonuc("Kontrast: [" + uygulanan[0] + ", " + uygulanan[1] + "] → [0, 255]", cikis);
                b.Sonuc("Sonuç histogramı", Grafik.Histogram(H.Hesapla(cikis), Grafik.Sari));
            }
            b.Sonuc("Gri giriş", gri);
            if (x2.Tam <= x1.Tam) b.Bilgi("X2, X1'den büyük olmalı.");
            else if (uygulanan == null) b.Bilgi("Sınırları seçip \"Kontrast uygula\"ya basın.");
            else b.Bilgi("Y = (X − " + uygulanan[0] + ") · 255 / (" + uygulanan[1] + " − " + uygulanan[0] + ")");
        }
    }

    /// <summary>W2 Ödev 5: a) kanal bazlı histogram kontrastı, b) hazır formül ile karşılaştırma.</summary>
    public sealed class RenkliKontrast : Odev
    {
        static readonly string[] Ad = { "R", "G", "B" };
        static readonly Color[] Renk = { Grafik.Kirmizi, Grafik.Yesil, Grafik.KanalMavi };
        static readonly Kanal[] Kanallar = { Kanal.R, Kanal.G, Kanal.B };
        readonly Sayi[] alt = new Sayi[3], ust = new Sayi[3];
        Kaydirici c;
        int[][] hist, uygulanan;

        public override string VarsayilanOrnek { get { return "karanlik"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            p.Not("Her kanal histogramında sol tık alt, sağ tık üst sınır.");
            for (int k = 0; k < 3; k++)
            {
                alt[k] = p.Sayi(Ad[k] + " alt", 0, 255, 0);
                ust[k] = p.Sayi(Ad[k] + " üst", 0, 255, 255);
            }
            p.Dugme("Otomatik sınırlar", () => { if (hist == null) return; for (int k = 0; k < 3; k++) { var s = H.OtomatikSinir(hist[k]); alt[k].Deger = s[0]; ust[k].Deger = s[1]; } });
            p.Dugme("Kanal kontrastını uygula", () =>
            {
                for (int k = 0; k < 3; k++) if (ust[k].Tam <= alt[k].Tam) return;
                uygulanan = new[] { new[] { alt[0].Tam, ust[0].Tam }, new[] { alt[1].Tam, ust[1].Tam }, new[] { alt[2].Tam, ust[2].Tam } };
            });
            c = p.Kaydirici("b) Formül: kontrast seviyesi C", -255, 255, 128);
        }

        public override void GirisDegisti(Resim giris) { uygulanan = null; }

        public override bool CikisTiklandi(int sonuc, int x, int y, MouseButtons tus)
        {
            if (sonuc > 2) return false;
            int v = Grafik.TonDegeri(x);
            if (tus == MouseButtons.Right) ust[sonuc].Deger = v; else alt[sonuc].Deger = v;
            return false;
        }

        public override void Calistir(Baglam b)
        {
            hist = new int[3][];
            for (int k = 0; k < 3; k++)
            {
                hist[k] = H.Hesapla(b.Giris, Kanallar[k]);
                b.Sonuc(Ad[k] + " histogramı – tıklayın", Grafik.Histogram(hist[k], Renk[k], new[] { new Grafik.Isaret(alt[k].Tam, Color.White, alt[k].Tam.ToString()), new Grafik.Isaret(ust[k].Tam, Grafik.Sari, ust[k].Tam.ToString()) }));
            }
            b.Sonuc("Orijinal", b.Giris);
            if (uygulanan != null)
            {
                // a) her kanal kendi sınırlarıyla
                b.Sonuc("a) Kanal bazlı histogram kontrastı", N.Uygula(b.Giris, N.Germe(uygulanan[0][0], uygulanan[0][1]), N.Germe(uygulanan[1][0], uygulanan[1][1]), N.Germe(uygulanan[2][0], uygulanan[2][1])));
                // Karşılaştırma: üç kanala ortak sınır (renk dengesi korunur)
                int lo = Math.Min(uygulanan[0][0], Math.Min(uygulanan[1][0], uygulanan[2][0]));
                int hi = Math.Max(uygulanan[0][1], Math.Max(uygulanan[1][1], uygulanan[2][1]));
                b.Sonuc("Ortak sınırlarla [" + lo + ", " + hi + "]", N.Uygula(b.Giris, N.Germe(lo, hi)));
            }
            b.Sonuc("b) Hazır formül, C = " + c.Deger, N.Uygula(b.Giris, N.KontrastFormulu(c.Deger)));
            b.Bilgi("F = 259(C + 255) / (255(259 − C)) = " + N.KontrastKatsayisi(c.Deger).ToString("0.000"));
            if (uygulanan == null) b.Bilgi("a) için sınırları seçip \"Kanal kontrastını uygula\"ya basın.");
        }
    }
}
