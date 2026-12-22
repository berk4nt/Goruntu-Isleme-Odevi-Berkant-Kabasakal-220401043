using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using GoruntuIsleme.Arayuz;
using GoruntuIsleme.Cekirdek;
using G = GoruntuIsleme.Cekirdek.Geometri;

namespace GoruntuIsleme.Odevler.W3
{
    static class W3Yardim
    {
        public static readonly Color Koyu = Color.FromArgb(40, 40, 40);
        public static readonly Color Tuval = Color.FromArgb(55, 60, 70);

        /// <summary>Uzun kenarı en çok <paramref name="enFazla"/> olacak şekilde küçültür (giriş hazırlığı).</summary>
        public static Resim Sigdir(Resim r, int enFazla)
        {
            int uzun = Math.Max(r.Genislik, r.Yukseklik);
            if (uzun <= enFazla) return r;
            double k = enFazla / (double)uzun;
            return r.Boyutlandir(Math.Max(1, (int)Math.Round(r.Genislik * k)), Math.Max(1, (int)Math.Round(r.Yukseklik * k)));
        }

        public static double Radyan(double derece) { return derece * Math.PI / 180; }
        public static string Derece(double radyan) { return (radyan * 180 / Math.PI).ToString("0.0"); }

        public static string Matris(double[] m)
        {
            Func<double, string> f = v => (Math.Abs(v) < 5e-10 ? 0 : v).ToString("0.0000").PadLeft(8);
            return "[" + f(m[0]) + " " + f(m[1]) + " ]\r\n[" + f(m[3]) + " " + f(m[4]) + " ]";
        }
    }

    /// <summary>W3 Ek ödev: dört kenar için eğme (shear) formülleri.</summary>
    public sealed class EgmeFormulleri : Odev
    {
        Secim kenar, ornekleme;
        Kaydirici b;
        Onay genislet;
        static readonly string[] Formul =
        {
            "x2 = x1 + b·y1,  y2 = y1   (üst kenar sabit, alt kenar kayar)",
            "x2 = x1 + b·(y1 − (H−1)),  y2 = y1   (alt kenar sabit, üst kenar kayar)",
            "x2 = x1,  y2 = b·x1 + y1   (sol kenar sabit, sağ kenar kayar)",
            "x2 = x1,  y2 = b·(x1 − (W−1)) + y1   (sağ kenar sabit, sol kenar kayar)",
        };

        public override void AyarlariKur(AyarPaneli p)
        {
            kenar = p.Secim("Sabit kalan kenar", "Üst", "Alt", "Sol", "Sağ");
            kenar.Indeks = 1;
            b = p.Kaydirici("Eğme katsayısı b (− değer ters yön)", -100, 100, 30, 100);
            ornekleme = p.Secim("Örnekleme", "En yakın komşu", "Çift doğrusal interpolasyon");
            genislet = p.Onay("Tuvali genişlet (taşan kısım kaybolmasın)", true);
        }

        public override void Calistir(Baglam bg)
        {
            int W = bg.Giris.Genislik, H = bg.Giris.Yukseklik;
            double k = b.Ondalik;
            double[] m = kenar.Indeks == 0 ? G.EgmeX(k, 0) : kenar.Indeks == 1 ? G.EgmeX(k, H - 1) : kenar.Indeks == 2 ? G.EgmeY(k, 0) : G.EgmeY(k, W - 1);
            bool ip = ornekleme.Indeks == 1;
            var c = genislet.Deger ? G.DonusturGenis(bg.Giris, m, ip) : G.Donustur(bg.Giris, m, W, H, ip);
            bg.Sonuc("Eğilmiş", G.Duzlestir(c, W3Yardim.Koyu));
            bg.Sonuc("Orijinal", bg.Giris);
            bg.Bilgi(Formul[kenar.Indeks].Replace("b", k.ToString("0.00")).Replace("(H−1)", (H - 1).ToString()).Replace("(W−1)", (W - 1).ToString()));
            bg.Bilgi("Yeni boyut: " + c.Genislik + "×" + c.Yukseklik);
        }
    }

    /// <summary>W3 Araştırma 1: üç kaydırmanın çarpımı döndürme matrisine eşittir.</summary>
    public sealed class ShearDondurmeIliskisi : Odev
    {
        Kaydirici aci;

        public override void AyarlariKur(AyarPaneli p) { aci = p.Kaydirici("Açı θ (derece)", -90, 90, 30); }

