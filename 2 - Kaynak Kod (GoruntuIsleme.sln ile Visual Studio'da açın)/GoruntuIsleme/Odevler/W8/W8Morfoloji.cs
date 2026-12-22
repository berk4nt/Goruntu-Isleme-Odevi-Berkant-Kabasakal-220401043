using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GoruntuIsleme.Arayuz;
using GoruntuIsleme.Cekirdek;
using K = GoruntuIsleme.Cekirdek.Kenar;
using M = GoruntuIsleme.Cekirdek.Morfoloji;
using N = GoruntuIsleme.Cekirdek.Netlestirme;

namespace GoruntuIsleme.Odevler.W8
{
    static class W8Yardim
    {
        /// <summary>İki resim aynı mı? (boyut + seyrek piksel karşılaştırması; sahne tanımak için)</summary>
        public static bool Ayni(Resim a, Resim b)
        {
            if (a == null || b == null || a.Genislik != b.Genislik || a.Yukseklik != b.Yukseklik) return false;
            for (int i = 0; i < a.Piksel.Length; i += 97) if (a.Piksel[i] != b.Piksel[i]) return false;
            return true;
        }

        /// <summary>"Fotoğraf 1…5" düğmeleri: basılınca sahne giriş resmi olur.</summary>
        public static void FotoDugmeleri(AyarPaneli p, Func<Odev> odev, Func<int, Resim> sahne)
        {
            p.Baslik("Fotoğraf");
            p.Dugmeler(Enumerable.Range(1, 5).Select(n => Tuple.Create<string, Action>(n.ToString(), () => { var o = odev(); if (o.GirisIstegi != null) o.GirisIstegi(sahne(n), "Fotoğraf " + n); })).ToArray());
            p.Not("Kendi fotoğrafınızı Resim Aç ile yükleyebilirsiniz.");
        }
    }

    /// <summary>W8 Ödev 1: ceviz ve fındıkları alanlarına göre ayırıp sayma.</summary>
    public sealed class CevizFindik : Odev
    {
        sealed class Sahne { public Resim Img; public int Ceviz, Findik; }
        static readonly Sahne[] Sahneler = new Sahne[6];
        static Sahne Al(int n)
        {
            if (Sahneler[n] == null) { int c, f; var r = W8Sahneler.CevizFindik(n, out c, out f); Sahneler[n] = new Sahne { Img = r, Ceviz = c, Findik = f }; }
            return Sahneler[n];
        }

        Kaydirici esik, acmaN, ayirN, enKucuk, sinir;
        Onay otomatik;
        Secim yontem;
        int aktif;

        public override string VarsayilanOrnek { get { return "ceviz1"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            W8Yardim.FotoDugmeleri(p, () => this, n => Al(n).Img.Kopya());
            esik = p.Kaydirici("Eşik (gri < eşik → nesne)", 60, 240, 170);
            acmaN = p.Kaydirici("Gürültü temizleme (açma adımı)", 0, 4, 1);
            ayirN = p.Kaydirici("Bitişikleri ayırma (aşındırma adımı)", 0, 10, 3);
            enKucuk = p.Kaydirici("En küçük alan (piksel)", 0, 1000, 150);
            otomatik = p.Onay("Ceviz/fındık sınırını otomatik bul", true);
            sinir = p.Kaydirici("Alan sınırı (üstü ceviz, otomatik kapalıyken)", 200, 8000, 2500);
            yontem = p.Secim("Etiketleme", "Slayt (çok geçişli)", "İki geçişli");
            yontem.Indeks = 1;
        }

        public override void GirisDegisti(Resim g)
        {
            aktif = 0;
            for (int n = 1; n <= 5; n++) if (W8Yardim.Ayni(g, Al(n).Img)) { aktif = n; break; }
        }

        sealed class Sonuc
        {
            public Resim Ham, Temiz, Renkli; public List<Bolge> Bolgeler; public HashSet<int> Buyuk; public double Sinir; public int Gecis, Ceviz, Findik;
        }

        /// <summary>İşlem hattı: eşik → açma → delik doldurma → (ayırma için aşındırma) → etiketleme → alan sınıflaması.</summary>
        Sonuc Analiz(Resim img, bool slayt)
        {
            int W = img.Genislik, H = img.Yukseklik;
            var ham = M.EsikMaskesi(img, esik.Deger, true);
            var m = M.DelikDoldur(M.Ac(ham, W, H, Sablon.Kare, acmaN.Deger), W, H);
            var tohum = ayirN.Deger > 0 ? M.Asindir(m, W, H, Sablon.Kare, ayirN.Deger) : m;
            int sayi, gecis = 2;
            var lab = slayt ? M.EtiketleCokGecis(tohum, W, H, out sayi, out gecis) : M.EtiketleIkiGecis(tohum, W, H, out sayi);
            var L = ayirN.Deger > 0 ? M.EtiketBuyut(lab, m, W, H, ayirN.Deger + 1) : lab;
            var bolgeler = M.Bolgeler(L, W, H, sayi).Where(r => r.Alan >= enKucuk.Deger).ToList();
            double s = otomatik.Deger ? M.IkiyeAyir(bolgeler.Select(r => (double)r.Alan)) : sinir.Deger;
            var buyuk = new HashSet<int>(bolgeler.Where(r => r.Alan > s).Select(r => r.Id));
            var tut = new HashSet<int>(bolgeler.Select(r => r.Id));
            var renkli = M.EtiketBoya(L, W, H, l => !tut.Contains(l) ? (Color?)null : buyuk.Contains(l) ? Color.FromArgb(200, 90, 60) : Color.FromArgb(240, 200, 60), Color.White);
            return new Sonuc { Ham = M.MaskeResmi(ham, W, H), Temiz = M.MaskeResmi(m, W, H), Renkli = renkli, Bolgeler = bolgeler, Buyuk = buyuk, Sinir = s, Gecis = gecis, Ceviz = buyuk.Count, Findik = bolgeler.Count - buyuk.Count };
        }

        public override void Calistir(Baglam b)
        {
            double ms;
            var r = Filtre.Sure(() => Analiz(b.Giris, yontem.Indeks == 0), out ms);
            b.Sonuc("Bölgeler (kırmızı: ceviz C, sarı: fındık F)", Grafik.Isaretle(r.Renkli, g =>
            {
                using (var f = new Font("Segoe UI", 14, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var orta = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    foreach (var q in r.Bolgeler)
                    {
                        bool c = r.Buyuk.Contains(q.Id);
                        using (var k = new Pen(c ? Color.FromArgb(138, 28, 28) : Color.FromArgb(122, 90, 0), 1.5f)) g.DrawRectangle(k, q.X0 - 1, q.Y0 - 1, q.X1 - q.X0 + 2, q.Y1 - q.Y0 + 2);
                        g.DrawString(c ? "C" : "F", f, Brushes.Black, (float)q.Cx, (float)q.Cy, orta);
                    }
            }));
            b.Sonuc("Eşiklenmiş", r.Ham);
            b.Sonuc("Açma + delik doldurma", r.Temiz);
            b.Bilgi(r.Ceviz + " ceviz, " + r.Findik + " fındık" + (aktif > 0 ? "   (gerçek: " + Al(aktif).Ceviz + " ceviz, " + Al(aktif).Findik + " fındık)" : ""));
            b.Bilgi("Alan sınırı " + Math.Round(r.Sinir) + " px · " + r.Gecis + " geçiş · " + ms.ToString("0") + " ms");
            b.Bilgi("Bölge alanları (küçükten büyüğe): " + string.Join(" ", r.Bolgeler.OrderBy(q => q.Alan).Select(q => q.Alan + (r.Buyuk.Contains(q.Id) ? "C" : "F"))));
            b.Bilgi("");
            b.Bilgi("5 fotoğrafta sonuç (iki geçişli etiketleme):");
            b.Bilgi("Foto  Ceviz  Gerçek  Fındık  Gerçek  Durum");
            for (int n = 1; n <= 5; n++)
            {
                var s = Al(n); var q = Analiz(s.Img, false);
                bool ok = q.Ceviz == s.Ceviz && q.Findik == s.Findik;
                b.Bilgi(n.ToString().PadLeft(4) + q.Ceviz.ToString().PadLeft(7) + s.Ceviz.ToString().PadLeft(8) + q.Findik.ToString().PadLeft(8) + s.Findik.ToString().PadLeft(8) + "  " + (ok ? "Doğru" : "Hatalı"));
            }
        }
    }

    /// <summary>W8 Ödev 2: düz duvar önündeki kişiyi ayırıp manzara önüne yerleştirme.</summary>
    public sealed class ArkaPlan : Odev
    {
        Secim arka;
        Kaydirici tol, temiz, yumusak;
        Color? secilen;
        Resim kaynak;

        public override string VarsayilanOrnek { get { return "kisi"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            var liste = Ornekler.Liste.Where(o => !o.Gizli).ToList();
            arka = p.Secim("Arka plan (manzara)", liste.Select(o => o.Ad).ToArray());
            p.Not("Duvar rengi kenarlardan otomatik bulunur. Değiştirmek için giriş resminde duvara tıklayın.");
            p.Dugme("Otomatik duvar rengine dön", () => secilen = null);
            tol = p.Kaydirici("Renk toleransı", 5, 160, 45);
            temiz = p.Kaydirici("Maske temizleme (aç + kapa)", 0, 6, 2);
            yumusak = p.Kaydirici("Kenar yumuşatma (piksel)", 0, 10, 2);
        }

        public override void GirisDegisti(Resim g) { secilen = null; kaynak = g; }

        public override bool GirisTiklandi(int x, int y, MouseButtons tus)
        {
            if (kaynak == null || tus != MouseButtons.Left) return false;
            secilen = kaynak.GetPixel(x, y);
            return true;
        }

        /// <summary>Duvar rengi tahmini: üst kenar ve iki yan kenar şeridinin ortalaması (kişi genelde ortada ve altta).</summary>
        static Color KenarRengi(Resim img)
        {
            int W = img.Genislik, H = img.Yukseklik; double r = 0, g = 0, b = 0; int n = 0;
            Action<int, int> ekle = (x, y) => { int p = img.Piksel[y * W + x]; r += (p >> 16) & 255; g += (p >> 8) & 255; b += p & 255; n++; };
            int ky = Math.Min(6, H), kx = Math.Min(6, W);   // çok küçük resimlerde kenar şeridi resmi aşmasın
            for (int x = 0; x < W; x += 2) for (int y = 0; y < ky; y++) ekle(x, y);
            for (int y = 0; y < H * 0.6; y += 2) for (int x = 0; x < kx; x++) { ekle(x, y); ekle(W - 1 - x, y); }
            return Color.FromArgb((int)(r / n), (int)(g / n), (int)(b / n));
        }

        public override void Calistir(Baglam b)
        {
            var img = b.Giris; kaynak = img;
            int W = img.Genislik, H = img.Yukseklik;
            var duvar = secilen ?? KenarRengi(img);
            // Kişi maskesi: duvar rengine uzaklığı toleranstan büyük pikseller → temizlik → en büyük bölge → delik doldurma
            var ham = new byte[W * H];
            for (int p = 0; p < W * H; p++)
            {
                int c = img.Piksel[p]; double dr = ((c >> 16) & 255) - duvar.R, dg = ((c >> 8) & 255) - duvar.G, db = (c & 255) - duvar.B;
                ham[p] = (byte)(Math.Sqrt(dr * dr + dg * dg + db * db) > tol.Deger ? 1 : 0);
            }
            var m = temiz.Deger > 0 ? M.Kapa(M.Ac(ham, W, H, Sablon.Kare, temiz.Deger), W, H, Sablon.Kare, temiz.Deger) : ham;
            int sayi; var lab = M.EtiketleIkiGecis(m, W, H, out sayi);
            var bolgeler = M.Bolgeler(lab, W, H, sayi);
            if (bolgeler.Count > 0)
            {
                int enb = bolgeler.OrderByDescending(q => q.Alan).First().Id;
                for (int p = 0; p < W * H; p++) m[p] = (byte)(lab[p] == enb ? 1 : 0);
            }
            m = M.DelikDoldur(m, W, H);
            var liste = Ornekler.Liste.Where(o => !o.Gizli).ToList();
            var arkaResim = Ornekler.Al(liste[arka.Indeks].Id).Boyutlandir(W, H);
            var cikis = N.MaskeyleBirlestir(img, arkaResim, N.YumusakMaske(m.Select(v => v != 0).ToArray(), W, H, yumusak.Deger));
            b.Sonuc("Manzara önünde", cikis);
            b.Sonuc("Duvardan farklı pikseller (ham)", M.MaskeResmi(ham, W, H));
            b.Sonuc("Temizlenmiş maske", M.MaskeResmi(m, W, H));
            b.Sonuc("Duvar rengi", Grafik.RenkOrnegi(duvar));
            b.Bilgi("Duvar rengi RGB(" + duvar.R + ", " + duvar.G + ", " + duvar.B + ") – " + (secilen.HasValue ? "tıklanarak seçildi" : "kenarlardan otomatik"));
            b.Bilgi("Kişi alanı: " + m.Count(v => v != 0) + " piksel");
        }
    }

    /// <summary>W8 Ödev 3: 9'luk kare ve 5'lik artı şablonla tuz-biber temizleme ve açıklık kapatma.</summary>
    public sealed class KareArtiSablon : Odev
    {
        static readonly Color On = Color.FromArgb(35, 80, 200), Zemin = Color.White;
        Secim gorev, islem;
        Kaydirici gurultu, tekrar;
        Sayi[] rAr, gAr, bAr;
        Resim temizGiris;

        public override string VarsayilanOrnek { get { return "mor3a"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            gorev = p.Secim("Görev", "a) Tuz-biber (mavi şekiller)", "b) Kesik kenar", "Giriş resmi (kendi resmim)");
            p.Dugmeler(Tuple.Create<string, Action>("Görev resmini yükle", () =>
            {
                if (GirisIstegi == null || gorev.Indeks == 2) return;
                GirisIstegi(W8Sahneler.Mor3(gorev.Indeks == 1), gorev.Indeks == 1 ? "Kesik kenarlı şekiller" : "Mavi şekiller");
            }));
            gurultu = p.Kaydirici("Tuz-biber oranı (%) – a şıkkında", 0, 30, 6);
            islem = p.Secim("İşlem", M.IslemAd);
            islem.Indeks = 4;
            tekrar = p.Kaydirici("Tekrar sayısı", 1, 5, 1);
            p.Baslik("Komşu sayılacak renk aralığı");
            rAr = p.SayiSatiri("R (en az, en çok)", 0, 255, 0, 120);
            gAr = p.SayiSatiri("G (en az, en çok)", 0, 255, 0, 160);
            bAr = p.SayiSatiri("B (en az, en çok)", 0, 255, 150, 255);
            p.Not("Görev b için İşlem = Kapa seçin. Aralığa uyan pikseller nesne (mavi) sayılır.");
        }

        public override void GirisDegisti(Resim g) { temizGiris = g; }

        /// <summary>
        /// İkili resim için tuz-biber: rastgele pikseller nesne rengine (mavi "biber") ya da beyaza ("tuz") çevrilir.
        /// Siyah/beyaz klasik gürültü mavi aralığa girmediği için yalnız delik açardı; böylece iki tür hata da oluşur.
        /// </summary>
        static Resim IkiliGurultu(Resim src, double oran, int tohum = 9)
        {
            var c = src.Kopya(); long s = tohum;
            Func<double> rnd = () => (s = s * 16807 % 2147483647) / 2147483647.0;
            int on = On.ToArgb(), z = Zemin.ToArgb();
            for (int p = 0; p < c.Piksel.Length; p++)
            {
                if (rnd() >= oran) continue;
                c.Piksel[p] = rnd() < 0.5 ? on : z;
            }
            return c;
        }

        /// <summary>Kapalı şekil sayısı: nesnenin çevrelediği (delik doldurmayla dolan) 50 pikselden büyük bölgeler.</summary>
        static int KapaliSekil(byte[] m, int W, int H)
        {
            var f = M.DelikDoldur(m, W, H);
            var delik = new byte[m.Length];
            for (int i = 0; i < m.Length; i++) delik[i] = (byte)(f[i] != 0 && m[i] == 0 ? 1 : 0);
            int sayi; var l = M.EtiketleIkiGecis(delik, W, H, out sayi, false);
            return M.Bolgeler(l, W, H, sayi).Count(r => r.Alan > 50);
        }

        public override void Calistir(Baglam b)
        {
            var temiz = b.Giris; int W = temiz.Genislik, H = temiz.Yukseklik;
            bool kesik = gorev.Indeks == 1;
            var giris = kesik || gurultu.Deger == 0 ? temiz : IkiliGurultu(temiz, gurultu.Deger / 100.0);
            Func<Resim, byte[]> aralik = r => M.AralikMaskesi(r, rAr[0].Tam, rAr[1].Tam, gAr[0].Tam, gAr[1].Tam, bAr[0].Tam, bAr[1].Tam);
            var m = aralik(giris); var ref0 = aralik(temiz);
            Func<byte[], int> hata = x => { int e = 0; for (int i = 0; i < x.Length; i++) if (x[i] != ref0[i]) e++; return e; };
            var op = (MorfIslem)islem.Indeks;
            b.Sonuc("Giriş" + (kesik ? "" : " (tuz-biber eklenmiş)"), giris);
            b.Sonuc("Aralığa uyan pikseller", M.MaskeResmi(m, W, H, On, Zemin));
            b.Bilgi("Aralık: " + rAr[0].Tam + " ≤ R ≤ " + rAr[1].Tam + ", " + gAr[0].Tam + " ≤ G ≤ " + gAr[1].Tam + ", " + bAr[0].Tam + " ≤ B ≤ " + bAr[1].Tam);
            b.Bilgi(kesik ? "Giriş: " + KapaliSekil(m, W, H) + " kapalı şekil (4 şekil var)" : "Giriş: temiz resimden " + hata(m) + " farklı piksel");
            foreach (Sablon s in new[] { Sablon.Kare, Sablon.Arti })
            {
                var o = M.Uygula(op, m, W, H, s, tekrar.Deger);
                b.Sonuc(M.SablonAd[(int)s] + " · " + M.IslemAd[islem.Indeks], M.MaskeResmi(o, W, H, On, Zemin));
                b.Bilgi(M.SablonAd[(int)s].PadRight(18) + (kesik ? KapaliSekil(o, W, H) + " kapalı şekil" : hata(o) + " hatalı piksel"));
            }
            if (!kesik && gorev.Indeks == 0) b.Bilgi("Not: hata, aynı resmin gürültüsüz haline göre ölçülür.");
        }
    }

    /// <summary>W8 Ödev 4: paraları çaplarından sayma ve yazı/tura tespiti.</summary>
    public sealed class ParaSayma : Odev
    {
        const int Halka = 6, Aci = 6;
        static readonly ParaTanim[] P = W8Sahneler.Paralar;
        static readonly Color[] Renk = { Color.FromArgb(230, 119, 0), Color.FromArgb(25, 113, 194), Color.FromArgb(43, 138, 62) };

        sealed class Sahne { public Resim Img; public List<ParaGercek> Gercek; }
        static readonly Sahne[] Sahneler = new Sahne[6];
        static Sahne Al(int n)
        {
            if (Sahneler[n] == null) { List<ParaGercek> g; var r = W8Sahneler.ParaSahnesi(n, out g); Sahneler[n] = new Sahne { Img = r, Gercek = g }; }
            return Sahneler[n];
        }

        Kaydirici esik, pxMm;
        Onay otomatik, ters;
        int aktif;

        public override string VarsayilanOrnek { get { return "para1"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            W8Yardim.FotoDugmeleri(p, () => this, n => Al(n).Img.Kopya());
            esik = p.Kaydirici("Eşik (gri < eşik → para)", 100, 250, 225);
            otomatik = p.Onay("Çap kalibrasyonu otomatik", true);
            pxMm = p.Kaydirici("mm başına piksel (otomatik kapalıyken)", 150, 1200, 420, 100);
            ters = p.Onay("Yazı/tura etiketlerini ters çevir");
            p.Not("Gerçek çaplar: 25 kr 20,5 mm · 50 kr 23,85 mm · 1 TL 26,15 mm");
        }

        public override void GirisDegisti(Resim g)
        {
            aktif = 0;
            for (int n = 1; n <= 5; n++) if (W8Yardim.Ayni(g, Al(n).Img)) { aktif = n; break; }
        }

        /// <summary>Sobel gradyanı resim başına bir kez hesaplanır.</summary>
        sealed class Gradyan { public float[] Gx, Gy; public int W, H; }
        static Gradyan GradyanAl(Resim img)
        {
            float[] gx, gy; K.Gradyan(K.Gri(img), GradyanOp.Sobel, out gx, out gy);
            return new Gradyan { Gx = gx, Gy = gy, W = img.Genislik, H = img.Yukseklik };
        }

        /// <summary>
        /// Yazı/tura özelliği (kenar deseni histogramı). Paranın içindeki (kenar halkası hariç) her pikselin Sobel
        /// büyüklüğü iki histograma eklenir: 1) merkeze uzaklık halkaları, 2) gradyan ile yarıçap doğrultusu arasındaki
        /// açı (0–90°). İkisi de para döndürülünce değişmez. Histogramlar toplamı 1 olacak şekilde normalize edilir.
        /// </summary>
        static double[] Ozellik(Gradyan gr, double cx, double cy, double r)
        {
            int R = (int)Math.Ceiling(r), x0 = Math.Max(0, (int)Math.Floor(cx - R)), y0 = Math.Max(0, (int)Math.Floor(cy - R));
            int x1 = Math.Min(gr.W - 1, (int)Math.Ceiling(cx + R)), y1 = Math.Min(gr.H - 1, (int)Math.Ceiling(cy + R));
            var halka = new double[Halka]; var aci = new double[Aci];
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    double dx = x - cx, dy = y - cy, d = Math.Sqrt(dx * dx + dy * dy), rho = d / r;
                    if (rho > 0.86) continue;
                    int i = y * gr.W + x; double m = Math.Sqrt(gr.Gx[i] * gr.Gx[i] + gr.Gy[i] * gr.Gy[i]);
                    halka[Math.Min(Halka - 1, (int)(rho / 0.86 * Halka))] += m;
                    if (rho < 0.05) continue;
                    // gradyan (y yukarı) ile yarıçap doğrultusu arasındaki açı
                    double pay = m * d; double cos = pay > 0 ? Math.Abs((gr.Gx[i] * dx - gr.Gy[i] * dy) / pay) : 1;
                    aci[Math.Min(Aci - 1, (int)(Math.Acos(Math.Min(1, cos)) / (Math.PI / 2) * Aci))] += m;
                }
            Func<double[], IEnumerable<double>> norm = h => { double s = h.Sum(); if (s == 0) s = 1; return h.Select(v => v / s); };
            return norm(halka).Concat(norm(aci)).ToArray();
        }

        /// <summary>
        /// Merkez düzeltme: sınır kutusu gölgeyi de içerdiği için merkez birkaç piksel kayar. Kutu merkezinin çevresinde
        /// küçük kaydırmalar ve yarıçaplar denenir; çember üzerindeki toplam Sobel gücü en büyük olan çember seçilir.
        /// </summary>
        static double[] CemberDuzelt(Gradyan gr, double cx, double cy, double r)
        {
            Func<double, double, double, double> uzerinde = (x, y, R) =>
            {
                double s = 0;
                for (int k = 0; k < 90; k++)
                {
                    double a = k / 90.0 * Math.PI * 2; int px = (int)Math.Round(x + Math.Cos(a) * R), py = (int)Math.Round(y + Math.Sin(a) * R);
                    if (px >= 0 && py >= 0 && px < gr.W && py < gr.H) { int i = py * gr.W + px; s += Math.Sqrt(gr.Gx[i] * gr.Gx[i] + gr.Gy[i] * gr.Gy[i]); }
                }
                return s;
            };
            double[] enIyi = { cx, cy, r, -1 };
            for (int dr = -8; dr <= 2; dr++)
                for (int dy = -6; dy <= 6; dy++)
                    for (int dx = -6; dx <= 6; dx++)
                    {
                        double v = uzerinde(cx + dx, cy + dy, r + dr);
                        if (v > enIyi[3]) enIyi = new[] { cx + dx, cy + dy, r + dr, v };
                    }
            return enIyi;
        }

        static double Uzaklik(double[] a, double[] b) { double s = 0; for (int i = 0; i < a.Length; i++) s += (a[i] - b[i]) * (a[i] - b[i]); return Math.Sqrt(s); }

        /// <summary>İki ortalamalı kümeleme (k-means, k = 2): başlangıç birbirine en uzak iki örnek.</summary>
        static int[] IkiOrtalama(List<double[]> f)
        {
            if (f.Count < 2) return f.Select(_ => 0).ToArray();
            int a = 0, bb = 1; double enb = -1;
            for (int i = 0; i < f.Count; i++) for (int j = i + 1; j < f.Count; j++) { double d = Uzaklik(f[i], f[j]); if (d > enb) { enb = d; a = i; bb = j; } }
            var c = new[] { f[a], f[bb] }; var lab = new int[f.Count];
            for (int it = 0; it < 20; it++)
            {
                for (int i = 0; i < f.Count; i++) lab[i] = Uzaklik(f[i], c[0]) <= Uzaklik(f[i], c[1]) ? 0 : 1;
                for (int k = 0; k < 2; k++)
                {
                    var uy = f.Where((_, i) => lab[i] == k).ToList();
                    if (uy.Count > 0) c[k] = Enumerable.Range(0, uy[0].Length).Select(d => uy.Average(x => x[d])).ToArray();
                }
            }
            return lab;
        }

        /// <summary>mm başına piksel: her çapın en yakın paraya göre bağıl hatasının karesi en küçük olacak ölçek.</summary>
        static double Kalibre(List<double> ds)
        {
            double enIyi = double.MaxValue, k = 4;
            for (double s = 1.5; s <= 12; s += 0.005)
            {
                double e = 0;
                foreach (var d in ds) e += P.Min(c => Math.Pow((d / s - c.Mm) / c.Mm, 2));
                if (e < enIyi) { enIyi = e; k = s; }
            }
            return k;
        }

        /// <summary>Şablon paralar: aynı tasarımın yazı ve tura yüzlerinin özellik vektörleri (kümelere ad vermek için).</summary>
        static readonly Lazy<double[][,]> Ref = new Lazy<double[][,]>(() =>
        {
            var o = new double[3][,];
            for (int k = 0; k < 3; k++)
            {
                o[k] = new double[2, Halka + Aci];
                for (int t = 0; t < 2; t++)
                {
                    var img = W8Sahneler.ParaResmi(k, t == 1, 4.2, 0.7); double c = img.Genislik / 2.0;
                    var f = Ozellik(GradyanAl(img), c, c, P[k].Mm * 4.2 / 2);
                    for (int d = 0; d < f.Length; d++) o[k][t, d] = f[d];
                }
            }
            return o;
        });

        static double[] RefAl(int tur, bool tura) { var a = Ref.Value[tur]; int t = tura ? 1 : 0; return Enumerable.Range(0, a.GetLength(1)).Select(d => a[t, d]).ToArray(); }

        sealed class Para { public Bolge B; public double D; public int Tur; public bool Tura; public double[] Ozellik; }

        List<Para> Analiz(Resim img, out double k, out byte[] maske, bool terse)
        {
            int W = img.Genislik, H = img.Yukseklik;
            maske = M.DelikDoldur(M.Ac(M.EsikMaskesi(img, esik.Deger, true), W, H, Sablon.Kare, 2), W, H);
            int sayi; var lab = M.EtiketleIkiGecis(maske, W, H, out sayi);
            var regs = M.Bolgeler(lab, W, H, sayi).Where(r => r.Alan > 300).ToList();
            // Çap: bölgenin en küçük ve en büyük koordinatları (sınır kutusu) → (genişlik + yükseklik) / 2
            var ds = regs.Select(r => (r.X1 - r.X0 + 1 + (r.Y1 - r.Y0 + 1)) / 2.0).ToList();
            k = otomatik.Deger ? Kalibre(ds) : pxMm.Ondalik;
            var gr = GradyanAl(img);
            var feats = regs.Select((r, i) => { var c = CemberDuzelt(gr, (r.X0 + r.X1) / 2.0, (r.Y0 + r.Y1) / 2.0, ds[i] / 2); return Ozellik(gr, c[0], c[1], c[2]); }).ToList();
            double kk = k;
            var turler = ds.Select(d => { double mm = d / kk; int t = 0; for (int j = 1; j < 3; j++) if (Math.Abs(P[j].Mm - mm) < Math.Abs(P[t].Mm - mm)) t = j; return t; }).ToList();
            var tura = new bool[regs.Count];
            // Yazı/tura karşılaştırması aynı büyüklükteki paralar arasında yapılır (ipucu): her tür ayrı kümelenir
            for (int tur = 0; tur < 3; tur++)
            {
                var idx = Enumerable.Range(0, regs.Count).Where(i => turler[i] == tur).ToList();
                if (idx.Count == 0) continue;
                double[] refT = RefAl(tur, true), refY = RefAl(tur, false);
                Func<double[], bool> turaya = f => Uzaklik(f, refT) < Uzaklik(f, refY);
                var cl = IkiOrtalama(idx.Select(i => feats[i]).ToList());
                Func<int, double[]> ort = c => { var uy = idx.Where((_, j) => cl[j] == c).Select(i => feats[i]).ToList(); return uy.Count == 0 ? null : Enumerable.Range(0, uy[0].Length).Select(d => uy.Average(x => x[d])).ToArray(); };
                double[] m0 = ort(0), m1 = ort(1);
                bool n0 = m0 != null && turaya(m0), n1 = m1 != null && turaya(m1);
                // İki küme farklı yüzlere benziyorsa küme adı kullanılır; yoksa her para şablonla karşılaştırılır
                for (int j = 0; j < idx.Count; j++) tura[idx[j]] = m0 != null && m1 != null && n0 != n1 ? (cl[j] == 0 ? n0 : n1) : turaya(feats[idx[j]]);
            }
            return regs.Select((r, i) => new Para { B = r, D = ds[i], Tur = turler[i], Tura = tura[i] != terse, Ozellik = feats[i] }).ToList();
        }

        static string TL(double v) { return v.ToString("0.00") + " TL"; }

        public override void Calistir(Baglam b)
        {
            var img = b.Giris; double k; byte[] maske;
            var paralar = Analiz(img, out k, out maske, ters.Deger);
            b.Sonuc("Etiketli paralar", Grafik.Isaretle(img, g =>
            {
                using (var f1 = new Font("Segoe UI", 13, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var f2 = new Font("Segoe UI", 12, GraphicsUnit.Pixel))
                using (var orta = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (var zemin = new SolidBrush(Color.FromArgb(217, 255, 255, 255)))
                    foreach (var c in paralar)
                    {
                        float cx = (c.B.X0 + c.B.X1) / 2f, cy = (c.B.Y0 + c.B.Y1) / 2f, r = (float)(c.D / 2 + 3);
                        using (var kal = new Pen(Renk[c.Tur], 3)) g.DrawEllipse(kal, cx - r, cy - r, 2 * r, 2 * r);
                        g.FillRectangle(zemin, cx - 40, cy + (float)c.D / 2 + 6, 80, 32);
                        g.DrawString(P[c.Tur].Ad, f1, Brushes.Black, cx, cy + (float)c.D / 2 + 15, orta);
                        g.DrawString((c.Tura ? "Tura" : "Yazı") + " · " + c.D.ToString("0") + " px", f2, Brushes.Black, cx, cy + (float)c.D / 2 + 30, orta);
                    }
            }));
            b.Sonuc("Bölgeler (eşik + açma + delik doldurma)", M.MaskeResmi(maske, img.Genislik, img.Yukseklik));
            double top = paralar.Sum(c => P[c.Tur].Deger);
            b.Bilgi(string.Join("  ·  ", Enumerable.Range(0, 3).Select(i => paralar.Count(c => c.Tur == i) + " × " + P[i].Ad)) + "  →  toplam " + TL(top));
            b.Bilgi(paralar.Count(c => !c.Tura) + " yazı · " + paralar.Count(c => c.Tura) + " tura · " + k.ToString("0.00") + " px/mm");
            if (aktif > 0)
            {
                var gt = Al(aktif).Gercek;
                b.Bilgi("Gerçek: " + TL(gt.Sum(c => P[c.Tur].Deger)) + ", " + gt.Count(c => !c.Tura) + " yazı / " + gt.Count(c => c.Tura) + " tura");
            }
            b.Bilgi("");
            b.Bilgi(" #  Çap(px)  Çap(mm)  Para       Yüz   Halka hist. (merkez→kenar)   Açı hist. (0→90°)");
            int n = 0;
            foreach (var c in paralar)
                b.Bilgi((++n).ToString().PadLeft(2) + c.D.ToString("0.0").PadLeft(9) + (c.D / k).ToString("0.00").PadLeft(9) + "  " + P[c.Tur].Ad.PadRight(10) + (c.Tura ? "Tura" : "Yazı").PadRight(6)
                        + string.Join(" ", c.Ozellik.Take(Halka).Select(v => v.ToString("0.00"))) + "   " + string.Join(" ", c.Ozellik.Skip(Halka).Select(v => v.ToString("0.00"))));
            b.Bilgi("");
            b.Bilgi("5 fotoğrafta sonuç:");
            b.Bilgi("Foto  Bulunan     Gerçek     Para türü  Yazı/tura");
            for (int s = 1; s <= 5; s++)
            {
                var sh = Al(s); double kk; byte[] mm;
                var r = Analiz(sh.Img, out kk, out mm, false);
                int turOk = 0, yuzOk = 0;
                foreach (var c in r)
                {
                    double cx = (c.B.X0 + c.B.X1) / 2.0, cy = (c.B.Y0 + c.B.Y1) / 2.0;
                    var tr = sh.Gercek.OrderBy(t => (t.X - cx) * (t.X - cx) + (t.Y - cy) * (t.Y - cy)).First();
                    if (tr.Tur == c.Tur) turOk++;
                    if (tr.Tura == c.Tura) yuzOk++;
                }
                b.Bilgi(s.ToString().PadLeft(4) + TL(r.Sum(c => P[c.Tur].Deger)).PadLeft(10) + TL(sh.Gercek.Sum(c => P[c.Tur].Deger)).PadLeft(11) + (turOk + " / " + sh.Gercek.Count).PadLeft(12) + (yuzOk + " / " + sh.Gercek.Count).PadLeft(11));
            }
        }
    }
}
