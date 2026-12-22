using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GoruntuIsleme.Arayuz;
using GoruntuIsleme.Cekirdek;
using D = GoruntuIsleme.Cekirdek.Dogrusal;
using P = GoruntuIsleme.Cekirdek.Perspektif;

namespace GoruntuIsleme.Odevler.W4
{
    static class W4Yardim
    {
        public static string S(double v)
        {
            if (Math.Abs(v) < 5e-10) v = 0;
            return (Math.Abs(v) >= 0.01 || v == 0 ? v.ToString("0.0000") : v.ToString("0.000E+0")).PadLeft(11);
        }

        public static string[] Matris3(string baslik, double[] m)
        {
            return new[] { baslik, "[" + S(m[0]) + S(m[1]) + S(m[2]) + " ]", "[" + S(m[3]) + S(m[4]) + S(m[5]) + " ]", "[" + S(m[6]) + S(m[7]) + S(m[8]) + " ]" };
        }
    }

    /// <summary>W4 Araştırma 1: homojen koordinatlar neden gerekli?</summary>
    public sealed class HomojenKoordinat : Odev
    {
        Kaydirici tx, ty, aci, olcek, persp, h;

        public override void AyarlariKur(AyarPaneli p)
        {
            tx = p.Kaydirici("Taşıma Tx", -200, 200, 60);
            ty = p.Kaydirici("Taşıma Ty", -200, 200, -30);
            aci = p.Kaydirici("Döndürme θ (merkez etrafında, derece)", -180, 180, 20);
            olcek = p.Kaydirici("Ölçek s", 20, 200, 80, 100);
            persp = p.Kaydirici("Perspektif a20 (×10⁻⁴)", -20, 20, 0);
            p.Baslik("Bir nokta, sonsuz homojen gösterim");
            h = p.Kaydirici("h", 1, 6, 2);
        }

        public override void Calistir(Baglam b)
        {
            var src = Odevler.W3.W3Yardim.Sigdir(b.Giris, 480);
            double cx = src.Genislik / 2.0, cy = src.Yukseklik / 2.0, th = aci.Deger * Math.PI / 180, c = Math.Cos(th), si = Math.Sin(th), s = olcek.Ondalik;
            var T1 = new double[] { 1, 0, -cx, 0, 1, -cy, 0, 0, 1 };
            var S = new double[] { s, 0, 0, 0, s, 0, 0, 0, 1 };
            var R = new double[] { c, -si, 0, si, c, 0, 0, 0, 1 };
            var T2 = new double[] { 1, 0, cx + tx.Deger, 0, 1, cy + ty.Deger, 0, 0, 1 };
            var Pm = new double[] { 1, 0, 0, 0, 1, 0, persp.Deger / 10000.0, 0, 1 };
            var M = D.Carp3(Pm, D.Carp3(T2, D.Carp3(R, D.Carp3(S, T1))));
            var Mi = D.Ters3(M);
            var cikis = P.Ters(src, M, src.Genislik, src.Yukseklik);
            var geri = P.Ters(cikis, Mi, src.Genislik, src.Yukseklik);
            var koyu = Color.FromArgb(40, 40, 40);
            b.Sonuc("M ile dönüştürülmüş", Geometri.Duzlestir(cikis, koyu));
            b.Sonuc("M⁻¹ ile geri alınmış (tuval dışına taşanlar kayıp)", Geometri.Duzlestir(geri, koyu));

            int hh = h.Deger;
            b.Bilgi("1) Kartezyen A(2, 3) ≡ homojen A(2·" + hh + ", 3·" + hh + ", " + hh + ") = A(" + 2 * hh + ", " + 3 * hh + ", " + hh + ") → (" + 2 * hh + "/" + hh + ", " + 3 * hh + "/" + hh + ") = (2, 3)");
            b.Bilgi("");
            b.Bilgi("2) Dönüşüm zinciri: M = Perspektif · T(c + t) · R(θ) · S(s) · T(−c)");
            foreach (var blok in new[] { W4Yardim.Matris3("Perspektif", Pm), W4Yardim.Matris3("T(c + t)", T2), W4Yardim.Matris3("R(θ)", R), W4Yardim.Matris3("S(s)", S), W4Yardim.Matris3("T(−c)", T1), W4Yardim.Matris3("= Tek matris M", M), W4Yardim.Matris3("M⁻¹ (geri dönüşüm)", Mi) })
                foreach (var satir in blok) b.Bilgi(satir);
            // 2×2 ile aynı zincir: x' = (R·S)·(x − c) + c + t  ⇒ matris ve AYRI bir vektör tutmak gerekir
            double[] RS = { c * s, -si * s, si * s, c * s };
            double vx = cx + tx.Deger - (RS[0] * cx + RS[1] * cy), vy = cy + ty.Deger - (RS[2] * cx + RS[3] * cy);
            b.Bilgi("");
            b.Bilgi("2×2 ile aynı zincir: x′ = [R·S]·x + v,  [R·S] = [" + RS[0].ToString("0.000") + ", " + RS[1].ToString("0.000") + "; " + RS[2].ToString("0.000") + ", " + RS[3].ToString("0.000") + "],  v = (" + vx.ToString("0.0") + ", " + vy.ToString("0.0") + ")");
            b.Bilgi("Matris ve vektör ayrı tutulmalı; zincire her adımda vektör yeniden hesaplanır. Perspektif (a20 ≠ 0) bu biçimde hiç yazılamaz.");
        }
    }

