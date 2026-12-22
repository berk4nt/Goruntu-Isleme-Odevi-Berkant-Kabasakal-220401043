using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using GoruntuIsleme.Arayuz;
using GoruntuIsleme.Cekirdek;
using L = GoruntuIsleme.Cekirdek.Mantik;

namespace GoruntuIsleme.Odevler.W10
{
    /// <summary>W10 için kodla üretilen örnek resimler (yalnız girdi üretir; işlemler Cekirdek/Mantik.cs'te elle yapılır).</summary>
    public static class W10Sahneler
    {
        const int W = 320, H = 240;

        static Resim Gurultu(Resim r, double genlik, int tohum)
        {
            long s = tohum | 1;
            for (int i = 0; i < r.Piksel.Length; i++)
            {
                s = s * 16807 % 2147483647; double n = (s / 2147483647.0 * 2 - 1) * genlik; int p = r.Piksel[i];
                r.Piksel[i] = unchecked((int)0xFF000000) | (Resim.Sinirla(((p >> 16) & 255) + n) << 16) | (Resim.Sinirla(((p >> 8) & 255) + n) << 8) | Resim.Sinirla((p & 255) + n);
            }
            return r;
        }

        static Resim Ciz(int w, int h, Action<Graphics> ciz)
        {
            using (var b = new Bitmap(w, h))
            {
                using (var g = Graphics.FromImage(b)) { g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias; ciz(g); }
                return Resim.Bitmaptan(b);
            }
        }

        static SolidBrush F(int v) { return new SolidBrush(Color.FromArgb(v, v, v)); }

        /// <summary>Uygulama 1 (s.16): beyaz zemin, koyu nesneler. Kare yerinde durur, daire taşınır, üçgen yalnız ikinci resimde.</summary>
        public static void Tasima(out Resim a, out Resim b)
        {
            Func<bool, int, Resim> ciz = (ikinci, tohum) => Gurultu(Ciz(W, H, g =>
            {
                g.Clear(Color.FromArgb(230, 230, 230));
                using (var br = F(43)) g.FillRectangle(br, 40, 40, 70, 70);
                using (var br = F(58)) { float x = ikinci ? 240 : 170, y = ikinci ? 170 : 75; g.FillEllipse(br, x - 34, y - 34, 68, 68); }
                if (ikinci) using (var br = F(64)) g.FillPolygon(br, new[] { new PointF(60, 210), new PointF(110, 210), new PointF(85, 160) });
            }), 6, tohum);
            a = ciz(false, 11); b = ciz(true, 23);
        }

        /// <summary>s.20–22: gri zemin üzerinde biri açık biri koyu iki nesne; koyu nesne taşınır. Tek eşikle ikisi birden ayrılamaz.</summary>
        public static void IkiTon(out Resim a, out Resim b)
        {
            Func<bool, int, Resim> ciz = (ikinci, tohum) => Gurultu(Ciz(W, H, g =>
            {
                g.Clear(Color.FromArgb(128, 128, 128));
                using (var br = F(232)) g.FillEllipse(br, 40, 60, 100, 120);
                using (var br = F(30)) g.FillRectangle(br, ikinci ? 200 : 170, ikinci ? 140 : 40, 70, 60);
            }), 5, tohum);
            a = ciz(false, 5); b = ciz(true, 9);
        }

        // ── Ödev 1: optik form ──
        public const int Soru = 10, Sik = 5, FW = 300, FH = 330, X0 = 70, Y0 = 40, DX = 44, DY = 28, R = 9;
        public static PointF Balon(int q, int o) { return new PointF(X0 + o * DX, Y0 + q * DY); }

