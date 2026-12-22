using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using GoruntuIsleme.Arayuz;
using GoruntuIsleme.Cekirdek;
using F = GoruntuIsleme.Cekirdek.Filtre;
using Sigdir = GoruntuIsleme.Odevler.W3.W3Yardim;

namespace GoruntuIsleme.Odevler.W5
{
    /// <summary>Tek sayılı çekirdek boyutu seçimi (3×3, 5×5, …).</summary>
    sealed class BoyutSecimi
    {
        readonly Secim s; readonly int min;
        public BoyutSecimi(AyarPaneli p, string etiket, int min, int max, int varsayilan)
        {
            this.min = min;
            var ad = new List<string>();
            for (int k = min; k <= max; k += 2) ad.Add(k + "×" + k);
            s = p.Secim(etiket, ad.ToArray());
            s.Indeks = (varsayilan - min) / 2;
        }
        public int Deger { get { return min + 2 * s.Indeks; } }
    }

    static class W5Yardim
    {
        /// <summary>Etiketli resim ızgarası: satır ve sütun başlıklarıyla tek bir karşılaştırma resmi.</summary>
        public static Bitmap Izgara(Resim[,] resimler, string[] satirAd, string[] sutunAd, string[,] altYazi)
        {
            int sat = resimler.GetLength(0), sut = resimler.GetLength(1);
            int w = resimler[0, 0].Genislik, h = resimler[0, 0].Yukseklik, sol = 70, ust = 28, alt = 20, ara = 8;
            var b = new Bitmap(sol + sut * (w + ara), ust + sat * (h + alt + ara));
            using (var g = Graphics.FromImage(b))
            using (var f = new Font("Segoe UI", 14, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var fk = new Font("Segoe UI", 12, GraphicsUnit.Pixel))
            using (var koyu = new SolidBrush(Color.FromArgb(43, 41, 37)))
            using (var gri = new SolidBrush(Color.FromArgb(119, 115, 107)))
            {
                g.Clear(Color.White);
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                for (int j = 0; j < sut; j++) g.DrawString(sutunAd[j], f, koyu, sol + j * (w + ara) + w / 2f - g.MeasureString(sutunAd[j], f).Width / 2, 5);
                for (int i = 0; i < sat; i++)
                {
                    g.DrawString(satirAd[i], f, koyu, 6, ust + i * (h + alt + ara) + h / 2f - 9);
                    for (int j = 0; j < sut; j++)
                    {
                        using (var bm = resimler[i, j].Bitmap()) g.DrawImage(bm, sol + j * (w + ara), ust + i * (h + alt + ara), w, h);
                        if (altYazi != null) g.DrawString(altYazi[i, j], fk, gri, sol + j * (w + ara), ust + i * (h + alt + ara) + h + 2);
                    }
                }
            }
            return b;
        }
    }

    /// <summary>W5 Araştırma 1: çekirdek eski pikselleri mi, yoksa değişmiş pikselleri mi okumalı?</summary>
    public sealed class YerindeKonvolusyon : Odev
    {
        BoyutSecimi boyut;

        public override string VarsayilanOrnek { get { return "kamera"; } }

        public override void AyarlariKur(AyarPaneli p) { boyut = new BoyutSecimi(p, "Çekirdek boyutu", 3, 15, 3); }

        public override void Calistir(Baglam b)
        {
            var src = Sigdir.Sigdir(b.Giris, 480);
            double t1, t2, ort, enb;
            var ayri = F.Sure(() => F.Mean(src, boyut.Deger), out t1);
            var yerinde = F.Sure(() => F.MeanYerinde(src, boyut.Deger), out t2);
            var fark = F.Fark(ayri, yerinde, 8, out ort, out enb);
            var uc = F.Mean(F.Mean(F.Mean(src, 3), 3), 3);
            var bes = F.Mean(src, 5);
            b.Sonuc("Ayrı tampon (slayttaki yöntem: hep ESKİ pikseller)", ayri);
            b.Sonuc("Yerinde (sol/üst komşular ZATEN DEĞİŞMİŞ)", yerinde);
            b.Sonuc("Fark ×8", fark);
            b.Sonuc("Orijinal", src);
            b.Sonuc("3 kez 3×3 Mean", uc);
            b.Sonuc("1 kez 5×5 Mean", bes);
            b.Bilgi("Ayrı tampon: " + t1.ToString("0") + " ms    Yerinde: " + t2.ToString("0") + " ms");
            b.Bilgi("Ortalama fark: " + ort.ToString("0.00") + ", en büyük: " + enb.ToString("0"));
            b.Bilgi("Slayttaki gözlem: 3 kez 3×3 ≈ 1 kez 5×5 → RMSE " + F.RMSE(uc, bes).ToString("0.00") + " (0–255 ölçeğinde)");
        }
    }