    /// <summary>W4 Ödev 1: 8 noktayı mouse ile seçerek perspektif düzeltme ve alias düzeltme.</summary>
    public sealed class PerspektifDuzeltme : Odev
    {
        static readonly string[] KaynakAd = { "1", "2", "3", "4" }, HedefAd = { "a", "b", "c", "d" };
        static readonly string[] Sira = { "sol üst", "sağ üst", "sol alt", "sağ alt" };
        readonly List<PointF> noktalar = new List<PointF>();
        int surukle = -1, W = 1, H = 1;
        Secim cozucu;
        Kaydirici gecis;

        public override string VarsayilanOrnek { get { return "tabela"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            p.Not("Giriş resminde önce 1–4 (kaynak), sonra a–d (hedef) noktalarını tıklayın. Sıra: sol üst, sağ üst, sol alt, sağ alt. Noktalar sürüklenebilir; sağ tık son noktayı siler.");
            p.Dugme("Örnek: satranç tahtasının köşeleri (1–4)", () => { if (W == 800 && H == 600) { noktalar.Clear(); noktalar.AddRange(Ornekler.TabelaKoseleri()); } });
            p.Dugmeler(Tuple.Create<string, Action>("a–d: tüm resim", () => Hedef(Dikdortgen(0, 0, W - 1, H - 1))),
                       Tuple.Create<string, Action>("a–d: oranlı", () => { if (noktalar.Count >= 4) Hedef(Oranli()); }));
            p.Dugme("Noktaları temizle", () => noktalar.Clear());
            cozucu = p.Secim("8×8 sistemin çözümü", "Slayt (Gauss–Jordan)", "Gauss–Jordan + pivot", "LU ayrıştırma");
            gecis = p.Kaydirici("3×3 ortalama geçiş sayısı", 1, 6, 1);
        }

        public override void GirisDegisti(Resim giris) { noktalar.Clear(); W = giris.Genislik; H = giris.Yukseklik; }

        void Hedef(PointF[] t)
        {
            if (noktalar.Count < 4) return;
            noktalar.RemoveRange(4, noktalar.Count - 4);
            noktalar.AddRange(t);
        }

        static PointF[] Dikdortgen(float x0, float y0, float x1, float y1) { return new[] { new PointF(x0, y0), new PointF(x1, y0), new PointF(x0, y1), new PointF(x1, y1) }; }

        /// <summary>Kaynak dörtgenin ortalama kenar uzunluklarına göre en-boy oranı korunan, resmin ortasında hedef dikdörtgen.</summary>
        PointF[] Oranli()
        {
            Func<PointF, PointF, double> d = (a, c) => Math.Sqrt((a.X - c.X) * (a.X - c.X) + (a.Y - c.Y) * (a.Y - c.Y));
            double w = (d(noktalar[0], noktalar[1]) + d(noktalar[2], noktalar[3])) / 2, h = (d(noktalar[0], noktalar[2]) + d(noktalar[1], noktalar[3])) / 2;
            double s = Math.Min(W * 0.9 / w, H * 0.9 / h);
            int rw = (int)Math.Round(w * s), rh = (int)Math.Round(h * s), x0 = (W - rw) / 2, y0 = (H - rh) / 2;
            return Dikdortgen(x0, y0, x0 + rw, y0 + rh);
        }

        public override bool GirisTiklandi(int x, int y, MouseButtons tus)
        {
            if (tus == MouseButtons.Right) { if (noktalar.Count > 0) noktalar.RemoveAt(noktalar.Count - 1); return true; }
            float tol = Math.Max(8, W / 60f);
            surukle = noktalar.FindIndex(q => Math.Abs(q.X - x) <= tol && Math.Abs(q.Y - y) <= tol);
            if (surukle >= 0) return false;
            if (noktalar.Count < 8) { noktalar.Add(new PointF(x, y)); return true; }
            return false;
        }

        public override bool GirisSurukle(int x, int y, MouseButtons tus)
        {
            if (surukle < 0) return false;
            noktalar[surukle] = new PointF(x, y);
            return noktalar.Count == 8;
        }

        public override bool GirisBirak(int x, int y, MouseButtons tus) { bool v = surukle >= 0; surukle = -1; return v; }

        static PointF[] Dortgen(IList<PointF> p) { return new[] { 0, 1, 3, 2 }.Where(i => i < p.Count).Select(i => p[i]).ToArray(); }

        public override void GirisUzerineCiz(Graphics g, ResimKutusu k)
        {
            var kn = noktalar.Select(q => k.KutuNoktasi(q.X, q.Y)).ToList();
            var s4 = kn.Take(4).ToList(); var d4 = kn.Skip(4).ToList();
            foreach (var grup in new[] { s4, d4 })
            {
                var dd = Dortgen(grup);
                if (dd.Length < 2) continue;
                using (var k1 = new Pen(Color.Black, 2)) using (var k2 = new Pen(Color.White, 2) { DashPattern = new[] { 4f, 3f } })
                {
                    if (grup.Count == 4) { g.DrawPolygon(k1, dd); g.DrawPolygon(k2, dd); }
                    else { g.DrawLines(k1, dd); g.DrawLines(k2, dd); }
                }
            }
            for (int i = 0; i < kn.Count; i++)
                Geometri.Kare(g, 420, kn[i].X, kn[i].Y, i < 4 ? Grafik.Kirmizi : Grafik.Yesil, i < 4 ? KaynakAd[i] : HedefAd[i - 4]);
        }

        public override void Calistir(Baglam b)
        {
            W = b.Giris.Genislik; H = b.Giris.Yukseklik;
            for (int i = 0; i < noktalar.Count; i++) b.Bilgi((i < 4 ? KaynakAd[i] : HedefAd[i - 4]) + ": (" + Math.Round(noktalar[i].X) + ", " + Math.Round(noktalar[i].Y) + ")");
            if (noktalar.Count < 8)
            {
                b.Bilgi("Sıradaki: " + (noktalar.Count < 4 ? KaynakAd[noktalar.Count] + ". kaynak noktası" : HedefAd[noktalar.Count - 4] + " hedef noktası") + " (" + Sira[noktalar.Count % 4] + ")");
                return;
            }
            var s4 = noktalar.Take(4).ToList(); var d4 = noktalar.Skip(4).ToList();
            P.Sonuc h;
            try { h = P.Homografi(s4, d4, (P.Cozucu)cozucu.Indeks); }
            catch (Exception e) { b.Bilgi("Hata: " + e.Message + ". Noktaların üçü aynı doğru üzerinde olmamalı."); return; }
            var ileri = P.Ileri(b.Giris, h.H, W, H);
            var maske = P.BoslukMaskesi(ileri, W, H, h.H);
            int bosluk = maske.Count(v => v), dolan, kalan;
            var duz = P.Doldur3x3(ileri, maske, gecis.Deger, out dolan, out kalan);
            b.Sonuc("1) Slayttaki yöntem (ileri eşleme, boşluklar siyah)", Geometri.Duzlestir(ileri));
            b.Sonuc("2) 3×3 komşu ortalamasıyla alias düzeltme (" + gecis.Deger + " geçiş)", Geometri.Duzlestir(duz));
            b.Sonuc("3) Daha iyi yöntem: ters eşleme + çift doğrusal interpolasyon", Geometri.Duzlestir(P.Ters(b.Giris, h.H, W, H)));
            b.Bilgi("");
            foreach (var s in W4Yardim.Matris3("Dönüşüm matrisi [A] (a22 = 1)", h.H)) b.Bilgi(s);
            b.Bilgi("Kontrol: 1–4 noktaları dönüşünce a–d'ye ortalama " + P.Hata(h.H, s4, d4).ToString("0.00E+0") + " piksel uzaklıkta");
            if (cozucu.Indeks == 0) b.Bilgi("Sıfır köşegen (0,0001 ile değiştirildi): " + h.SifirSayisi + " kez");
            b.Bilgi("Alias boşluğu: " + bosluk + " piksel → düzeltme sonrası kalan: " + kalan);
            b.Bilgi("");
            b.Bilgi("8×8 [B] matrisi | [C]");
            for (int i = 0; i < 8; i++)
            {
                var sb = new System.Text.StringBuilder();
                for (int j = 0; j < 8; j++) sb.Append(Math.Round(h.B[i, j], 2).ToString().PadLeft(11));
                b.Bilgi(sb + " | " + h.C[i]);
            }
        }
    }

