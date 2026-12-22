using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GoruntuIsleme.Arayuz;
using GoruntuIsleme.Cekirdek;
using G = GoruntuIsleme.Cekirdek.Geometri;

namespace GoruntuIsleme.Odevler.W3
{
    /// <summary>W3 Ödev 7: tıklanan nokta etrafında, kutuya girilen açı kadar döndürme.</summary>
    public sealed class NoktaDondurme : Odev
    {
        Resim guncel;
        Point? merkez;
        Sayi aci;
        Secim ornekleme;

        public override void AyarlariKur(AyarPaneli p)
        {
            p.Not("Döndürme merkezi için çıkış resmine tıklayın.");
            aci = p.Sayi("Açı (derece, + saat yönü)", -360, 360, 30, 1);
            ornekleme = p.Secim("Örnekleme", "En yakın komşu", "Çift doğrusal interpolasyon");
            ornekleme.Indeks = 1;
            p.Dugme("Döndür", () =>
            {
                if (guncel == null || !merkez.HasValue) return;
                guncel = G.Duzlestir(G.Donustur(guncel, G.Dondurme(W3Yardim.Radyan(aci.Ondalik), merkez.Value.X, merkez.Value.Y), guncel.Genislik, guncel.Yukseklik, ornekleme.Indeks == 1));
                merkez = null; // dönme işleminden sonra işaret kalkar
            });
            p.Dugme("Orijinale dön", () => { guncel = null; merkez = null; });
        }

        public override void GirisDegisti(Resim giris) { guncel = null; merkez = null; }

        public override bool CikisTiklandi(int sonuc, int x, int y, MouseButtons tus)
        {
            if (sonuc != 0 || tus != MouseButtons.Left) return false;
            merkez = new Point(x, y);
            return true;
        }

        public override void Calistir(Baglam b)
        {
            if (guncel == null) guncel = b.Giris;
            var r = guncel;
            b.Sonuc("Resim", Grafik.Isaretle(r, g => { if (merkez.HasValue) G.Arti(g, r.Genislik, merkez.Value.X, merkez.Value.Y, Grafik.Kirmizi); }));
            b.Bilgi(merkez.HasValue ? "Merkez: (" + merkez.Value.X + ", " + merkez.Value.Y + ") → \"Döndür\"e basın." : "Döndürme merkezi için resme tıklayın.");
            b.Bilgi("x2 = (x1−x0)cosθ − (y1−y0)sinθ + x0");
            b.Bilgi("y2 = (x1−x0)sinθ + (y1−y0)cosθ + y0");
        }
    }

    /// <summary>W3 Ödev 8: köşe ve kenar tutamaçlarıyla ölçekleme.</summary>
    public sealed class TutamacOlcekleme : Odev
    {
        const double TuvalKat = 1.6;
        RectangleF? dik;          // resmin tuvaldeki yeri
        RectangleF dik0, anlik;
        string tutamac;           // "nw", "n", "ne", "e", "se", "s", "sw", "w"
        Onay acik;
        int CW, CH;

        public override void AyarlariKur(AyarPaneli p)
        {
            acik = p.Onay("Ölçekleme açık", true);
            p.Not("Çıkış resmindeki MAVİ köşe tutamaçları orantılı büyütür/küçültür. TURUNCU kenar tutamaçları yalnız yatay ya da dikey uzatır. Sürükleyip bırakın.");
            p.Dugme("Sıfırla", () => dik = null);
        }

        public override void GirisDegisti(Resim giris) { dik = null; tutamac = null; }

        static Tuple<string, float, float>[] Tutamaclar(RectangleF r)
        {
            return new[]
            {
                Tuple.Create("nw", r.Left, r.Top), Tuple.Create("n", r.Left + r.Width / 2, r.Top), Tuple.Create("ne", r.Right, r.Top),
                Tuple.Create("e", r.Right, r.Top + r.Height / 2), Tuple.Create("se", r.Right, r.Bottom), Tuple.Create("s", r.Left + r.Width / 2, r.Bottom),
                Tuple.Create("sw", r.Left, r.Bottom), Tuple.Create("w", r.Left, r.Top + r.Height / 2),
            };
        }

