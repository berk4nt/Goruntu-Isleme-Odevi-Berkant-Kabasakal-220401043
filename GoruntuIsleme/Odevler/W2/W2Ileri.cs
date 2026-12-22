using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using GoruntuIsleme.Arayuz;
using GoruntuIsleme.Cekirdek;
using H = GoruntuIsleme.Cekirdek.Histogram;
using N = GoruntuIsleme.Cekirdek.NoktaIslem;

namespace GoruntuIsleme.Odevler.W2
{
    /// <summary>W2 Ödev 6: fareyle çizilen kapalı bölgede parlaklık, kontrast ve renk değişimi; nokta içeride mi testi.</summary>
    public sealed class BolgeDuzenleme : Odev
    {
        readonly List<PointF> noktalar = new List<PointF>();
        bool kapali;
        Point? test; bool testIcinde;
        Kaydirici parlak, c, kr, ky, km;
        Secim mod;
        Sayi x1, x2;
        int[] bolgeHist;

        public override void AyarlariKur(AyarPaneli p)
        {
            p.Not("a) Giriş resmine tıklayarak köşe ekleyin. İlk noktaya tıklayınca ya da sağ tıkla bölge kapanır.\nb) Bölge kapandıktan sonra giriş resmine tıklayın: nokta İÇERİDE mi DIŞARIDA mı yazılır.");
            p.Dugmeler(Tuple.Create<string, Action>("Geri al", () => { if (!kapali && noktalar.Count > 0) noktalar.RemoveAt(noktalar.Count - 1); }),
                       Tuple.Create<string, Action>("Kapat", () => { if (noktalar.Count >= 3) kapali = true; }),
                       Tuple.Create<string, Action>("Temizle", () => { noktalar.Clear(); kapali = false; test = null; }));
            parlak = p.Kaydirici("i) Parlaklık", -255, 255, 0);
            mod = p.Secim("ii) Kontrast", "Yok", "Histogram (X1, X2)", "Formül (C)");
            mod.Indeks = 1;
            x1 = p.Sayi("X1 (bölge histogramında sol tık)", 0, 255, 0);
            x2 = p.Sayi("X2 (bölge histogramında sağ tık)", 0, 255, 255);
            p.Dugme("Bölgeye göre otomatik sınır", () => { if (bolgeHist == null) return; var s = H.OtomatikSinir(bolgeHist); x1.Deger = s[0]; x2.Deger = s[1]; });
            c = p.Kaydirici("Kontrast seviyesi C (formül)", -255, 255, 80);
            kr = p.Kaydirici("iii) Kırmızı", -255, 255, 0);
            ky = p.Kaydirici("iii) Yeşil", -255, 255, 0);
            km = p.Kaydirici("iii) Mavi", -255, 255, 0);
        }

        public override void GirisDegisti(Resim giris) { noktalar.Clear(); kapali = false; test = null; }

        public override bool GirisTiklandi(int x, int y, MouseButtons tus)
        {
            if (kapali)
            {
                test = new Point(x, y);
                testIcinde = Cokgen.Icinde(x + 0.5, y + 0.5, noktalar);
                return true;
            }
            if (tus == MouseButtons.Right) { if (noktalar.Count >= 3) kapali = true; return true; }
            // İlk noktaya yakın tıklama bölgeyi kapatır
            if (noktalar.Count >= 3 && Math.Abs(noktalar[0].X - x) + Math.Abs(noktalar[0].Y - y) < 12) { kapali = true; return true; }
            noktalar.Add(new PointF(x, y));
            return true;
        }

        public override bool CikisTiklandi(int sonuc, int x, int y, MouseButtons tus)
        {
            if (sonuc != 1 || bolgeHist == null) return false;
            int v = Grafik.TonDegeri(x);
            if (tus == MouseButtons.Right) x2.Deger = v; else x1.Deger = v;
            return false;
        }

        public override void GirisUzerineCiz(Graphics g, ResimKutusu k) { CokgenCiz(g, p => k.KutuNoktasi(p.X, p.Y), 1); }