    /// <summary>W5 Ödev 1: 4 resim × 3 algoritma × 4 matris boyutu.</summary>
    public sealed class FiltreKarsilastirma : Odev
    {
        static readonly int[] Boyutlar = { 3, 5, 7, 9 };
        static readonly string[] ResimId = { "yuz", "izgara", "manzara", "manzara" };
        Secim resim;
        Kaydirici gurultu;

        public override bool GirisGerekli { get { return false; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            resim = p.Secim("Resim", "Yüz", "Izgara", "Manzara", "Tuz-biber gürültülü manzara");
            resim.Indeks = 3;
            gurultu = p.Kaydirici("Gürültü oranı (%) – yalnız tuz-biber", 1, 30, 8);
            p.Not("Resimler 360 piksele küçültülür. Hata (RMSE), sonucun tuz-biberde gürültüsüz orijinale, diğerlerinde girişe uzaklığıdır.");
        }

        public override void Calistir(Baglam b)
        {
            bool tb = resim.Indeks == 3;
            var temel = Sigdir.Sigdir(Ornekler.Al(ResimId[resim.Indeks]), 360);
            var giris = tb ? F.TuzBiber(temel, gurultu.Deger / 100.0) : temel;
            var sonuc = new Resim[3, 4]; var yazi = new string[3, 4]; var ms = new double[3, 4]; var hata = new double[3, 4];
            for (int a = 0; a < 3; a++)
                for (int s = 0; s < 4; s++)
                {
                    sonuc[a, s] = F.Sure(() => F.Algo(a, giris, Boyutlar[s]), out ms[a, s]);
                    hata[a, s] = F.RMSE(sonuc[a, s], temel);
                    yazi[a, s] = ms[a, s].ToString("0") + " ms · RMSE " + hata[a, s].ToString("0.0");
                }
            b.Sonuc("3 algoritma × 4 matris boyutu", W5Yardim.Izgara(sonuc, F.AlgoAd, Boyutlar.Select(s => s + "×" + s).ToArray(), yazi));
            b.Sonuc("Giriş", giris);
            int ea = 0, es = 0;
            for (int a = 0; a < 3; a++) for (int s = 0; s < 4; s++) if (hata[a, s] < hata[ea, es]) { ea = a; es = s; }
            b.Bilgi("Algoritma   " + string.Join("", Boyutlar.Select(s => (s + "×" + s + " süre").PadLeft(12))) + string.Join("", Boyutlar.Select(s => (s + "×" + s + " RMSE").PadLeft(12))));
            for (int a = 0; a < 3; a++)
                b.Bilgi(F.AlgoAd[a].PadRight(12) + string.Join("", Enumerable.Range(0, 4).Select(s => (ms[a, s].ToString("0.0") + " ms").PadLeft(12))) + string.Join("", Enumerable.Range(0, 4).Select(s => hata[a, s].ToString("0.00").PadLeft(12))));
            b.Bilgi("");
            b.Bilgi("Bu resimde " + (tb ? "gürültüyü en iyi temizleyen" : "ayrıntıyı en iyi koruyan") + ": " + F.AlgoAd[ea] + " " + Boyutlar[es] + "×" + Boyutlar[es] + " (RMSE " + hata[ea, es].ToString("0.00") + ")");
        }
    }

    /// <summary>W5 Ödev 2: notlarda olmayan algoritmalar (Conservative, Crimmins) ile Mean/Median/Gauss karşılaştırması.</summary>
    public sealed class FarkliAlgoritma : Odev
    {
        Secim gurultu;
        Kaydirici oran, iter;