        /// <summary>Tutamaç sürüklenince yeni dikdörtgen. Karşı kenar sabit kalır; köşelerde oran korunur.</summary>
        static RectangleF Surukle(RectangleF r0, string h, float px, float py)
        {
            bool sol = h.Contains("w"), sag = h.Contains("e"), ust = h.Contains("n"), alt = h.Contains("s");
            float ax = sol ? r0.Right : r0.Left, ay = ust ? r0.Bottom : r0.Top;
            float w = r0.Width, hh = r0.Height;
            if (sol || sag) w = Math.Max(8, sol ? ax - px : px - ax);
            if (ust || alt) hh = Math.Max(8, ust ? ay - py : py - ay);
            if ((sol || sag) && (ust || alt)) { float s = Math.Max(w / r0.Width, hh / r0.Height); w = r0.Width * s; hh = r0.Height * s; }
            return new RectangleF(sol ? ax - w : (sag ? ax : r0.Left), ust ? ay - hh : (alt ? ay : r0.Top), w, hh);
        }

        public override bool CikisTiklandi(int sonuc, int x, int y, MouseButtons tus)
        {
            if (!acik.Deger || !dik.HasValue) return false;
            float tol = Math.Max(10, CW / 45f);
            var t = Tutamaclar(dik.Value).FirstOrDefault(h => Math.Abs(h.Item2 - x) <= tol && Math.Abs(h.Item3 - y) <= tol);
            if (t == null) return false;
            tutamac = t.Item1; dik0 = dik.Value; anlik = dik0;
            return false;
        }

        public override bool CikisSurukle(int sonuc, int x, int y, MouseButtons tus)
        {
            if (tutamac == null) return false;
            anlik = Surukle(dik0, tutamac, x, y);
            return true;
        }

        public override bool CikisBirak(int sonuc, int x, int y, MouseButtons tus)
        {
            if (tutamac == null) return false;
            dik = anlik; tutamac = null;
            return true;
        }

        public override void Calistir(Baglam b)
        {
            var src = b.Giris;
            CW = (int)Math.Round(src.Genislik * TuvalKat); CH = (int)Math.Round(src.Yukseklik * TuvalKat);
            if (!dik.HasValue) dik = new RectangleF((CW - src.Genislik) / 2, (CH - src.Yukseklik) / 2, src.Genislik, src.Yukseklik);
            var r = dik.Value;
            // Resim, dikdörtgenin içine çift doğrusal interpolasyonla ölçeklenerek çizilir (bırakınca)
            var m = new double[] { r.Width / src.Genislik, 0, r.X, 0, r.Height / src.Yukseklik, r.Y };
            var tuval = G.Duzlestir(G.Donustur(src, m, CW, CH, true), Color.FromArgb(228, 231, 236));
            var cerceve = tutamac != null ? anlik : r;
            b.Sonuc("Tuval", Grafik.Isaretle(tuval, g =>
            {
                if (!acik.Deger) return;
                G.KesikliDikdortgen(g, G.Kalinlik(CW), cerceve.Left, cerceve.Top, cerceve.Right, cerceve.Bottom);
                float s = Math.Max(8, CW / 70f);
                foreach (var h in Tutamaclar(cerceve))
                    using (var f = new SolidBrush(h.Item1.Length == 2 ? Color.FromArgb(47, 111, 222) : Color.FromArgb(255, 159, 10)))
                    {
                        g.FillRectangle(f, h.Item2 - s / 2, h.Item3 - s / 2, s, s);
                        g.DrawRectangle(Pens.White, h.Item2 - s / 2, h.Item3 - s / 2, s, s);
                    }
            }));
            b.Bilgi("Boyut: " + Math.Round(cerceve.Width) + "×" + Math.Round(cerceve.Height));
            b.Bilgi("sx = " + (cerceve.Width / src.Genislik).ToString("0.000") + ", sy = " + (cerceve.Height / src.Yukseklik).ToString("0.000"));
        }
    }