        void CokgenCiz(Graphics g, Func<PointF, PointF> donustur, float olcek)
        {
            if (noktalar.Count == 0) return;
            var pts = noktalar.Select(donustur).ToArray();
            using (var kalem = new Pen(Color.FromArgb(255, 214, 10), 2 * olcek) { DashStyle = kapali ? DashStyle.Solid : DashStyle.Dash })
            {
                if (pts.Length > 1) { if (kapali) g.DrawPolygon(kalem, pts); else g.DrawLines(kalem, pts); }
                foreach (var p in pts) g.FillEllipse(Brushes.Yellow, p.X - 3 * olcek, p.Y - 3 * olcek, 6 * olcek, 6 * olcek);
            }
            if (test.HasValue)
            {
                var t = donustur(test.Value);
                using (var f = new SolidBrush(testIcinde ? Color.LimeGreen : Color.Red)) g.FillEllipse(f, t.X - 5 * olcek, t.Y - 5 * olcek, 10 * olcek, 10 * olcek);
            }
        }

        public override void Calistir(Baglam b)
        {
            bolgeHist = null;
            if (!kapali)
            {
                b.Bilgi("a) Resme tıklayarak köşe ekleyin. Nokta sayısı: " + noktalar.Count);
                b.Bilgi("İlk noktaya tıklayın ya da sağ tık → bölgeyi kapat.");
                return;
            }
            var maske = Cokgen.Maske(b.Giris.Genislik, b.Giris.Yukseklik, noktalar);
            bolgeHist = H.Hesapla(b.Giris, Kanal.Gri, maske);
            // Sıra: parlaklık → kontrast → kanal kaydırma. Üç adım tek tabloda birleştirilir.
            int[] kontrast = mod.Indeks == 1 ? N.Germe(x1.Tam, x2.Tam) : mod.Indeks == 2 ? N.KontrastFormulu(c.Deger) : N.Tablo(v => v);
            int pd = parlak.Deger;
            Func<int, int[]> kanal = d => N.Tablo(v => kontrast[Resim.Sinirla((int)v + pd)] + d);
            var cikis = N.Uygula(b.Giris, kanal(kr.Deger), kanal(ky.Deger), kanal(km.Deger), maske);
            float olcek = Math.Max(1, b.Giris.Genislik / 600f);
            b.Sonuc("Bölge içi düzenlenmiş", Grafik.Isaretle(cikis, g => CokgenCiz(g, p => p, olcek)));
            b.Sonuc("Bölge histogramı – sol tık X1, sağ tık X2", Grafik.Histogram(bolgeHist, Grafik.Acik, new[] { new Grafik.Isaret(x1.Tam, Grafik.Mavi, "X1=" + x1.Tam), new Grafik.Isaret(x2.Tam, Grafik.Sari, "X2=" + x2.Tam) }));
            b.Bilgi("b) Bölge kapalı (" + noktalar.Count + " köşe, " + maske.Count(m => m) + " piksel). Giriş resmine tıklayın:");
            b.Bilgi(test.HasValue ? "(" + test.Value.X + ", " + test.Value.Y + ") → " + (testIcinde ? "İÇERİDE" : "DIŞARIDA") : "nokta testi");
        }
    }

    /// <summary>W2 Ödev 7: renkli resimde kanal histogramları, istatistikler ve otomatik yorum.</summary>
    public sealed class KanalHistogramlari : Odev
    {
        public override void Calistir(Baglam b)
        {
            var kanallar = new[] { Kanal.R, Kanal.G, Kanal.B, Kanal.Gri };
            var adlar = new[] { "Kırmızı", "Yeşil", "Mavi", "Gri (parlaklık)" };
            var renkler = new[] { Grafik.Kirmizi, Grafik.Yesil, Grafik.KanalMavi, Grafik.Acik };
            var h = kanallar.Select(k => H.Hesapla(b.Giris, k)).ToArray();
            var s = h.Select(H.Istatistik).ToArray();
            b.Sonuc("R, G, B üst üste", Grafik.Histogram(h.Take(3).ToArray(), renkler.Take(3).ToArray()));
            for (int k = 0; k < 4; k++) b.Sonuc(adlar[k] + " histogramı", Grafik.Histogram(h[k], renkler[k]));
            b.Sonuc("Giriş", b.Giris);

            b.Bilgi("Kanal        Min  Max  Ortalama  Std.sapma  Medyan  Tepe (ton:adet)");
            for (int k = 0; k < 4; k++)
                b.Bilgi(adlar[k].Split(' ')[0].PadRight(12) + s[k].Min.ToString().PadLeft(4) + s[k].Max.ToString().PadLeft(5) + s[k].Ortalama.ToString("0.0").PadLeft(10) + s[k].StdSapma.ToString("0.0").PadLeft(11) + s[k].Medyan.ToString().PadLeft(8) + ("   " + s[k].Tepe + ": " + s[k].TepeAdet));
            b.Bilgi("");
            b.Bilgi("Otomatik yorum:");
            foreach (var y in Yorumlar(s)) b.Bilgi("• " + y);
        }