        public override void AyarlariKur(AyarPaneli p)
        {
            gurultu = p.Secim("Gürültü", "Tuz-biber", "Yok");
            oran = p.Kaydirici("Gürültü oranı (%)", 1, 20, 5);
            iter = p.Kaydirici("Crimmins iterasyon", 1, 5, 2);
        }

        public override void Calistir(Baglam b)
        {
            var src = Sigdir.Sigdir(b.Giris, 420);
            var giris = gurultu.Indeks == 0 ? F.TuzBiber(src, oran.Deger / 100.0) : src;
            var islemler = new List<Tuple<string, Func<Resim>>>
            {
                Tuple.Create<string, Func<Resim>>("Conservative smoothing 3×3", () => F.Muhafazakar(giris, 3)),
                Tuple.Create<string, Func<Resim>>("Crimmins benek giderme (" + iter.Deger + " iterasyon)", () => F.Crimmins(giris, iter.Deger)),
                Tuple.Create<string, Func<Resim>>("Mean 3×3", () => F.Mean(giris, 3)),
                Tuple.Create<string, Func<Resim>>("Median 3×3", () => F.Median(giris, 3)),
                Tuple.Create<string, Func<Resim>>("Gauss 3×3", () => F.GaussFiltre(giris, 3)),
            };
            b.Bilgi("Giriş: temiz resme RMSE " + F.RMSE(giris, src).ToString("0.00"));
            foreach (var t in islemler)
            {
                double ms;
                var r = F.Sure(t.Item2, out ms);
                double e = F.RMSE(r, src);
                b.Sonuc(t.Item1 + " · RMSE " + e.ToString("0.00"), r);
                b.Bilgi(t.Item1.PadRight(38) + (ms.ToString("0") + " ms").PadLeft(8) + "   temiz resme RMSE " + e.ToString("0.00"));
            }
            b.Sonuc("Giriş", giris);
        }
    }

    /// <summary>W5 Ödev 3: reklamın köşelerine tıklayıp yalnız o bölgeyi buzlu cam ile gizleme.</summary>
    public sealed class BuzluCam : Odev
    {
        readonly List<PointF> noktalar = new List<PointF>();
        Secim etki;
        Kaydirici siddet;
        int W, H;

        public override string VarsayilanOrnek { get { return "levha"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            p.Not("Giriş resminde reklamın 4 köşesine tıklayın (sıra önemli değil). Beşinci tıklama yeni seçime başlar.");
            p.Dugme("Örnek: yol tabelasının köşeleri", () => { if (W == 800 && H == 454) { noktalar.Clear(); noktalar.AddRange(Ornekler.LevhaKoseleri()); } });
            etki = p.Secim("Etki", "Buzlu cam", "Gauss", "Mean");
            siddet = p.Kaydirici("Şiddet (yarıçap)", 2, 20, 9);
        }

        public override void GirisDegisti(Resim giris) { noktalar.Clear(); }

        public override bool GirisTiklandi(int x, int y, MouseButtons tus)
        {
            if (tus != MouseButtons.Left) return false;
            if (noktalar.Count >= 4) noktalar.Clear();
            noktalar.Add(new PointF(x, y));
            return true;
        }

        public override void GirisUzerineCiz(Graphics g, ResimKutusu k)
        {
            var p = noktalar.Select(q => k.KutuNoktasi(q.X, q.Y)).ToArray();
            if (p.Length > 1 && p.Length < 4) using (var kalem = new Pen(Color.White, 2) { DashPattern = new[] { 4f, 3f } }) g.DrawLines(kalem, p);
            for (int i = 0; i < p.Length; i++) Geometri.Kare(g, 420, p[i].X, p[i].Y, Grafik.Kirmizi, (i + 1).ToString());
        }

        public override void Calistir(Baglam b)
        {
            W = b.Giris.Genislik; H = b.Giris.Yukseklik;
            if (noktalar.Count < 4) { b.Bilgi("Köşeleri seçin (" + noktalar.Count + "/4)."); return; }
            int s = siddet.Deger, boyut = s * 2 + 1;
            var bulanik = etki.Indeks == 0 ? F.BuzluCam(b.Giris, s) : etki.Indeks == 1 ? F.GaussFiltre(b.Giris, boyut, boyut / 4.0) : F.Mean(b.Giris, boyut);
            // Köşeler saat yönünde tıklanmamış olabilir: merkeze göre açıya göre sıralanır
            float cx = noktalar.Average(q => q.X), cy = noktalar.Average(q => q.Y);
            var cokgen = noktalar.OrderBy(q => Math.Atan2(q.Y - cy, q.X - cx)).ToList();
            b.Sonuc("Reklam gizlendi", F.Karistir(b.Giris, bulanik, F.MaskeAgirlik(Cokgen.Maske(W, H, cokgen))));
            b.Bilgi("Bölge: " + string.Join(" ", cokgen.Select(q => "(" + q.X + ", " + q.Y + ")")));
        }
    }