    /// <summary>W3 Ödev 9: piksel değiştirme ve piksel interpolasyonu ile büyütmenin karşılaştırması.</summary>
    public sealed class BuyutmeKarsilastirma : Odev
    {
        const int Mercek = 24;
        Kaydirici k;
        Point? c;
        int gW, gH;

        public override string VarsayilanOrnek { get { return "kamera"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            k = p.Kaydirici("Büyütme katsayısı (×)", 2, 8, 4);
            p.Not("Giriş, uzun kenarı 160 piksel olacak şekilde küçültülür. İncelenecek bölge için giriş resmine tıklayın.");
        }

        public override void GirisDegisti(Resim giris) { c = null; }

        public override bool GirisTiklandi(int x, int y, MouseButtons tus) { c = new Point(x, y); return true; }

        public override bool GirisSurukle(int x, int y, MouseButtons tus) { c = new Point(x, y); return true; }

        /// <summary>Giriş kutusundaki resim tam boyutludur; mercek küçültülmüş resim üzerinde hesaplanır.</summary>
        Rectangle MercekAlani(int W, int H, double olcek)
        {
            int cx = c.HasValue ? (int)(c.Value.X * olcek) : W / 2, cy = c.HasValue ? (int)(c.Value.Y * olcek) : H / 2;
            int x0 = Math.Max(0, Math.Min(W - Mercek, cx - Mercek / 2)), y0 = Math.Max(0, Math.Min(H - Mercek, cy - Mercek / 2));
            return new Rectangle(x0, y0, Mercek, Mercek);
        }

        public override void GirisUzerineCiz(Graphics g, ResimKutusu kutu)
        {
            if (kutu.Image == null || gW == 0) return;
            double olcek = gW / (double)kutu.Image.Width;
            var m = MercekAlani(gW, gH, olcek);
            PointF a = kutu.KutuNoktasi((float)(m.Left / olcek), (float)(m.Top / olcek)), bb = kutu.KutuNoktasi((float)(m.Right / olcek), (float)(m.Bottom / olcek));
            G.KesikliDikdortgen(g, 2, a.X, a.Y, bb.X, bb.Y);
        }

        public override void Calistir(Baglam b)
        {
            var src = W3Yardim.Sigdir(b.Giris, 160);
            gW = src.Genislik; gH = src.Yukseklik;
            int kk = k.Deger;
            var rep = G.Cogalt(src, kk);
            var bil = G.Boyutla(src, src.Genislik * kk, src.Yukseklik * kk, true);
            var m = MercekAlani(gW, gH, gW / (double)b.Giris.Genislik);
            // Karşılaştırma için iki sonuçtan aynı bölgenin kesiti (Paint'te büyütüp bakmanın karşılığı)
            int x0 = m.X * kk, y0 = m.Y * kk, s = Mercek * kk - 1;
            b.Sonuc("Piksel değiştirme (yakın plan)", G.Kirp(rep, x0, y0, x0 + s, y0 + s));
            b.Sonuc("Piksel interpolasyonu (yakın plan)", G.Kirp(bil, x0, y0, x0 + s, y0 + s));
            b.Sonuc("Piksel değiştirme " + kk + "×", rep);
            b.Sonuc("Piksel interpolasyonu " + kk + "×", bil);
            b.Bilgi(src.Genislik + "×" + src.Yukseklik + " → " + rep.Genislik + "×" + rep.Yukseklik);
            b.Bilgi("Yakın plan: küçük resimde (" + m.X + ", " + m.Y + ") köşeli " + Mercek + "×" + Mercek + " bölge");
        }
    }