        public override void Calistir(Baglam b)
        {
            var src = W3Yardim.Sigdir(b.Giris, 420);
            double th = W3Yardim.Radyan(aci.Deger), t = Math.Tan(th / 2), s = Math.Sin(th);
            var A = G.EgmeX(-t); var B = G.EgmeY(s);
            var carpim = G.Carp(A, G.Carp(B, A));
            var R = new[] { Math.Cos(th), -Math.Sin(th), 0, Math.Sin(th), Math.Cos(th), 0 };
            int D = (int)Math.Ceiling(Math.Sqrt(src.Genislik * (double)src.Genislik + src.Yukseklik * (double)src.Yukseklik));
            int ox = (D - src.Genislik) / 2, oy = (D - src.Yukseklik) / 2;
            var adlar = new[] { "1) Sağa kaydırma (x)", "2) Aşağı kaydırma (y)", "3) Tekrar sağa kaydırma → döndürülmüş" };
            for (int k = 3; k >= 1; k--)
                b.Sonuc(adlar[k - 1], G.Duzlestir(G.KaydirmaIleDondur(src, th, src.Genislik / 2.0, src.Yukseklik / 2.0, D, D, false, ox, oy, k), W3Yardim.Koyu));
            b.Bilgi("tan(θ/2) = " + t.ToString("0.0000") + "    sin θ = " + s.ToString("0.0000"));
            b.Bilgi("");
            b.Bilgi("Kaydırma X (−tan θ/2):");
            b.Bilgi(W3Yardim.Matris(A));
            b.Bilgi("× Kaydırma Y (sin θ):");
            b.Bilgi(W3Yardim.Matris(B));
            b.Bilgi("× Kaydırma X (−tan θ/2):");
            b.Bilgi(W3Yardim.Matris(A));
            b.Bilgi("= Çarpım:");
            b.Bilgi(W3Yardim.Matris(carpim));
            b.Bilgi("≡ Döndürme R(θ):");
            b.Bilgi(W3Yardim.Matris(R));
        }
    }

    /// <summary>W3 Araştırma 2: alias düzeltildiği halde 30°'de neden boşluk çıkıyor?</summary>
    public sealed class Alias30 : Odev
    {
        Kaydirici aci;
        Secim yontem, yuvarlama;
        static readonly int[] Acilar = { 10, 20, 30, 45, 60, 90 };
        Resim tabloGirisi; string tablo;

        public override void AyarlariKur(AyarPaneli p)
        {
            aci = p.Kaydirici("Açı (derece)", 0, 90, 30);
            yontem = p.Secim("Yöntem", "Düz (ileri) döndürme", "3 kaydırma");
            yontem.Indeks = 1;
            yuvarlama = p.Secim("Yuvarlama", "C# Convert.ToInt16 (çifte yuvarla)", "⌊v + 0,5⌋");
        }

        static Resim Dondur(Resim src, int derece, bool kaydirma, bool banker)
        {
            double th = W3Yardim.Radyan(derece);
            return kaydirma ? G.KaydirmaIleDondur(src, th, src.Genislik / 2.0, src.Yukseklik / 2.0, src.Genislik, src.Yukseklik, banker) : G.IleriDondur(src, th, banker);
        }

        public override void Calistir(Baglam b)
        {
            int sayi;
            var r = G.BosluklariBoya(Dondur(b.Giris, aci.Deger, yontem.Indeks == 1, yuvarlama.Indeks == 0), out sayi);
            b.Sonuc("Boşluklar eflatun (magenta) boyandı", G.Duzlestir(r));
            b.Bilgi("Dönmüş resmin içindeki boş piksel sayısı: " + sayi);
            b.Bilgi("");
            if (tabloGirisi != b.Giris || tablo == null)
            {
                // Tablo, 240 piksel genişliğe küçültülmüş resimdeki iç boşlukları sayar
                var kucuk = b.Giris.Boyutlandir(240, Math.Max(1, (int)Math.Round(240.0 * b.Giris.Yukseklik / b.Giris.Genislik)));
                var sb = new StringBuilder();
                sb.AppendLine("Açı   Düz ileri   3 kaydırma + ToInt16   3 kaydırma + ⌊v+0,5⌋");
                foreach (int a in Acilar)
                    sb.AppendLine((a + "°").PadRight(6) + G.BoslukSayisi(Dondur(kucuk, a, false, true)).ToString().PadLeft(9)
                        + G.BoslukSayisi(Dondur(kucuk, a, true, true)).ToString().PadLeft(23) + G.BoslukSayisi(Dondur(kucuk, a, true, false)).ToString().PadLeft(23));
                sb.Append("(240 piksel genişliğe küçültülmüş resimde iç boşluk sayısı)");
                tablo = sb.ToString(); tabloGirisi = b.Giris;
            }
            b.Bilgi(tablo);
        }

