using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using GoruntuIsleme.Arayuz;
using GoruntuIsleme.Cekirdek;
using GoruntuIsleme.Odevler.W5;
using F = GoruntuIsleme.Cekirdek.Filtre;
using K = GoruntuIsleme.Cekirdek.Kenar;
using N = GoruntuIsleme.Cekirdek.Netlestirme;
using Sigdir = GoruntuIsleme.Odevler.W3.W3Yardim;

namespace GoruntuIsleme.Odevler.W7
{
    static class W7Yardim
    {
        public static readonly int[] SekizYon = { 0, 45, 90, 135, 180, 225, 270, 315 };
        public static int[] OnDerece() { return Enumerable.Range(0, 36).Select(i => i * 10).ToArray(); }

        /// <summary>Çift kesinlikli 3×3 tamsayı matrisi FiltreCekirdegi'ne çevirir (tablo çizimi için).</summary>
        public static FiltreCekirdegi Cekirdek(int[] k) { return new FiltreCekirdegi(3, k.Select(v => (double)v).ToArray()); }
    }

    /// <summary>W7 Ödev 1: 5 kenar algoritması × 5 farklı tarzda resim.</summary>
    public sealed class KenarKarsilastirma : Odev
    {
        static readonly string[] Algolar = { "Sobel", "Prewitt", "Canny", "Bulanıklık farkı", "Aşındırma" };
        static readonly string[] Sabit = { "manzara", "yuz", "sekiller", "celik" };
        static readonly string[] SabitAd = { "Manzara", "Yüz", "Şekiller / yazı", "Çelik yapı" };
        Onay ikili;
        Kaydirici tGrad, tBul, tAsin, sigma, alt, ust;

        public override string VarsayilanOrnek { get { return "tabela"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            p.Not("Dört sabit örnek resim + 5. satırda giriş resmi (Resim Aç ile kendi resminizi seçebilirsiniz).");
            ikili = p.Onay("Eşikle (siyah/beyaz)", true);
            tGrad = p.Kaydirici("Sobel / Prewitt eşiği", 10, 400, 100);
            tBul = p.Kaydirici("Bulanıklık farkı eşiği", 1, 60, 12);
            tAsin = p.Kaydirici("Aşındırma eşiği", 1, 120, 30);
            p.Baslik("Canny");
            sigma = p.Kaydirici("Gauss σ", 5, 40, 14, 10);
            alt = p.Kaydirici("Alt eşik (T2)", 1, 200, 30);
            ust = p.Kaydirici("Üst eşik (T1)", 1, 400, 90);
        }

        Resim[] Uygula(Resim r)
        {
            var g = K.Gri(r); int W = g.Genislik, H = g.Yukseklik;
            Func<GriResim, double, double, Resim> goster = (m, t, kazanc) => ikili.Deger ? K.Esikle(m, t) : K.Resme(m, kazanc);
            float[] sx, sy, px, py;
            K.Gradyan(g, GradyanOp.Sobel, out sx, out sy); K.Gradyan(g, GradyanOp.Prewitt, out px, out py);
            GriResim nms, mag;
            double a = Math.Min(alt.Deger, ust.Deger), u = Math.Max(alt.Deger, ust.Deger);
            return new[]
            {
                r,
                goster(K.Buyukluk(sx, sy, W, H), tGrad.Deger, 1),
                goster(K.Buyukluk(px, py, W, H), tGrad.Deger, 1),
                K.Resme(K.Canny(g, sigma.Ondalik, a, u, out nms, out mag)),
                goster(K.BulaniklikFarki(g, 3), tBul.Deger, 6),
                goster(K.AsindirmaKenari(g, 3), tAsin.Deger, 2),
            };
        }

        public override void Calistir(Baglam b)
        {
            var resimler = Sabit.Select(Ornekler.Al).ToList(); resimler.Add(b.Giris);
            // Izgarada aynı boyut gerekir: hepsi 260×195'e getirilir
            var tablo = new Resim[5, 6]; var yazi = new string[5, 6];
            for (int i = 0; i < 5; i++)
            {
                var c = Uygula(resimler[i].Boyutlandir(260, 195));
                for (int k = 0; k < 6; k++) { tablo[i, k] = c[k]; yazi[i, k] = ""; }
            }
            var satir = SabitAd.Concat(new[] { "Seçilen" }).ToArray();
            b.Sonuc("5 algoritma × 5 resim", W5Yardim.Izgara(tablo, satir, new[] { "Giriş" }.Concat(Algolar).ToArray(), yazi));
            var tam = Uygula(Sigdir.Sigdir(b.Giris, 640));
            for (int k = 1; k < 6; k++) b.Sonuc("Seçilen resim – " + Algolar[k - 1], tam[k]);
            b.Bilgi("Canny: σ = " + sigma.Ondalik.ToString("0.0") + ", alt eşik " + Math.Min(alt.Deger, ust.Deger) + ", üst eşik " + Math.Max(alt.Deger, ust.Deger));
            b.Bilgi("Izgarada resimler 260×195'e getirildi; seçilen resmin tam boyutlu sonuçları ayrı çıkışlarda.");
        }
    }

