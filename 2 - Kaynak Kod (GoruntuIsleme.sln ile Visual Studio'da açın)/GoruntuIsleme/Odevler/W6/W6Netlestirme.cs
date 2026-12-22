using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using GoruntuIsleme.Arayuz;
using GoruntuIsleme.Cekirdek;
using GoruntuIsleme.Odevler.W5;
using F = GoruntuIsleme.Cekirdek.Filtre;
using N = GoruntuIsleme.Cekirdek.Netlestirme;
using Sigdir = GoruntuIsleme.Odevler.W3.W3Yardim;

namespace GoruntuIsleme.Odevler.W6
{
    /// <summary>Ödev 4 ve 6 için ortak: netleştirme ve bulanıklaştırma algoritması seçimi; iki işlenmiş resim önbellekte tutulur.</summary>
    sealed class NetBulanik
    {
        Secim netAlgo, bulAlgo;
        Kaydirici miktar;
        BoyutSecimi bulBoyut;
        Resim kaynak, net, bulanik; string netAnahtar, bulAnahtar;

        public void AyarlariKur(AyarPaneli p)
        {
            netAlgo = p.Secim("Netleştirme algoritması", N.NetAd);
            netAlgo.Indeks = 2;
            miktar = p.Kaydirici("Netleştirme ölçeği k (çekirdekte güç a)", 2, 30, 12, 10);
            bulAlgo = p.Secim("Bulanıklaştırma algoritması", F.AlgoAd);
            bulAlgo.Indeks = 2;
            bulBoyut = new BoyutSecimi(p, "Bulanıklaştırma matrisi", 3, 21, 11);
        }

        public Resim Net(Resim src)
        {
            string k = netAlgo.Indeks + "/" + miktar.Deger;
            if (src != kaynak) { kaynak = src; net = bulanik = null; }
            if (net == null || k != netAnahtar) { net = N.Netlestir(netAlgo.Indeks, src, 5, miktar.Ondalik, Normalizasyon.Kirp); netAnahtar = k; }
            return net;
        }

        public Resim Bulanik(Resim src)
        {
            string k = bulAlgo.Indeks + "/" + bulBoyut.Deger;
            if (src != kaynak) { kaynak = src; net = bulanik = null; }
            if (bulanik == null || k != bulAnahtar) { bulanik = F.Algo(bulAlgo.Indeks, src, bulBoyut.Deger); bulAnahtar = k; }
            return bulanik;
        }

        public string Ozet { get { return N.NetAd[netAlgo.Indeks] + " (k = " + miktar.Ondalik.ToString("0.0") + "), " + F.AlgoAd[bulAlgo.Indeks] + " " + bulBoyut.Deger + "×" + bulBoyut.Deger; } }
    }

    /// <summary>W6 Ödev 1: kenar görüntüsü ile netleştirmede Mean yerine Median ve Gauss da kullanılır.</summary>
    public sealed class UcYontemNetlestirme : Odev
    {
        BoyutSecimi boyut;
        Kaydirici k;
        Secim norm;

        public override string VarsayilanOrnek { get { return "yuz"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            boyut = new BoyutSecimi(p, "Bulanıklaştırma matrisi", 3, 15, 5);
            k = p.Kaydirici("Ölçek k", 1, 30, 7, 10);
            norm = p.Secim("Sınır dışı değerler", N.NormalizasyonAd);
        }

        public override void Calistir(Baglam b)
        {
            var src = Sigdir.Sigdir(b.Giris, 420);
            var tablo = new Resim[3, 3]; var yazi = new string[3, 3];
            for (int a = 0; a < 3; a++)
            {
                double ms; Aralik ar;
                var bul = F.Sure(() => F.Algo(a, src, boyut.Deger), out ms);
                var net = N.Resme(N.Unsharp(src, bul, k.Ondalik), (Normalizasyon)norm.Indeks, out ar);
                tablo[a, 0] = bul; tablo[a, 1] = N.KenarGoruntusu(src, bul, 4); tablo[a, 2] = net;
                yazi[a, 0] = ms.ToString("0") + " ms"; yazi[a, 1] = "";
                yazi[a, 2] = "netlik " + N.Netlik(net).ToString("0") + " · aralık [" + ar.A.ToString("0") + ", " + ar.B.ToString("0") + "]";
            }
            b.Sonuc("Mean / Median / Gauss ile netleştirme", W5Yardim.Izgara(tablo, F.AlgoAd, new[] { "Bulanık f_yumuşak", "Kenar görüntüsü |f − f_yumuşak| ×4", "Netleştirilmiş f + k·g" }, yazi));
            for (int a = 0; a < 3; a++) b.Sonuc(F.AlgoAd[a] + " ile netleştirilmiş", tablo[a, 2]);
            b.Sonuc("Orijinal", src);
            b.Bilgi("Orijinal netlik (Laplace varyansı): " + N.Netlik(src).ToString("0"));
            for (int a = 0; a < 3; a++) b.Bilgi(F.AlgoAd[a].PadRight(8) + yazi[a, 0].PadLeft(8) + "   " + yazi[a, 2]);
        }
    }

    /// <summary>W6 Ödev 2: bulanık bir resimde netleştirme matrisinin boyutunu aşama aşama artırmak.</summary>
    public sealed class MatrisBoyutuNetlik : Odev
    {
        static readonly int[] Boyutlar = { 3, 5, 7, 9, 11, 15, 21 };
        Kaydirici bulSigma, k;
        Secim algo;

        public override string VarsayilanOrnek { get { return "kamera"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            bulSigma = p.Kaydirici("Girişi bulanıklaştır (Gauss σ)", 0, 50, 25, 10);
            algo = p.Secim("Bulanıklaştırma yöntemi", F.AlgoAd);
            algo.Indeks = 2;
            k = p.Kaydirici("Ölçek k", 2, 30, 15, 10);
        }

        public override void Calistir(Baglam b)
        {
            var src = Sigdir.Sigdir(b.Giris, 360);
            double s = bulSigma.Ondalik;
            // Girişi bilerek bulanıklaştırıyoruz: "bulanık resim" ödevin girdisi
            var bulanik = s > 0 ? F.GaussAyrik(src, 2 * (int)Math.Ceiling(3 * s) + 1, s) : src;
            var seri = Boyutlar.Select(n => N.Resme(N.Unsharp(bulanik, F.Algo(algo.Indeks, bulanik, n), k.Ondalik), Normalizasyon.Kirp)).ToArray();
            var degerler = new List<Tuple<string, double, Color>> { Tuple.Create("Bulanık giriş", N.Netlik(bulanik), Color.FromArgb(173, 181, 189)) };
            for (int i = 0; i < Boyutlar.Length; i++) degerler.Add(Tuple.Create(Boyutlar[i] + "×" + Boyutlar[i], N.Netlik(seri[i]), Color.FromArgb(91, 63, 140)));
            degerler.Add(Tuple.Create("Orijinal (net)", N.Netlik(src), Color.FromArgb(43, 147, 72)));
            b.Sonuc("Netlik ölçüsü (Laplace varyansı) – matris boyutuna göre", Cubuklar(degerler));
            b.Sonuc("Bulanık giriş", bulanik);
            for (int i = 0; i < Boyutlar.Length; i++) b.Sonuc(F.AlgoAd[algo.Indeks] + " " + Boyutlar[i] + "×" + Boyutlar[i] + " ile netleştirilmiş", seri[i]);
            foreach (var d in degerler) b.Bilgi(d.Item1.PadRight(16) + d.Item2.ToString("0").PadLeft(8));
        }

        /// <summary>Yatay çubuk grafik.</summary>
        static Bitmap Cubuklar(List<Tuple<string, double, Color>> d)
        {
            int W = 620, satir = 30, H = d.Count * satir + 20, sol = 120, sag = 70;
            double max = d.Max(x => x.Item2);
            var b = new Bitmap(W, H);
            using (var g = Graphics.FromImage(b))
            using (var f = new Font("Segoe UI", 13, GraphicsUnit.Pixel))
            {
                g.Clear(Color.White);
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                for (int i = 0; i < d.Count; i++)
                {
                    int y = 10 + i * satir;
                    g.DrawString(d[i].Item1, f, Brushes.Black, 6, y + 4);
                    float w = (float)(d[i].Item2 / max * (W - sol - sag));
                    using (var fr = new SolidBrush(d[i].Item3)) g.FillRectangle(fr, sol, y + 3, Math.Max(1, w), satir - 8);
                    g.DrawString(d[i].Item2.ToString("0"), f, Brushes.DimGray, sol + w + 6, y + 4);
                }
            }
            return b;
        }
    }

    /// <summary>W6 Ödev 3: sınır dışına çıkan değerleri kırpmak yerine normalize etmek.</summary>
    public sealed class NormalizasyonOdevi : Odev
    {
        Secim islem, giris;
        Kaydirici k, a, bb, pin;

        public override void AyarlariKur(AyarPaneli p)
        {
            islem = p.Secim("Netleştirme", "Çekirdek matris", "Kenar görüntüsü (Mean 9×9)");
            k = p.Kaydirici("Ölçek k (kenar görüntüsünde)", 2, 30, 10, 10);
            giris = p.Secim("Giriş aralığı", "30–230 (siyah/beyaz yok)", "Orijinal");
            p.Baslik("Slayttaki örnek hesap");
            a = p.Kaydirici("a (en küçük)", -200, 100, -30);
            bb = p.Kaydirici("b (en büyük)", 150, 500, 330);
            pin = p.Kaydirici("Pin", -200, 500, 120);
        }

        public override void Calistir(Baglam b)
        {
            var src = Sigdir.Sigdir(b.Giris, 420);
            // Ödevdeki durum: resimde hiç siyah/beyaz yok (30–230 gibi)
            var g = giris.Indeks == 0 ? NoktaIslem.Uygula(src, NoktaIslem.Sikistirma(30, 230)) : src;
            var f = islem.Indeks == 1 ? N.Unsharp(g, F.Mean(g, 9), k.Ondalik) : N.Konvolusyon3(g, N.SlaytCekirdek, 3);
            b.Sonuc("Giriş", g);
            b.Sonuc("Giriş histogramı", Grafik.Histogram(Histogram.Hesapla(g), Grafik.Acik));
            b.Bilgi("Yöntem                                  a (en küçük)  b (en büyük)       c       d   0 altı  255 üstü");
            for (int m = 0; m < 3; m++)
            {
                Aralik ar;
                var r = N.Resme(f, (Normalizasyon)m, out ar);
                b.Sonuc(N.NormalizasyonAd[m], r);
                b.Sonuc(N.NormalizasyonAd[m] + " – histogram", Grafik.Histogram(Histogram.Hesapla(r), Color.FromArgb(201, 184, 230)));
                b.Bilgi(N.NormalizasyonAd[m].PadRight(40) + ar.A.ToString("0.0").PadLeft(12) + ar.B.ToString("0.0").PadLeft(14) + (m == 0 ? "—" : ar.C.ToString("0.0")).PadLeft(8) + (m == 0 ? "—" : ar.D.ToString("0.0")).PadLeft(8) + ar.Alti.ToString().PadLeft(9) + ar.Ustu.ToString().PadLeft(10));
            }
            double A = a.Deger, B = bb.Deger, P = Math.Max(A, Math.Min(B, pin.Deger));
            double c = A < 0 ? 0 : A, d = B > 255 ? 255 : B, pout = (P - A) * (d - c) / (B - A) + c;
            b.Bilgi("");
            b.Bilgi("Slayttaki örnek: c = " + c + ", d = " + d);
            b.Bilgi("Pout = (Pin − a)(d − c)/(b − a) + c = (" + P + " − (" + A + "))·(" + d + " − " + c + ")/(" + B + " − (" + A + ")) + " + c + " = " + pout.ToString("0.00"));
        }
    }

    /// <summary>W6 Ödev 4: köşelere tıklanarak çizilen bölgenin içi netleşir, dışı bulanıklaşır.</summary>
    public sealed class CokgenNetBulanik : Odev
    {
        readonly CokgenSecici cokgen = new CokgenSecici();
        readonly NetBulanik nb = new NetBulanik();
        int W;

        public override string VarsayilanOrnek { get { return "yuz"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            p.Not("Giriş resminde bölgenin köşelerine tıklayın; noktalar çizgiyle birleşir. İlk noktaya tıklayınca ya da sağ tıkla bölge kapanır.");
            p.Dugmeler(Tuple.Create<string, Action>("Kapat", cokgen.Kapat), Tuple.Create<string, Action>("Geri al", cokgen.GeriAl), Tuple.Create<string, Action>("Temizle", cokgen.Temizle));
            nb.AyarlariKur(p);
        }

        public override void GirisDegisti(Resim giris) { cokgen.Temizle(); W = giris.Genislik; }
        public override bool GirisTiklandi(int x, int y, MouseButtons tus) { return cokgen.Tikla(x, y, tus, W); }
        public override void GirisUzerineCiz(Graphics g, ResimKutusu k) { cokgen.KutudaCiz(g, k); }

        public override void Calistir(Baglam b)
        {
            W = b.Giris.Genislik;
            if (!cokgen.Kapali) { b.Bilgi(cokgen.Noktalar.Count + " nokta. Bölgeyi kapatın."); return; }
            var r = N.MaskeyleBirlestir(nb.Net(b.Giris), nb.Bulanik(b.Giris), F.MaskeAgirlik(cokgen.Maske(b.Giris.Genislik, b.Giris.Yukseklik)));
            float olcek = Math.Max(1, W / 600f);
            b.Sonuc("İçi net, dışı bulanık", Grafik.Isaretle(r, g => cokgen.Ciz(g, q => q, olcek)));
            b.Sonuc("Sınır çizgisi olmadan", r);
            b.Bilgi(nb.Ozet);
        }
    }

    /// <summary>W6 Ödev 5: mouse'u takip eden netleştirme fırçası.</summary>
    public sealed class NetlestirmeFircasi : Odev
    {
        readonly Firca firca = new Firca();
        Secim giris, algo;
        Kaydirici yogunluk;
        Resim kaynak, hazir, net; string anahtar;

        public override string VarsayilanOrnek { get { return "yuz"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            p.Not("Çıkış resminin üzerinde sol tuşa basılı tutup boyayın.");
            giris = p.Secim("Giriş", "Hafif bulanık (etki rahat görülsün)", "Orijinal");
            p.Dugme("Temizle", () => { if (hazir != null) firca.Sifirla(hazir.Genislik, hazir.Yukseklik); });
            firca.AyarlariKur(p);
            yogunluk = p.Kaydirici("Yoğunluk", 3, 40, 15, 10);
            algo = p.Secim("Algoritma", "Kenar bulma (unsharp, Gauss 7×7)", "Matris (çekirdek)");
        }

        public override void GirisDegisti(Resim g) { firca.Sifirla(g.Genislik, g.Yukseklik); }

        public override bool CikisTiklandi(int sonuc, int x, int y, MouseButtons tus)
        {
            if (sonuc != 0 || tus != MouseButtons.Left || hazir == null) return false;
            firca.Bas(x, y, hazir.Genislik, hazir.Yukseklik);
            return true;
        }

        public override bool CikisSurukle(int sonuc, int x, int y, MouseButtons tus) { return CikisTiklandi(sonuc, x, y, tus); }

        public override void Calistir(Baglam b)
        {
            string k = giris.Indeks + "/" + algo.Indeks + "/" + yogunluk.Deger;
            if (b.Giris != kaynak || k != anahtar || net == null)
            {
                bool girisDegisti = giris.Indeks.ToString() != (anahtar ?? "").Split('/')[0];
                kaynak = b.Giris; anahtar = k;
                // Etkinin rahat görülmesi için giriş istenirse hafifçe bulanıklaştırılır
                hazir = giris.Indeks == 0 ? F.GaussFiltre(b.Giris, 7, 1.5) : b.Giris;
                net = N.Netlestir(algo.Indeks == 0 ? 2 : 3, hazir, 7, yogunluk.Ondalik, Normalizasyon.Kirp);
                if (girisDegisti) firca.Sifirla(hazir.Genislik, hazir.Yukseklik);
            }
            b.Sonuc("Basılı tutup boyayın", firca.ImlecliCiz(firca.Uygula(hazir, net)));
            b.Sonuc("Tamamen netleştirilmiş (karşılaştırma)", net);
        }
    }

    /// <summary>W6 Ödev 6: belirlenen bölgenin içi net, dışı bulanık (otomatik); iç/dış yer değiştirebilir, sınır çizilir.</summary>
    public sealed class OtomatikBolge : Odev
    {
        readonly CokgenSecici cokgen = new CokgenSecici();
        readonly NetBulanik nb = new NetBulanik();
        Secim sekil;
        Onay degistir, sinir;
        Kaydirici gecis;
        RectangleF? kutu; PointF bas; bool surukluyor;
        int W, H;

        public override void AyarlariKur(AyarPaneli p)
        {
            sekil = p.Secim("Bölge", "Elips", "Dikdörtgen", "Çokgen");
            p.Not("Elips/dikdörtgen bölge otomatik olarak ortada oluşturulur; giriş resminde sürükleyerek yeniden çizebilirsiniz. Çokgende köşelere tıklayın, ilk noktaya tıklayarak kapatın.");
            p.Dugmeler(Tuple.Create<string, Action>("Otomatik bölge", () => kutu = Otomatik()), Tuple.Create<string, Action>("Çokgeni temizle", cokgen.Temizle));
            degistir = p.Onay("İç bulanık, dış net (yer değiştir)");
            sinir = p.Onay("Bölge sınırını çiz", true);
            gecis = p.Kaydirici("Kenar geçişi (piksel)", 0, 30, 6);
            nb.AyarlariKur(p);
        }

        /// <summary>Resmin ortasında, kenarlardan içeride otomatik bölge.</summary>
        RectangleF Otomatik() { return RectangleF.FromLTRB(W * 0.2f, H * 0.15f, W * 0.8f, H * 0.85f); }

        public override void GirisDegisti(Resim g) { W = g.Genislik; H = g.Yukseklik; kutu = Otomatik(); cokgen.Temizle(); }

        public override bool GirisTiklandi(int x, int y, MouseButtons tus)
        {
            if (sekil.Indeks == 2) return cokgen.Tikla(x, y, tus, W);
            if (tus != MouseButtons.Left) return false;
            bas = new PointF(x, y); surukluyor = true; kutu = new RectangleF(x, y, 0, 0);
            return false;
        }

        public override bool GirisSurukle(int x, int y, MouseButtons tus)
        {
            if (sekil.Indeks < 2 && surukluyor) kutu = RectangleF.FromLTRB(Math.Min(bas.X, x), Math.Min(bas.Y, y), Math.Max(bas.X, x), Math.Max(bas.Y, y));
            return false;
        }

        public override bool GirisBirak(int x, int y, MouseButtons tus)
        {
            if (!surukluyor) return false;
            surukluyor = false;
            if (kutu.HasValue && (kutu.Value.Width < 4 || kutu.Value.Height < 4)) kutu = Otomatik();
            return true;
        }

        void KutuCiz(Graphics g, RectangleF r, float kalin)
        {
            using (var k1 = new Pen(Color.Black, kalin)) using (var k2 = new Pen(Color.FromArgb(255, 214, 10), kalin) { DashPattern = new[] { 4f, 4f } })
            {
                if (sekil.Indeks == 1) { g.DrawRectangle(k1, r.X, r.Y, r.Width, r.Height); g.DrawRectangle(k2, r.X, r.Y, r.Width, r.Height); }
                else { g.DrawEllipse(k1, r); g.DrawEllipse(k2, r); }
            }
        }

        public override void GirisUzerineCiz(Graphics g, ResimKutusu k)
        {
            if (sekil.Indeks == 2) { cokgen.KutudaCiz(g, k); return; }
            if (!kutu.HasValue) return;
            PointF a = k.KutuNoktasi(kutu.Value.Left, kutu.Value.Top), c = k.KutuNoktasi(kutu.Value.Right, kutu.Value.Bottom);
            KutuCiz(g, RectangleF.FromLTRB(a.X, a.Y, c.X, c.Y), 2);
        }

        bool[] KutuMaskesi(RectangleF r)
        {
            var m = new bool[W * H];
            double cx = (r.Left + r.Right) / 2, cy = (r.Top + r.Bottom) / 2, rx = Math.Max(1, r.Width / 2), ry = Math.Max(1, r.Height / 2);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    double px = x + 0.5, py = y + 0.5;
                    m[y * W + x] = sekil.Indeks == 1 ? px >= r.Left && px <= r.Right && py >= r.Top && py <= r.Bottom
                                                     : (px - cx) * (px - cx) / (rx * rx) + (py - cy) * (py - cy) / (ry * ry) <= 1;
                }
            return m;
        }

        public override void Calistir(Baglam b)
        {
            W = b.Giris.Genislik; H = b.Giris.Yukseklik;
            if (!kutu.HasValue) kutu = Otomatik();
            bool[] maske = null;
            if (sekil.Indeks == 2) { if (cokgen.Kapali) maske = cokgen.Maske(W, H); }
            else if (!surukluyor) maske = KutuMaskesi(kutu.Value);
            if (maske == null) { b.Bilgi(sekil.Indeks == 2 ? cokgen.Noktalar.Count + " nokta. Çokgeni kapatın." : "Bölgeyi sürükleyin."); return; }
            var m = N.YumusakMaske(maske, W, H, gecis.Deger);
            Resim net = nb.Net(b.Giris), bul = nb.Bulanik(b.Giris);
            var r = degistir.Deger ? N.MaskeyleBirlestir(bul, net, m) : N.MaskeyleBirlestir(net, bul, m);
            float kal = Math.Max(2, W / 300f);
            b.Sonuc(degistir.Deger ? "İçi bulanık, dışı net" : "İçi net, dışı bulanık", !sinir.Deger ? r.Bitmap() : Grafik.Isaretle(r, g =>
            {
                if (sekil.Indeks == 2) cokgen.Ciz(g, q => q, Math.Max(1, W / 600f)); else KutuCiz(g, kutu.Value, kal);
            }));
            b.Bilgi(nb.Ozet + ", kenar geçişi " + gecis.Deger + " piksel");
        }
    }
}