        /// <summary>Histogram istatistiklerinden otomatik yorum cümleleri üretir.</summary>
        static IEnumerable<string> Yorumlar(HistIstatistik[] s)
        {
            var ad = new[] { "kırmızı", "yeşil", "mavi" };
            var ort = new[] { s[0].Ortalama, s[1].Ortalama, s[2].Ortalama };
            int ust = Array.IndexOf(ort, ort.Max()), dus = Array.IndexOf(ort, ort.Min());
            yield return "Baskın kanal " + ad[ust] + " (ortalama " + ort[ust].ToString("0") + "), en zayıf kanal " + ad[dus] + " (ortalama " + ort[dus].ToString("0") + "). Resmin genel renk tonu " + ad[ust] + " yönünde.";
            yield return ort.Max() - ort.Min() > 25
                ? "Kanal ortalamaları birbirinden belirgin farklı: resimde bir renk kayması var. Beyaz dengesi düzeltilebilir."
                : "Kanal ortalamaları birbirine yakın: renkler dengeli, belirgin bir renk kayması yok.";
            var g = s[3];
            if (g.Ortalama < 70) yield return "Parlaklık ortalaması " + g.Ortalama.ToString("0") + ": resim karanlık, histogram sola yığılmış. Parlaklık veya kontrast artırılabilir.";
            else if (g.Ortalama > 185) yield return "Parlaklık ortalaması " + g.Ortalama.ToString("0") + ": resim çok açık, histogram sağa yığılmış.";
            else yield return "Parlaklık ortalaması " + g.Ortalama.ToString("0") + ": tonlar orta bölgede.";
            yield return g.Max - g.Min < 150 || g.StdSapma < 35
                ? "Gri tonlar " + g.Min + "–" + g.Max + " aralığında (std " + g.StdSapma.ToString("0") + "): kontrast düşük. Histogram germe ile iyileştirilebilir."
                : "Gri tonlar " + g.Min + "–" + g.Max + " aralığına yayılmış (std " + g.StdSapma.ToString("0") + "): kontrast yeterli.";
        }
    }

    /// <summary>W2 Ödev 8: gri resimde 10 noktaya verilen renklerden tüm resmi renklendirme.</summary>
    public sealed class NoktadanRenklendirme : Odev
    {
        const int Azami = 10;
        sealed class Tohum { public int X, Y; public Color Renk; }
        readonly List<Tohum> tohumlar = new List<Tohum>();
        RenkSecici renk;
        Kaydirici konum, ton;

        public override void AyarlariKur(AyarPaneli p)
        {
            renk = p.Renk("Sıradaki noktanın rengi", Color.FromArgb(0xc0, 0x39, 0x2b));
            p.Not("Gri resme (ilk çıkış) tıklayarak en çok 10 nokta ekleyin.");
            p.Dugmeler(Tuple.Create<string, Action>("Son noktayı sil", () => { if (tohumlar.Count > 0) tohumlar.RemoveAt(tohumlar.Count - 1); }),
                       Tuple.Create<string, Action>("Temizle", () => tohumlar.Clear()));
            p.Dugme("Orijinalden 10 nokta (gösterim)", OrijinaldenAl);
            konum = p.Kaydirici("Konum etkisi (piksel)", 10, 500, 120);
            ton = p.Kaydirici("Ton benzerliği etkisi", 3, 150, 25);
        }

        Resim sonGiris;

        public override void GirisDegisti(Resim giris) { tohumlar.Clear(); }

        /// <summary>Gösterim için: orijinal renkli resimden 5 sütun × 2 satırlık ızgaranın hücre merkezlerinin rengini al.</summary>
        void OrijinaldenAl()
        {
            if (sonGiris == null) return;
            tohumlar.Clear();
            for (int k = 0; k < Azami; k++)
            {
                int x = (int)Math.Round((k % 5 + 0.5) * sonGiris.Genislik / 5), y = (int)Math.Round((k / 5 + 0.5) * sonGiris.Yukseklik / 2);
                tohumlar.Add(new Tohum { X = x, Y = y, Renk = sonGiris.GetPixel(x, y) });
            }
        }