        /// <summary>Optik form resmi: isaretler = (soru, şık) listesi.</summary>
        public static Resim Form(IEnumerable<Tuple<int, int>> isaretler, int tohum)
        {
            var pembe = Color.FromArgb(194, 24, 91);
            return Gurultu(Ciz(FW, FH, g =>
            {
                g.Clear(Color.FromArgb(247, 243, 232));
                using (var f = new Font("Segoe UI", 13, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var br = new SolidBrush(pembe))
                using (var orta = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (var kal = new Pen(Color.FromArgb(229, 115, 153), 1.5f))
                {
                    for (int o = 0; o < Sik; o++) g.DrawString("ABCDE"[o].ToString(), f, br, X0 + o * DX, 20, orta);
                    for (int q = 0; q < Soru; q++)
                    {
                        g.DrawString((q + 1).ToString(), f, br, 30, Y0 + q * DY, orta);
                        for (int o = 0; o < Sik; o++) { var p = Balon(q, o); g.DrawEllipse(kal, p.X - R, p.Y - R, 2 * R, 2 * R); }
                    }
                }
                using (var br = F(26))
                    foreach (var m in isaretler) { var p = Balon(m.Item1, m.Item2); float r = R - 1.5f; g.FillEllipse(br, p.X + 0.5f - r, p.Y - r, 2 * r, 2 * r); }
            }), 6, tohum);
        }

        /// <summary>Renkli yıldız çıkartması ve ikili maskesi (maske: çıkartmanın olduğu yer 255).</summary>
        public static void Cikartma(int boyut, out Resim resim, out Resim maske)
        {
            var noktalar = Enumerable.Range(0, 10).Select(i =>
            {
                double a = -Math.PI / 2 + i * Math.PI / 5, r = i % 2 == 1 ? boyut * 0.22 : boyut * 0.48;
                return new PointF((float)(boyut / 2.0 + r * Math.Cos(a)), (float)(boyut / 2.0 + r * Math.Sin(a)));
            }).ToArray();
            resim = Ciz(boyut, boyut, g =>
            {
                g.Clear(Color.Black);
                using (var yol = new GraphicsPath())
                {
                    yol.AddPolygon(noktalar);
                    using (var br = new PathGradientBrush(yol) { CenterPoint = new PointF(boyut / 2f, boyut / 2f), CenterColor = Color.FromArgb(255, 245, 157) })
                    {
                        br.SurroundColors = new[] { Color.FromArgb(230, 81, 0) };
                        br.InterpolationColors = new ColorBlend { Colors = new[] { Color.FromArgb(230, 81, 0), Color.FromArgb(255, 179, 0), Color.FromArgb(255, 245, 157) }, Positions = new[] { 0f, 0.4f, 1f } };
                        g.FillPath(br, yol);
                    }
                }
                using (var br = new SolidBrush(Color.FromArgb(62, 39, 35))) { g.FillEllipse(br, boyut * 0.42f - 3, boyut * 0.47f - 3, 6, 6); g.FillEllipse(br, boyut * 0.58f - 3, boyut * 0.47f - 3, 6, 6); }
            });
            maske = Ciz(boyut, boyut, g => { g.Clear(Color.Black); g.FillPolygon(Brushes.White, noktalar); });
            // maske ikili olmalı (kenar yumuşatması ara değer üretir)
            for (int i = 0; i < maske.Piksel.Length; i++) maske.Piksel[i] = ((maske.Piksel[i] >> 16) & 255) >= 128 ? Color.White.ToArgb() : Color.Black.ToArgb();
        }
    }

    /// <summary>W10 Uygulama 1: iki resim arasında AND/OR/XOR/NAND/NOR/XNOR ve NOT; gri (bitsel) ya da eşiklenmiş ikili girdiyle.</summary>
    public sealed class IkiResimMantik : Odev
    {
        Secim kaynak, op, girdi; Kaydirici esik; Onay ters; Sayi na, nb; Label ad;
        Resim ikinci;

        public override string VarsayilanOrnek { get { return "kamera"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            kaynak = p.Secim("Resimler", "Taşınan nesne", "Açık + koyu nesne", "Giriş resmi (A) + ikinci resim (B)");
            p.Dugme("B resmini aç…", () =>
            {
                using (var d = new OpenFileDialog { Filter = "Resimler|*.bmp;*.png;*.jpg;*.jpeg;*.gif;*.tif;*.tiff" })
                    if (d.ShowDialog() == DialogResult.OK)
                        try { using (var b = new Bitmap(d.FileName)) ikinci = Resim.Bitmaptan(b); ad.Text = "B: " + Path.GetFileName(d.FileName); kaynak.Indeks = 2; }
                        catch (ArgumentException) { ad.Text = "Resim açılamadı."; }
            });
            ad = p.Not("B: seçilmedi (ızgara deseni kullanılır)");
            op = p.Secim("Operatör", L.OpAd.Concat(new[] { "NOT A" }).ToArray());
            girdi = p.Secim("Girdi", "Gri (8 bit, bitsel)", "Siyah-beyaz (eşik)");
            esik = p.Kaydirici("Eşik (siyah-beyazda)", 1, 254, 128);
            ters = p.Onay("İşlemden önce iki resmin tersini al (nesne = 1)");
            p.Baslik("Bitsel hesap makinesi");
            var s = p.SayiSatiri("A, B", 0, 255, 128, 127); na = s[0]; nb = s[1];
        }

        public override void Calistir(Baglam b)
        {
            Resim a, c;
            if (kaynak.Indeks == 0) W10Sahneler.Tasima(out a, out c);
            else if (kaynak.Indeks == 1) W10Sahneler.IkiTon(out a, out c);
            else { a = b.Giris; c = (ikinci ?? Ornekler.Al("izgara")).Boyutlandir(a.Genislik, a.Yukseklik); }
            Func<Resim, Resim> hazirla = rs => { var g = girdi.Indeks == 0 ? L.Gri(rs) : L.Ikilestir(rs, esik.Deger); return ters.Deger ? L.Not(g) : g; };
            Resim A = hazirla(a), B = hazirla(c);
            bool not = op.Indeks == 6; var o = not ? L.Not(A) : L.Resimler(A, B, (MantikOp)op.Indeks);
            string ad = not ? "NOT A" : "A " + L.OpAd[op.Indeks] + " B";
            b.Sonuc(ad, o);
            b.Sonuc(ters.Deger ? "A (ters)" : "A", A);
            b.Sonuc(ters.Deger ? "B (ters)" : "B", B);
            // doğruluk tablosu
            b.Bilgi("Doğruluk tablosu (tek bit):");
            if (not) { b.Bilgi("  A  NOT A"); b.Bilgi("  0    1"); b.Bilgi("  1    0"); }
            else
            {
                b.Bilgi("  A  B  " + L.OpAd[op.Indeks]);
                foreach (var x in new[] { new[] { 0, 0 }, new[] { 0, 1 }, new[] { 1, 0 }, new[] { 1, 1 } })
                    b.Bilgi("  " + x[0] + "  " + x[1] + "  " + (L.Bit((MantikOp)op.Indeks, x[0] * 255, x[1] * 255) != 0 ? 1 : 0));
            }
            int va = na.Tam, vb = nb.Tam, r = not ? ~va & 255 : L.Bit((MantikOp)op.Indeks, va, vb);
            b.Bilgi("");
            b.Bilgi("A       " + L.Ikili(va) + "  (" + va + ")");
            if (!not) b.Bilgi("B       " + L.Ikili(vb) + "  (" + vb + ")");
            b.Bilgi(ad.PadRight(8).Substring(0, 8) + L.Ikili(r) + "  (" + r + ")");
        }
    }

    /// <summary>
    /// W10 Ek ödev: maskeleme. Maske hedef bölgede 255 (11111111), dışında 0. Klasik: Q = P AND M.
    /// Ek ödev: dış kısım silinmek yerine bulanıklaştırılır (Q = M ? P : Bulanık(P)) ya da hedef bölge merkezine
    /// göre büyütülür (Q(x) = P(c + (x − c)/z)).
    /// </summary>
    public sealed class Maskeleme : Odev
    {
        Secim mod, sekil; Kaydirici r, bulanik, yumusak, zoom;
        PointF? merkez;
        Resim bulanikResim; int bulanikSigma = -1; Resim bulanikKaynak;

        public override string VarsayilanOrnek { get { return "yuz"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            mod = p.Secim("Mod", "AND (dışı siyah)", "Dışı bulanık", "Hedef büyütülmüş", "İkisi birlikte"); mod.Indeks = 3;
            sekil = p.Secim("Maske şekli", "Daire", "Kare");
            r = p.Kaydirici("Maske yarıçapı", 10, 300, 70);
            bulanik = p.Kaydirici("Bulanıklık (σ)", 1, 20, 6);
            yumusak = p.Kaydirici("Kenar yumuşatma", 0, 40, 6);
            zoom = p.Kaydirici("Büyütme", 4, 20, 8, 4);
            p.Not("Maskenin yerini değiştirmek için giriş resmine tıklayın ya da sürükleyin.");
        }

        public override void GirisDegisti(Resim giris) { merkez = null; }
        public override bool GirisTiklandi(int x, int y, MouseButtons t) { merkez = new PointF(x, y); return true; }
        public override bool GirisSurukle(int x, int y, MouseButtons t) { merkez = new PointF(x, y); return true; }

        PointF Merkez(Resim g) { return merkez ?? new PointF(g.Genislik / 2f, g.Yukseklik / 2f); }
        Resim sonGiris;

        public override void GirisUzerineCiz(Graphics g, ResimKutusu kutu)
        {
            if (sonGiris == null) return;
            var c = Merkez(sonGiris); float rr = r.Deger;
            PointF a = kutu.KutuNoktasi(c.X - rr, c.Y - rr), z = kutu.KutuNoktasi(c.X + rr, c.Y + rr);
            using (var k = new Pen(Color.FromArgb(255, 214, 10), 1.5f) { DashPattern = new[] { 4f, 3f } })
                if (sekil.Indeks == 0) g.DrawEllipse(k, a.X, a.Y, z.X - a.X, z.Y - a.Y); else g.DrawRectangle(k, a.X, a.Y, z.X - a.X, z.Y - a.Y);
        }

        public override void Calistir(Baglam b)
        {
            var img = b.Giris; sonGiris = img; int W = img.Genislik, H = img.Yukseklik;
            int md = mod.Indeks; bool bulanikMi = md == 1 || md == 3, zoomMu = md == 2 || md == 3;
            if (bulanikMi && (bulanikSigma != bulanik.Deger || bulanikKaynak != img))
            {
                bulanikSigma = bulanik.Deger; bulanikKaynak = img;
                bulanikResim = Filtre.GaussAyrik(img, 2 * (int)Math.Ceiling(bulanikSigma * 2.5) + 1, bulanikSigma);
            }
            var c = Merkez(img); double R = r.Deger, z = zoom.Ondalik, fe = yumusak.Deger;
            var maske = new Resim(W, H); var o = new Resim(W, H);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    double dx = x - c.X, dy = y - c.Y;
                    // bölge sınırına uzaklık (negatif: içeride)
                    double d = sekil.Indeks == 0 ? Math.Sqrt(dx * dx + dy * dy) - R : Math.Max(Math.Abs(dx), Math.Abs(dy)) - R;
                    bool ic = d <= 0; int i = y * W + x, mv = ic ? 255 : 0;
                    // yumuşak kenar ağırlığı: içeride 1, dışarıda 0 (bulanık modda)
                    double w = md == 0 || md == 2 || fe == 0 ? (ic ? 1 : 0) : Math.Min(1, Math.Max(0, 0.5 - d / fe));
                    maske.Piksel[i] = Color.FromArgb(mv, mv, mv).ToArgb();
                    int p = img.Piksel[i];
                    if (md == 0) { o.Piksel[i] = unchecked((int)0xFF000000) | (p & (mv | mv << 8 | mv << 16)); continue; }   // Q = P AND M
                    int si = i;
                    if (zoomMu && ic)
                    {
                        int sx = Math.Min(W - 1, Math.Max(0, (int)Math.Round(c.X + dx / z))), sy = Math.Min(H - 1, Math.Max(0, (int)Math.Round(c.Y + dy / z)));
                        si = sy * W + sx;
                    }
                    int on = img.Piksel[si], ar = bulanikMi ? bulanikResim.Piksel[i] : p;
                    Func<int, int> k = sh => Resim.Sinirla(((on >> sh) & 255) * w + ((ar >> sh) & 255) * (1 - w));
                    o.Piksel[i] = unchecked((int)0xFF000000) | (k(16) << 16) | (k(8) << 8) | k(0);
                }
            b.Sonuc("Sonuç", o);
            b.Sonuc("Maske (255 / 0)", maske);
            b.Bilgi("Merkez (" + c.X.ToString("0") + ", " + c.Y.ToString("0") + "), yarıçap " + R + (zoomMu ? ", büyütme " + z.ToString("0.00") + "×" : ""));
        }
    }

    /// <summary>
    /// W10 Ödev 1: mantıksal operatörlerin günlük hayatta kullanıldığı alanlar.
    /// Senaryo 1 – optik form okuma; Senaryo 2 – fotoğrafa çıkartma (sprite) ekleme.
    /// </summary>
    public sealed class GunlukHayat : Odev
    {
        static readonly int[] Anahtar = { 1, 3, 0, 4, 2, 2, 0, 3, 1, 4 };
        readonly List<Tuple<int, int>> isaret = new[] { new[] { 0, 1 }, new[] { 1, 3 }, new[] { 2, 2 }, new[] { 3, 4 }, new[] { 5, 2 }, new[] { 6, 0 }, new[] { 6, 2 }, new[] { 7, 1 }, new[] { 8, 1 }, new[] { 9, 4 } }.Select(x => Tuple.Create(x[0], x[1])).ToList();
        Secim senaryo; Kaydirici esik, boyut;
        PointF? konum;
        static Resim anahtarResmi;

        public override void AyarlariKur(AyarPaneli p)
        {
            senaryo = p.Secim("Senaryo", "Optik form okuma", "Fotoğrafa çıkartma ekleme");
            p.Baslik("Optik form");
            esik = p.Kaydirici("İşaret eşiği (koyu = işaret)", 20, 200, 90);
            p.Not("Çıkışlardaki öğrenci formunun şıklarına tıklayarak işaret ekleyip silebilirsiniz.");
            p.Baslik("Çıkartma");
            boyut = p.Kaydirici("Çıkartma boyutu", 30, 200, 90);
            p.Not("Çıkartmanın yerini seçmek için giriş resmine tıklayın ya da sürükleyin.");
        }

        public override void GirisDegisti(Resim giris) { konum = null; }
        public override bool GirisTiklandi(int x, int y, MouseButtons t) { if (senaryo.Indeks != 1) return false; konum = new PointF(x, y); return true; }
        public override bool GirisSurukle(int x, int y, MouseButtons t) { return GirisTiklandi(x, y, t); }

        public override bool CikisTiklandi(int sonuc, int x, int y, MouseButtons t)
        {
            if (senaryo.Indeks != 0 || sonuc != 0) return false;
            for (int q = 0; q < W10Sahneler.Soru; q++)
                for (int o = 0; o < W10Sahneler.Sik; o++)
                {
                    var c = W10Sahneler.Balon(q, o);
                    if ((x - c.X) * (x - c.X) + (y - c.Y) * (y - c.Y) > (W10Sahneler.R + 3) * (W10Sahneler.R + 3)) continue;
                    int i = isaret.FindIndex(m => m.Item1 == q && m.Item2 == o);
                    if (i >= 0) isaret.RemoveAt(i); else isaret.Add(Tuple.Create(q, o));
                    return true;
                }
            return false;
        }

        /// <summary>Bir şık dairesinin içindeki beyaz (1) piksel oranı.</summary>
        static double Doluluk(Resim r, int q, int o)
        {
            var c = W10Sahneler.Balon(q, o); int rr = W10Sahneler.R - 3, on = 0, n = 0;
            for (int y = (int)Math.Round(c.Y - rr); y <= c.Y + rr; y++)
                for (int x = (int)Math.Round(c.X - rr); x <= c.X + rr; x++)
                {
                    if ((x - c.X) * (x - c.X) + (y - c.Y) * (y - c.Y) > rr * rr) continue;
                    n++; if ((r.Piksel[y * r.Genislik + x] & 255) != 0) on++;
                }
            return on / (double)n;
        }

        public override void Calistir(Baglam b)
        {
            if (senaryo.Indeks == 0) Optik(b); else Cikartma(b);
        }

        /// <summary>
        /// İşaretler siyah olduğu için önce eşiklenip ters çevrilir (işaret = 1).
        /// Doğru = Anahtar AND Öğrenci, Yanlış işaret = Öğrenci AND NOT Anahtar, Boş = Anahtar AND NOT Öğrenci,
        /// Tüm farklar = Anahtar XOR Öğrenci.
        /// </summary>
        void Optik(Baglam b)
        {
            if (anahtarResmi == null) anahtarResmi = W10Sahneler.Form(Anahtar.Select((o, q) => Tuple.Create(q, o)), 3);
            var ogr = W10Sahneler.Form(isaret, 7);
            Resim K = L.Not(L.Ikilestir(anahtarResmi, esik.Deger)), S = L.Not(L.Ikilestir(ogr, esik.Deger));
            var and = L.Resimler(K, S, MantikOp.AND); var yanlis = L.Resimler(S, L.Not(K), MantikOp.AND);
            var bos = L.Resimler(K, L.Not(S), MantikOp.AND); var xor = L.Resimler(K, S, MantikOp.XOR);
            b.Sonuc("Öğrenci formu (tıklanabilir)", ogr);
            b.Sonuc("Cevap anahtarı", anahtarResmi);
            b.Sonuc("NOT eşik(anahtar)", K);
            b.Sonuc("NOT eşik(öğrenci)", S);
            b.Sonuc("Anahtar AND Öğrenci: doğrular", and);
            b.Sonuc("Öğrenci AND NOT Anahtar: yanlış işaretler", yanlis);
            b.Sonuc("Anahtar AND NOT Öğrenci: kaçırılanlar", bos);
            b.Sonuc("Anahtar XOR Öğrenci: tüm farklar", xor);
            int D = 0, Y = 0;
            b.Bilgi("Soru  Anahtar  İşaret   Sonuç");
            for (int q = 0; q < W10Sahneler.Soru; q++)
            {
                var isaretli = Enumerable.Range(0, W10Sahneler.Sik).Where(o => Doluluk(S, q, o) > 0.5).ToList();
                bool dogru = Doluluk(and, q, Anahtar[q]) > 0.5, hata = Enumerable.Range(0, W10Sahneler.Sik).Any(o => Doluluk(yanlis, q, o) > 0.5);
                string st = isaretli.Count == 0 ? "boş" : hata || !dogru ? "✗ yanlış" : "✓ doğru";
                if (st == "✓ doğru") D++; else if (st != "boş") Y++;
                b.Bilgi((q + 1).ToString().PadLeft(4) + "     " + "ABCDE"[Anahtar[q]] + "     " + (isaretli.Count > 0 ? string.Join(",", isaretli.Select(o => "ABCDE"[o])) : "–").PadRight(8) + " " + st);
            }
            b.Bilgi("Doğru " + D + " · Yanlış " + Y + " · Boş " + (W10Sahneler.Soru - D - Y) + " · Net " + (D - Y / 4.0).ToString("0.00"));
        }

        /// <summary>Arka plandaki yer önce maskenin tersiyle AND'lenip siyaha boşaltılır, sonra çıkartma OR ile yerleşir: Q = (P AND NOT M) OR (S AND M).</summary>
        void Cikartma(Baglam b)
        {
            var bg = b.Giris; int W = bg.Genislik, H = bg.Yukseklik, n = boyut.Deger;
            Resim st, sm; W10Sahneler.Cikartma(n, out st, out sm);
            var p = konum ?? new PointF(W / 2f, H / 2f); int x0 = (int)Math.Round(p.X - n / 2.0), y0 = (int)Math.Round(p.Y - n / 2.0);
            var M = new Resim(W, H); var S = new Resim(W, H);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    int X = x0 + x, Y = y0 + y;
                    if (X < 0 || Y < 0 || X >= W || Y >= H) continue;
                    M.Piksel[Y * W + X] = sm.Piksel[y * n + x]; S.Piksel[Y * W + X] = st.Piksel[y * n + x];
                }
            var delik = L.Resimler(bg, L.Not(M), MantikOp.AND); var sAnd = L.Resimler(S, M, MantikOp.AND);
            b.Sonuc("Sonuç: (P AND NOT M) OR (S AND M)", L.Resimler(delik, sAnd, MantikOp.OR));
            b.Sonuc("Karşılaştırma: yalnız P OR S (renkler karışır)", L.Resimler(bg, S, MantikOp.OR));
            b.Sonuc("Maske M", M);
            b.Sonuc("P AND NOT M (yer boşaltıldı)", delik);
            b.Sonuc("Çıkartma S", S);
            b.Sonuc("S AND M", sAnd);
        }
    }

    /// <summary>
    /// W10 Ödev 2: 0. ve 5. bit düzlemlerinden oluşan resimleri toplama ve çıkarma.
    /// "Bit değeri" gösteriminde düzlemler gerçek değerleriyle (bit 0 → 0/1, bit 5 → 0/32) işlenir;
    /// "Düzlem (0/255)" gösteriminde her düzlem siyah-beyaz resim gibi ele alınır.
    /// </summary>
    public sealed class BitDuzlemleri : Odev
    {
        Onay gri; Kaydirici i, j, olcek; Secim gosterim;

        public override void AyarlariKur(AyarPaneli p)
        {
            gri = p.Onay("Gri seviyeye çevir", true);
            i = p.Kaydirici("Birinci düzlem (i)", 0, 7, 0);
            j = p.Kaydirici("İkinci düzlem (j)", 0, 7, 5);
            gosterim = p.Secim("Düzlemlerin değeri", "Bit değeri (2^k)", "Düzlem (0/255)");
            olcek = p.Kaydirici("Gösterim ölçeği (bit değerinde)", 1, 255, 7);
        }

        /// <summary>İki resim arası piksel işlemi (her kanal), sonuç ölçeklenip 0–255'e kırpılır.</summary>
        static Resim Birlestir(Resim a, Resim b, Func<int, int, int> f, int k = 1)
        {
            var o = new Resim(a.Genislik, a.Yukseklik);
            for (int n = 0; n < a.Piksel.Length; n++)
            {
                int p = a.Piksel[n], q = b.Piksel[n];
                o.Piksel[n] = unchecked((int)0xFF000000) | (Resim.Sinirla(f((p >> 16) & 255, (q >> 16) & 255) * k) << 16) | (Resim.Sinirla(f((p >> 8) & 255, (q >> 8) & 255) * k) << 8) | Resim.Sinirla(f(p & 255, q & 255) * k);
            }
            return o;
        }

        public override void Calistir(Baglam b)
        {
            var src = gri.Deger ? L.Gri(b.Giris) : b.Giris;
            bool deger = gosterim.Indeks == 0; int s = deger ? olcek.Deger : 1, di = i.Deger, dj = j.Deger;
            Resim A = L.BitDuzlemi(src, di, !deger), B = L.BitDuzlemi(src, dj, !deger);
            b.Sonuc("Düzlem " + di + " + düzlem " + dj, Birlestir(A, B, (x, y) => x + y, s));
            b.Sonuc("Düzlem " + dj + " − düzlem " + di + " (negatif → 0)", Birlestir(B, A, (x, y) => Math.Max(0, x - y), s));
            b.Sonuc("Düzlem " + di + " − düzlem " + dj + " (negatif → 0)", Birlestir(A, B, (x, y) => Math.Max(0, x - y), s));
            b.Sonuc("|fark|", Birlestir(A, B, (x, y) => Math.Abs(x - y), s));
            b.Sonuc("Düzlem " + di + (s > 1 ? " (×" + s + ")" : ""), Birlestir(A, A, (x, y) => x, s));
            b.Sonuc("Düzlem " + dj + (s > 1 ? " (×" + s + ")" : ""), Birlestir(B, B, (x, y) => x, s));
            for (int k = 7; k >= 0; k--) b.Sonuc(k + ". bit düzlemi" + (k == 7 ? " (en anlamlı)" : k == 0 ? " (en az anlamlı)" : ""), L.BitDuzlemi(src, k));
            int vi = deger ? 1 << di : 255, vj = deger ? 1 << dj : 255;
            b.Bilgi("Piksel değerleri: düzlem " + di + " = 0 ya da " + vi + ", düzlem " + dj + " = 0 ya da " + vj + ".");
            b.Bilgi("Toplam: 0, " + Math.Min(vi, vj) + ", " + Math.Max(vi, vj) + " ya da " + (vi + vj) + (deger ? "" : " (255'te kırpılır, OR gibi davranır; |fark| XOR'a eşittir)."));
        }
    }

    /// <summary>
    /// W10 Ödev 3: slaytta yalnız 0. bit yansıtılmıştı (P AND 00000001). Tersi: 0. bit atılır, diğer 7 bit yansıtılır
    /// (P AND 11111110 = P AND 254). Her bit için "yalnız bu bit" ve "bu bit hariç" karşılaştırılır.
    /// </summary>
    public sealed class TersBitMaske : Odev
    {
        Onay gri; Onay[] bitler = new Onay[8]; Kaydirici kazanc; Secim hazir;
        static readonly int[] Hazir = { 1, 254, 240, 127 };

        public override void AyarlariKur(AyarPaneli p)
        {
            gri = p.Onay("Gri seviyeye çevir", true);
            hazir = p.Secim("Hazır maske", "Elle (aşağıdaki bitler)", "Yalnız 0. bit (1)", "0. bit hariç (254)", "Yüksek 4 bit (240)", "7. bit hariç (127)"); hazir.Indeks = 2;
            p.Baslik("Maskenin bitleri (elle)");
            for (int k = 7; k >= 0; k--) bitler[k] = p.Onay(k + ". bit (" + (1 << k) + ")", (254 & (1 << k)) != 0);
            kazanc = p.Kaydirici("Sonuç ölçeği", 1, 255, 1);
        }

        public override void Calistir(Baglam b)
        {
            var src = gri.Deger ? L.Gri(b.Giris) : b.Giris;
            int mask = hazir.Indeks > 0 ? Hazir[hazir.Indeks - 1] : Enumerable.Range(0, 8).Where(k => bitler[k].Deger).Sum(k => 1 << k), ters = ~mask & 255;
            var raw = L.Sabit(src, mask, MantikOp.AND);
            int invGain = Math.Max(1, 255 / Math.Max(1, ters));
            b.Sonuc("P AND " + mask + (kazanc.Deger > 1 ? " (×" + kazanc.Deger + ")" : ""), L.Sabit(src, mask, MantikOp.AND, kazanc.Deger));
            b.Sonuc("Atılan kısım: P AND " + ters + " (×" + invGain + ")", L.Sabit(src, ters, MantikOp.AND, invGain));
            b.Sonuc("Orijinal", src);
            double ort, ps; int mx; L.Karsilastir(src, raw, out ort, out mx, out ps);
            b.Bilgi("Maske  " + L.Ikili(mask) + " = " + mask);
            b.Bilgi("Tersi  " + L.Ikili(ters) + " = " + ters);
            b.Bilgi("Orijinale ortalama fark " + ort.ToString("0.00") + " · en büyük fark " + mx + " · PSNR " + (double.IsInfinity(ps) ? "∞ (aynı)" : ps.ToString("0.0") + " dB"));
            b.Bilgi("");
            b.Bilgi("Bit  Yalnız bu bit PSNR  Bu bit hariç PSNR  En büyük fark");
            for (int k = 0; k < 8; k++)
            {
                double o1, p1, o2, p2; int m1, m2;
                L.Karsilastir(src, L.Sabit(src, 1 << k, MantikOp.AND), out o1, out m1, out p1);
                L.Karsilastir(src, L.Sabit(src, 255 ^ (1 << k), MantikOp.AND), out o2, out m2, out p2);
                b.Bilgi(k.ToString().PadLeft(3) + (p1.ToString("0.0") + " dB").PadLeft(20) + (double.IsInfinity(p2) ? "∞" : p2.ToString("0.0") + " dB").PadLeft(19) + m2.ToString().PadLeft(15));
            }
        }
    }

    /// <summary>W10 Ödev 4: sola ve sağa bit kaydırma; aritmetik karşılığı sola n → ×2^n, sağa n → ⌊P / 2^n⌋.</summary>
    public sealed class BitKaydirma : Odev
    {
        Onay gri; Secim yon, tasma; Kaydirici n;

        public override void AyarlariKur(AyarPaneli p)
        {
            gri = p.Onay("Gri seviyeye çevir", true);
            yon = p.Secim("Yön", "← Sola (<<)", "Sağa (>>) →");
            n = p.Kaydirici("Kaydırma miktarı (bit)", 0, 7, 1);
            tasma = p.Secim("Dışarı taşan bitler", L.TasmaAd);
        }

        static Resim Aritmetik(Resim r, int s)
        {
            var o = new Resim(r.Genislik, r.Yukseklik);
            Func<int, int> f = v => s >= 0 ? Math.Min(255, v << s) : v >> -s;
            for (int i = 0; i < r.Piksel.Length; i++) { int p = r.Piksel[i]; o.Piksel[i] = unchecked((int)0xFF000000) | (f((p >> 16) & 255) << 16) | (f((p >> 8) & 255) << 8) | f(p & 255); }
            return o;
        }

        public override void Calistir(Baglam b)
        {
            var src = gri.Deger ? L.Gri(b.Giris) : b.Giris;
            int s = yon.Indeks == 0 ? n.Deger : -n.Deger; var t = (Tasma)tasma.Indeks;
            var o = L.Kaydir(src, s, t); var ar = Aritmetik(src, s);
            string opAd = s >= 0 ? "P << " + n.Deger : "P >> " + n.Deger, arAd = s >= 0 ? "min(255, P × " + (1 << n.Deger) + ")" : "⌊P / " + (1 << n.Deger) + "⌋";
            int ayni = 0; for (int i = 0; i < o.Piksel.Length; i++) if (o.Piksel[i] == ar.Piksel[i]) ayni++;
            b.Sonuc("Kaydırılmış: " + opAd, o);
            b.Sonuc("Aritmetik: " + arAd, ar);
            b.Sonuc("Orijinal", src);
            b.Sonuc("Orijinal histogram", Grafik.Histogram(Histogram.Hesapla(src), Color.FromArgb(73, 80, 87)));
            b.Sonuc("Kaydırılmış histogram", Grafik.Histogram(Histogram.Hesapla(o), Color.FromArgb(201, 184, 230)));
            b.Bilgi(opAd + " ile " + arAd + " aynı olan piksel: %" + (ayni * 100.0 / o.Piksel.Length).ToString("0.0"));
            b.Bilgi("");
            b.Bilgi("  P   İkili      " + opAd.PadRight(9) + " Sonuç");
            foreach (int v in new[] { 45, 100, 129, 200 })
            {
                int r = L.Kaydir(v, s, t);
                b.Bilgi(v.ToString().PadLeft(3) + "   " + L.Ikili(v) + "   " + L.Ikili(r) + "  " + r);
            }
        }
    }
}