        public override void GirisDegisti(Resim giris) { tablo = null; }
    }

    /// <summary>W3 Ödev 1: a) tıklayarak taşıma, b) sürükleyerek taşıma, c) açılı eksene göre aynalama.</summary>
    public sealed class TasimaAynalama : Odev
    {
        Secim mod;
        Kaydirici aci;
        Point T;
        Point? ilk; Point[] son;
        Point surukBas, surukTaban; bool surukluyor;
        PointF? merkez;

        public override void AyarlariKur(AyarPaneli p)
        {
            mod = p.Secim("Mod", "a) Tıklayarak taşıma", "b) Sürükleyerek taşıma", "c) Aynalama");
            p.Not("a) Çıkış resminde taşınacak noktaya, sonra gideceği yere tıklayın.\nb) Çıkış resmini basılı tutup sürükleyin.\nc) Eksenin geçeceği (x0, y0) noktası için giriş resmine tıklayın (varsayılan: merkez).");
            aci = p.Kaydirici("c) Eksen açısı θ (derece)", -90, 90, 45);
            p.Dugme("Sıfırla", () => { T = Point.Empty; ilk = null; son = null; merkez = null; });
        }

        public override void GirisDegisti(Resim giris) { T = Point.Empty; ilk = null; son = null; merkez = null; }

        public override bool CikisTiklandi(int sonuc, int x, int y, MouseButtons tus)
        {
            if (sonuc != 0 || tus != MouseButtons.Left) return false;
            if (mod.Indeks == 0)
            {
                if (!ilk.HasValue) { ilk = new Point(x, y); son = null; }
                else { T = new Point(T.X + x - ilk.Value.X, T.Y + y - ilk.Value.Y); son = new[] { ilk.Value, new Point(x, y) }; ilk = null; }
                return true;
            }
            if (mod.Indeks == 1) { surukBas = new Point(x, y); surukTaban = T; surukluyor = true; }
            return false;
        }

        public override bool CikisSurukle(int sonuc, int x, int y, MouseButtons tus)
        {
            if (!surukluyor) return false;
            T = new Point(surukTaban.X + x - surukBas.X, surukTaban.Y + y - surukBas.Y);
            return true;
        }

        public override bool CikisBirak(int sonuc, int x, int y, MouseButtons tus) { bool v = surukluyor; surukluyor = false; return v; }

        public override bool GirisTiklandi(int x, int y, MouseButtons tus)
        {
            if (mod.Indeks != 2) return false;
            merkez = new PointF(x, y);
            return true;
        }

        public override void GirisUzerineCiz(Graphics g, ResimKutusu k)
        {
            if (mod.Indeks != 2 || k.Image == null) return;
            var c = merkez ?? new PointF(k.Image.Width / 2f, k.Image.Height / 2f);
            double th = W3Yardim.Radyan(aci.Deger);
            PointF a = k.KutuNoktasi(c.X, c.Y), bb = k.KutuNoktasi(c.X + (float)Math.Cos(th) * 10, c.Y + (float)Math.Sin(th) * 10);
            G.SonsuzDogru(g, 2, k.Width * 2, k.Height * 2, a, bb, Grafik.Sari);
            G.Arti(g, 300, a.X, a.Y, Grafik.Kirmizi);
        }