        public override bool CikisTiklandi(int sonuc, int x, int y, MouseButtons tus)
        {
            if (sonuc != 0 || tus != MouseButtons.Left || tohumlar.Count >= Azami) return false;
            tohumlar.Add(new Tohum { X = x, Y = y, Renk = renk.Deger });
            return true;
        }

        static double[] YCbCr(Color c)
        {
            return new[] { 0.299 * c.R + 0.587 * c.G + 0.114 * c.B, -0.168736 * c.R - 0.331264 * c.G + 0.5 * c.B, 0.5 * c.R - 0.418688 * c.G - 0.081312 * c.B };
        }

        /// <summary>
        /// Her piksel için tohumların ağırlıklı ortalaması: w = 1 / ((d/konum)² + (Δgri/ton)² + ε)².
        /// Parlaklık (Y) pikselin kendi gri değerinden, renk farkları (Cb, Cr) tohumlardan gelir.
        /// </summary>
        Resim Renklendir(Resim gri)
        {
            var cikis = gri.Kopya();
            if (tohumlar.Count == 0) return cikis;
            double S2 = konum.Deger * (double)konum.Deger, T2 = ton.Deger * (double)ton.Deger;
            var td = tohumlar.Select(t => { var y = YCbCr(t.Renk); return new[] { t.X, t.Y, gri.R(t.X, t.Y), y[1], y[2] }; }).ToArray();
            for (int y = 0; y < gri.Yukseklik; y++)
                for (int x = 0; x < gri.Genislik; x++)
                {
                    double g = gri.R(x, y), ws = 0, cb = 0, cr = 0;
                    foreach (var s in td)
                    {
                        double d2 = ((x - s[0]) * (x - s[0]) + (y - s[1]) * (y - s[1])) / S2 + (g - s[2]) * (g - s[2]) / T2 + 1e-6;
                        double w = 1 / (d2 * d2);
                        ws += w; cb += w * s[3]; cr += w * s[4];
                    }
                    cb /= ws; cr /= ws;
                    cikis.SetPixel(x, y, Resim.Sinirla(g + 1.402 * cr), Resim.Sinirla(g - 0.344136 * cb - 0.714136 * cr), Resim.Sinirla(g + 1.772 * cb));
                }
            return cikis;
        }

        Bitmap NoktalarlaCiz(Resim r)
        {
            float rr = Math.Max(5, r.Genislik / 70f);
            return Grafik.Isaretle(r, g =>
            {
                using (var yazi = new Font("Segoe UI", rr * 1.2f, FontStyle.Bold, GraphicsUnit.Pixel))
                    for (int k = 0; k < tohumlar.Count; k++)
                    {
                        var t = tohumlar[k];
                        using (var f = new SolidBrush(t.Renk)) g.FillEllipse(f, t.X - rr, t.Y - rr, 2 * rr, 2 * rr);
                        using (var kalem = new Pen(Color.White, 2)) g.DrawEllipse(kalem, t.X - rr, t.Y - rr, 2 * rr, 2 * rr);
                        g.DrawString((k + 1).ToString(), yazi, Brushes.White, t.X + rr + 1, t.Y - 2 * rr);
                    }
            });
        }

        public override void Calistir(Baglam b)
        {
            sonGiris = b.Giris;
            var gri = N.Gri(b.Giris);
            var cikis = Renklendir(gri);
            b.Sonuc("Eski siyah-beyaz resim (tıklayın)", NoktalarlaCiz(gri));
            b.Sonuc("Algoritmanın renklendirmesi", NoktalarlaCiz(cikis));
            b.Sonuc("Karşılaştırma: gerçek renkli resim", b.Giris);
            b.Bilgi("Nokta sayısı: " + tohumlar.Count + "/" + Azami);
            for (int k = 0; k < tohumlar.Count; k++) b.Bilgi("  " + (k + 1) + ". (" + tohumlar[k].X + ", " + tohumlar[k].Y + ")  RGB(" + tohumlar[k].Renk.R + ", " + tohumlar[k].Renk.G + ", " + tohumlar[k].Renk.B + ")");
            if (tohumlar.Count > 0)
            {
                double s = 0;
                for (int y = 0; y < cikis.Yukseklik; y++)
                    for (int x = 0; x < cikis.Genislik; x++)
                        s += Math.Abs(cikis.R(x, y) - b.Giris.R(x, y)) + Math.Abs(cikis.G(x, y) - b.Giris.G(x, y)) + Math.Abs(cikis.B(x, y) - b.Giris.B(x, y));
                b.Bilgi("Gerçek renklerden ortalama mutlak fark: " + (s / (cikis.Genislik * cikis.Yukseklik * 3.0)).ToString("0.0") + " (0 = birebir aynı)");
            }
        }
    }