    /// <summary>W7 Ödev 2: çizgi açılarını Sobel ve Compass ile bulup renklendirme, 10°'lik renk skalası.</summary>
    public sealed class AciRenklendirme : Odev
    {
        Secim yontem;
        Kaydirici tYuzde, yumusat;
        Onay incelt, dogrultu;

        public override string VarsayilanOrnek { get { return "celik"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            yontem = p.Secim("Yöntem", "Sobel (2 matris)", "Compass (8 matris)");
            tYuzde = p.Kaydirici("Eşik (% en büyük değer)", 1, 80, 15);
            yumusat = p.Kaydirici("Ön yumuşatma (Gauss σ)", 0, 30, 8, 10);
            incelt = p.Onay("İnceltme (tek piksellik çizgi)");
            dogrultu = p.Onay("Yalnız doğrultu (θ ile θ+180° aynı renk)");
        }

        public override void Calistir(Baglam b)
        {
            var g = K.GaussGri(K.Gri(b.Giris), yumusat.Ondalik);
            GriResim mag; float[] aci;
            bool sobel = yontem.Indeks == 0;
            if (sobel)
            {
                float[] gx, gy; K.Gradyan(g, GradyanOp.Sobel, out gx, out gy);
                mag = K.Buyukluk(gx, gy, g.Genislik, g.Yukseklik, true);
                aci = K.AciHaritasi(gx, gy);
            }
            else
            {
                var ks = K.CompassMatrisleri(0); var ka = ks.Select(K.MatrisKenarAcisi).ToArray();
                byte[] idx; mag = K.Compass(g, ks, out idx);
                aci = idx.Select(i => (float)ka[i]).ToArray();
            }
            Func<int, double> acisi = i => dogrultu.Deger ? aci[i] % 180 : aci[i];
            if (incelt.Deger) mag = K.Incelt(mag, i => aci[i]);
            double t = mag.EnBuyuk() * tYuzde.Deger / 100;
            // açı histogramı (10°'lik kutular)
            var hist = new int[36];
            for (int i = 0; i < mag.Veri.Length; i++) if (mag.Veri[i] > t) hist[(int)(acisi(i) / 10) % 36]++;
            b.Sonuc("Açıya göre renkli kenarlar", K.AciylaRenklendir(mag, acisi, t, sobel ? 10 : 0));
            b.Sonuc(sobel ? "Renk – açı skalası (10°)" : "Renk – açı skalası (Compass 45°)", K.AciSkalasi(sobel ? W7Yardim.OnDerece() : W7Yardim.SekizYon, sobel ? "Renk – açı skalası (10°)" : "Renk – açı skalası (Compass 45°)"));
            b.Sonuc("Kenar piksellerinin açı dağılımı", AciHistogrami(hist));
            int top = hist.Sum();
            b.Bilgi(top + " kenar pikseli. En sık açılar:");
            foreach (var k in Enumerable.Range(0, 36).OrderByDescending(k => hist[k]).Take(5).Where(k => hist[k] > 0))
                b.Bilgi("  " + (k * 10) + "–" + (k * 10 + 9) + "°: " + hist[k] + " piksel (%" + (100.0 * hist[k] / Math.Max(1, top)).ToString("0.0") + ")");
        }

        static Bitmap AciHistogrami(int[] h)
        {
            int W = 36 * 16 + 40, H = 200, alt = 24; int max = Math.Max(1, h.Max());
            var bmp = new Bitmap(W, H);
            using (var g = Graphics.FromImage(bmp))
            using (var f = new Font("Segoe UI", 11, GraphicsUnit.Pixel))
            {
                g.Clear(Color.White);
                for (int i = 0; i < 36; i++)
                {
                    int y = (int)((H - alt - 10) * (double)h[i] / max);
                    using (var fr = new SolidBrush(K.AciRengi(i * 10 + 5))) g.FillRectangle(fr, 20 + i * 16, H - alt - y, 14, y);
                }
                g.DrawLine(Pens.Gray, 20, H - alt, 20 + 36 * 16, H - alt);
                for (int a = 0; a <= 360; a += 90) g.DrawString(a + "°", f, Brushes.DimGray, 12 + a * 16 / 10, H - alt + 3);
            }
            return bmp;
        }
    }