    /// <summary>W5 Ödev 4: Gauss'ta standart sapmanın etkisi.</summary>
    public sealed class GaussSigma : Odev
    {
        static readonly double[] Sigmalar = { 0.5, 1, 2, 4 };
        Kaydirici sigma;
        Onay oto;
        BoyutSecimi boyut;

        public override string VarsayilanOrnek { get { return "yuz"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            sigma = p.Kaydirici("Standart sapma σ", 3, 50, 10, 10);
            oto = p.Onay("Boyutu σ'ya göre seç (2·⌈3σ⌉ + 1)", true);
            boyut = new BoyutSecimi(p, "Çekirdek boyutu (otomatik kapalıyken)", 3, 21, 5);
        }

        static int OtoBoyut(double s) { return 2 * (int)Math.Ceiling(3 * s) + 1; }

        /// <summary>1B Gauss eğrileri: farklı σ değerlerinde çanın genişliği; seçili σ kırmızı.</summary>
        static Bitmap Profiller(double secili)
        {
            const int W = 420, H = 200; const double X = 8;
            var b = new Bitmap(W, H);
            double tepe = 1 / Math.Sqrt(2 * Math.PI * 0.25);
            Func<double, float> px = x => (float)((x + X) / (2 * X) * W);
            Func<double, float> py = v => (float)(H - 16 - v / tepe * (H - 26));
            using (var g = Graphics.FromImage(b))
            using (var f = new Font("Segoe UI", 10, GraphicsUnit.Pixel))
            {
                g.Clear(Color.White); g.SmoothingMode = SmoothingMode.AntiAlias;
                g.DrawLine(Pens.LightGray, 0, py(0), W, py(0));
                for (int x = -8; x <= 8; x += 2) g.DrawString(x.ToString(), f, Brushes.Gray, px(x) - 5, H - 14);
                Action<double, Color, float> ciz = (s, renk, kal) =>
                {
                    var pts = Enumerable.Range(0, W + 1).Select(k => { double x = k / (double)W * 2 * X - X; return new PointF(k, py(Math.Exp(-(x * x) / (2 * s * s)) / Math.Sqrt(2 * Math.PI * s * s))); }).ToArray();
                    using (var kalem = new Pen(renk, kal)) g.DrawLines(kalem, pts);
                };
                for (int i = 0; i < Sigmalar.Length; i++) ciz(Sigmalar[i], Color.FromArgb(150 - i * 20, 170, 205), 1);
                ciz(secili, Color.FromArgb(214, 40, 40), 2.5f);
                g.DrawString("σ = " + secili.ToString("0.0") + " (kırmızı); ince çizgiler σ = 0,5 · 1 · 2 · 4", f, Brushes.DimGray, 6, 4);
            }
            return b;
        }

        public override void Calistir(Baglam b)
        {
            var src = Sigdir.Sigdir(b.Giris, 420);
            double s = sigma.Ondalik;
            int n = oto.Deger ? OtoBoyut(s) : boyut.Deger;
            var k = F.Gauss(n, s);
            double kenarOran = k.Deger[0] / k.Deger[(n * n - 1) / 2];
            b.Sonuc("σ = " + s.ToString("0.0") + " (" + n + "×" + n + ")", n <= 9 ? F.Konvolusyon(src, k) : F.GaussAyrik(src, n, s));
            b.Sonuc("Çekirdeğin 3B görünümü", Grafik.Cekirdek3B(k));
            if (n <= 11) b.Sonuc("Tam sayıya çevrilmiş çekirdek (köşe = 1)", Grafik.CekirdekTablosu(F.TamSayili(k)));
            if (n <= 7) b.Sonuc("Gerçek değerler", Grafik.CekirdekTablosu(k, 4));
            b.Sonuc("1B Gauss eğrileri", Profiller(s));
            b.Sonuc("Orijinal", src);
            foreach (double sg in Sigmalar)
            {
                int sz = oto.Deger ? OtoBoyut(sg) : boyut.Deger;
                b.Sonuc("σ = " + sg + "  (" + sz + "×" + sz + ")", F.GaussAyrik(src, sz, sg));
            }
            b.Sonuc("Slayttaki 5×5 çekirdek (toplam 273)", F.Konvolusyon(src, F.SlaytGauss));
            b.Bilgi("Çekirdek: " + n + "×" + n + "    Köşe / merkez oranı: " + kenarOran.ToString("0.00E+0"));
            if (kenarOran > 0.05) b.Bilgi("Matris σ için küçük: çan kenarda kesiliyor.");
            b.Bilgi("Büyük çekirdeklerde ayrılabilir Gauss (yatay + dikey iki geçiş) kullanılır; sonuç 2B çekirdekle aynıdır.");
        }
    }