    /// <summary>W2 Ödev 9: gece görüş – çoklu doğrusal germe ve seçilen bölgede ek aydınlatma.</summary>
    public sealed class GeceGorus : Odev
    {
        Sayi x1, x2;
        Kaydirici orta, ortaCikis, kazanc;
        Rectangle? bolge;
        Point surukBas;
        bool surukluyor;

        public override string VarsayilanOrnek { get { return "karanlik"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            x1 = p.Sayi("X1 (giriş histogramında sol tık)", 0, 253, 0);
            x2 = p.Sayi("X2 (giriş histogramında sağ tık)", 2, 255, 255);
            orta = p.Kaydirici("Orta nokta (giriş tonu)", 1, 254, 128);
            ortaCikis = p.Kaydirici("Orta noktanın çıkış tonu", 1, 254, 128);
            p.Not("Orta noktayı yukarı çekmek karanlık tonları açar, açık tonları birbirine yaklaştırır.");
            p.Dugme("Otomatik ayarla", () => { if (sonGiris != null) Otomatik(sonGiris); });
            kazanc = p.Kaydirici("Bölgesel ışık artırma (%)", 0, 300, 60);
            p.Not("Giriş resminde sürükleyerek aydınlatılacak bölgeyi seçin.");
            p.Dugme("Bölgeyi kaldır", () => bolge = null);
        }

        Resim sonGiris;

        public override void GirisDegisti(Resim giris) { bolge = null; Otomatik(giris); }

        void Otomatik(Resim giris)
        {
            var h = H.Hesapla(giris);
            var s = H.OtomatikSinir(h);
            int med = H.Istatistik(h).Medyan;
            x1.Deger = s[0]; x2.Deger = Math.Max(s[0] + 2, s[1]);
            // Orta tonu (medyan) 128'in biraz üstüne taşıyarak karanlık tonları aç
            orta.Deger = Math.Min(x2.Tam - 1, Math.Max(x1.Tam + 1, med));
            ortaCikis.Deger = 150;
        }

        public override bool GirisTiklandi(int x, int y, MouseButtons tus)
        {
            if (tus != MouseButtons.Left) return false;
            surukBas = new Point(x, y); surukluyor = true;
            bolge = new Rectangle(x, y, 0, 0);
            return false;
        }

        public override bool GirisSurukle(int x, int y, MouseButtons tus)
        {
            if (!surukluyor) return false;
            bolge = Rectangle.FromLTRB(Math.Min(surukBas.X, x), Math.Min(surukBas.Y, y), Math.Max(surukBas.X, x), Math.Max(surukBas.Y, y));
            return false; // sürüklerken yalnız çerçeve çizilir
        }

        public override bool GirisBirak(int x, int y, MouseButtons tus)
        {
            if (!surukluyor) return false;
            surukluyor = false;
            if (bolge.HasValue && bolge.Value.Width < 4 && bolge.Value.Height < 4) bolge = null;
            return true;
        }

        public override void GirisUzerineCiz(Graphics g, ResimKutusu k)
        {
            if (!bolge.HasValue) return;
            var r = bolge.Value;
            PointF a = k.KutuNoktasi(r.Left, r.Top), c = k.KutuNoktasi(r.Right, r.Bottom);
            using (var kalem = new Pen(Color.FromArgb(255, 214, 10), 2) { DashStyle = DashStyle.Dash }) g.DrawRectangle(kalem, a.X, a.Y, c.X - a.X, c.Y - a.Y);
        }

        public override bool CikisTiklandi(int sonuc, int x, int y, MouseButtons tus)
        {
            if (sonuc != 1) return false;
            int v = Grafik.TonDegeri(x);
            if (tus == MouseButtons.Right) x2.Deger = Math.Max(v, x1.Tam + 2); else x1.Deger = Math.Min(v, x2.Tam - 2);
            return false;
        }

        /// <summary>Seçilen bölgede çarpımsal ek aydınlatma; etki kenarlara doğru yumuşakça azalır (sınırda keskin çizgi oluşmaz).</summary>
        static void BolgeselIsik(Resim r, Rectangle b, int kazanc, int yumusak)
        {
            int x0 = Math.Max(0, b.Left), x1 = Math.Min(r.Genislik - 1, b.Right), y0 = Math.Max(0, b.Top), y1 = Math.Min(r.Yukseklik - 1, b.Bottom);
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    int kenar = Math.Min(Math.Min(x - x0, x1 - x), Math.Min(y - y0, y1 - y));
                    double w = yumusak > 0 ? Math.Min(1, kenar / (double)yumusak) : 1;
                    double k = 1 + kazanc / 100.0 * w;
                    r.SetPixel(x, y, Resim.Sinirla(r.R(x, y) * k), Resim.Sinirla(r.G(x, y) * k), Resim.Sinirla(r.B(x, y) * k));
                }
        }