    /// <summary>W7 Ödev 3: 6. ve 7. haftada kodu verilen algoritmaların galerisi.</summary>
    public sealed class AlgoritmaGalerisi : Odev
    {
        sealed class Kart
        {
            public string Ad, Hafta, Ornek, Neden; public double Hazirla;   // Hazirla: önce bu σ ile bulanıklaştır (0: yok)
            public Func<Resim, List<Tuple<string, Resim>>> Calis;
        }

        static List<Tuple<string, Resim>> L(params object[] x)
        {
            var l = new List<Tuple<string, Resim>>();
            for (int i = 0; i < x.Length; i += 2) l.Add(Tuple.Create((string)x[i], (Resim)x[i + 1]));
            return l;
        }

        static GriResim Gr(Resim r, GradyanOp op, out float[] gx, out float[] gy) { var g = K.Gri(r); K.Gradyan(g, op, out gx, out gy); return K.Buyukluk(gx, gy, g.Genislik, g.Yukseklik); }

        static readonly Kart[] Kartlar =
        {
            new Kart { Ad = "Netleştirme (Mean ile kenar görüntüsü)", Hafta = "W6", Ornek = "sekiller", Hazirla = 1.5,
                Calis = r => L("f + k·(f − Mean)", N.Netlestir(0, r, 5, 1.5)),
                Neden = "Hafif bulanık yazı ve keskin geometrik şekillerde en iyisidir: kenarlar tek ve belirgin olduğu için eklenen kenar görüntüsü harfleri hemen toparlar." },
            new Kart { Ad = "Netleştirme matrisi [0 −2 0; −2 11 −2; 0 −2 0]/3", Hafta = "W6", Ornek = "tabela", Hazirla = 1,
                Calis = r => L("Netleştirme matrisi", N.Netlestir(3, r, 3, 2.0 / 3)),
                Neden = "Tek geçişli 3×3 işlem olduğundan 1 piksellik hafif yumuşamayı (odak kayması, sıkıştırma) gidermede en iyisidir; satranç taşları gibi ince ayrıntılar netleşir." },
            new Kart { Ad = "Netleştirme + normalizasyon", Hafta = "W6", Ornek = "karanlik",
                Calis = r => L("Kırpma ile", N.Netlestir(0, r, 5, 1.5), "Normalizasyon ile", N.Netlestir(0, r, 5, 1.5, Normalizasyon.Tam)),
                Neden = "Karanlık, dar aralıklı resimlerde taşan değerleri kırpmak yerine germek hem ayrıntıyı korur hem de kontrastı açar." },
            new Kart { Ad = "Sobel (1. kodlama: P1…P9, |Gx| + |Gy|)", Hafta = "W7", Ornek = "celik",
                Calis = r => { float[] gx, gy; var m = Gr(r, GradyanOp.Sobel, out gx, out gy); return L("Sobel |Gx|+|Gy|", K.Resme(m), "Eşik 100", K.Esikle(m, 100)); },
                Neden = "Düz ve yüksek kontrastlı kirişler gibi yapay yapılarda en iyisidir; 1-2-1 ağırlığı gürültüyü bir miktar yumuşattığı için çizgiler kesintisiz çıkar." },
            new Kart { Ad = "Sobel (2. kodlama: matris dizisi, X ve Y ayrı)", Hafta = "W7", Ornek = "izgara",
                Calis = r =>
                {
                    float[] gx, gy; Gr(r, GradyanOp.Sobel, out gx, out gy);
                    return L("|Gx|: dikey çizgiler", K.Resme(new GriResim(r.Genislik, r.Yukseklik, gx.Select(Math.Abs).ToArray())),
                             "|Gy|: yatay çizgiler", K.Resme(new GriResim(r.Genislik, r.Yukseklik, gy.Select(Math.Abs).ToArray())));
                },
                Neden = "Yatay ve dikey çizgilerin karıştığı ızgara desenlerinde iki matrisin ayrı çıktıları yönleri birbirinden temizce ayırır." },
            new Kart { Ad = "Prewitt", Hafta = "W7", Ornek = "manzara",
                Calis = r => { float[] gx, gy; return L("Prewitt |Gx|+|Gy|", K.Resme(Gr(r, GradyanOp.Prewitt, out gx, out gy))); },
                Neden = "Gürültüsüz, yumuşak geçişli doğal sahnelerde (çizim, manzara) Sobel ile neredeyse aynı sonucu biraz daha düşük yanıtla verir; köşegen kenarlarda zayıftır." },
            new Kart { Ad = "Robert Cross (2×2)", Hafta = "W7", Ornek = "sekiller",
                Calis = r => { float[] gx, gy; var m = Gr(r, GradyanOp.Roberts, out gx, out gy); return L("Robert Cross", K.Resme(m, 2), "Eşik 50", K.Esikle(m, 50)); },
                Neden = "Zemin ile nesne arasında sert fark olan resimlerde en iyisidir: çok ince ve hızlı kenar verir; bulanık resimlerde 2×2 pencere geçişi göremez." },
            new Kart { Ad = "Sobel ile kenar açısı", Hafta = "W7", Ornek = "celik",
                Calis = r => { float[] gx, gy; var m = Gr(r, GradyanOp.Sobel, out gx, out gy); var a = K.AciHaritasi(gx, gy); return L("Açıya göre renk", K.AciylaRenklendir(m, i => a[i], m.EnBuyuk() * 0.15, 10)); },
                Neden = "Farklı yönlerde düz çizgiler içeren yapılarda en iyisidir; her çizgi boyunca açı sabit kaldığı için renkler düzgün çıkar." },
        };