    /// <summary>W5 Ödev 5: nesnenin çevresi çok noktalı çerçeveyle seçilir; dışı Mean ile bulanıklaşır, içi net kalır.</summary>
    public sealed class NesneNet : Odev
    {
        readonly CokgenSecici cokgen = new CokgenSecici();
        Secim mod;
        BoyutSecimi boyut;
        Rectangle? dik; Point bas; bool surukluyor;
        int W;

        public override string VarsayilanOrnek { get { return "tabela"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            mod = p.Secim("Seçim", "Çok noktalı", "Dikdörtgen");
            p.Not("Çok noktalı: nesnenin dış hatları boyunca giriş resmine tıklayın; ilk noktaya tıklayınca ya da sağ tıkla çerçeve kapanır.\nDikdörtgen: basılı tutup sürükleyin.");
            p.Dugmeler(Tuple.Create<string, Action>("Kapat", cokgen.Kapat), Tuple.Create<string, Action>("Geri al", cokgen.GeriAl), Tuple.Create<string, Action>("Temizle", () => { cokgen.Temizle(); dik = null; }));
            p.Dugme("Örnek: satranç tahtasının köşeleri", () => { if (W == 800) { cokgen.Temizle(); dik = null; mod.Indeks = 0; foreach (var k in Ornekler.TabelaKoseleri().Select((q, i) => new { q, i }).OrderBy(t => new[] { 0, 1, 3, 2 }[t.i]).Select(t => t.q)) cokgen.Noktalar.Add(k); cokgen.Kapat(); } });
            boyut = new BoyutSecimi(p, "Mean çekirdek boyutu", 3, 21, 9);
        }

        public override void GirisDegisti(Resim giris) { cokgen.Temizle(); dik = null; W = giris.Genislik; }

        public override bool GirisTiklandi(int x, int y, MouseButtons tus)
        {
            if (mod.Indeks == 0) return cokgen.Tikla(x, y, tus, W);
            bas = new Point(x, y); surukluyor = true; dik = new Rectangle(x, y, 0, 0);
            return false;
        }

        public override bool GirisSurukle(int x, int y, MouseButtons tus)
        {
            if (mod.Indeks == 1 && surukluyor) dik = Rectangle.FromLTRB(Math.Min(bas.X, x), Math.Min(bas.Y, y), Math.Max(bas.X, x), Math.Max(bas.Y, y));
            return false;
        }

        public override bool GirisBirak(int x, int y, MouseButtons tus) { bool v = surukluyor; surukluyor = false; return v; }

        public override void GirisUzerineCiz(Graphics g, ResimKutusu k)
        {
            if (mod.Indeks == 0) { cokgen.KutudaCiz(g, k); return; }
            if (!dik.HasValue) return;
            PointF a = k.KutuNoktasi(dik.Value.Left, dik.Value.Top), c = k.KutuNoktasi(dik.Value.Right, dik.Value.Bottom);
            Geometri.KesikliDikdortgen(g, 2, a.X, a.Y, c.X, c.Y);
        }

        public override void Calistir(Baglam b)
        {
            W = b.Giris.Genislik;
            List<PointF> bolge = null;
            if (mod.Indeks == 0 && cokgen.Kapali) bolge = cokgen.Noktalar;
            if (mod.Indeks == 1 && dik.HasValue && !surukluyor && dik.Value.Width > 2 && dik.Value.Height > 2)
            {
                var r = dik.Value;
                bolge = new List<PointF> { new PointF(r.Left, r.Top), new PointF(r.Right, r.Top), new PointF(r.Right, r.Bottom), new PointF(r.Left, r.Bottom) };
            }
            if (bolge == null) { b.Bilgi(mod.Indeks == 0 ? cokgen.Noktalar.Count + " nokta. Çerçeveyi kapatın." : "Bir dikdörtgen sürükleyin."); return; }
            // Mean tüm resimde hesaplanır; maskenin İÇİ orijinalden, DIŞI bulanık resimden alınır
            var bulanik = F.Mean(b.Giris, boyut.Deger);
            b.Sonuc("Nesne net, arka plan bulanık", F.Karistir(b.Giris, bulanik, F.MaskeAgirlik(Cokgen.Maske(b.Giris.Genislik, b.Giris.Yukseklik, bolge), true)));
            b.Sonuc("Tamamen bulanık (karşılaştırma)", bulanik);
            b.Bilgi(bolge.Count + " köşeli bölge, Mean " + boyut.Deger + "×" + boyut.Deger);
        }
    }