        public override void Calistir(Baglam b)
        {
            sonGiris = b.Giris;
            int a = x1.Tam, c = Math.Max(a + 2, x2.Tam);
            int m = Math.Min(c - 1, Math.Max(a + 1, orta.Deger));
            var t = N.Parcali(new[] { a, 0 }, new[] { m, ortaCikis.Deger }, new[] { c, 255 });
            var cikis = N.Uygula(b.Giris, t);
            if (bolge.HasValue) BolgeselIsik(cikis, bolge.Value, kazanc.Deger, 25);
            b.Sonuc("Gece görüş sonucu", cikis);
            b.Sonuc("Giriş histogramı ve dönüşüm eğrisi (sol tık X1, sağ tık X2)", Grafik.Histogram(H.Hesapla(b.Giris), Grafik.Acik,
                new[] { new Grafik.Isaret(a, Grafik.Mavi, "X1=" + a), new Grafik.Isaret(c, Grafik.Sari, "X2=" + c), new Grafik.Isaret(m, Grafik.Turuncu) }, null, t));
            b.Sonuc("Sonuç histogramı", Grafik.Histogram(H.Hesapla(cikis), Grafik.Sari));
            b.Sonuc("Gece çekimi (giriş)", b.Giris);
            b.Bilgi("Kırılma noktaları: (" + a + ", 0) → (" + m + ", " + ortaCikis.Deger + ") → (" + c + ", 255)");
            b.Bilgi(bolge.HasValue ? "Bölge: " + bolge.Value.Width + "×" + bolge.Value.Height + " piksel, +" + kazanc.Deger + "% ışık" : "Bölge seçilmedi (giriş resminde sürükleyin).");
        }
    }

    /// <summary>W2 Ödev 10: kişiye özel renk paleti – 16.777.216 rengin tamamından seçim ve kaydetme.</summary>
    public sealed class RenkPaleti : Odev
    {
        static Bitmap tumRenkler;
        static readonly string PaletDosyasi = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GoruntuIsleme", "kisisel_palet.txt");
        Color taban = Color.FromArgb(200, 60, 40), secilen = Color.FromArgb(200, 60, 40);
        readonly List<Color> kayitli = new List<Color>();
        Kaydirici mavi;
        bool guncelleniyor;

        public override bool GirisGerekli { get { return false; } }

        public RenkPaleti()
        {
            try { if (File.Exists(PaletDosyasi)) foreach (var s in File.ReadAllLines(PaletDosyasi)) if (s.Length == 7) kayitli.Add(ColorTranslator.FromHtml(s)); } catch { }
        }

        public override void AyarlariKur(AyarPaneli p)
        {
            mavi = p.Kaydirici("Mavi (B) – karo seçimi", 0, 255, taban.B);
            p.Degisti += () => { if (!guncelleniyor && mavi.Deger != taban.B) TabanSec(Color.FromArgb(taban.R, taban.G, mavi.Deger)); };
            p.Dugme("Seçilen rengi palete kaydet", () => { kayitli.Add(secilen); if (kayitli.Count > 32) kayitli.RemoveAt(0); PaletiYaz(); });
            p.Dugme("Paleti temizle", () => { kayitli.Clear(); PaletiYaz(); });
            p.Not("Tüm renkler resmine, B karosuna ya da ton şeridine tıklayarak (sürükleyerek) renk seçin. Kişisel palet resminde sol tık rengi seçer, sağ tık siler. Palet bilgisayarda saklanır.");
        }