        Secim mod;


        public override void AyarlariKur(AyarPaneli p)
        {
            mod = p.Secim("Gösterim", "En iyi örnek resim", "Hepsi giriş resminde");
            p.Not("Her algoritma için ayrı bir çıkış üretilir; alttaki küçük resimlerden seçin. Sonuç bilgisinde neden o resmin seçildiği yazar.");
        }

        public override void Calistir(Baglam b)
        {
            foreach (var k in Kartlar)
            {
                var taban = Sigdir.Sigdir(mod.Indeks == 1 ? b.Giris : Ornekler.Al(k.Ornek), 360);
                var giris = mod.Indeks == 0 && k.Hazirla > 0 ? F.GaussAyrik(taban, 2 * (int)Math.Ceiling(3 * k.Hazirla) + 1, k.Hazirla) : taban;
                var cikislar = k.Calis(giris);
                var tablo = new Resim[1, cikislar.Count + 1]; var alt = new string[1, cikislar.Count + 1];
                tablo[0, 0] = giris; alt[0, 0] = "";
                for (int i = 0; i < cikislar.Count; i++) { tablo[0, i + 1] = cikislar[i].Item2; alt[0, i + 1] = ""; }
                b.Sonuc(k.Hafta + " · " + k.Ad, W5Yardim.Izgara(tablo, new[] { k.Hafta }, new[] { "Giriş" }.Concat(cikislar.Select(c => c.Item1)).ToArray(), alt));
                b.Bilgi(k.Hafta + " · " + k.Ad);
                if (mod.Indeks == 0) b.Bilgi("   " + k.Neden);
            }
        }
    }

    /// <summary>W7 Ödev 4: Compass algoritması üç matris türüyle; yöne göre renkli çizgiler.</summary>
    public sealed class CompassUcMatris : Odev
    {
        Kaydirici tYuzde, yumusat;
        Onay incelt, golge;

        public override string VarsayilanOrnek { get { return "kamera"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            tYuzde = p.Kaydirici("Eşik (% en büyük değer)", 1, 80, 18);
            yumusat = p.Kaydirici("Ön yumuşatma (Gauss σ)", 0, 30, 10, 10);
            incelt = p.Onay("İnceltme (tek piksellik çizgi)", true);
            golge = p.Onay("Parlaklık kenar gücüne göre", true);
        }

        public override void Calistir(Baglam b)
        {
            var src = Sigdir.Sigdir(b.Giris, 640);
            var g = K.GaussGri(K.Gri(src), yumusat.Ondalik);
            for (int s = 0; s < 3; s++)
            {
                double ms;
                var img = F.Sure(() =>
                {
                    var ks = K.CompassMatrisleri(s); var ka = ks.Select(K.MatrisKenarAcisi).ToArray();
                    byte[] idx; var mag = K.Compass(g, ks, out idx);
                    Func<int, double> aci = i => ka[idx[i]];
                    if (incelt.Deger) mag = K.Incelt(mag, aci);
                    return K.AciylaRenklendir(mag, aci, mag.EnBuyuk() * tYuzde.Deger / 100, 0, golge.Deger);
                }, out ms);
                b.Sonuc(K.CompassAd[s], img);
                b.Bilgi(K.CompassAd[s].PadRight(26) + ms.ToString("0").PadLeft(6) + " ms");
            }
            b.Sonuc("Yön renkleri (8 matris, 45°)", K.AciSkalasi(W7Yardim.SekizYon, "Yön renkleri (8 matris, 45°)"));
            for (int s = 0; s < 3; s++)
            {
                var ks = K.CompassMatrisleri(s);
                var parcalar = ks.Select((k, i) => Grafik.CekirdekTablosu(W7Yardim.Cekirdek(k), 0, "G" + (i + 1) + ": kenar " + K.MatrisKenarAcisi(k) + "°")).ToList();
                b.Sonuc("Kullanılan 8 matris – " + K.CompassAd[s], Yanyana(parcalar));
            }
        }

        static Bitmap Yanyana(List<Bitmap> p)
        {
            int ara = 10, w = p.Max(x => x.Width), h = p.Max(x => x.Height);
            var b = new Bitmap(4 * (w + ara) + ara, 2 * (h + ara) + ara);
            using (var g = Graphics.FromImage(b))
            {
                g.Clear(Color.White);
                for (int i = 0; i < p.Count; i++) g.DrawImage(p[i], ara + i % 4 * (w + ara), ara + i / 4 * (h + ara));
            }
            return b;
        }
    }