    /// <summary>W3 Ödev 10: mouse ile döndürme – sürüklerken dönen çerçeve, bırakınca dönmüş resim.</summary>
    public sealed class MouseDondurme : Odev
    {
        Resim guncel;
        double toplam, a0, a;
        bool surukluyor;

        public override void AyarlariKur(AyarPaneli p)
        {
            p.Not("Çıkış resminde sol tuşa basılı tutup merkezin etrafında döndürme hareketi yapın. Bırakınca resim döner.");
            p.Dugme("Orijinale dön", () => { guncel = null; toplam = 0; });
        }

        public override void GirisDegisti(Resim giris) { guncel = null; toplam = 0; }

        double Aci(int x, int y) { return Math.Atan2(y - guncel.Yukseklik / 2.0, x - guncel.Genislik / 2.0); }

        public override bool CikisTiklandi(int sonuc, int x, int y, MouseButtons tus)
        {
            if (guncel == null || tus != MouseButtons.Left) return false;
            a0 = a = Aci(x, y); surukluyor = true;
            return false;
        }

        public override bool CikisSurukle(int sonuc, int x, int y, MouseButtons tus)
        {
            if (!surukluyor) return false;
            a = Aci(x, y);
            return true;
        }

        public override bool CikisBirak(int sonuc, int x, int y, MouseButtons tus)
        {
            if (!surukluyor) return false;
            surukluyor = false;
            double d = a - a0;
            if (Math.Abs(d) > 1e-3)
            {
                // Resim çerçevenin içinde dönmüş olarak çizilir; tuval dışına taşan kısımlar görünmez
                guncel = G.Duzlestir(G.Donustur(guncel, G.Dondurme(d, guncel.Genislik / 2.0, guncel.Yukseklik / 2.0), guncel.Genislik, guncel.Yukseklik, true));
                toplam += d;
            }
            a = a0 = 0;
            return true;
        }

        public override void Calistir(Baglam b)
        {
            if (guncel == null) guncel = b.Giris;
            var r = guncel;
            double d = surukluyor ? a - a0 : 0;
            b.Sonuc("PictureBox", Grafik.Isaretle(r, g =>
            {
                if (!surukluyor) return;
                var m = G.Dondurme(d, r.Genislik / 2.0, r.Yukseklik / 2.0);
                var p = new[] { G.Uygula(m, 0, 0), G.Uygula(m, r.Genislik, 0), G.Uygula(m, r.Genislik, r.Yukseklik), G.Uygula(m, 0, r.Yukseklik) };
                float k = Math.Max(2, r.Genislik / 250f);
                using (var kalem = new Pen(Grafik.Sari, k)) g.DrawPolygon(kalem, p);
                using (var f = new SolidBrush(Grafik.Sari)) g.FillEllipse(f, r.Genislik / 2f - 2 * k, r.Yukseklik / 2f - 2 * k, 4 * k, 4 * k);
            }));
            b.Bilgi("Bu hareket: " + W3Yardim.Derece(d) + "°");
            b.Bilgi("Toplam: " + W3Yardim.Derece(toplam + d) + "°");
        }
    }

    /// <summary>W3 Ödev 11: açı girmeden, köşelerden belli piksel kaydırarak döndürme.</summary>
    public sealed class ShearIleDondurme : Odev
    {
        Resim orijinal, guncel;
        Kaydirici kayma;
        double toplam;

        public override void AyarlariKur(AyarPaneli p)
        {
            kayma = p.Kaydirici("Köşelerden kaydırma (piksel)", 5, 200, 50);
            p.Dugmeler(Tuple.Create<string, Action>("↻ Saat yönünde", () => Dondur(1)), Tuple.Create<string, Action>("↺ Tersine", () => Dondur(-1)));
            p.Dugme("Orijinale dön", () => { guncel = orijinal; toplam = 0; });
        }

        public override void GirisDegisti(Resim giris) { orijinal = null; }