        void PaletiYaz()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(PaletDosyasi));
                File.WriteAllLines(PaletDosyasi, kayitli.Select(Hex));
            }
            catch { }
        }

        static string Hex(Color c) { return "#" + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2"); }

        void TabanSec(Color c)
        {
            taban = c; secilen = c;
            guncelleniyor = true; mavi.Deger = c.B; guncelleniyor = false;
        }

        /// <summary>
        /// 256³ = 16.777.216 rengin tamamı: 16×16 karodan oluşan 4096×4096 resim.
        /// Karo numarası mavi (B); karo içinde yatay eksen kırmızı (R), dikey eksen yeşil (G):
        /// x = (B mod 16)·256 + R,  y = ⌊B / 16⌋·256 + G
        /// </summary>
        static Bitmap TumRenkler()
        {
            if (tumRenkler != null) return tumRenkler;
            var r = new Resim(4096, 4096);
            for (int b = 0; b < 256; b++)
            {
                int ox = b % 16 * 256, oy = b / 16 * 256;
                for (int g = 0; g < 256; g++)
                    for (int k = 0; k < 256; k++) r.SetPixel(ox + k, oy + g, k, g, b);
            }
            return tumRenkler = r.Bitmap();
        }

        /// <summary>Seçilen rengin tonları: soldan sağa beyaz → renk → siyah.</summary>
        static Color Ton(Color c, double t)
        {
            if (t < 0.5) { double u = t * 2; return Color.FromArgb((int)Math.Round(255 + (c.R - 255) * u), (int)Math.Round(255 + (c.G - 255) * u), (int)Math.Round(255 + (c.B - 255) * u)); }
            double v = (t - 0.5) * 2;
            return Color.FromArgb((int)Math.Round(c.R * (1 - v)), (int)Math.Round(c.G * (1 - v)), (int)Math.Round(c.B * (1 - v)));
        }

        public override bool CikisTiklandi(int sonuc, int x, int y, MouseButtons tus)
        {
            switch (sonuc)
            {
                case 0: TabanSec(Color.FromArgb(x % 256, y % 256, y / 256 * 16 + x / 256)); return true;
                case 1: TabanSec(Color.FromArgb(x, y, taban.B)); return true;
                case 2: secilen = Ton(taban, x / 255.0); return true;
                case 3:
                    int i = y / 40 * 8 + x / 40;
                    if (i >= kayitli.Count) return false;
                    if (tus == MouseButtons.Right) { kayitli.RemoveAt(i); PaletiYaz(); } else secilen = kayitli[i];
                    return true;
            }
            return false;
        }

        public override bool CikisSurukle(int sonuc, int x, int y, MouseButtons tus) { return sonuc < 3 && CikisTiklandi(sonuc, x, y, tus); }

        public override void Calistir(Baglam b)
        {
            b.KaliciSonuc("16.777.216 rengin tamamı (16×16 karo, karo = B)", TumRenkler());
            var karo = new Resim(256, 256);
            for (int g = 0; g < 256; g++) for (int r = 0; r < 256; r++) karo.SetPixel(r, g, r, g, taban.B);
            b.Sonuc("B = " + taban.B + " karosu (yatay R, dikey G)", karo);
            var ton = new Resim(256, 32);
            for (int x = 0; x < 256; x++) { var c = Ton(taban, x / 255.0); for (int y = 0; y < 32; y++) ton.SetPixel(x, y, c); }
            b.Sonuc("Seçilen rengin tonları: açıktan koyuya", ton);
            var palet = new Bitmap(320, Math.Max(40, (kayitli.Count + 7) / 8 * 40));
            using (var g = Graphics.FromImage(palet))
            {
                g.Clear(Color.White);
                for (int i = 0; i < kayitli.Count; i++)
                    using (var f = new SolidBrush(kayitli[i])) g.FillRectangle(f, i % 8 * 40 + 2, i / 8 * 40 + 2, 36, 36);
            }
            b.Sonuc("Kişisel palet (" + kayitli.Count + ")", palet);
            b.Sonuc("Seçilen renk", Grafik.RenkOrnegi(secilen));
            b.Bilgi("Seçilen renk  R: " + secilen.R + "  G: " + secilen.G + "  B: " + secilen.B + "   " + Hex(secilen));
            b.Bilgi("Taban renk    R: " + taban.R + "  G: " + taban.G + "  B: " + taban.B);
        }
    }
}