    /// <summary>W7 Ödev 5: çizgi açısını Sobel ve Compass ile ölçme.</summary>
    public sealed class CizgiAcisi : Odev
    {
        Secim kaynak, tur;
        Kaydirici aci, kalinlik, dagilma, gurultu;
        static readonly int[][] Compass = K.CompassMatrisleri(0);
        static readonly int[] CompassAci = Compass.Select(K.MatrisKenarAcisi).ToArray();

        public override string VarsayilanOrnek { get { return "celik"; } }

        public override void AyarlariKur(AyarPaneli p)
        {
            kaynak = p.Secim("Kaynak", "Çizgi üret", "Giriş resmi");
            aci = p.Kaydirici("Gerçek açı (°)", 0, 179, 48);
            tur = p.Secim("Çizgi", "Düz", "Dağınık (etrafa saçılmış parçalar)");
            kalinlik = p.Kaydirici("Kalınlık", 1, 10, 3);
            dagilma = p.Kaydirici("Dağılma (piksel, dağınıkta)", 0, 40, 12);
            gurultu = p.Kaydirici("Gürültü", 0, 120, 0);
        }

        /// <summary>Siyah zemine beyaz çizgi: düz ya da etrafa saçılmış kısa parçalar (yaklaşık düz).</summary>
        static Resim Cizgi(int boyut, double derece, bool daginik, int kalin, double yayilma, int gurultu, int tohum = 5)
        {
            long s = tohum;
            Func<double> rnd = () => (s = s * 16807 % 2147483647) / 2147483647.0;
            double a = derece * Math.PI / 180, ux = Math.Cos(a), uy = -Math.Sin(a), L = boyut * 0.36, cx = boyut / 2.0, cy = boyut / 2.0;
            var bmp = new Bitmap(boyut, boyut);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Black); g.SmoothingMode = SmoothingMode.AntiAlias;
                if (!daginik)
                    using (var k = new Pen(Color.White, kalin) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        g.DrawLine(k, (float)(cx - ux * L), (float)(cy - uy * L), (float)(cx + ux * L), (float)(cy + uy * L));
                else
                    // çizgi boyunca, dik yönde rastgele kaydırılmış ve rastgele eğik kısa parçalar
                    for (int n = 0; n < 70; n++)
                    {
                        double t = (rnd() * 2 - 1) * L, off = (rnd() * 2 - 1) * yayilma, len = 3 + rnd() * 8, da = (rnd() * 2 - 1) * 50 * Math.PI / 180;
                        double px = cx + ux * t - uy * off, py = cy + uy * t + ux * off, vx = Math.Cos(a + da), vy = -Math.Sin(a + da);
                        using (var k = new Pen(Color.White, (float)(1 + rnd() * kalin)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                            g.DrawLine(k, (float)(px - vx * len), (float)(py - vy * len), (float)(px + vx * len), (float)(py + vy * len));
                    }
            }
            var r = Resim.Bitmaptan(bmp); bmp.Dispose();
            if (gurultu > 0)
                for (int i = 0; i < r.Piksel.Length; i++)
                {
                    int v = Resim.Sinirla((r.Piksel[i] & 255) + (rnd() * 2 - 1) * gurultu);
                    r.Piksel[i] = unchecked((int)0xFF000000) | (v << 16) | (v << 8) | v;
                }
            return r;
        }

        struct Olcum { public double Sobel, Compass; public int CompassEnSik, N; }

        /// <summary>Sobel (2 matris) ve Compass (8 matris) ile ortalama çizgi açısı (0–180°).</summary>
        static Olcum Olc(Resim img)
        {
            var g = K.Gri(img);
            float[] gx, gy; K.Gradyan(g, GradyanOp.Sobel, out gx, out gy);
            var mag = K.Buyukluk(gx, gy, g.Genislik, g.Yukseklik, true);
            double t = mag.EnBuyuk() * 0.2;
            var sa = new List<double>(); var sw = new List<double>();
            for (int i = 0; i < mag.Veri.Length; i++) if (mag.Veri[i] > t) { sa.Add(K.KenarAcisi(gx[i], gy[i])); sw.Add(mag.Veri[i]); }
            byte[] idx; var c = K.Compass(g, Compass, out idx);
            double tc = c.EnBuyuk() * 0.2;
            var ca = new List<double>(); var cw = new List<double>(); var hist = new Dictionary<int, int>();
            for (int i = 0; i < c.Veri.Length; i++)
                if (c.Veri[i] > tc)
                {
                    int a = CompassAci[idx[i]];
                    ca.Add(a); cw.Add(c.Veri[i]);
                    int h; hist.TryGetValue(a % 180, out h); hist[a % 180] = h + 1;
                }
            return new Olcum { Sobel = K.OrtalamaCizgiAcisi(sa, sw), Compass = K.OrtalamaCizgiAcisi(ca, cw), CompassEnSik = hist.Count > 0 ? hist.OrderByDescending(x => x.Value).First().Key : 0, N = sa.Count };
        }

        static string Ac(double v) { return v.ToString("0.0") + "°"; }

        public override void Calistir(Baglam b)
        {
            bool uret = kaynak.Indeks == 0 || b.Giris == null;
            bool dag = tur.Indeks == 1;
            var img = uret ? Cizgi(300, aci.Deger, dag, kalinlik.Deger, dagilma.Deger, gurultu.Deger) : Sigdir.Sigdir(b.Giris, 512);
            var m = Olc(img);
            b.Sonuc("Giriş", img);
            b.Bilgi("Sobel (2 matris) açısı:           " + Ac(m.Sobel));
            b.Bilgi("Compass (8 matris) ortalama açı:  " + Ac(m.Compass));
            b.Bilgi("Compass en sık yön:               " + m.CompassEnSik + "°");
            b.Bilgi(m.N + " kenar pikseli kullanıldı.");
            if (uret)
                b.Bilgi("Hata → Sobel " + Ac(K.CizgiFarki(m.Sobel, aci.Deger)) + ", Compass (ortalama) " + Ac(K.CizgiFarki(m.Compass, aci.Deger)) + ", Compass (en sık yön) " + Ac(K.CizgiFarki(m.CompassEnSik, aci.Deger)));

            // Hassasiyet taraması: 0–175° arası her 5°'de iki yöntemin hatası
            var s = new List<double>(); var c = new List<double>(); var ct = new List<double>();
            for (int a = 0; a < 180; a += 5)
            {
                var r = Olc(Cizgi(160, a, dag, kalinlik.Deger, dagilma.Deger * 0.55, gurultu.Deger, 11 + a));
                s.Add(K.CizgiFarki(r.Sobel, a)); c.Add(K.CizgiFarki(r.Compass, a)); ct.Add(K.CizgiFarki(r.CompassEnSik, a));
            }
            b.Bilgi("");
            b.Bilgi("Hassasiyet (aynı ayarlarla 0–175°, 5°'lik adımlar):");
            b.Bilgi("                 Sobel   Compass (ort.)   Compass (en sık)");
            b.Bilgi("Ortalama hata  " + Ac(s.Average()).PadLeft(7) + Ac(c.Average()).PadLeft(17) + Ac(ct.Average()).PadLeft(19));
            b.Bilgi("En büyük hata  " + Ac(s.Max()).PadLeft(7) + Ac(c.Max()).PadLeft(17) + Ac(ct.Max()).PadLeft(19));
            b.Sonuc("Hata grafiği (mavi: Sobel, turuncu: Compass ortalama)", HataGrafigi(s, c));
        }

        static Bitmap HataGrafigi(List<double> s, List<double> c)
        {
            int n = s.Count, W = n * 16 + 60, H = 220, alt = 26, sol = 40;
            double max = Math.Max(5, Math.Max(s.Max(), c.Max()));
            var bmp = new Bitmap(W, H);
            using (var g = Graphics.FromImage(bmp))
            using (var f = new Font("Segoe UI", 10, GraphicsUnit.Pixel))
            {
                g.Clear(Color.White);
                float olc = (float)((H - alt - 14) / max);
                for (int i = 0; i < n; i++)
                {
                    float hs = (float)(s[i] * olc), hc = (float)(c[i] * olc);
                    g.FillRectangle(new SolidBrush(Color.FromArgb(10, 132, 255)), sol + i * 16, H - alt - hs, 7, Math.Max(1, hs));
                    g.FillRectangle(new SolidBrush(Color.FromArgb(255, 159, 10)), sol + i * 16 + 7, H - alt - hc, 7, Math.Max(1, hc));
                }
                g.DrawLine(Pens.Gray, sol, H - alt, sol + n * 16, H - alt);
                g.DrawLine(Pens.Gray, sol, 10, sol, H - alt);
                g.DrawString(max.ToString("0.0") + "°", f, Brushes.DimGray, 2, 8);
                g.DrawString("0°", f, Brushes.DimGray, 18, H - alt - 7);
                for (int a = 0; a < 180; a += 45) g.DrawString(a + "°", f, Brushes.DimGray, sol + a / 5 * 16, H - alt + 4);
            }
            return bmp;
        }
    }