    /// <summary>W4 Araştırma 2: Gauss–Jordan adım adım; 8×8 sistemde slayt algoritması, pivotlu GJ ve LU karşılaştırması.</summary>
    public sealed class GaussJordan : Odev
    {
        Secim mod, set;
        Sayi[][] A;
        Sayi[] C;
        static readonly int[,] SlaytA = { { 1, 2, 2 }, { 3, 2, -1 }, { 2, -1, 1 } };
        static readonly int[] SlaytC = { 11, 4, 3 };
        static readonly string[] SetAd = { "Slayttaki plaka (s.29)", "1. nokta x = 0", "Kaynak = resim köşeleri" };
        static readonly int[][][] Setler =
        {
            new[] { new[] { 47, 155 }, new[] { 806, 101 }, new[] { 46, 291 }, new[] { 726, 417 } },
            new[] { new[] { 0, 155 }, new[] { 806, 101 }, new[] { 46, 291 }, new[] { 726, 417 } },
            new[] { new[] { 0, 0 }, new[] { 799, 0 }, new[] { 0, 599 }, new[] { 799, 599 } },
        };

        public override bool GirisGerekli { get { return false; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            mod = p.Secim("Gösterim", "Denklem çözümü (3×3)", "Ters matris (3×3)", "8×8 perspektif sistemi");
            A = new Sayi[3][];
            p.Baslik("[A] katsayıları ve [C]");
            for (int i = 0; i < 3; i++)
            {
                var satir = p.SayiSatiri("", -99, 99, SlaytA[i, 0], SlaytA[i, 1], SlaytA[i, 2], SlaytC[i]);
                A[i] = satir.Take(3).ToArray();
                if (C == null) C = new Sayi[3];
                C[i] = satir[3];
            }
            p.Not("Her satırın son kutusu [C] değeridir (yalnız denklem çözümünde kullanılır).");
            p.Dugme("Slayttaki örnek", () => { for (int i = 0; i < 3; i++) { for (int j = 0; j < 3; j++) A[i][j].Deger = SlaytA[i, j]; C[i].Deger = SlaytC[i]; } });
            set = p.Secim("8×8: nokta seti", SetAd);
        }

        public override void Calistir(Baglam b)
        {
            if (mod.Indeks < 2) { Adimlar(b); return; }
            var src = Setler[set.Indeks].Select(q => new PointF(q[0], q[1])).ToList();
            var dst = new[] { new PointF(0, 0), new PointF(800, 0), new PointF(0, 600), new PointF(800, 600) };
            double[,] B; double[] c;
            P.Sistem(src, dst, out B, out c);
            int z, sw; int[] perm;
            var ts = D.GaussJordanSlayt(B, out z); var tp = D.GaussJordanPivot(B, out sw); var lu = D.LU(B, out perm);
            var adlar = new[] { "Slayttaki GJ (pivotsuz, 0 → 0,0001)", "Kısmi pivotlu GJ", "LU (PA = LU) + yerine koyma" };
            var notlar = new[] { z + " kez sıfır köşegen", sw + " satır değişimi", "ters alınmaz" };
            var hata = new[] { D.TersHatasi(B, ts), D.TersHatasi(B, tp), double.NaN };
            var a = new[] { D.VektorCarp(ts, c), D.VektorCarp(tp, c), D.LUCoz(lu, perm, c) };
            Func<Action, double> sure = f => { var sa = Stopwatch.StartNew(); for (int i = 0; i < 2000; i++) f(); return sa.Elapsed.TotalMilliseconds * 1000 / 2000; };
            int zz, ss; int[] pp;
            var t = new[] { sure(() => D.GaussJordanSlayt(B, out zz)), sure(() => D.GaussJordanPivot(B, out ss)), sure(() => D.LUCoz(D.LU(B, out pp), pp, c)) };
            var satirlar = new List<string>(); var renk = new List<Color>();
            satirlar.Add("Yöntem                                 Not                    max|B·B⁻¹−I|   Katsayı farkı   Süre/çözüm");
            renk.Add(Color.FromArgb(91, 63, 140));
            for (int k = 0; k < 3; k++)
            {
                double fark = a[k].Select((v, i) => Math.Abs(v - a[1][i])).Max();
                satirlar.Add(adlar[k].PadRight(39) + notlar[k].PadRight(23) + (double.IsNaN(hata[k]) ? "—" : hata[k].ToString("0.00E+0")).PadLeft(12) + fark.ToString("0.00E+0").PadLeft(16) + (t[k].ToString("0.0") + " µs").PadLeft(13));
                renk.Add(fark > 1e-3 ? Color.FromArgb(180, 67, 47) : Color.Empty);
            }
            satirlar.Add(""); renk.Add(Color.Empty);
            satirlar.Add("Katsayılar       " + string.Join("", new[] { "a00", "a01", "a02", "a10", "a11", "a12", "a20", "a21" }.Select(s => s.PadLeft(13))));
            renk.Add(Color.FromArgb(91, 63, 140));
            for (int k = 0; k < 3; k++) { satirlar.Add(adlar[k].Split(' ')[0].PadRight(17) + string.Join("", a[k].Select(v => v.ToString("G6").PadLeft(13)))); renk.Add(Color.Empty); }
            satirlar.Add(""); renk.Add(Color.Empty);
            satirlar.Add("[B] matrisi | [C]   (" + SetAd[set.Indeks] + " → 800×600)"); renk.Add(Color.FromArgb(91, 63, 140));
            for (int i = 0; i < 8; i++)
            {
                var sb = new System.Text.StringBuilder();
                for (int j = 0; j < 8; j++) sb.Append(B[i, j].ToString().PadLeft(9));
                satirlar.Add(sb + "  | " + c[i]); renk.Add(Color.Empty);
            }
            b.Sonuc("8×8 sistemin üç yöntemle çözümü", Grafik.MetinResmi(satirlar, renk, null, 13));
            b.Bilgi("Kırmızı satır: pivotlu GJ'den 10⁻³'ten fazla sapan katsayılar.");
        }

        void Adimlar(Baglam b)
        {
            bool denklem = mod.Indeks == 0;
            var Am = new int[3, 3];
            for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) Am[i, j] = A[i][j].Tam;
            var sol = new int[3, denklem ? 1 : 3];
            for (int i = 0; i < 3; i++) if (denklem) sol[i, 0] = C[i].Tam; else sol[i, i] = 1;
            List<D.GJAdim> adimlar;
            try { adimlar = D.GaussJordanAdimlari(Am, sol); }
            catch (Exception e) { b.Bilgi(e.Message); return; }
            var satirlar = new List<string>(); var renk = new List<Color>(); var zemin = new List<Color>();
            Action<string, Color, Color> ekle = (s, r, z) => { satirlar.Add(s); renk.Add(r); zemin.Add(z); };
            var mavi = Color.FromArgb(47, 111, 222); var mor = Color.FromArgb(91, 63, 140); var sari = Color.FromArgb(255, 243, 191);
            ekle("Başlangıç: solda " + (denklem ? "[C]" : "[I]") + ", sağda [A]", Color.Empty, Color.Empty);
            for (int i = 0; i < 3; i++)
            {
                string l = string.Join("", Enumerable.Range(0, sol.GetLength(1)).Select(j => sol[i, j].ToString().PadLeft(7)));
                string r = string.Join("", Enumerable.Range(0, 3).Select(j => Am[i, j].ToString().PadLeft(7)));
                ekle(l + "  |" + r, Color.Empty, Color.Empty);
            }
            for (int k = 0; k < adimlar.Count; k++)
            {
                var s = adimlar[k];
                ekle("", Color.Empty, Color.Empty);
                ekle((k + 1) + ") " + s.Islem + (s.Jordan ? "   [Jordan]" : "   [Gauss]"), s.Jordan ? mor : mavi, Color.Empty);
                for (int i = 0; i < 3; i++)
                    ekle(string.Join("", s.Sol[i].Select(v => v.ToString().PadLeft(7))) + "  |" + string.Join("", s.Sag[i].Select(v => v.ToString().PadLeft(7))), Color.Empty, i == s.Satir ? sari : Color.Empty);
            }
            ekle("", Color.Empty, Color.Empty);
            var son = adimlar.Count > 0 ? adimlar[adimlar.Count - 1].Sol : null;
            ekle("Sonuç: " + (denklem ? (son == null ? "" : "x = " + son[0][0] + ",  y = " + son[1][0] + ",  z = " + son[2][0]) : "sol taraftaki matris A⁻¹ oldu."), Color.FromArgb(61, 115, 80), Color.Empty);
            // Uzun adım listesi iki sütuna bölünür (her adım 4 satırlık bloktur; blok ortadan bölünmez)
            int yari = satirlar.Count / 2;
            while (yari < satirlar.Count && satirlar[yari] != "") yari++;
            Bitmap resim;
            if (satirlar.Count > 30 && yari < satirlar.Count - 1)
            {
                using (var sol1 = Grafik.MetinResmi(satirlar.Take(yari).ToList(), renk.Take(yari).ToList(), zemin.Take(yari).ToList()))
                using (var sag1 = Grafik.MetinResmi(satirlar.Skip(yari + 1).ToList(), renk.Skip(yari + 1).ToList(), zemin.Skip(yari + 1).ToList()))
                {
                    resim = new Bitmap(sol1.Width + sag1.Width + 10, Math.Max(sol1.Height, sag1.Height));
                    using (var g = Graphics.FromImage(resim))
                    {
                        g.Clear(Color.White);
                        g.DrawImage(sol1, 0, 0, sol1.Width, sol1.Height);
                        using (var k = new Pen(Color.FromArgb(217, 211, 198))) g.DrawLine(k, sol1.Width + 4, 8, sol1.Width + 4, resim.Height - 8);
                        g.DrawImage(sag1, sol1.Width + 10, 0, sag1.Width, sag1.Height);
                    }
                }
            }
            else resim = Grafik.MetinResmi(satirlar, renk, zemin);
            b.Sonuc(denklem ? "Gauss–Jordan ile denklem çözümü" : "Gauss–Jordan ile ters matris", resim);
            b.Bilgi("Mavi başlıklar Gauss eliminasyonu (köşegenin altı), mor başlıklar Jordan (köşegenin üstü). Değişen satır sarı zeminli.");
            b.Bilgi(adimlar.Count + " satır işlemi.");
        }
    }
}