    /// <summary>W5 Ödev 6: mouse'u takip eden ayarlanabilir bulanıklaştırma fırçası.</summary>
    public sealed class BlurFirca : Odev
    {
        readonly Firca firca = new Firca();
        BoyutSecimi yogunluk;
        Secim algo;
        Resim bulanik, kaynak; string anahtar;

        public override string VarsayilanOrnek { get { return "yuz"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            p.Not("Çıkış resminin üzerinde sol tuşa basılı tutup boyayın.");
            firca.AyarlariKur(p);
            yogunluk = new BoyutSecimi(p, "Yoğunluk (çekirdek boyutu)", 3, 15, 7);
            algo = p.Secim("Algoritma", F.AlgoAd);
            algo.Indeks = 2;
            p.Dugme("Temizle", () => { if (kaynak != null) firca.Sifirla(kaynak.Genislik, kaynak.Yukseklik); });
        }

        public override void GirisDegisti(Resim giris) { firca.Sifirla(giris.Genislik, giris.Yukseklik); }

        public override bool CikisTiklandi(int sonuc, int x, int y, MouseButtons tus)
        {
            if (sonuc != 0 || tus != MouseButtons.Left || kaynak == null) return false;
            firca.Bas(x, y, kaynak.Genislik, kaynak.Yukseklik);
            return true;
        }

        public override bool CikisSurukle(int sonuc, int x, int y, MouseButtons tus) { return CikisTiklandi(sonuc, x, y, tus); }

        public override void Calistir(Baglam b)
        {
            kaynak = b.Giris;
            // Seçili algoritma ve yoğunlukla bulanıklaştırılmış resim bir kez hesaplanır; fırça yalnız karıştırır
            string k = algo.Indeks + "/" + yogunluk.Deger + "/" + b.Giris.Genislik + "x" + b.Giris.Yukseklik;
            if (k != anahtar || bulanik == null) { bulanik = F.Algo(algo.Indeks, b.Giris, yogunluk.Deger); anahtar = k; }
            b.Sonuc("Basılı tutup boyayın", firca.ImlecliCiz(firca.Uygula(b.Giris, bulanik)));
            b.Bilgi(F.AlgoAd[algo.Indeks] + " " + yogunluk.Deger + "×" + yogunluk.Deger + " ile bulanıklaştırma fırçası");
        }
    }

    /// <summary>W5 Ödev 7: penceredeki en sık değeri atayan mod filtresi.</summary>
    public sealed class ModFiltresi : Odev
    {
        static readonly int[] SlaytDizi = { 1, 1, 1, 2, 2, 3, 3, 3, 3, 3, 3, 3, 3, 3, 4, 7, 7, 8, 8, 8, 8, 9, 9, 9, 9 };
        static readonly int[] KutuSayisi = { 256, 64, 16 };
        BoyutSecimi boyut;
        Secim kutu;
        Onay sureTablosu;