    /// <summary>W7 Ödev 6: 8 matrisi iki boyutlu dizide tutan kenar programı.</summary>
    public sealed class MatrisDizisiProgram : Odev
    {
        static readonly string[] SetAd = { "Kirsch", "Compass", "Sobel", "Robinson" };

        /// <summary>Slayttaki (s.46–47) iki boyutlu diziler: 8 satır (matris) × 9 sütun (3×3 eleman, satır satır).</summary>
        static readonly int[][,] SlaytSetleri =
        {
            new int[,] { {-3,-3,5,-3,0,5,-3,-3,5}, {-3,5,5,-3,0,5,-3,-3,-3}, {5,5,5,-3,0,-3,-3,-3,-3}, {5,5,-3,5,0,-3,-3,-3,-3},
                         {5,-3,-3,5,0,3,5,-3,-3}, {-3,-3,-3,5,0,-3,5,5,-3}, {-3,-3,-3,-3,0,-3,5,5,5}, {-3,-3,-3,-3,0,5,-3,5,5} },
            new int[,] { {-1,-1,-1,1,-2,1,1,1,1}, {-1,-1,1,-1,-2,1,1,1,1}, {-1,1,1,-1,-2,1,-1,1,1}, {1,1,1,-1,-2,1,-1,-1,1},
                         {1,1,1,1,-2,1,-1,-1,-1}, {1,1,1,1,-2,-1,1,-1,-1}, {1,1,-1,1,-2,-1,1,1,-1}, {1,-1,-1,1,-2,-1,1,1,1} },
            new int[,] { {-1,0,1,-2,0,2,-1,0,1}, {0,1,2,-1,0,1,-2,-1,0}, {1,2,1,0,0,0,-1,-2,-1}, {2,1,0,1,0,-1,0,-1,-2},
                         {1,0,-1,2,0,-2,1,0,-1}, {0,-1,-2,1,0,-1,2,1,0}, {-1,-2,-1,0,0,0,1,2,1}, {-2,-1,0,-1,0,1,0,1,2} },
            new int[,] { {-1,0,1,-1,0,1,-1,0,1}, {0,1,1,-1,0,1,-1,-1,0}, {1,1,1,0,0,0,-1,-1,-1}, {1,1,0,1,0,-1,0,-1,-1},
                         {1,0,-1,1,0,-1,1,0,-1}, {0,-1,-1,1,0,-1,1,1,0}, {-1,-1,-1,0,0,0,1,1,1}, {-1,-1,0,-1,0,1,0,1,1} },
        };

