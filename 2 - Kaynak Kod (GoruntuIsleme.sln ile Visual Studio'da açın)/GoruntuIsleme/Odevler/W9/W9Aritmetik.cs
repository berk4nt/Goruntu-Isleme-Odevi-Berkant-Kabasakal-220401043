using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using GoruntuIsleme.Arayuz;
using GoruntuIsleme.Cekirdek;
using A = GoruntuIsleme.Cekirdek.Aritmetik;
using M = GoruntuIsleme.Cekirdek.Morfoloji;

namespace GoruntuIsleme.Odevler.W9
{
    static class W9Yardim
    {
        public static readonly Color Gri = Color.FromArgb(85, 85, 85), Lila = Color.FromArgb(201, 184, 230), Turuncu = Color.FromArgb(230, 119, 0);

        public static Bitmap Hist(Resim r, Color c, int[] egri = null) { return Grafik.Histogram(Histogram.Hesapla(r), c, null, null, egri); }

        /// <summary>Yazı/nesne piksellerinde doğruluk: kesinlik, duyarlılık ve F1 (1 = nesne).</summary>
        public static void Skor(byte[] tahmin, byte[] gercek, out double p, out double r, out double f1)
        {
            int tp = 0, fp = 0, fn = 0;
            for (int i = 0; i < gercek.Length; i++)
            {
                if (tahmin[i] != 0 && gercek[i] != 0) tp++;
                else if (tahmin[i] != 0) fp++;
                else if (gercek[i] != 0) fn++;
            }
            p = tp / (double)Math.Max(1, tp + fp); r = tp / (double)Math.Max(1, tp + fn); f1 = 2 * p * r / Math.Max(1e-9, p + r);
        }

        public static double F1(byte[] t, byte[] g) { double p, r, f; Skor(t, g, out p, out r, out f); return f; }

        /// <summary>Siyah piksel (değer &lt; 128) = yazı/nesne; whiteMask: beyaz = nesne.</summary>
        public static byte[] Koyu(Resim r) { return r.Piksel.Select(p => (byte)(((p >> 16) & 255) < 128 ? 1 : 0)).ToArray(); }
        public static byte[] Beyaz(Resim r) { return r.Piksel.Select(p => (byte)(((p >> 16) & 255) >= 128 ? 1 : 0)).ToArray(); }
        public static string Yuzde(double v) { return "%" + (v * 100).ToString("0.0"); }

        /// <summary>Hareket bölgeleri: fark → eşik → açma → (kapama) → etiketleme → alan filtresi.</summary>
        public sealed class Hareket
        {
            public byte[] Ham, Maske; public int[] Etiket; public List<Bolge> Tumu, Bloklar;
        }

        public static Hareket Bloklar(Resim kare, Resim arka, double t, int acmaN, int enKucuk, int kapaN = 0)
        {
            int W = kare.Genislik, H = kare.Yukseklik;
            var ham = A.FarkMaskesi(kare, arka, t);
            var m = acmaN > 0 ? M.Ac(ham, W, H, Sablon.Kare, acmaN) : ham;
            // Kapama: aynı cismin kopuk parçalarını (ör. yaprak kümeleri) tek bölgede birleştirir
            if (kapaN > 0) m = M.Kapa(m, W, H, Sablon.Kare, kapaN);
            int sayi; var L = M.EtiketleIkiGecis(m, W, H, out sayi);
            var tumu = M.Bolgeler(L, W, H, sayi);
            return new Hareket { Ham = ham, Maske = m, Etiket = L, Tumu = tumu, Bloklar = tumu.Where(b => b.Alan >= enKucuk).ToList() };
        }

        /// <summary>Maskeyi göster: kaldırılan pikseller gri, kalan bölgeler beyaz.</summary>
        public static Resim MaskeGorunum(Hareket h, int W, int H)
        {
            var tut = new HashSet<int>(h.Bloklar.Select(b => b.Id));
            var o = new Resim(W, H);
            for (int p = 0; p < W * H; p++) { int v = h.Etiket[p] != 0 && tut.Contains(h.Etiket[p]) ? 255 : h.Ham[p] != 0 ? 90 : 0; o.Piksel[p] = Color.FromArgb(v, v, v).ToArgb(); }
            return o;
        }

        public static void Cerceve(Graphics g, Bolge b, Color c, float kalin = 2)
        {
            using (var k = new Pen(c, kalin)) g.DrawRectangle(k, b.X0, b.Y0, b.X1 - b.X0, b.Y1 - b.Y0);
        }

        public static Bitmap Isaretle(Resim r, Action<Graphics> ciz)
        {
            var b = r.Bitmap();
            using (var g = Graphics.FromImage(b)) { g.SmoothingMode = SmoothingMode.AntiAlias; ciz(g); }
            return b;
        }
    }

    /// <summary>W9 Ödev 1: gece görüş kamerası – sabit ekleme ya da normalizasyon (en küçük → sürgü, en büyük → 255).</summary>
    public sealed class GeceGorus : Odev
    {
        readonly CanliKaynak canli = new CanliKaynak(W9Sahneler.Gece, "Gece sokağı (üretilen)", true);
        Secim yontem; Kaydirici c, alt;

        public override string VarsayilanOrnek { get { return "w9gece"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            canli.AyarlariKur(p, this);
            yontem = p.Secim("Yöntem", "Sabit ekle", "Normalizasyon");
            c = p.Kaydirici("Eklenecek sabit C", 0, 220, 90);
            alt = p.Kaydirici("En küçük değerin gideceği ton (normalizasyonda)", 0, 200, 100);
        }

        public override void Kapat() { canli.Kapat(); }

        public override void Calistir(Baglam b)
        {
            int lo, hi; A.EnKucukEnBuyuk(b.Giris, out lo, out hi);
            bool ekle = yontem.Indeks == 0;
            var cikis = ekle ? A.SabitEkle(b.Giris, c.Deger) : A.Normalize(b.Giris, alt.Deger, 255, lo, hi);
            b.Sonuc(ekle ? "Q = P + " + c.Deger : "Normalizasyon [" + lo + ", " + hi + "] → [" + alt.Deger + ", 255]", cikis);
            b.Sonuc("Kamera histogramı", W9Yardim.Hist(b.Giris, W9Yardim.Gri));
            b.Sonuc("Sonuç histogramı", W9Yardim.Hist(cikis, W9Yardim.Lila));
            b.Bilgi("Karedeki en küçük / en büyük değer: " + lo + " / " + hi + (ekle ? "" : "  →  " + alt.Deger + " / 255"));
        }
    }

    /// <summary>W9 Araştırma 1: gamma düzeltme ile gece görüşü.</summary>
    public sealed class Gamma : Odev
    {
        readonly CanliKaynak canli = new CanliKaynak(W9Sahneler.Gece, "Gece sokağı (üretilen)", true);
        Kaydirici g, c;

        public override string VarsayilanOrnek { get { return "w9gece"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            canli.AyarlariKur(p, this);
            g = p.Kaydirici("γ (gamma)", 3, 50, 26, 10);
            c = p.Kaydirici("Karşılaştırma: sabit ekleme C", 0, 200, 90);
        }

        public override void Kapat() { canli.Kapat(); }

        public override void Calistir(Baglam b)
        {
            double gm = g.Ondalik;
            var egri = Enumerable.Range(0, 256).Select(x => Resim.Sinirla(255 * Math.Pow(x / 255.0, 1 / gm))).ToArray();
            var gc = A.Gamma(b.Giris, gm); var ek = A.SabitEkle(b.Giris, c.Deger);
            b.Sonuc("Gamma γ = " + gm.ToString("0.0"), gc);
            b.Sonuc("Sabit ekleme (+" + c.Deger + ")", ek);
            b.Sonuc("Dönüşüm eğrisi Q = 255·(P/255)^(1/" + gm.ToString("0.0") + ")", W9Yardim.Hist(b.Giris, Color.FromArgb(173, 181, 189), egri));
            b.Sonuc("Gamma sonucu histogramı", W9Yardim.Hist(gc, W9Yardim.Lila));
            b.Sonuc("Sabit ekleme histogramı", W9Yardim.Hist(ek, W9Yardim.Turuncu));
            b.Bilgi("Ortalama parlaklık: giriş " + A.Ortalama(b.Giris).ToString("0.0") + ", sabit ekleme " + A.Ortalama(ek).ToString("0.0") + ", gamma " + A.Ortalama(gc).ToString("0.0"));
        }
    }

    /// <summary>W9 Ödev 2: boş kâğıt görüntüsünü çıkararak gölgeli yazıyı okunaklı yapma.</summary>
    public sealed class YaziOkuma : Odev
    {
        readonly IkiResim iki = new IkiResim();
        Kaydirici t1, t2;
        static Resim ornA, ornB; static byte[] ornM;

        public override string VarsayilanOrnek { get { return "w9kagit"; } }
        internal static void Ornek(out Resim a, out Resim b, out byte[] m) { if (ornA == null) W9Sahneler.Kagit(out ornA, out ornB, out ornM); a = ornA; b = ornB; m = ornM; }

        public override void AyarlariKur(AyarPaneli p)
        {
            iki.AyarlariKur(p, "Boş kâğıt (aynı ışık)");
            t1 = p.Kaydirici("Doğrudan eşik", 0, 255, 100);
            t2 = p.Kaydirici("Fark resminde eşik", 0, 255, 170);
        }

        public override void Calistir(Baglam b)
        {
            Resim a, bos; byte[] maske = null;
            if (iki.Ornek) Ornek(out a, out bos, out maske);
            else { a = b.Giris; bos = iki.Ikinci(a); if (bos == null) { b.Bilgi("Boş kâğıt resmini seçin."); return; } }
            int W = a.Genislik, H = a.Yukseklik;
            var dogrudan = A.GriEsik(A.Gri(a), W, H, t1.Deger);
            var fark = A.Cikar(bos, a, CikarmaModu.Sifir);   // boş − yazılı: yazı pikselleri pozitif, zemin ≈ 0
            var neg = A.Negatif(fark);
            var ikili = A.GriEsik(A.Gri(neg), W, H, t2.Deger);
            b.Sonuc("Negatif, eşik " + t2.Deger, ikili);
            b.Sonuc("Yazılı kâğıt (gölgeli)", a);
            b.Sonuc("Boş kâğıt (gölge resmi)", bos);
            b.Sonuc("Doğrudan eşik " + t1.Deger + ": başarısız", dogrudan);
            b.Sonuc("Fark: boş − yazılı", fark);
            b.Sonuc("Farkın negatifi", neg);
            if (maske != null)
            {
                b.Bilgi("Yazı piksellerinde F1 (gerçek yazı maskesine göre):");
                b.Bilgi("  Doğrudan eşik      " + W9Yardim.Yuzde(W9Yardim.F1(W9Yardim.Koyu(dogrudan), maske)));
                b.Bilgi("  Çıkarma + eşik     " + W9Yardim.Yuzde(W9Yardim.F1(W9Yardim.Koyu(ikili), maske)));
            }
        }
    }

    /// <summary>W9 Araştırma 2: Fourier dönüşümü, logaritma operatörü, histogram eşitleme, frekans filtresi.</summary>
    public sealed class Fourier : Odev
    {
        const int N = 256;
        Secim konu, tur; Kaydirici d0; Onay yuksek;

        public override string VarsayilanOrnek { get { return "tugla"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            konu = p.Secim("Konu", "Fourier dönüşümü", "Logaritma operatörü", "Histogram eşitleme", "Frekans filtresi");
            p.Baslik("Frekans filtresi");
            tur = p.Secim("Filtre", A.FiltreAd); tur.Indeks = 1;
            d0 = p.Kaydirici("Kesim yarıçapı D0", 2, 120, 20);
            yuksek = p.Onay("Yüksek geçiren");
        }

        public override void Calistir(Baglam b)
        {
            var src = b.Giris;
            if (konu.Indeks == 1)
            {
                var o = A.Logaritma(src);
                b.Sonuc("Logaritma: Q = c·log(1 + P)", o);
                b.Sonuc("Giriş histogramı", W9Yardim.Hist(src, W9Yardim.Gri));
                b.Sonuc("Sonuç histogramı", W9Yardim.Hist(o, W9Yardim.Lila));
                return;
            }
            if (konu.Indeks == 2)
            {
                int[] lut; var o = A.Esitle(src, out lut);
                b.Sonuc("Histogram eşitlenmiş", o);
                b.Sonuc("Giriş histogramı", W9Yardim.Hist(src, W9Yardim.Gri));
                b.Sonuc("Sonuç histogramı ve dönüşüm tablosu (CDF)", W9Yardim.Hist(o, W9Yardim.Lila, lut));
                return;
            }
            Resim gorunum;
            var re = A.KareGri(src, N, out gorunum); var im = new double[N * N];
            A.FFT2(re, im, N);
            if (konu.Indeks == 0)
            {
                double[] r2 = (double[])re.Clone(), i2 = (double[])im.Clone();
                A.FFT2(r2, i2, N, true);
                b.Sonuc("Genlik spektrumu log(1 + |F|), merkez = 0 frekans", A.Spektrum(re, im, N));
                b.Sonuc("Gri giriş (256×256)", gorunum);
                b.Sonuc("Ters dönüşüm (geri elde edilen resim)", A.OndaliktanResim(r2, N));
                return;
            }
            var Hm = A.FiltreMaskesi(N, tur.Indeks, d0.Deger, yuksek.Deger);
            double[] fr = re.Select((v, i) => v * Hm[i]).ToArray(), fi = im.Select((v, i) => v * Hm[i]).ToArray();
            if (yuksek.Deger) { fr[0] = re[0]; fi[0] = im[0]; }   // ortalama korunur
            A.FFT2(fr, fi, N, true);
            b.Sonuc(yuksek.Deger ? "Yüksek geçiren: kenarlar" : "Alçak geçiren: bulanık", A.OndaliktanResim(fr, N, yuksek.Deger));
            b.Sonuc("Spektrum ve filtre (" + (yuksek.Deger ? "yüksek" : "alçak") + " geçiren, D0 = " + d0.Deger + ")", A.Spektrum(re, im, N, Hm));
            b.Sonuc("Gri giriş", gorunum);
        }
    }

    /// <summary>W9 Ödev 3: iki resmi toplama – manuel ölçek, otomatik ölçek (ortalamaya göre), ham toplam + normalizasyon.</summary>
    public sealed class IkiResimToplama : Odev
    {
        Secim ikinci; Kaydirici k1, k2;

        public override string VarsayilanOrnek { get { return "karanlik"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            p.Not("1. resim giriş resmidir (varsayılan: az pozlanmış fotoğraf).");
            ikinci = p.Secim("2. resim (açık)", Ornekler.Liste.Where(o => !o.Gizli).Select(o => o.Ad).ToArray());
            p.Baslik("a) Manuel ölçek");
            k1 = p.Kaydirici("k1 (1. resim)", 0, 300, 130, 100);
            k2 = p.Kaydirici("k2 (2. resim)", 0, 300, 60, 100);
        }

        /// <summary>Ölçekli toplama Q = k1·P1 + k2·P2 (255'e kırpılır); sat: beyazlayan piksel oranı.</summary>
        static Resim Toplam(Resim a, Resim b, double k1, double k2, out double sat)
        {
            var o = new Resim(a.Genislik, a.Yukseklik); int s = 0;
            for (int i = 0; i < a.Piksel.Length; i++)
            {
                int p = a.Piksel[i], q = b.Piksel[i]; var c = new double[3]; bool tas = false;
                for (int k = 0; k < 3; k++) { int sh = 16 - 8 * k; c[k] = k1 * ((p >> sh) & 255) + k2 * ((q >> sh) & 255); if (c[k] > 255) tas = true; }
                if (tas) s++;
                o.Piksel[i] = unchecked((int)0xFF000000) | (Resim.Sinirla(c[0]) << 16) | (Resim.Sinirla(c[1]) << 8) | Resim.Sinirla(c[2]);
            }
            sat = s / (double)a.Piksel.Length;
            return o;
        }

        static Resim HamNormalize(Resim a, Resim b)
        {
            var top = new int[a.Piksel.Length * 3]; int lo = int.MaxValue, hi = int.MinValue;
            for (int i = 0; i < a.Piksel.Length; i++) for (int k = 0; k < 3; k++) { int sh = 16 - 8 * k, v = ((a.Piksel[i] >> sh) & 255) + ((b.Piksel[i] >> sh) & 255); top[i * 3 + k] = v; lo = Math.Min(lo, v); hi = Math.Max(hi, v); }
            var o = new Resim(a.Genislik, a.Yukseklik); double kk = 255.0 / Math.Max(1, hi - lo);
            for (int i = 0; i < a.Piksel.Length; i++)
                o.Piksel[i] = unchecked((int)0xFF000000) | (Resim.Sinirla((top[i * 3] - lo) * kk) << 16) | (Resim.Sinirla((top[i * 3 + 1] - lo) * kk) << 8) | Resim.Sinirla((top[i * 3 + 2] - lo) * kk);
            return o;
        }

        public override void Calistir(Baglam b)
        {
            var a = b.Giris;
            var liste = Ornekler.Liste.Where(o => !o.Gizli).ToList();
            var b2 = Ornekler.Al(liste[ikinci.Indeks].Id).Boyutlandir(a.Genislik, a.Yukseklik);
            double m1 = A.Ortalama(a), m2 = A.Ortalama(b2), sat;
            // Otomatik: katsayılar ortalamalarla ters orantılı (k1·m1 = k2·m2 → iki resim eşit katkı verir).
            // Ortak çarpan s, beyazlayan piksel oranı %1'i geçmeyecek en büyük değer olarak ikili aramayla bulunur.
            double lo = 0, hi = 255;
            for (int it = 0; it < 18; it++) { double s = (lo + hi) / 2; Toplam(a, b2, s / m1, s / m2, out sat); if (sat <= 0.01) lo = s; else hi = s; }
            double a1 = lo / m1, a2 = lo / m2, sMan, sAuto, sHam;
            var man = Toplam(a, b2, k1.Ondalik, k2.Ondalik, out sMan);
            var oto = Toplam(a, b2, a1, a2, out sAuto);
            var ham = Toplam(a, b2, 1, 1, out sHam);
            var norm = HamNormalize(a, b2);
            b.Sonuc("a) Manuel: " + k1.Ondalik.ToString("0.00") + "·P1 + " + k2.Ondalik.ToString("0.00") + "·P2", man);
            b.Sonuc("b) Otomatik: " + a1.ToString("0.00") + "·P1 + " + a2.ToString("0.00") + "·P2", oto);
            b.Sonuc("c) Ham toplam, normalizasyon", norm);
            b.Sonuc("Ham toplam (255'e kırpılmış)", ham);
            b.Sonuc("2. resim", b2);
            b.Bilgi("Yöntem                    k1      k2    Beyazlayan piksel");
            b.Bilgi("a) Manuel             " + k1.Ondalik.ToString("0.00").PadLeft(6) + k2.Ondalik.ToString("0.00").PadLeft(8) + "    " + W9Yardim.Yuzde(sMan));
            b.Bilgi("b) Otomatik           " + a1.ToString("0.00").PadLeft(6) + a2.ToString("0.00").PadLeft(8) + "    " + W9Yardim.Yuzde(sAuto));
            b.Bilgi("Ham toplam                 1       1    " + W9Yardim.Yuzde(sHam));
            b.Bilgi("c) Ham + normalizasyon  [min, max] → [0, 255]   %0");
            b.Bilgi("Ortalamalar: 1. resim " + m1.ToString("0.0") + ", 2. resim " + m2.ToString("0.0"));
        }
    }

    /// <summary>W9 Ödev 4: değişen ışıkta bant ürününü arka plan çıkararak siyah-beyaz ayırma.</summary>
    public sealed class BantUrunu : Odev
    {
        readonly IkiResim iki = new IkiResim();
        Kaydirici t1, t2;
        static Resim ornA, ornB; static byte[] ornM;

        public override string VarsayilanOrnek { get { return "w9kasik"; } }
        internal static void Ornek(out Resim a, out Resim b, out byte[] m) { if (ornA == null) W9Sahneler.Kasik(out ornA, out ornB, out ornM); a = ornA; b = ornB; m = ornM; }

        public override void AyarlariKur(AyarPaneli p)
        {
            iki.AyarlariKur(p, "Arka plan (boş zemin)");
            t1 = p.Kaydirici("Doğrudan eşik (gri < eşik → nesne)", 0, 255, 110);
            t2 = p.Kaydirici("Fark eşiği |nesneli − arka plan|", 1, 150, 30);
        }

        public override void Calistir(Baglam b)
        {
            Resim a, arka; byte[] maske = null;
            if (iki.Ornek) Ornek(out a, out arka, out maske);
            else { a = b.Giris; arka = iki.Ikinci(a); if (arka == null) { b.Bilgi("Arka plan resmini seçin."); return; } }
            int W = a.Genislik, H = a.Yukseklik;
            var dogrudan = A.GriEsik(A.Gri(a), W, H, t1.Deger, true);   // koyu → beyaz (nesne)
            var fark = A.Cikar(a, arka, CikarmaModu.Mutlak);
            var ikili = A.GriEsik(A.Gri(fark), W, H, t2.Deger);
            b.Sonuc("Fark eşiklenmiş (" + t2.Deger + "): YSA'ya gidecek siyah-beyaz resim", ikili);
            b.Sonuc("Arka plan (gölgeli boş zemin)", arka);
            b.Sonuc("Nesneli resim", a);
            b.Sonuc("Doğrudan eşik " + t1.Deger + ": gölge de nesne sanılır", dogrudan);
            b.Sonuc("|Nesneli − arka plan|", fark);
            if (maske != null)
            {
                b.Bilgi("Nesne piksellerinde F1:");
                b.Bilgi("  Doğrudan eşik              " + W9Yardim.Yuzde(W9Yardim.F1(W9Yardim.Beyaz(dogrudan), maske)));
                b.Bilgi("  Arka plan çıkarma + eşik   " + W9Yardim.Yuzde(W9Yardim.F1(W9Yardim.Beyaz(ikili), maske)));
            }
        }
    }

    /// <summary>W9 Ödev 5: hareketli cismin merkezine göre kamera (silah) ekseninin yatay ve dikey dönüş açısı.</summary>
    public sealed class EksenAcisi : Odev
    {
        readonly CanliKaynak canli = new CanliKaynak(W9Sahneler.Hareket, "Sokak (üretilen)");
        Kaydirici t, enKucuk, fovY, fovD;

        public override string VarsayilanOrnek { get { return "w9sokak"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            canli.AyarlariKur(p, this);
            t = p.Kaydirici("Fark eşiği", 5, 120, 30);
            enKucuk = p.Kaydirici("En küçük alan", 0, 2000, 150);
            fovY = p.Kaydirici("Kameranın yatay görüş açısı (°)", 20, 120, 60);
            fovD = p.Kaydirici("Kameranın dikey görüş açısı (°)", 15, 100, 45);
        }

        public override void Kapat() { canli.Kapat(); }

        /// <summary>
        /// Pikselin görüş açısındaki karşılığı (iğne deliği kamera): merkezden u piksel uzaktaki nokta
        /// θ = atan( u / (W/2) · tan(FOV/2) ) açısındadır.
        /// </summary>
        static double Aci(double u, double yari, double fov) { return Math.Atan(u / yari * Math.Tan(fov / 2 * Math.PI / 180)) * 180 / Math.PI; }

        public override void Calistir(Baglam b)
        {
            var kare = b.Giris; int W = kare.Genislik, H = kare.Yukseklik;
            if (canli.Arka == null || canli.Arka.Genislik != W) { b.Sonuc("Kamera", kare); b.Bilgi("Önce boş sahneyi alın."); return; }
            var m = W9Yardim.Bloklar(kare, canli.Arka, t.Deger, 1, enKucuk.Deger);
            // En büyük hareketli cisim hedef alınır
            var hedef = m.Bloklar.OrderByDescending(x => x.Alan).FirstOrDefault();
            b.Sonuc("Kamera ve hedef", W9Yardim.Isaretle(kare, g =>
            {
                using (var k = new Pen(Color.FromArgb(180, 255, 255, 255)) { DashPattern = new[] { 4f, 4f } }) { g.DrawLine(k, W / 2f, 0, W / 2f, H); g.DrawLine(k, 0, H / 2f, W, H / 2f); }
                if (hedef == null) return;
                W9Yardim.Cerceve(g, hedef, Color.FromArgb(255, 214, 10), 1);
                using (var k = new Pen(Color.FromArgb(255, 23, 68))) g.DrawLine(k, W / 2f, H / 2f, (float)hedef.Cx, (float)hedef.Cy);
                A.Arti(g, (float)hedef.Cx, (float)hedef.Cy, 10);
            }));
            b.Sonuc("Hareket maskesi (gri: elenen küçük parçalar)", W9Yardim.MaskeGorunum(m, W, H));
            if (hedef == null) { b.Bilgi("Hareket yok."); return; }
            double yaw = Aci(hedef.Cx - W / 2.0, W / 2.0, fovY.Deger), pitch = Aci(H / 2.0 - hedef.Cy, H / 2.0, fovD.Deger);
            b.Bilgi("Merkez (" + hedef.Cx.ToString("0") + ", " + hedef.Cy.ToString("0") + ")");
            b.Bilgi("Yatay dönüş " + Math.Abs(yaw).ToString("0.0") + "° " + (yaw >= 0 ? "sağa" : "sola"));
            b.Bilgi("Dikey dönüş " + Math.Abs(pitch).ToString("0.0") + "° " + (pitch >= 0 ? "yukarı" : "aşağı"));
        }
    }
}