        public override void Calistir(Baglam b)
        {
            var src = b.Giris;
            if (mod.Indeks < 2)
            {
                var tasinan = G.Duzlestir(G.Donustur(src, G.Tasima(T.X, T.Y), src.Genislik, src.Yukseklik, false), W3Yardim.Tuval);
                b.Sonuc("Tuval üzerindeki resim", Grafik.Isaretle(tasinan, g =>
                {
                    if (ilk.HasValue) G.Kare(g, src.Genislik, ilk.Value.X, ilk.Value.Y, Grafik.Kirmizi, "1");
                    if (son != null) { G.Kare(g, src.Genislik, son[0].X, son[0].Y, Grafik.Turuncu, "1"); G.Kare(g, src.Genislik, son[1].X, son[1].Y, Grafik.Yesil, "2"); }
                }));
                b.Bilgi("Tx = " + T.X + ", Ty = " + T.Y);
                b.Bilgi("x2 = x1 + Tx,  y2 = y1 + Ty");
                if (mod.Indeks == 0) b.Bilgi(ilk.HasValue ? "Şimdi noktanın gideceği yere tıklayın." : "Taşınacak noktaya tıklayın.");
                return;
            }
            var c = merkez ?? new PointF(src.Genislik / 2f, src.Yukseklik / 2f);
            double th = W3Yardim.Radyan(aci.Deger);
            var ayna = G.Duzlestir(G.Donustur(src, G.Ayna(th, c.X, c.Y), src.Genislik, src.Yukseklik, false));
            b.Sonuc("Aynalanmış (θ = " + aci.Deger + "°)", Grafik.Isaretle(ayna, g =>
            {
                G.SonsuzDogru(g, G.Kalinlik(src.Genislik), src.Genislik, src.Yukseklik, c, new PointF(c.X + (float)Math.Cos(th), c.Y + (float)Math.Sin(th)), Grafik.Sari);
                G.Arti(g, src.Genislik, c.X, c.Y, Grafik.Kirmizi);
            }));
            b.Bilgi("x0 = " + c.X.ToString("0") + ", y0 = " + c.Y.ToString("0") + ", θ = " + aci.Deger + "°");
            b.Bilgi("Δ = (x1−x0)sinθ − (y1−y0)cosθ");
            b.Bilgi("x2 = x1 − 2Δ·sinθ");
            b.Bilgi("y2 = y1 + 2Δ·cosθ");
        }
    }

    /// <summary>W3 Ödev 2: kenarlardan tutarak, aynı tuval üzerinde ardışık eğme.</summary>
    public sealed class KenarEgme : Odev
    {
        const double Bolge = 0.14;
        double[] taban = G.Birim();
        int kenar = -1; Point bas; double d;   // kenar: 0 üst, 1 alt, 2 sol, 3 sağ

        public override void AyarlariKur(AyarPaneli p)
        {
            p.Not("Çıkış resminde üst ya da alt kenara yakın yerde basılı tutup YANA, sol ya da sağ kenara yakın yerde AŞAĞI/YUKARI sürükleyin. Karşı kenar sabit kalır. İşlemler üst üste uygulanabilir.");
            p.Dugme("Sıfırla", () => taban = G.Birim());
        }

        public override void GirisDegisti(Resim giris) { taban = G.Birim(); kenar = -1; }

        static double[] KenarEgmesi(int e, double d, int W, int H)
        {
            switch (e)
            {
                case 0: return G.EgmeX(-d / H, H);   // y = 0'da kayma = d, alt kenar sabit
                case 1: return G.EgmeX(d / H, 0);
                case 2: return G.EgmeY(-d / W, W);
                default: return G.EgmeY(d / W, 0);
            }
        }

        static int KenarBul(int x, int y, int W, int H)
        {
            double z = Math.Min(W, H) * Bolge;
            var uz = new double[] { y, H - 1 - y, x, W - 1 - x };
            int en = 0;
            for (int i = 1; i < 4; i++) if (uz[i] < uz[en]) en = i;
            return uz[en] <= z ? en : -1;
        }

        int W, H;

        public override bool CikisTiklandi(int sonuc, int x, int y, MouseButtons tus)
        {
            kenar = KenarBul(x, y, W, H);
            bas = new Point(x, y); d = 0;
            return kenar >= 0;
        }

        public override bool CikisSurukle(int sonuc, int x, int y, MouseButtons tus)
        {
            if (kenar < 0) return false;
            d = kenar < 2 ? x - bas.X : y - bas.Y;
            return true;
        }

        public override bool CikisBirak(int sonuc, int x, int y, MouseButtons tus)
        {
            if (kenar < 0) return false;
            taban = G.Carp(KenarEgmesi(kenar, d, W, H), taban);
            kenar = -1; d = 0;
            return true;
        }

