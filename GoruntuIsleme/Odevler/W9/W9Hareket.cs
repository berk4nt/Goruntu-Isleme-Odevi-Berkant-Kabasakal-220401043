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
    /// <summary>W9 Ödev 6: hareket eden cisimlerde ağaç ile insanı ayırma, cismi takip eden artı işareti.</summary>
    public sealed class AgacInsan : Odev
    {
        sealed class Iz { public int Id, Yas, Kayip; public List<PointF> Yol = new List<PointF>(); public Bolge B; public double Yesil; }
        enum Tur { Agac, Insan, Arac, Belirsiz }
        static readonly string[] TurAd = { "Ağaç", "İnsan", "Araç", "…" };
        static readonly Color[] Renk = { Color.FromArgb(43, 147, 72), Color.FromArgb(255, 23, 68), Color.FromArgb(30, 136, 229), Color.FromArgb(173, 181, 189) };
        const int Gecmis = 24;

        readonly CanliKaynak canli = new CanliKaynak(W9Sahneler.Hareket, "Sokak (üretilen)");
        Kaydirici t, enKucuk, ilerleme;
        List<Iz> izler = new List<Iz>(); int sonrakiId = 1;
        W9Yardim.Hareket son;

        public override string VarsayilanOrnek { get { return "w9sokak"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            canli.AyarlariKur(p, this);
            canli.KareGeldi = Guncelle;
            t = p.Kaydirici("Fark eşiği", 5, 120, 28);
            enKucuk = p.Kaydirici("En küçük alan", 0, 1500, 60);
            ilerleme = p.Kaydirici("İlerleme eşiği (2 sn'de piksel)", 5, 100, 25);
        }

        public override void Kapat() { canli.Kapat(); }

        /// <summary>Bölgedeki piksellerin yeşil baskınlığı: G − (R + B)/2 ortalaması.</summary>
        static double Yesillik(Resim kare, int[] L, Bolge b)
        {
            double s = 0; int n = 0;
            for (int y = b.Y0; y <= b.Y1; y++)
                for (int x = b.X0; x <= b.X1; x++)
                {
                    int p = y * kare.Genislik + x;
                    if (L[p] != b.Id) continue;
                    int c = kare.Piksel[p];
                    s += ((c >> 8) & 255) - (((c >> 16) & 255) + (c & 255)) / 2.0; n++;
                }
            return n > 0 ? s / n : 0;
        }

        /// <summary>
        /// Her karede: hareket bölgeleri bulunur, her bölge bir önceki karedeki en yakın izle (40 piksel içinde)
        /// eşleşir; eşleşmeyen bölge yeni iz başlatır, 3 kare görünmeyen iz silinir.
        /// </summary>
        void Guncelle(Resim kare, Resim arka, double zaman)
        {
            son = W9Yardim.Bloklar(kare, arka, t.Deger, 1, enKucuk.Deger, 5);
            var kullanilan = new HashSet<int>(); var yeni = new List<Iz>();
            foreach (var b in son.Bloklar)
            {
                Iz enIyi = null; double bd = 40;
                foreach (var iz in izler)
                {
                    if (kullanilan.Contains(iz.Id)) continue;
                    var s = iz.Yol[iz.Yol.Count - 1]; double d = Math.Sqrt((s.X - b.Cx) * (s.X - b.Cx) + (s.Y - b.Cy) * (s.Y - b.Cy));
                    if (d < bd) { bd = d; enIyi = iz; }
                }
                double g = Yesillik(kare, son.Etiket, b);
                if (enIyi != null)
                {
                    kullanilan.Add(enIyi.Id);
                    enIyi.B = b; enIyi.Yol.Add(new PointF((float)b.Cx, (float)b.Cy)); if (enIyi.Yol.Count > Gecmis) enIyi.Yol.RemoveAt(0);
                    enIyi.Yesil = enIyi.Yesil * 0.8 + g * 0.2; enIyi.Yas++; enIyi.Kayip = 0;
                    yeni.Add(enIyi);
                }
                else yeni.Add(new Iz { Id = sonrakiId++, B = b, Yol = { new PointF((float)b.Cx, (float)b.Cy) }, Yesil = g, Yas = 1 });
            }
            foreach (var iz in izler) if (!kullanilan.Contains(iz.Id) && iz.Kayip < 3) { iz.Kayip++; yeni.Add(iz); }
            izler = yeni;
        }

        /// <summary>
        /// Sınıflama ölçütleri (son 2 saniye):
        /// - Yer değiştirme: ilk ve son merkez arası uzaklık. Ağaç yerinde sallanır (küçük), insan/araç ilerler (büyük).
        /// - En/boy oranı: insan dik (yükseklik &gt; genişlik), araç yatık.
        /// - Renk: ağaç bölgesinde yeşil baskındır.
        /// </summary>
        Tur Sinifla(Iz iz)
        {
            if (iz.Yesil > 25) return Tur.Agac;
            if (iz.Yol.Count < 6) return Tur.Belirsiz;
            PointF a = iz.Yol[0], z = iz.Yol[iz.Yol.Count - 1];
            double yer = Math.Sqrt((z.X - a.X) * (z.X - a.X) + (z.Y - a.Y) * (z.Y - a.Y));
            if (yer < ilerleme.Deger) return iz.Yesil > 5 ? Tur.Agac : Tur.Belirsiz;
            return iz.B.Y1 - iz.B.Y0 + 1 > (iz.B.X1 - iz.B.X0 + 1) * 1.1 ? Tur.Insan : Tur.Arac;
        }

        public override void Calistir(Baglam b)
        {
            var kare = b.Giris; int W = kare.Genislik, H = kare.Yukseklik;
            var gorunur = izler.Where(i => i.Kayip == 0).ToList();
            b.Sonuc("Takip ve sınıf", W9Yardim.Isaretle(kare, g =>
            {
                foreach (var iz in gorunur)
                {
                    var tur = Sinifla(iz); var c = Renk[(int)tur];
                    W9Yardim.Cerceve(g, iz.B, c, 1.5f);
                    if (iz.Yol.Count > 1) using (var k = new Pen(c, 1.5f)) g.DrawLines(k, iz.Yol.ToArray());
                    A.Arti(g, (float)iz.B.Cx, (float)iz.B.Cy, 8, c, TurAd[(int)tur]);
                }
            }));
            if (son != null && son.Etiket.Length == W * H) b.Sonuc("Hareket bölgeleri", W9Yardim.MaskeGorunum(son, W, H));
            if (canli.SabitResim || canli.Arka == null) b.Bilgi("Önce boş sahneyi alın.");
            foreach (var iz in gorunur)
            {
                PointF a = iz.Yol[0], z = iz.Yol[iz.Yol.Count - 1];
                b.Bilgi(TurAd[(int)Sinifla(iz)].PadRight(6) + " #" + iz.Id + " · ilerleme " + Math.Sqrt((z.X - a.X) * (z.X - a.X) + (z.Y - a.Y) * (z.Y - a.Y)).ToString("0") + " px · en/boy "
                        + ((iz.B.X1 - iz.B.X0 + 1) / (double)(iz.B.Y1 - iz.B.Y0 + 1)).ToString("0.00") + " · yeşil " + iz.Yesil.ToString("0"));
            }
        }
    }

    /// <summary>
    /// W9 Ödev 7: değişen ışıkta nesneyi ayırma.
    /// - Sabit: ilk boş sahneden fark. Işık değişince tüm zemin "nesne" çıkar.
    /// - Parlaklık düzeltmeli: kare medyan(B/F) oranıyla ölçeklenir; yalnız genel ışık değişimini düzeltir.
    /// - Uyarlamalı: arka plan her karede B ← (1 − a)B + a·F ile güncellenir; nesne olarak bulunan pikseller
    ///   çok yavaş güncellenir (nesne arka plana karışmasın). Yavaş ışık ve gölge değişimlerini izler.
    /// </summary>
    public sealed class IsikDayanikli : Odev
    {
        static readonly string[] Ad = { "Sabit arka plan", "Parlaklık düzeltmeli", "Uyarlamalı arka plan" };
        readonly CanliKaynak canli = new CanliKaynak(W9Sahneler.Isik, "Bant, değişen ışık (üretilen)");
        Kaydirici t, a;
        float[] B; byte[][] maskeler; double[] skor = new double[3]; int n; double kazanc = 1;

        public override string VarsayilanOrnek { get { return "w9bant"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            canli.AyarlariKur(p, this);
            canli.KareGeldi = Guncelle;
            t = p.Kaydirici("Fark eşiği", 5, 100, 28);
            a = p.Kaydirici("Uyarlama hızı a", 1, 100, 16, 200);
            p.Dugme("Uyarlamalı arka planı sıfırla", () => { B = null; n = 0; });
        }

        public override void Kapat() { canli.Kapat(); }

        /// <summary>Gürültü temizliği: açma + yalnız 300 pikselden büyük bölgeler.</summary>
        static byte[] Temizle(byte[] m, int W, int H)
        {
            var o = M.Ac(m, W, H, Sablon.Kare, 1); int sayi; var L = M.EtiketleIkiGecis(o, W, H, out sayi);
            var tut = new HashSet<int>(M.Bolgeler(L, W, H, sayi).Where(r => r.Alan > 300).Select(r => r.Id));
            return L.Select(l => (byte)(l != 0 && tut.Contains(l) ? 1 : 0)).ToArray();
        }

        void Guncelle(Resim kare, Resim arka0, double zaman)
        {
            int W = kare.Genislik, H = kare.Yukseklik;
            float[] F = A.Gri(kare), B0 = A.Gri(arka0);
            if (B == null || B.Length != F.Length) B = (float[])B0.Clone();
            // medyan oran: nesne pikselleri azınlıkta kaldığı için sonucu etkilemez
            var r = new List<double>();
            for (int p = 0; p < F.Length; p += 7) r.Add(B0[p] / Math.Max(1, F[p]));
            r.Sort(); kazanc = r[r.Count / 2];
            double tt = t.Deger, k = kazanc;
            var ham = new[]
            {
                F.Select((v, p) => (byte)(Math.Abs(v - B0[p]) > tt ? 1 : 0)).ToArray(),
                F.Select((v, p) => (byte)(Math.Abs(v * k - B0[p]) > tt ? 1 : 0)).ToArray(),
                F.Select((v, p) => (byte)(Math.Abs(v - B[p]) > tt ? 1 : 0)).ToArray(),
            };
            maskeler = ham.Select(m => Temizle(m, W, H)).ToArray();
            // seçici güncelleme: nesne olmayan pikseller arka plana katılır
            double aa = a.Ondalik;
            for (int p = 0; p < B.Length; p++) B[p] = (float)(maskeler[2][p] != 0 ? (1 - aa * 0.05) * B[p] + aa * 0.05 * F[p] : (1 - aa) * B[p] + aa * F[p]);
            n++;
            // gerçek nesne maskesi (yalnız üretilen sahnede bilinir)
            if (canli.Uretilen)
            {
                var bos = A.Gri(W9Sahneler.Isik(zaman, true));
                var gercek = F.Select((v, p) => (byte)(Math.Abs(v - bos[p]) > 12 ? 1 : 0)).ToArray();
                double w = Math.Max(1.0 / n, 0.05);
                for (int i = 0; i < 3; i++) skor[i] = skor[i] * (1 - w) + W9Yardim.F1(maskeler[i], gercek) * w;
            }
        }

        public override void Calistir(Baglam b)
        {
            var kare = b.Giris; int W = kare.Genislik, H = kare.Yukseklik;
            if (maskeler == null || maskeler[0].Length != W * H) { b.Bilgi("Kareler bekleniyor…"); return; }
            for (int i = 0; i < 3; i++) b.Sonuc(Ad[i], M.MaskeResmi(maskeler[i], W, H));
            if (canli.Arka != null) b.Sonuc("İlk boş sahne", canli.Arka);
            if (B != null) b.Sonuc("Uyarlamalı arka plan (şu an)", A.GriResim(B, W, H));
            b.Bilgi("Parlaklık oranı medyan(B/F): " + kazanc.ToString("0.00"));
            if (canli.Uretilen && n > 0)
            {
                b.Bilgi("F1 (son karelerin ortalaması):");
                for (int i = 0; i < 3; i++) b.Bilgi("  " + Ad[i].PadRight(22) + "%" + (skor[i] * 100).ToString("0"));
            }
        }
    }

    /// <summary>W9 Ödev 8: ayarlanabilir, çapraz ve saydam yazı (filigran).</summary>
    public sealed class Filigran : Odev
    {
        MetinKutusu yazi; Kaydirici aci, alfa, boyut; RenkSecici renk; Onay dose;

        public override void AyarlariKur(AyarPaneli p)
        {
            yazi = p.Metin("Yazı", "GÖRÜNTÜ İŞLEME");
            aci = p.Kaydirici("Açı (°)", -90, 90, 35);
            alfa = p.Kaydirici("Saydamlık (opaklık α, %)", 0, 100, 35);
            boyut = p.Kaydirici("Yazı boyutu", 10, 160, 48);
            renk = p.Renk("Renk", Color.White);
            dose = p.Onay("Tüm resme tekrarla");
        }

        /// <summary>
        /// Yazı maskesi: yazı ayrı bir tuvale açısıyla çizilir (yalnız hangi piksellerin yazı olduğunu bulmak için);
        /// her pikselin 0–1 arası kaplama oranı (alfa) döner. Karıştırma aşağıda elle yapılır.
        /// </summary>
        static float[] YaziMaskesi(int W, int H, string metin, int boy, double derece, bool tekrar)
        {
            using (var bmp = new Bitmap(W, H))
            {
                using (var g = Graphics.FromImage(bmp))
                using (var f = new Font("Arial", boy, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var orta = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.Clear(Color.Black); g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                    float tw = g.MeasureString(metin, f).Width + boy;
                    g.TranslateTransform(W / 2f, H / 2f); g.RotateTransform((float)-derece);
                    if (tekrar)
                    {
                        float R = (float)Math.Sqrt(W * W + H * H), adim = boy * 2.4f; int satir = 0;
                        for (float y = -R; y < R; y += adim, satir++)
                            for (float x = -R + (satir % 2) * tw * 0.5f; x < R; x += tw) g.DrawString(metin, f, Brushes.White, x, y, orta);
                    }
                    else g.DrawString(metin, f, Brushes.White, 0, 0, orta);
                }
                var r = Resim.Bitmaptan(bmp);
                return r.Piksel.Select(p => ((p >> 16) & 255) / 255f).ToArray();
            }
        }

        public override void Calistir(Baglam b)
        {
            var src = b.Giris; int W = src.Genislik, H = src.Yukseklik;
            var m = YaziMaskesi(W, H, yazi.Deger, boyut.Deger, aci.Deger, dose.Deger);
            var c = renk.Deger; double al = alfa.Deger / 100.0;
            var o = new Resim(W, H);
            // Saydam karıştırma: Q = (1 − α·m)·P + α·m·renk
            for (int p = 0; p < W * H; p++)
            {
                double w = al * m[p]; int s = src.Piksel[p];
                o.Piksel[p] = unchecked((int)0xFF000000) | (Resim.Sinirla(((s >> 16) & 255) * (1 - w) + c.R * w) << 16) | (Resim.Sinirla(((s >> 8) & 255) * (1 - w) + c.G * w) << 8) | Resim.Sinirla((s & 255) * (1 - w) + c.B * w);
            }
            b.Sonuc("Filigranlı resim", o);
            b.Bilgi("Q = (1 − α·m)·P + α·m·renk,  α = " + al.ToString("0.00") + ", açı " + aci.Deger + "°");
        }
    }

    /// <summary>
    /// W9 Ödev 9: gelişmiş gölgeli yazı iyileştirme.
    /// Bölme (düz alan düzeltmesi): görüntü = ışık × yüzey olduğundan yazılı / boş = yüzey (ışıktan bağımsız).
    /// Ardından Otsu (genel) ya da Sauvola (yerel) eşik.
    /// </summary>
    public sealed class GelismisYazi : Odev
    {
        readonly IkiResim iki = new IkiResim();
        Kaydirici t, r, k;

        public override string VarsayilanOrnek { get { return "w9kagit"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            iki.AyarlariKur(p, "Boş kâğıt (aynı ışık)");
            t = p.Kaydirici("Basit yöntem eşiği", 0, 255, 170);
            r = p.Kaydirici("Sauvola pencere yarıçapı", 3, 40, 6);
            k = p.Kaydirici("Sauvola k", 5, 60, 50, 100);
        }

        static Resim MaskeResmi(byte[] m, int W, int H) { return M.MaskeResmi(m, W, H, Color.Black, Color.White); }

        public override void Calistir(Baglam b)
        {
            Resim a, bos; byte[] maske = null;
            if (iki.Ornek) YaziOkuma.Ornek(out a, out bos, out maske);
            else { a = b.Giris; bos = iki.Ikinci(a); if (bos == null) { b.Bilgi("Boş kâğıt resmini seçin."); return; } }
            int W = a.Genislik, H = a.Yukseklik;
            // 1) Basit: fark + negatif + sabit eşik (Ödev 2)
            var neg = A.Gri(A.Negatif(A.Cikar(bos, a, CikarmaModu.Sifir)));
            var basit = neg.Select(v => (byte)(v <= t.Deger ? 1 : 0)).ToArray();
            // 2) Bölme: oran = yazılı / boş (0–1), 255 ile ölçeklenir
            float[] ga = A.Gri(a), gb = A.Gri(bos);
            var oran = new float[W * H];
            for (int p = 0; p < W * H; p++) oran[p] = Math.Min(255, 255 * ga[p] / Math.Max(4, gb[p]));
            int tOtsu = A.Otsu(oran);
            var bolOtsu = oran.Select(v => (byte)(v <= tOtsu ? 1 : 0)).ToArray();
            // 3) Bölme + yerel eşik (Sauvola); 4) yalnız yerel eşik (boş kâğıt olmadan)
            var bolSauvola = A.Sauvola(oran, W, H, r.Deger, k.Ondalik);
            var yalnizSauvola = A.Sauvola(ga, W, H, r.Deger, k.Ondalik);
            var liste = new[]
            {
                Tuple.Create("Basit: fark + negatif + eşik " + t.Deger, basit),
                Tuple.Create("Bölme + Otsu (eşik " + tOtsu + ")", bolOtsu),
                Tuple.Create("Bölme + Sauvola (yerel eşik)", bolSauvola),
                Tuple.Create("Boş kâğıtsız: yalnız Sauvola", yalnizSauvola),
            };
            foreach (var x in liste) b.Sonuc(x.Item1, MaskeResmi(x.Item2, W, H));
            b.Sonuc("Bölme: 255 · yazılı / boş (gölge yok olur)", A.GriResim(oran, W, H));
            b.Sonuc("Yazılı kâğıt", a);
            if (maske != null)
            {
                b.Bilgi("Yöntem                               Kesinlik  Duyarlılık      F1");
                foreach (var x in liste)
                {
                    double p, rr, f; W9Yardim.Skor(x.Item2, maske, out p, out rr, out f);
                    b.Bilgi(x.Item1.PadRight(36) + W9Yardim.Yuzde(p).PadLeft(9) + W9Yardim.Yuzde(rr).PadLeft(12) + W9Yardim.Yuzde(f).PadLeft(8));
                }
            }
        }
    }

    /// <summary>W9 Ödev 10: foto-kapan – boş sahneden fark, hareketli piksellerin ağırlık merkezi, çerçeve ve yakınlaştırma.</summary>
    public sealed class FotoKapan : Odev
    {
        sealed class Kutu { public double Cx, Cy; public int X0, Y0, X1, Y1, N; }
        sealed class Cekim { public Resim Kare; public Kutu Kutu; public double Zaman; }

        readonly CanliKaynak canli = new CanliKaynak(W9Sahneler.Hareket, "Sokak (üretilen)");
        Kaydirici t, enAz;
        readonly List<Cekim> cekimler = new List<Cekim>(); double son = -99;

        public override string VarsayilanOrnek { get { return "w9sokak"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            canli.AyarlariKur(p, this);
            canli.KareGeldi = (kare, arka, zaman) =>
            {
                // Hareket varsa en fazla 2 saniyede bir fotoğraf çekilir (son 8 fotoğraf tutulur)
                byte[] m; var k = Bul(kare, arka, out m);
                if (k != null && zaman - son > 2) { son = zaman; cekimler.Insert(0, new Cekim { Kare = kare, Kutu = k, Zaman = zaman }); if (cekimler.Count > 8) cekimler.RemoveAt(8); }
            };
            t = p.Kaydirici("Fark eşiği", 5, 120, 30);
            enAz = p.Kaydirici("Hareket sayılacak en az piksel", 10, 3000, 200);
            p.Dugme("Fotoğrafları temizle", () => { cekimler.Clear(); son = -99; });
        }

        public override void Kapat() { canli.Kapat(); }

        /// <summary>Siyah-beyaz fark (açma ile tek piksellik gürültü silinir) ve hareketli piksellerin ağırlık merkezi/çerçevesi.</summary>
        Kutu Bul(Resim kare, Resim arka, out byte[] m)
        {
            int W = kare.Genislik, H = kare.Yukseklik;
            m = M.Ac(A.FarkMaskesi(kare, arka, t.Deger), W, H, Sablon.Kare, 1);
            var k = new Kutu { X0 = W, Y0 = H, X1 = -1, Y1 = -1 }; double sx = 0, sy = 0;
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                    if (m[y * W + x] != 0) { k.N++; sx += x; sy += y; k.X0 = Math.Min(k.X0, x); k.X1 = Math.Max(k.X1, x); k.Y0 = Math.Min(k.Y0, y); k.Y1 = Math.Max(k.Y1, y); }
            if (k.N < enAz.Deger) return null;
            k.Cx = sx / k.N; k.Cy = sy / k.N;
            return k;
        }

        /// <summary>Çerçeveli bölgeyi (kenar payıyla) kesip en yakın komşu ile büyütür: otomatik yakınlaştırma.</summary>
        static Resim Yakinlastir(Resim kare, Kutu b, int ow = 240, int oh = 180)
        {
            int pay = 12; double bw = b.X1 - b.X0 + 1 + 2 * pay, bh = b.Y1 - b.Y0 + 1 + 2 * pay;
            // en/boy oranı korunarak kesilecek alan
            double k = Math.Max(bw / ow, bh / oh), x0 = b.Cx - ow * k / 2, y0 = b.Cy - oh * k / 2;
            var o = new Resim(ow, oh);
            for (int y = 0; y < oh; y++)
                for (int x = 0; x < ow; x++)
                {
                    int sx = Math.Min(kare.Genislik - 1, Math.Max(0, (int)Math.Floor(x0 + x * k))), sy = Math.Min(kare.Yukseklik - 1, Math.Max(0, (int)Math.Floor(y0 + y * k)));
                    o.Piksel[y * ow + x] = kare.Piksel[sy * kare.Genislik + sx];
                }
            return o;
        }

        static Bitmap Isaretli(Resim r, Kutu k)
        {
            return W9Yardim.Isaretle(r, g =>
            {
                if (k == null) return;
                using (var kal = new Pen(Color.FromArgb(255, 214, 10), 2)) g.DrawRectangle(kal, k.X0, k.Y0, k.X1 - k.X0 + 1, k.Y1 - k.Y0 + 1);
                A.Arti(g, (float)k.Cx, (float)k.Cy, 10);
            });
        }

        public override void Calistir(Baglam b)
        {
            var kare = b.Giris;
            if (canli.Arka == null || canli.Arka.Genislik != kare.Genislik) { b.Sonuc("Kamera", kare); b.Bilgi("Önce boş sahneyi alın."); return; }
            byte[] m; var k = Bul(kare, canli.Arka, out m);
            b.Sonuc("Kamera: artı ve çerçeve", Isaretli(kare, k));
            b.Sonuc("Siyah-beyaz fark", M.MaskeResmi(m, kare.Genislik, kare.Yukseklik));
            if (k != null) b.Sonuc("Otomatik yakınlaştırma", Yakinlastir(kare, k));
            foreach (var c in cekimler) b.Sonuc("Çekim " + c.Zaman.ToString("0.0") + " sn", Isaretli(c.Kare, c.Kutu));
            b.Bilgi(k != null ? "Hareket var · merkez (" + k.Cx.ToString("0") + ", " + k.Cy.ToString("0") + ") · " + k.N + " piksel" : "Hareket yok");
            b.Bilgi(cekimler.Count + " foto-kapan çekimi (en fazla 2 saniyede bir, son 8).");
        }
    }

    /// <summary>
    /// W9 Ödev 11: camdaki yansımayı iki resmi çıkararak kaldırma.
    /// Cam bölgesinde: yansıma ≈ açık − kapalı (içerideki ışığın camda oluşturduğu ek parlaklık);
    /// temiz dış görüntü = açık − k·yansıma. Cam dışında ışık açık resim kullanılır.
    /// </summary>
    public sealed class Yansima : Odev
    {
        readonly IkiResim iki = new IkiResim();
        Kaydirici k;
        Rectangle cam = W9Sahneler.Cam; Point? bas;
        static Resim ornKapali, ornAcik;

        public override string VarsayilanOrnek { get { return "w9oda"; } }
        internal static Resim OrnekAcik() { if (ornAcik == null) W9Sahneler.Oda(out ornKapali, out ornAcik); return ornAcik; }

        public override void AyarlariKur(AyarPaneli p)
        {
            p.Not("Giriş resmi ışık AÇIK resimdir. Cam bölgesini giriş resmi üzerinde sürükleyerek seçin.");
            iki.AyarlariKur(p, "Işık kapalı resim");
            k = p.Kaydirici("Yansıma çıkarma katsayısı k", 0, 150, 100, 100);
            p.Dugme("Cam bölgesini sıfırla", () => cam = W9Sahneler.Cam);
        }

        public override bool GirisTiklandi(int x, int y, MouseButtons tus) { bas = new Point(x, y); return false; }
        public override bool GirisSurukle(int x, int y, MouseButtons tus)
        {
            if (bas.HasValue) cam = Rectangle.FromLTRB(Math.Min(bas.Value.X, x), Math.Min(bas.Value.Y, y), Math.Max(bas.Value.X, x), Math.Max(bas.Value.Y, y));
            return false;
        }
        public override bool GirisBirak(int x, int y, MouseButtons tus) { bas = null; return true; }

        public override void GirisUzerineCiz(Graphics g, ResimKutusu kutu)
        {
            PointF a = kutu.KutuNoktasi(cam.Left, cam.Top), c = kutu.KutuNoktasi(cam.Right, cam.Bottom);
            using (var kal = new Pen(Color.FromArgb(255, 214, 10), 2) { DashPattern = new[] { 3f, 2f } }) g.DrawRectangle(kal, a.X, a.Y, c.X - a.X, c.Y - a.Y);
        }

        public override void Calistir(Baglam b)
        {
            Resim acik, kapali;
            if (iki.Ornek) { acik = OrnekAcik(); kapali = ornKapali; }
            else { acik = b.Giris; kapali = iki.Ikinci(acik); if (kapali == null) { b.Bilgi("Işık kapalı resmi seçin."); return; } }
            int W = acik.Genislik, H = acik.Yukseklik;
            var yans = new Resim(W, H); var cikis = new Resim(W, H); double kk = k.Ondalik;
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int i = y * W + x; bool camda = cam.Contains(x, y); var rr = new double[3]; var oo = new double[3];
                    for (int c = 0; c < 3; c++)
                    {
                        int s = 16 - 8 * c, on = (acik.Piksel[i] >> s) & 255, off = (kapali.Piksel[i] >> s) & 255, r = Math.Max(0, on - off);
                        rr[c] = camda ? r : 0; oo[c] = camda ? on - kk * r : on;
                    }
                    yans.Piksel[i] = unchecked((int)0xFF000000) | (Resim.Sinirla(rr[0]) << 16) | (Resim.Sinirla(rr[1]) << 8) | Resim.Sinirla(rr[2]);
                    cikis.Piksel[i] = unchecked((int)0xFF000000) | (Resim.Sinirla(oo[0]) << 16) | (Resim.Sinirla(oo[1]) << 8) | Resim.Sinirla(oo[2]);
                }
            b.Sonuc("Sonuç: oda aydınlık, camda yansıma yok", cikis);
            b.Sonuc("Yansıma tahmini: açık − kapalı (cam içinde)", yans);
            b.Sonuc("Işık kapalı: dışarısı net, oda karanlık", kapali);
            b.Bilgi("Cam bölgesi: (" + cam.X + ", " + cam.Y + ") " + cam.Width + "×" + cam.Height + ", k = " + kk.ToString("0.00"));
        }
    }

    /// <summary>
    /// W9 Ödev 12: büyük nesne hareket algılama. Küçük hareketler (yaprak, sinek, gölge kırıntısı) iki aşamada
    /// elenir: 1) açma, ince/küçük parçaları siler; 2) bağlantılı bölgelerden alanı eşikten küçük olanlar atılır.
    /// </summary>
    public sealed class BuyukNesne : Odev
    {
        readonly CanliKaynak canli = new CanliKaynak(W9Sahneler.Hareket, "Sokak (üretilen)");
        Kaydirici t, acma, enKucuk;

        public override string VarsayilanOrnek { get { return "w9sokak"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            canli.AyarlariKur(p, this);
            t = p.Kaydirici("Fark eşiği", 5, 120, 30);
            acma = p.Kaydirici("Açma (küçük parça silme)", 0, 4, 1);
            enKucuk = p.Kaydirici("En küçük nesne alanı (piksel)", 0, 2000, 250);
        }

        public override void Kapat() { canli.Kapat(); }

        public override void Calistir(Baglam b)
        {
            var kare = b.Giris; int W = kare.Genislik, H = kare.Yukseklik;
            if (canli.Arka == null || canli.Arka.Genislik != W) { b.Sonuc("Kamera", kare); b.Bilgi("Önce boş sahneyi alın."); return; }
            var res = W9Yardim.Bloklar(kare, canli.Arka, t.Deger, acma.Deger, enKucuk.Deger);
            var ham = W9Yardim.Bloklar(kare, canli.Arka, t.Deger, 0, 1);
            b.Sonuc("Büyük nesneler (artı), elenen küçükler (ince çerçeve)", W9Yardim.Isaretle(kare, g =>
            {
                foreach (var x in res.Tumu.Where(x => x.Alan < enKucuk.Deger)) W9Yardim.Cerceve(g, x, Color.FromArgb(150, 255, 255, 255), 1);
                foreach (var x in res.Bloklar) { W9Yardim.Cerceve(g, x, Color.FromArgb(255, 214, 10)); A.Arti(g, (float)x.Cx, (float)x.Cy, 9, null, x.Alan.ToString()); }
            }));
            b.Sonuc("Fark maskesi: beyaz kalan, gri elenen", W9Yardim.MaskeGorunum(res, W, H));
            b.Bilgi("Ham farkta " + ham.Tumu.Count + " bölge · açmadan sonra " + res.Tumu.Count + " · büyük nesne " + res.Bloklar.Count);
        }
    }
}
