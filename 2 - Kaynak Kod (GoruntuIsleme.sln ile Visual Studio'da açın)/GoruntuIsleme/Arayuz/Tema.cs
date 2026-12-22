using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Windows.Forms;

namespace GoruntuIsleme.Arayuz
{
    /// <summary>
    /// Uygulamanın renkleri ve ortak görünüm yardımcıları: sıcak nötr zemin, beyaz kartlar,
    /// koyu kömür üst bant ve mor vurgu. Düğmeler her zaman çerçeveli/dolgulu çizilir ki yerleri belli olsun.
    /// </summary>
    public static class Tema
    {
        public static readonly Color Zemin = Color.FromArgb(0xF4, 0xF1, 0xEA);
        public static readonly Color Kart = Color.White;
        public static readonly Color Kenar = Color.FromArgb(0xDE, 0xD8, 0xCB);
        public static readonly Color KenarKoyu = Color.FromArgb(0xC9, 0xC2, 0xB3);
        public static readonly Color Koyu = Color.FromArgb(0x29, 0x28, 0x24);
        public static readonly Color KoyuUzeri = Color.FromArgb(0x3A, 0x38, 0x33);
        public static readonly Color KoyuMetin = Color.FromArgb(0xEC, 0xE8, 0xDF);
        public static readonly Color Vurgu = Color.FromArgb(0x5B, 0x3F, 0x8C);
        public static readonly Color VurguKoyu = Color.FromArgb(0x48, 0x31, 0x70);
        public static readonly Color VurguAcik = Color.FromArgb(0xEC, 0xE6, 0xF4);
        public static readonly Color VurguOrta = Color.FromArgb(0xDA, 0xCF, 0xEA);
        public static readonly Color Metin = Color.FromArgb(0x2B, 0x29, 0x25);
        public static readonly Color Ikincil = Color.FromArgb(0x77, 0x73, 0x6B);
        public static readonly Color ResimZemin = Color.FromArgb(0xEE, 0xEB, 0xE4);

        public static readonly Font Yazi = new Font("Segoe UI", 9f);
        public static readonly Font YaziKalin = new Font("Segoe UI Semibold", 9f);
        public static readonly Font Baslik = new Font("Segoe UI Semibold", 10f);

        static readonly bool ikonVar = new InstalledFontCollection().Families.Any(f => f.Name == "Segoe MDL2 Assets");

        /// <summary>Segoe MDL2 Assets yazı tipinden bir simge çizer (yazı tipi yoksa null).</summary>
        public static Bitmap Ikon(char glif, Color renk, int boyut = 16)
        {
            if (!ikonVar) return null;
            var b = new Bitmap(boyut, boyut);
            using (var g = Graphics.FromImage(b))
            using (var f = new Font("Segoe MDL2 Assets", boyut * 0.62f, GraphicsUnit.Pixel))
            using (var br = new SolidBrush(renk))
            {
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(glif.ToString(), f, br, new RectangleF(0, 0, boyut, boyut + 1), sf);
            }
            return b;
        }

        public static GraphicsPath Yuvarlak(RectangleF r, float yaricap)
        {
            float d = yaricap * 2;
            var p = new GraphicsPath();
            if (d <= 0) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        /// <summary>Ayar panelindeki düğmeleri belirgin yapar: açık mor dolgu, mor çerçeve, el imleci.</summary>
        public static void DugmeStili(Button b, bool birincil = false)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.Cursor = Cursors.Hand;
            b.Font = YaziKalin;
            b.UseVisualStyleBackColor = false;
            b.FlatAppearance.BorderSize = 1;
            if (birincil)
            {
                b.BackColor = Vurgu; b.ForeColor = Color.White;
                b.FlatAppearance.BorderColor = VurguKoyu;
                b.FlatAppearance.MouseOverBackColor = VurguKoyu;
                b.FlatAppearance.MouseDownBackColor = Koyu;
            }
            else
            {
                b.BackColor = VurguAcik; b.ForeColor = Vurgu;
                b.FlatAppearance.BorderColor = Vurgu;
                b.FlatAppearance.MouseOverBackColor = VurguOrta;
                b.FlatAppearance.MouseDownBackColor = Color.FromArgb(0xC6, 0xB6, 0xE0);
            }
        }
    }

    /// <summary>Üst menü (koyu bant) ve araç çubuğu (beyaz, düğmeleri çerçeveli) için çizici.</summary>
    public sealed class TemaCizici : ToolStripProfessionalRenderer
    {
        public TemaCizici() : base(new TemaRenkleri()) { RoundedEdges = false; }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            if (e.ToolStrip is MenuStrip) { e.Graphics.Clear(Tema.Koyu); return; }
            if (e.ToolStrip is StatusStrip)
            {
                e.Graphics.Clear(Tema.Kart);
                using (var p = new Pen(Tema.Kenar)) e.Graphics.DrawLine(p, 0, 0, e.ToolStrip.Width, 0);
                return;
            }
            if (e.ToolStrip is ToolStripDropDown) { base.OnRenderToolStripBackground(e); return; }
            e.Graphics.Clear(Tema.Kart);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            if (e.ToolStrip is ToolStripDropDown) { using (var p = new Pen(Tema.KenarKoyu)) e.Graphics.DrawRectangle(p, 0, 0, e.AffectedBounds.Width - 1, e.AffectedBounds.Height - 1); return; }
            if (e.ToolStrip is MenuStrip || e.ToolStrip is StatusStrip) return;
            using (var p = new Pen(Tema.Kenar)) e.Graphics.DrawLine(p, 0, e.ToolStrip.Height - 1, e.ToolStrip.Width, e.ToolStrip.Height - 1);
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item.Owner is MenuStrip)
            {
                if (e.Item.Selected || e.Item.Pressed)
                    using (var b = new SolidBrush(e.Item.Pressed ? Tema.Vurgu : Tema.KoyuUzeri))
                        e.Graphics.FillRectangle(b, new Rectangle(Point.Empty, e.Item.Size));
                return;
            }
            if (e.Item.Selected && e.Item.Enabled)
            {
                var r = new Rectangle(3, 1, e.Item.Width - 6, e.Item.Height - 2);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var b = new SolidBrush(Tema.VurguAcik)) using (var yol = Tema.Yuvarlak(r, 4)) e.Graphics.FillPath(b, yol);
                return;
            }
            base.OnRenderMenuItemBackground(e);
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            if (e.Item.Owner is MenuStrip) e.TextColor = Tema.KoyuMetin;
            else if (e.Item is ToolStripButton && e.Item.Tag as string == "birincil") e.TextColor = Color.White;
            else if (e.Item is ToolStripButton) e.TextColor = Tema.Vurgu;
            else if (e.Item.Owner is ToolStripDropDown && e.Item.Selected && e.Item.Enabled) e.TextColor = Tema.Vurgu;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = e.Item.Selected ? Tema.Vurgu : Tema.Ikincil;
            base.OnRenderArrow(e);
        }

        /// <summary>Araç çubuğu düğmeleri her zaman yuvarlak köşeli kutu olarak çizilir.</summary>
        protected override void OnRenderButtonBackground(ToolStripItemRenderEventArgs e)
        {
            var item = e.Item;
            bool birincil = item.Tag as string == "birincil";
            var r = new RectangleF(0.5f, 2.5f, item.Width - 1.5f, item.Height - 5.5f);
            Color dolgu = birincil ? (item.Pressed ? Tema.Koyu : item.Selected ? Tema.VurguKoyu : Tema.Vurgu)
                                   : (item.Pressed ? Color.FromArgb(0xC6, 0xB6, 0xE0) : item.Selected ? Tema.VurguOrta : Tema.VurguAcik);
            Color kenar = birincil ? Tema.VurguKoyu : Tema.Vurgu;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var yol = Tema.Yuvarlak(r, 5))
            using (var b = new SolidBrush(dolgu))
            using (var p = new Pen(Color.FromArgb(birincil ? 255 : 150, kenar)))
            {
                e.Graphics.FillPath(b, yol);
                e.Graphics.DrawPath(p, yol);
            }
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            if (e.Item.Owner is ToolStripDropDown) { using (var p = new Pen(Tema.Kenar)) e.Graphics.DrawLine(p, 28, e.Item.Height / 2, e.Item.Width - 4, e.Item.Height / 2); return; }
            using (var p = new Pen(Tema.Kenar)) e.Graphics.DrawLine(p, e.Item.Width / 2, 6, e.Item.Width / 2, e.Item.Height - 6);
        }

        protected override void OnRenderLabelBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item.Tag as string != "etiket" || string.IsNullOrEmpty(e.Item.Text)) return;
            var r = new RectangleF(0.5f, 3.5f, e.Item.Width - 1.5f, e.Item.Height - 7.5f);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var yol = Tema.Yuvarlak(r, r.Height / 2))
            using (var b = new SolidBrush(Tema.Zemin))
            using (var p = new Pen(Tema.Kenar))
            {
                e.Graphics.FillPath(b, yol);
                e.Graphics.DrawPath(p, yol);
            }
        }
    }

    sealed class TemaRenkleri : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground { get { return Tema.Kart; } }
        public override Color ImageMarginGradientBegin { get { return Tema.Kart; } }
        public override Color ImageMarginGradientMiddle { get { return Tema.Kart; } }
        public override Color ImageMarginGradientEnd { get { return Tema.Kart; } }
        public override Color MenuBorder { get { return Tema.KenarKoyu; } }
        public override Color MenuItemBorder { get { return Color.Transparent; } }
        public override Color MenuItemSelected { get { return Tema.VurguAcik; } }
        public override Color SeparatorDark { get { return Tema.Kenar; } }
        public override Color SeparatorLight { get { return Tema.Kart; } }
        public override Color StatusStripGradientBegin { get { return Tema.Kart; } }
        public override Color StatusStripGradientEnd { get { return Tema.Kart; } }
        public override Color CheckBackground { get { return Tema.VurguAcik; } }
        public override Color CheckSelectedBackground { get { return Tema.VurguOrta; } }
    }

    /// <summary>
    /// Beyaz kart: ince kenarlıklı, üstünde başlık şeridi olan panel. İçerik Govde paneline eklenir.
    /// </summary>
    public sealed class Kart : Panel
    {
        public readonly Label BaslikEtiketi;
        public readonly Panel Govde;

        public Kart(string baslik, Control icerik = null, int icBosluk = 0)
        {
            Dock = DockStyle.Fill;
            BackColor = Tema.Kart;
            Padding = new Padding(1);
            DoubleBuffered = true;
            Govde = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Kart, Padding = new Padding(icBosluk) };
            BaslikEtiketi = new Label
            {
                Text = baslik, Dock = DockStyle.Top, Height = 32, TextAlign = ContentAlignment.MiddleLeft,
                Font = Tema.YaziKalin, ForeColor = Tema.Metin, BackColor = Tema.Kart, Padding = new Padding(12, 0, 8, 0), AutoEllipsis = true,
            };
            BaslikEtiketi.Paint += (s, e) =>
            {
                using (var p = new Pen(Tema.Kenar)) e.Graphics.DrawLine(p, 0, BaslikEtiketi.Height - 1, BaslikEtiketi.Width, BaslikEtiketi.Height - 1);
                using (var b = new SolidBrush(Tema.Vurgu)) e.Graphics.FillRectangle(b, 0, 9, 3, BaslikEtiketi.Height - 18);
            };
            if (baslik == null) BaslikEtiketi.Visible = false;
            if (icerik != null) { icerik.Dock = DockStyle.Fill; Govde.Controls.Add(icerik); }
            Controls.Add(Govde);
            Controls.Add(BaslikEtiketi);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var p = new Pen(Tema.Kenar)) e.Graphics.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
        }

        protected override void OnResize(EventArgs e) { base.OnResize(e); Invalidate(); }
    }

    /// <summary>
    /// Sekme başlıkları yerine geçen bölümlü düğme grubu (Görev | Ayarlar | Açıklama).
    /// Arkadaki TabControl'ün başlıkları gizlenir; seçim iki yönde eşlenir.
    /// </summary>
    public sealed class SekmeSecici : Control
    {
        readonly TabControl sekmeler;
        int uzerinde = -1;

        public SekmeSecici(TabControl sekmeler)
        {
            this.sekmeler = sekmeler;
            Dock = DockStyle.Top;
            Height = 44;
            Font = Tema.YaziKalin;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            sekmeler.SelectedIndexChanged += (s, e) => Invalidate();
        }

        Rectangle Alan { get { return new Rectangle(0, 6, Width - 1, Height - 12); } }

        RectangleF Dilim(int i)
        {
            var a = Alan; int n = Math.Max(1, sekmeler.TabCount);
            float w = (a.Width - 8) / (float)n;
            return new RectangleF(a.X + 4 + i * w, a.Y + 4, w, a.Height - 8);
        }

        int Hangisi(Point p)
        {
            for (int i = 0; i < sekmeler.TabCount; i++) if (Dilim(i).Contains(p)) return i;
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e) { int h = Hangisi(e.Location); if (h != uzerinde) { uzerinde = h; Invalidate(); } base.OnMouseMove(e); }
        protected override void OnMouseLeave(EventArgs e) { uzerinde = -1; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { int h = Hangisi(e.Location); if (h >= 0) sekmeler.SelectedIndex = h; base.OnMouseDown(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Tema.Zemin);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            using (var yol = Tema.Yuvarlak(Alan, 7)) using (var b = new SolidBrush(Color.FromArgb(0xE8, 0xE3, 0xD8))) g.FillPath(b, yol);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            for (int i = 0; i < sekmeler.TabCount; i++)
            {
                var r = Dilim(i);
                bool secili = i == sekmeler.SelectedIndex;
                if (secili)
                    using (var yol = Tema.Yuvarlak(r, 5)) using (var b = new SolidBrush(Tema.Vurgu)) g.FillPath(b, yol);
                else if (i == uzerinde)
                    using (var yol = Tema.Yuvarlak(r, 5)) using (var b = new SolidBrush(Tema.Kart)) g.FillPath(b, yol);
                using (var b = new SolidBrush(secili ? Color.White : i == uzerinde ? Tema.Vurgu : Tema.Metin))
                    g.DrawString(sekmeler.TabPages[i].Text, Font, b, r, sf);
            }
        }
    }

    /// <summary>Başlık şeridi ve kenarlığı olmayan TabControl: yalnız seçili sayfanın içeriği görünür (başlıklar SekmeSecici'de).</summary>
    public sealed class SayfaKutusu : TabControl
    {
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x1328 && !DesignMode) { m.Result = (IntPtr)1; return; } // TCM_ADJUSTRECT
            base.WndProc(ref m);
        }
    }
}
