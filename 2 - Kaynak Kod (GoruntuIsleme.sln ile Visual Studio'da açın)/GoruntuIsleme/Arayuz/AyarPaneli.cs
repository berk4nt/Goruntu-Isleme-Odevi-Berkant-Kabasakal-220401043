using System;
using System.Drawing;
using System.Windows.Forms;

namespace GoruntuIsleme.Arayuz
{
    /// <summary>
    /// Seçilen ödevin ayarlarını alt alta dizen panel. Ödevler AyarlariKur içinde buradaki yöntemlerle
    /// kaydırıcı, seçim kutusu, onay kutusu, sayı kutusu ve düğme ekler. Bir değer değişince
    /// Degisti olayı tetiklenir ve ana form ödevi yeniden çalıştırır.
    /// </summary>
    public sealed class AyarPaneli : FlowLayoutPanel
    {
        /// <summary>Herhangi bir ayar değişince tetiklenir.</summary>
        public event Action Degisti;

        public AyarPaneli()
        {
            FlowDirection = FlowDirection.TopDown;
            WrapContents = false;
            AutoScroll = true;
            Padding = new Padding(8);
            Resize += (s, e) =>
            {
                foreach (Control c in Controls)
                {
                    c.Width = SatirGenisligi;
                    if ("not".Equals(c.Tag)) NotYuksekligi((Label)c);
                }
            };
        }

        int SatirGenisligi { get { return Math.Max(120, ClientSize.Width - Padding.Horizontal - 6); } }

        /// <summary>Denetim genişliklerini ve not yüksekliklerini panelin güncel genişliğine göre yeniden ayarlar.</summary>
        public void Genislikleri()
        {
            foreach (Control c in Controls)
            {
                c.Width = SatirGenisligi;
                if ("not".Equals(c.Tag)) NotYuksekligi((Label)c);
            }
        }

        internal void Bildir() { var d = Degisti; if (d != null) d(); }

        public void Temizle()
        {
            Degisti = null;
            SuspendLayout();
            while (Controls.Count > 0) { var c = Controls[0]; Controls.RemoveAt(0); c.Dispose(); }
            ResumeLayout();
        }

        T Ekle<T>(T c) where T : Control
        {
            c.Width = SatirGenisligi;
            c.Margin = new Padding(0, 0, 0, 6);
            Controls.Add(c);
            return c;
        }

        Label Etiket(string metin, bool kalin = false)
        {
            return Ekle(new Label
            {
                Text = metin,
                AutoSize = false,
                Height = 18,
                Margin = new Padding(0, 4, 0, 0),
                Font = kalin ? Tema.Baslik : Tema.YaziKalin,
                ForeColor = Tema.Metin,
            });
        }

        /// <summary>Kalın bir ara başlık.</summary>
        public void Baslik(string metin) { Etiket(metin, true).Margin = new Padding(0, 10, 0, 2); }

        /// <summary>Gri, çok satırlı açıklama notu.</summary>
        public Label Not(string metin)
        {
            var l = Ekle(new Label { Text = metin, AutoSize = false, Tag = "not", ForeColor = Tema.Ikincil });
            NotYuksekligi(l);
            return l;
        }

        /// <summary>Notun metni değişince yüksekliğini yeniden ayarlar.</summary>
        public static void NotYuksekligi(Label l)
        {
            using (var g = l.CreateGraphics())
                l.Height = (int)Math.Ceiling(g.MeasureString(l.Text, l.Font, l.Width).Height) + 4;
        }

        /// <summary>Tamsayı kaydırıcı. bolen > 1 ise değer bolen'e bölünerek ondalık gösterilir (Deger yine tamsayı döner, Ondalik ondalık).</summary>
        public Kaydirici Kaydirici(string etiket, int min, int max, int deger, int bolen = 1)
        {
            var l = Etiket(etiket);
            var t = Ekle(new TrackBar { Minimum = min, Maximum = max, Value = Math.Max(min, Math.Min(max, deger)), TickStyle = TickStyle.None, AutoSize = false, Height = 28 });
            var k = new Kaydirici(t, l, etiket, bolen);
            t.ValueChanged += (s, e) => { k.Yaz(); Bildir(); };
            return k;
        }

        public Secim Secim(string etiket, params string[] secenekler)
        {
            Etiket(etiket);
            var c = Ekle(new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList });
            c.Items.AddRange(secenekler);
            if (secenekler.Length > 0) c.SelectedIndex = 0;
            c.SelectedIndexChanged += (s, e) => Bildir();
            return new Secim(c);
        }

        public Onay Onay(string etiket, bool deger = false)
        {
            var c = Ekle(new CheckBox { Text = etiket, Checked = deger, AutoSize = false, Height = 24 });
            c.CheckedChanged += (s, e) => Bildir();
            return new Onay(c);
        }

        public Sayi Sayi(string etiket, decimal min, decimal max, decimal deger, int ondalik = 0)
        {
            Etiket(etiket);
            var n = Ekle(new NumericUpDown { Minimum = min, Maximum = max, Value = deger, DecimalPlaces = ondalik, Increment = ondalik > 0 ? (decimal)Math.Pow(10, -ondalik) : 1 });
            n.ValueChanged += (s, e) => Bildir();
            return new Sayi(n);
        }

        /// <summary>Yan yana sayı kutuları (ör. bir matris satırı). etiket boşsa başlık satırı eklenmez.</summary>
        public Sayi[] SayiSatiri(string etiket, decimal min, decimal max, params decimal[] degerler)
        {
            if (!string.IsNullOrEmpty(etiket)) Etiket(etiket);
            var satir = Ekle(new TableLayoutPanel { Height = 26, ColumnCount = degerler.Length, RowCount = 1, Margin = new Padding(0, 0, 0, 3) });
            var sonuc = new Sayi[degerler.Length];
            for (int i = 0; i < degerler.Length; i++)
            {
                satir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / degerler.Length));
                var n = new NumericUpDown { Minimum = min, Maximum = max, Value = degerler[i], Dock = DockStyle.Fill, Margin = new Padding(i == 0 ? 0 : 2, 0, i == degerler.Length - 1 ? 0 : 2, 0), TextAlign = HorizontalAlignment.Right };
                n.ValueChanged += (s, e) => Bildir();
                satir.Controls.Add(n, i, 0);
                sonuc[i] = new Sayi(n);
            }
            return sonuc;
        }

        /// <summary>Tek satırlık metin kutusu; yazdıkça sonuç yenilenir.</summary>
        public MetinKutusu Metin(string etiket, string deger)
        {
            Etiket(etiket);
            var t = Ekle(new TextBox { Text = deger });
            t.TextChanged += (s, e) => Bildir();
            return new MetinKutusu(t);
        }

        /// <summary>Tıklanınca renk seçme penceresi açan düğme.</summary>
        public RenkSecici Renk(string etiket, Color deger)
        {
            Etiket(etiket);
            var b = Ekle(new Button { Height = 28, FlatStyle = FlatStyle.Flat });
            var r = new RenkSecici(b) { Deger = deger };
            b.Click += (s, e) =>
            {
                using (var d = new ColorDialog { Color = r.Deger, FullOpen = true })
                    if (d.ShowDialog(FindForm()) == DialogResult.OK) { r.Deger = d.Color; Bildir(); }
            };
            return r;
        }

        /// <summary>Yan yana iki ya da daha çok düğme.</summary>
        public void Dugmeler(params Tuple<string, Action>[] dugmeler)
        {
            var satir = Ekle(new TableLayoutPanel { Height = 34, ColumnCount = dugmeler.Length, RowCount = 1, Margin = new Padding(0, 2, 0, 6) });
            for (int i = 0; i < dugmeler.Length; i++)
            {
                satir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / dugmeler.Length));
                var d = dugmeler[i];
                var b = new Button { Text = d.Item1, Dock = DockStyle.Fill, Margin = new Padding(i == 0 ? 0 : 3, 0, i == dugmeler.Length - 1 ? 0 : 3, 0) };
                Tema.DugmeStili(b);
                b.Click += (s, e) => { d.Item2(); Bildir(); };
                satir.Controls.Add(b, i, 0);
            }
        }

        public Button Dugme(string metin, Action eylem)
        {
            var b = Ekle(new Button { Text = metin, Height = 34 });
            b.Margin = new Padding(0, 2, 0, 6);
            Tema.DugmeStili(b);
            b.Click += (s, e) => { eylem(); Bildir(); };
            return b;
        }
    }

    public sealed class RenkSecici
    {
        readonly Button b;
        internal RenkSecici(Button b) { this.b = b; }
        public Color Deger { get { return b.BackColor; } set { b.BackColor = value; b.ForeColor = value.GetBrightness() > 0.55 ? Color.Black : Color.White; b.Text = "#" + value.R.ToString("X2") + value.G.ToString("X2") + value.B.ToString("X2"); } }
    }

    public sealed class Kaydirici
    {
        readonly TrackBar t; readonly Label l; readonly string ad; readonly int bolen;

        internal Kaydirici(TrackBar t, Label l, string ad, int bolen) { this.t = t; this.l = l; this.ad = ad; this.bolen = bolen; Yaz(); }

        internal void Yaz() { l.Text = ad + ": " + (bolen == 1 ? t.Value.ToString() : Ondalik.ToString("0.##")); }

        public int Deger { get { return t.Value; } set { t.Value = Math.Max(t.Minimum, Math.Min(t.Maximum, value)); } }

        public double Ondalik { get { return t.Value / (double)bolen; } }
    }

    public sealed class Secim
    {
        readonly ComboBox c;
        internal Secim(ComboBox c) { this.c = c; }
        public int Indeks { get { return c.SelectedIndex; } set { c.SelectedIndex = value; } }
        public string Metin { get { return (string)c.SelectedItem; } }
    }

    public sealed class Onay
    {
        readonly CheckBox c;
        internal Onay(CheckBox c) { this.c = c; }
        public bool Deger { get { return c.Checked; } set { c.Checked = value; } }
    }

    public sealed class MetinKutusu
    {
        readonly TextBox t;
        internal MetinKutusu(TextBox t) { this.t = t; }
        public string Deger { get { return t.Text; } set { t.Text = value; } }
    }

    public sealed class Sayi
    {
        readonly NumericUpDown n;
        internal Sayi(NumericUpDown n) { this.n = n; }
        public decimal Deger { get { return n.Value; } set { n.Value = value; } }
        public int Tam { get { return (int)n.Value; } }
        public double Ondalik { get { return (double)n.Value; } }
    }
}