        // Köşedeki ilk kaydırma miktarı = tan(θ/2)·(H/2)  ⇒  θ = 2·atan(2·kaydırma / H)
        double Teta { get { return 2 * Math.Atan(2.0 * kayma.Deger / (orijinal != null ? orijinal.Yukseklik : 1)); } }

        void Dondur(int yon)
        {
            if (guncel == null) return;
            guncel = G.KaydirmaIleDondur(guncel, yon * Teta, guncel.Genislik / 2.0, guncel.Yukseklik / 2.0, guncel.Genislik, guncel.Yukseklik, false);
            toplam += yon * Teta;
        }

        public override void Calistir(Baglam b)
        {
            if (orijinal == null) { orijinal = G.KosegeneYerlestir(W3Yardim.Sigdir(b.Giris, 520)); guncel = orijinal; toplam = 0; }
            b.Sonuc("Üç kaydırma ile dönmüş resim", G.Duzlestir(guncel, W3Yardim.Koyu));
            b.Bilgi("Karşılık gelen açı: " + W3Yardim.Derece(Teta) + "°");
            b.Bilgi("Toplam dönüş: " + W3Yardim.Derece(toplam) + "°");
            b.Bilgi("İç boşluk sayısı: " + G.BoslukSayisi(guncel));
        }
    }

    /// <summary>W3 Ödev 12: a) alias gidermeli döndürme, b) köşeden kaydırarak döndürme.</summary>
    public sealed class AliasDondurme : Odev
    {
        Secim bolum;
        Kaydirici aci;

        public override void AyarlariKur(AyarPaneli p)
        {
            bolum = p.Secim("Bölüm", "a) Alias giderme", "b) Köşeden kaydırma");
            aci = p.Kaydirici("Açı (derece)", -90, 90, 30);
        }

        public override void Calistir(Baglam b)
        {
            var src = W3Yardim.Sigdir(b.Giris, 520);
            double th = W3Yardim.Radyan(aci.Deger);
            if (bolum.Indeks == 0)
            {
                var ileri = G.IleriDondur(src, th, true);
                int bos, dolan;
                var boyali = G.BosluklariBoya(ileri, out bos);
                var dolu = G.BosluklariDoldur(ileri, out dolan);
                b.Sonuc("Komşu ortalamasıyla doldurulmuş", G.Duzlestir(dolu));
                b.Sonuc("İleri döndürme (alias boşlukları siyah)", G.Duzlestir(ileri));
                b.Sonuc("Boşluklar işaretli", G.Duzlestir(boyali));
                b.Sonuc("Karşılaştırma: ters eşleme + interpolasyon", G.Duzlestir(G.Donustur(src, G.Dondurme(th, src.Genislik / 2.0, src.Yukseklik / 2.0), src.Genislik, src.Yukseklik, true)));
                b.Bilgi("İleri döndürmede boş piksel: " + bos);
                b.Bilgi("Doldurulan: " + dolan + ", kalan boşluk: " + G.BoslukSayisi(dolu));
                return;
            }
            // b) Üç kaydırma resmin köşesine (sol üst, orijin) göre; tuval dönmüş resmin tamamı sığacak kadar büyük
            double t = Math.Tan(th / 2), s = Math.Sin(th);
            double xmin = 0, ymin = 0, xmax = 0, ymax = 0;
            foreach (var p in new[] { new[] { 0.0, 0 }, new double[] { src.Genislik, 0 }, new double[] { 0, src.Yukseklik }, new double[] { src.Genislik, src.Yukseklik } })
            {
                double x1 = p[0] - t * p[1], y2 = s * x1 + p[1], x3 = x1 - t * y2;
                xmin = Math.Min(xmin, Math.Min(x1, x3)); xmax = Math.Max(xmax, Math.Max(Math.Max(x1, x3), p[0]));
                ymin = Math.Min(ymin, y2); ymax = Math.Max(ymax, Math.Max(y2, p[1]));
            }
            int ox = -(int)Math.Floor(xmin) + 1, oy = -(int)Math.Floor(ymin) + 1;
            int W = (int)Math.Ceiling(xmax) + ox + 2, H = (int)Math.Ceiling(ymax) + oy + 2;
            var adlar = new[] { "1) Yana kaydırma", "2) Aşağı kaydırma", "3) Tekrar yana kaydırma = döndürme" };
            for (int k = 3; k >= 1; k--)
                b.Sonuc(adlar[k - 1], G.Duzlestir(G.KaydirmaIleDondur(src, th, 0, 0, W, H, false, ox, oy, k), W3Yardim.Koyu));
            var sn = G.Sinirlar(G.Dondurme(th, 0, 0), src.Genislik, src.Yukseklik);
            b.Bilgi("Dönen çerçeve " + Math.Round(sn.Width) + "×" + Math.Round(sn.Height) + ", tuval " + W + "×" + H + ": hiçbir parça kaybolmadı.");
        }
    }