        public override void Calistir(Baglam b)
        {
            W = b.Giris.Genislik; H = b.Giris.Yukseklik;
            var m = kenar >= 0 ? G.Carp(KenarEgmesi(kenar, d, W, H), taban) : taban;
            // Her seferinde ORİJİNAL resim birikmiş matrisle çizilir: tuval dışına taşan pikseller kaybolmaz
            var r = G.Duzlestir(G.Donustur(b.Giris, m, W, H, false), W3Yardim.Tuval);
            b.Sonuc("PictureBox1 – kenarlardan sürükleyin", Grafik.Isaretle(r, g =>
            {
                float z = (float)(Math.Min(W, H) * Bolge);
                var bolgeler = new[] { new RectangleF(0, 0, W, z), new RectangleF(0, H - z, W, z), new RectangleF(0, 0, z, H), new RectangleF(W - z, 0, z, H) };
                using (var f = new SolidBrush(Color.FromArgb(kenar >= 0 ? 46 : 22, 255, 214, 10)))
                using (var k = new Pen(Color.FromArgb(kenar >= 0 ? 230 : 90, 255, 214, 10), Math.Max(2, W / 300f)))
                    for (int i = 0; i < 4; i++)
                        if (kenar < 0 || kenar == i) { g.FillRectangle(f, bolgeler[i]); g.DrawRectangle(k, bolgeler[i].X, bolgeler[i].Y, bolgeler[i].Width, bolgeler[i].Height); }
            }));
            b.Bilgi("Birikmiş dönüşüm matrisi:");
            b.Bilgi("[" + m[0].ToString("0.000") + "  " + m[1].ToString("0.000") + "  " + m[2].ToString("0.0") + "]");
            b.Bilgi("[" + m[3].ToString("0.000") + "  " + m[4].ToString("0.000") + "  " + m[5].ToString("0.0") + "]");
        }
    }

    /// <summary>W3 Ödev 3: tıklanan iki noktadan geçen eksene göre aynalama.</summary>
    public sealed class IkiNoktaAyna : Odev
    {
        readonly System.Collections.Generic.List<Point> noktalar = new System.Collections.Generic.List<Point>();
        Onay genislet;

        public override void AyarlariKur(AyarPaneli p)
        {
            p.Not("Eksen için giriş resmine iki nokta tıklayın. Üçüncü tıklama yeni eksene başlar.");
            genislet = p.Onay("Tuvali genişlet");
        }

        public override void GirisDegisti(Resim giris) { noktalar.Clear(); }

        public override bool GirisTiklandi(int x, int y, MouseButtons tus)
        {
            if (tus != MouseButtons.Left) return false;
            if (noktalar.Count >= 2) noktalar.Clear();
            noktalar.Add(new Point(x, y));
            return true;
        }

        public override void GirisUzerineCiz(Graphics g, ResimKutusu k)
        {
            var p = noktalar.ConvertAll(n => k.KutuNoktasi(n.X, n.Y));
            if (p.Count == 2) G.SonsuzDogru(g, 2, k.Width * 2, k.Height * 2, p[0], p[1], Grafik.Sari);
            for (int i = 0; i < p.Count; i++) G.Kare(g, 400, p[i].X, p[i].Y, i == 0 ? Grafik.Kirmizi : Grafik.Yesil, "P" + (i + 1));
        }

        public override void Calistir(Baglam b)
        {
            for (int i = 0; i < noktalar.Count; i++) b.Bilgi("P" + (i + 1) + " = (" + noktalar[i].X + ", " + noktalar[i].Y + ")");
            if (noktalar.Count < 2 || noktalar[0] == noktalar[1]) { b.Bilgi("İki farklı nokta seçin."); return; }
            var m = G.Ayna(noktalar[0], noktalar[1]);
            var r = genislet.Deger ? G.DonusturGenis(b.Giris, m, false) : G.Donustur(b.Giris, m, b.Giris.Genislik, b.Giris.Yukseklik, false);
            b.Sonuc("Eksene göre aynalanmış", G.Duzlestir(r));
            b.Bilgi("Eksen açısı θ = " + (Math.Atan2(noktalar[1].Y - noktalar[0].Y, noktalar[1].X - noktalar[0].X) * 180 / Math.PI).ToString("0.00") + "°");
        }
    }

    /// <summary>W3 Ödev 4: küçük resmi belli oranda büyütme ve alias boşluklarına çözüm.</summary>
    public sealed class Buyutme : Odev
    {
        Kaydirici k;

        public override void AyarlariKur(AyarPaneli p)
        {
            k = p.Kaydirici("Büyütme oranı (×)", 10, 50, 25, 10);
            p.Not("Giriş, uzun kenarı 200 piksel olacak şekilde küçültülerek kullanılır.");
        }