        public override string VarsayilanOrnek { get { return "kamera"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            boyut = new BoyutSecimi(p, "Matris boyutu", 3, 9, 5);
            kutu = p.Secim("Gri seviye sayısı (sayma kutusu)", "256", "64", "16");
            sureTablosu = p.Onay("Tüm boyutlar için süre tablosu", true);
        }

        public override void Calistir(Baglam b)
        {
            var src = Sigdir.Sigdir(b.Giris, 400);
            int n = boyut.Deger, k = KutuSayisi[kutu.Indeks];
            double t1, t2, t3;
            b.Sonuc("Mod " + n + "×" + n, F.Sure(() => F.Mod(src, n, k), out t1));
            b.Sonuc("Mean " + n + "×" + n, F.Sure(() => F.Mean(src, n), out t2));
            b.Sonuc("Median " + n + "×" + n, F.Sure(() => F.Median(src, n), out t3));
            b.Sonuc("Orijinal", src);
            var say = SlaytDizi.GroupBy(v => v).OrderBy(g => g.Key).ToList();
            int mod = say.OrderByDescending(g => g.Count()).First().Key;
            b.Bilgi("Slayt örneği (5×5): [" + string.Join(", ", SlaytDizi) + "]");
            b.Bilgi("Sayımlar: " + string.Join("  ", say.Select(g => g.Key + ":" + g.Count())));
            b.Bilgi("En sık değer = " + mod + " → piksele " + mod + " atanır");
            b.Bilgi("");
            b.Bilgi("Bu boyut: Mod " + t1.ToString("0") + " ms, Mean " + t2.ToString("0") + " ms, Median " + t3.ToString("0") + " ms");
            if (!sureTablosu.Deger) return;
            b.Bilgi("Boyut        Mod       Mean     Median");
            foreach (int s in new[] { 3, 5, 7, 9 })
            {
                double a, m, d;
                F.Sure(() => F.Mod(src, s, k), out a); F.Sure(() => F.Mean(src, s), out m); F.Sure(() => F.Median(src, s), out d);
                b.Bilgi((s + "×" + s).PadRight(7) + (a.ToString("0.0") + " ms").PadLeft(10) + (m.ToString("0.0") + " ms").PadLeft(11) + (d.ToString("0.0") + " ms").PadLeft(11));
            }
        }
    }

    /// <summary>W5 Ödev 8: Gauss tepesi yerine piramit şeklindeki çekirdekle bulanıklaştırma.</summary>
    public sealed class PiramitCekirdek : Odev
    {
        BoyutSecimi boyut;
        Secim sekil;

        public override string VarsayilanOrnek { get { return "yuz"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            boyut = new BoyutSecimi(p, "Çekirdek boyutu", 3, 15, 7);
            sekil = p.Secim("Şekil", "Kare piramit", "Koni");
        }

        public override void Calistir(Baglam b)
        {
            var src = Sigdir.Sigdir(b.Giris, 420);
            int n = boyut.Deger;
            var k = sekil.Indeks == 0 ? F.Piramit(n) : F.Koni(n);
            var g = F.Gauss(n, F.VarsayilanSigma(n));
            var pr = F.Konvolusyon(src, k); var gs = F.Konvolusyon(src, g); var m = F.Mean(src, n);
            double ort, enb;
            var fark = F.Fark(pr, gs, 10, out ort, out enb);
            string ad = sekil.Indeks == 0 ? "Piramit" : "Koni";
            b.Sonuc(ad + " " + n + "×" + n, pr);
            b.Sonuc(ad + " çekirdeğinin 3B görünümü", Grafik.Cekirdek3B(k));
            if (n <= 11) b.Sonuc("Çekirdek matrisi", Grafik.CekirdekTablosu(k, sekil.Indeks == 1 ? 2 : 0));
            b.Sonuc("Karşılaştırma: Gauss tepesi (3B)", Grafik.Cekirdek3B(g));
            b.Sonuc("Gauss " + n + "×" + n, gs);
            b.Sonuc("Mean " + n + "×" + n, m);
            b.Sonuc("Fark (piramit − Gauss) ×10", fark);
            b.Sonuc("Orijinal", src);
            b.Bilgi("Piramit − Gauss ortalama fark: " + ort.ToString("0.00") + " (en büyük " + enb.ToString("0") + ")");
        }
    }
}