    /// <summary>W3 Ödev 13: mouse'u takip eden çizgiyle kırpma.</summary>
    public sealed class KirpmaSurukle : Odev
    {
        Rectangle? secim; Point bas; bool surukluyor;

        public override void AyarlariKur(AyarPaneli p) { p.Not("Giriş resminin üzerinde basılı tutup sürükleyin; bırakınca kırpılır."); }

        public override void GirisDegisti(Resim giris) { secim = null; }

        public override bool GirisTiklandi(int x, int y, MouseButtons tus)
        {
            if (tus != MouseButtons.Left) return false;
            bas = new Point(x, y); surukluyor = true; secim = new Rectangle(x, y, 0, 0);
            return false;
        }

        public override bool GirisSurukle(int x, int y, MouseButtons tus)
        {
            if (!surukluyor) return false;
            secim = Rectangle.FromLTRB(Math.Min(bas.X, x), Math.Min(bas.Y, y), Math.Max(bas.X, x), Math.Max(bas.Y, y));
            return false;
        }

        public override bool GirisBirak(int x, int y, MouseButtons tus)
        {
            if (!surukluyor) return false;
            GirisSurukle(x, y, tus);
            surukluyor = false;
            return true;
        }

        public override void GirisUzerineCiz(Graphics g, ResimKutusu k)
        {
            if (!secim.HasValue || k.Image == null) return;
            var r = secim.Value;
            PointF a = k.KutuNoktasi(r.Left, r.Top), c = k.KutuNoktasi(r.Right, r.Bottom);
            var alan = k.CizimAlani;
            // Seçimin dışını karart, içini kesikli çizgiyle çerçevele
            using (var f = new SolidBrush(Color.FromArgb(115, 0, 0, 0)))
            {
                g.FillRectangle(f, alan.Left, alan.Top, alan.Width, a.Y - alan.Top);
                g.FillRectangle(f, alan.Left, c.Y, alan.Width, alan.Bottom - c.Y);
                g.FillRectangle(f, alan.Left, a.Y, a.X - alan.Left, c.Y - a.Y);
                g.FillRectangle(f, c.X, a.Y, alan.Right - c.X, c.Y - a.Y);
            }
            G.KesikliDikdortgen(g, 2, a.X, a.Y, c.X, c.Y);
        }

        public override void Calistir(Baglam b)
        {
            if (!secim.HasValue || surukluyor || secim.Value.Width < 2 || secim.Value.Height < 2) { b.Bilgi("Bir bölge sürükleyin."); return; }
            var r = secim.Value;
            var c = G.Kirp(b.Giris, r.Left, r.Top, r.Right, r.Bottom);
            b.Sonuc("Kırpılmış", c);
            b.Bilgi("(" + r.Left + ", " + r.Top + ") – (" + r.Right + ", " + r.Bottom + ")");
            b.Bilgi(c.Genislik + "×" + c.Yukseklik);
        }
    }
}