        Secim set;
        Kaydirici esik;
        Onay duzelt;

        public override void AyarlariKur(AyarPaneli p)
        {
            set = p.Secim("Matris seti", SetAd);
            esik = p.Kaydirici("Eşik (GM >)", 0, 600, 50);
            duzelt = p.Onay("Kirsch: slayttaki yazım hatasını düzelt (5. matris, 3 → −3)", true);
            p.Not("Programın kendisi Açıklama sekmesinde ve bu dosyadaki MatrisDizisiIleKenarBul yönteminde.");
        }

        /// <summary>
        /// Slayttaki programın açık adlarla yeniden yazılmış hali: her piksel için 8 matrisin yanıtı hesaplanır,
        /// mutlak değerce en büyüğü eşikten büyükse piksel sarı, değilse siyah yapılır.
        /// </summary>
        static Resim MatrisDizisiIleKenarBul(Resim GirisResmi, int[,] KenarMatrisleri, int Esik, int[] KazananSayisi)
        {
            int ResimGenisligi = GirisResmi.Genislik, ResimYuksekligi = GirisResmi.Yukseklik;
            int MatrisSayisi = KenarMatrisleri.GetLength(0);   // 8
            var CikisResmi = new Resim(ResimGenisligi, ResimYuksekligi);
            int[] Komsular = new int[9];                        // P1..P9
            for (int x = 1; x < ResimGenisligi - 1; x++)
                for (int y = 1; y < ResimYuksekligi - 1; y++)
                {
                    int k = 0;
                    for (int dy = -1; dy <= 1; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            Color Renk = GirisResmi.GetPixel(x + dx, y + dy);
                            Komsular[k++] = (Renk.R + Renk.G + Renk.B) / 3;
                        }

                    int EnBuyukYanit = 0, Kazanan = -1;
                    for (int MatrisNo = 0; MatrisNo < MatrisSayisi; MatrisNo++)
                    {
                        int Toplam = 0;
                        for (int Eleman = 0; Eleman < 9; Eleman++)
                            Toplam += Komsular[Eleman] * KenarMatrisleri[MatrisNo, Eleman];
                        if (Math.Abs(Toplam) > EnBuyukYanit) { EnBuyukYanit = Math.Abs(Toplam); Kazanan = MatrisNo; }
                    }

                    if (EnBuyukYanit > Esik) { CikisResmi.SetPixel(x, y, Color.Yellow); KazananSayisi[Kazanan]++; }
                    else CikisResmi.SetPixel(x, y, Color.Black);
                }
            return CikisResmi;
        }

