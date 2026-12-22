using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using GoruntuIsleme.Cekirdek;

namespace GoruntuIsleme.Arayuz
{
    /// <summary>
    /// Resim üzerinde tıklayarak çokgen seçme: tıklama köşe ekler, ilk noktaya tıklama ya da sağ tık çokgeni kapatır.
    /// Birden çok ödevde (bölge düzenleme, nesne net, bölgesel keskinleştirme…) ortak kullanılır.
    /// </summary>
    public sealed class CokgenSecici
    {
        public readonly List<PointF> Noktalar = new List<PointF>();
        public bool Kapali { get; private set; }

        public void Temizle() { Noktalar.Clear(); Kapali = false; }
        public void GeriAl() { if (Kapali) Kapali = false; else if (Noktalar.Count > 0) Noktalar.RemoveAt(Noktalar.Count - 1); }
        public void Kapat() { if (Noktalar.Count >= 3) Kapali = true; }

        /// <summary>true → çokgen değişti.</summary>
        public bool Tikla(int x, int y, MouseButtons tus, int resimGenisligi)
        {
            if (Kapali) return false;
            if (tus == MouseButtons.Right) { Kapat(); return Kapali; }
            float tol = Math.Max(8, resimGenisligi / 60f);
            if (Noktalar.Count >= 3 && Math.Abs(Noktalar[0].X - x) <= tol && Math.Abs(Noktalar[0].Y - y) <= tol) { Kapali = true; return true; }
            Noktalar.Add(new PointF(x, y));
            return true;
        }

        public bool[] Maske(int w, int h) { return Cokgen.Maske(w, h, Noktalar); }

        public void Ciz(Graphics g, Func<PointF, PointF> donustur, float olcek = 1)
        {
            if (Noktalar.Count == 0) return;
            var p = Noktalar.Select(donustur).ToArray();
            using (var k1 = new Pen(Color.Black, 2 * olcek))
            using (var k2 = new Pen(Color.FromArgb(255, 214, 10), 2 * olcek) { DashStyle = Kapali ? DashStyle.Solid : DashStyle.Dash })
                if (p.Length > 1)
                {
                    if (Kapali) { g.DrawPolygon(k1, p); g.DrawPolygon(k2, p); }
                    else { g.DrawLines(k1, p); g.DrawLines(k2, p); }
                }
            foreach (var q in p) g.FillEllipse(Brushes.Yellow, q.X - 3 * olcek, q.Y - 3 * olcek, 6 * olcek, 6 * olcek);
        }

        public void KutudaCiz(Graphics g, ResimKutusu k) { Ciz(g, q => k.KutuNoktasi(q.X, q.Y)); }
    }

    /// <summary>
    /// Mouse'u takip eden fırça (W5 Ödev 6 bulanıklaştırma, W6 Ödev 5 netleştirme).
    /// İşlenmiş resim (hedef) bir kez hesaplanır; fırça yalnız orijinal ile hedefi ağırlığa göre karıştırır:
    /// çıkış = orijinal + w·(hedef − orijinal). Her piksel için şimdiye kadarki en büyük ağırlık tutulur;
    /// aynı yere tekrar gelmek etkiyi katlamaz.
    /// </summary>
    public sealed class Firca
    {
        Kaydirici boyut, gecis;
        Secim sekil;
        float[] agirlik;
        public Point? Imlec;

        public void AyarlariKur(AyarPaneli p)
        {
            boyut = p.Kaydirici("Fırça boyutu (piksel)", 10, 150, 50);
            sekil = p.Secim("Fırça şekli", "Daire", "Kare");
            gecis = p.Kaydirici("Kenar geçişi (%)", 0, 100, 50);
        }

        public void Sifirla(int w, int h) { agirlik = new float[w * h]; Imlec = null; }

        /// <summary>Merkezde 1, kenarda 0. Geçiş %g ise merkezden (1 − g)·r uzaklığa kadar tam etki, oradan kenara doğrusal azalır.</summary>
        double Agirlik(double dx, double dy, double r)
        {
            double d = sekil.Indeks == 1 ? Math.Max(Math.Abs(dx), Math.Abs(dy)) : Math.Sqrt(dx * dx + dy * dy);
            if (d > r) return 0;
            double ic = r * (1 - gecis.Deger / 100.0);
            return d <= ic ? 1 : (r - d) / (r - ic);
        }

        public void Bas(int cx, int cy, int W, int H)
        {
            if (agirlik == null || agirlik.Length != W * H) Sifirla(W, H);
            Imlec = new Point(cx, cy);
            double r = boyut.Deger / 2.0;
            for (int y = Math.Max(0, (int)Math.Floor(cy - r)); y <= Math.Min(H - 1, (int)Math.Ceiling(cy + r)); y++)
                for (int x = Math.Max(0, (int)Math.Floor(cx - r)); x <= Math.Min(W - 1, (int)Math.Ceiling(cx + r)); x++)
                {
                    float k = (float)Agirlik(x - cx, y - cy, r);
                    if (k > agirlik[y * W + x]) agirlik[y * W + x] = k;
                }
        }

        public Resim Uygula(Resim orijinal, Resim hedef)
        {
            if (agirlik == null || agirlik.Length != orijinal.Piksel.Length) Sifirla(orijinal.Genislik, orijinal.Yukseklik);
            return Filtre.Karistir(orijinal, hedef, agirlik);
        }

        /// <summary>Fırçanın sınırını (dış çizgi ve tam etki sınırı) resmin üzerine çizer.</summary>
        public Bitmap ImlecliCiz(Resim r)
        {
            if (!Imlec.HasValue) return r.Bitmap();
            var c = Imlec.Value; float rr = boyut.Deger / 2f, ic = rr * (1 - gecis.Deger / 100f);
            return Grafik.Isaretle(r, g =>
            {
                using (var k1 = new Pen(Color.White, Math.Max(1.5f, r.Genislik / 500f)))
                using (var k2 = new Pen(Color.FromArgb(150, 255, 255, 255), 1) { DashPattern = new[] { 4f, 4f } })
                {
                    if (sekil.Indeks == 1) { g.DrawRectangle(k1, c.X - rr, c.Y - rr, 2 * rr, 2 * rr); g.DrawRectangle(k2, c.X - ic, c.Y - ic, 2 * ic, 2 * ic); }
                    else { g.DrawEllipse(k1, c.X - rr, c.Y - rr, 2 * rr, 2 * rr); g.DrawEllipse(k2, c.X - ic, c.Y - ic, 2 * ic, 2 * ic); }
                }
            });
        }
    }
}