        public override void Calistir(Baglam b)
        {
            var src = W3Yardim.Sigdir(b.Giris, 200);
            double o = k.Ondalik;
            var ileri = G.IleriOlcekle(src, o);
            int bos = G.BosPiksel(ileri), W = ileri.Genislik, H = ileri.Yukseklik;
            b.Sonuc("1) İleri eşleme: x2 = x1·k (boşluklar siyah)", G.Duzlestir(ileri));
            b.Sonuc("2) Çözüm: ters eşleme + piksel kopyalama (en yakın komşu)", G.Boyutla(src, W, H, false));
            b.Sonuc("3) Çözüm: ters eşleme + çift doğrusal interpolasyon", G.Boyutla(src, W, H, true));
            b.Sonuc("Küçük giriş", src);
            b.Bilgi(src.Genislik + "×" + src.Yukseklik + " → " + W + "×" + H + " (" + o.ToString("0.0") + "×)");
            b.Bilgi("İleri eşlemede boş kalan piksel: " + bos + "  (%" + (bos * 100.0 / (W * H)).ToString("0.0") + ")");
        }
    }

    /// <summary>W3 Ödev 5: iki tıklamanın oluşturduğu dikdörtgenle kırpma.</summary>
    public sealed class KirpmaDikdortgen : Odev
    {
        readonly System.Collections.Generic.List<Point> noktalar = new System.Collections.Generic.List<Point>();

        public override void AyarlariKur(AyarPaneli p) { p.Not("Kırpılacak dikdörtgenin iki karşı köşesine giriş resminde tıklayın."); }

        public override void GirisDegisti(Resim giris) { noktalar.Clear(); }

        public override bool GirisTiklandi(int x, int y, MouseButtons tus)
        {
            if (tus != MouseButtons.Left) return false;
            if (noktalar.Count >= 2) noktalar.Clear();
            noktalar.Add(new Point(x, y));
            return true;
        }

        public override void GirisUzerineCiz(Graphics g, ResimKutusu k)
        {
            var p = noktalar.ConvertAll(n => k.KutuNoktasi(n.X, n.Y));
            if (p.Count == 2) G.KesikliDikdortgen(g, 2, p[0].X, p[0].Y, p[1].X, p[1].Y);
            for (int i = 0; i < p.Count; i++) G.Kare(g, 400, p[i].X, p[i].Y, i == 0 ? Grafik.Kirmizi : Grafik.Yesil);
        }

        public override void Calistir(Baglam b)
        {
            for (int i = 0; i < noktalar.Count; i++) b.Bilgi("Köşe " + (i + 1) + ": (" + noktalar[i].X + ", " + noktalar[i].Y + ")");
            if (noktalar.Count < 2) { b.Bilgi("İki köşe seçin."); return; }
            var r = G.Kirp(b.Giris, noktalar[0].X, noktalar[0].Y, noktalar[1].X, noktalar[1].Y);
            b.Sonuc("Kırpılmış (PictureBox2)", r);
            b.Bilgi("Yeni boyut: " + r.Genislik + "×" + r.Yukseklik);
        }
    }

    /// <summary>W3 Ödev 6: %70, %30 gibi oranlarda küçültme.</summary>
    public sealed class OranliKucultme : Odev
    {
        Kaydirici yuzde;

        public override string VarsayilanOrnek { get { return "tugla"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            yuzde = p.Kaydirici("Küçültme oranı (%)", 5, 100, 70);
            p.Dugmeler(Tuple.Create<string, Action>("%70", () => yuzde.Deger = 70), Tuple.Create<string, Action>("%50", () => yuzde.Deger = 50),
                       Tuple.Create<string, Action>("%30", () => yuzde.Deger = 30), Tuple.Create<string, Action>("%10", () => yuzde.Deger = 10));
        }

        public override void Calistir(Baglam b)
        {
            double o = yuzde.Deger / 100.0;
            var sec = G.KucultSec(b.Giris, o);
            b.Sonuc("Piksel interpolasyonu (alan ortalaması)", G.KucultAlan(b.Giris, o));
            b.Sonuc("Piksel değiştirme (bloktan tek piksel)", sec);
            b.Bilgi(b.Giris.Genislik + "×" + b.Giris.Yukseklik + " → " + sec.Genislik + "×" + sec.Yukseklik + " (%" + yuzde.Deger + ")");
            b.Bilgi("Küçük resimleri kıyaslamak için çıkışlar arasında geçiş yapın; ızgara çizgilerine dikkat edin.");
        }
    }
}