        public override void Calistir(Baglam b)
        {
            var m = (int[,])SlaytSetleri[set.Indeks].Clone();
            bool kirsch = set.Indeks == 0;
            if (kirsch && duzelt.Deger) m[4, 5] = -3;
            var kazanan = new int[8];
            var src = Sigdir.Sigdir(b.Giris, 640);
            b.Sonuc(SetAd[set.Indeks] + ", eşik " + esik.Deger, MatrisDizisiIleKenarBul(src, m, esik.Deger, kazanan));
            int top = Math.Max(1, kazanan.Sum());
            var satirlar = new List<string> { "İki boyutlu dizi: Matris[8, 9]", "", "i  " + string.Join("", Enumerable.Range(0, 9).Select(j => ("[i," + j + "]").PadLeft(7))) + "    Kazandığı piksel" };
            var renk = new List<Color> { Color.Black, Color.Black, Color.DimGray };
            for (int i = 0; i < 8; i++)
            {
                satirlar.Add(i + "  " + string.Join("", Enumerable.Range(0, 9).Select(j => m[i, j].ToString().PadLeft(7))) + "    " + kazanan[i] + " (%" + (100.0 * kazanan[i] / top).ToString("0.0") + ")");
                renk.Add(kirsch && i == 4 ? Color.FromArgb(91, 63, 140) : Color.Black);
            }
            if (kirsch) { satirlar.Add(""); satirlar.Add("Mor satır: slaytta 6. eleman \"3\" yazılmış; doğrusu −3."); renk.Add(Color.Black); renk.Add(Color.DimGray); }
            b.Sonuc("Matris dizisi tablosu", Grafik.MetinResmi(satirlar, renk));
            for (int i = 0; i < 8; i++) b.Bilgi("Matris " + i + ": " + kazanan[i] + " piksel (%" + (100.0 * kazanan[i] / top).ToString("0.0") + ")");
        }
    }

    /// <summary>W7 Araştırma: Sobel enerjisiyle içerik tabanlı ölçekleme (seam carving).</summary>
    public sealed class DikisOyma : Odev
    {
        Kaydirici yuzdeD, yuzdeY;

        public override void AyarlariKur(AyarPaneli p)
        {
            yuzdeD = p.Kaydirici("Genişlikten kaldır (%)", 0, 60, 30);
            yuzdeY = p.Kaydirici("Yükseklikten kaldır (%)", 0, 50, 0);
            p.Not("Her dikişte enerji yeniden hesaplandığından süre W·H·dikiş ile artar; giriş 400 piksele küçültülür.");
        }

        public override void Calistir(Baglam b)
        {
            var src = Sigdir.Sigdir(b.Giris, 400);
            int nD = src.Genislik * yuzdeD.Deger / 100, nY = src.Yukseklik * yuzdeY.Deger / 100;
            Resim dikis = null, enerji = null, birikim = null; double ms;
            var c = F.Sure(() => Dikis.Oy(src, nD, nY, out dikis, out enerji, out birikim), out ms);
            b.Sonuc("İçerik tabanlı ölçekleme", c);
            b.Sonuc("Kaldırılan dikişler (kırmızı: dikey, mavi: yatay)", dikis);
            b.Sonuc("Enerji haritası (Sobel |Gx|+|Gy|)", enerji);
            b.Sonuc("Birikimli enerji M (dinamik programlama)", birikim);
            b.Sonuc("Karşılaştırma: düz ölçekleme (aynı boyut)", src.Boyutlandir(c.Genislik, c.Yukseklik));
            b.Sonuc("Orijinal", src);
            b.Bilgi(nD + " dikey, " + nY + " yatay dikiş · " + src.Genislik + "×" + src.Yukseklik + " → " + c.Genislik + "×" + c.Yukseklik + " · " + ms.ToString("0") + " ms");
        }
    }
}
