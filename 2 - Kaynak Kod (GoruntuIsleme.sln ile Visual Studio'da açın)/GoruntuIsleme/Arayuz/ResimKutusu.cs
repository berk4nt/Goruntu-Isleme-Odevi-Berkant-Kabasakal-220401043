using System;
using System.Drawing;
using System.Windows.Forms;

namespace GoruntuIsleme.Arayuz
{
    /// <summary>
    /// Resmi oranını koruyarak sığdıran PictureBox (hocanın kullandığı SizeMode = Zoom).
    /// Fare konumunu resim pikseline çevirir; böylece tıklama ve üzerine gelme bilgisi doğru piksele denk gelir.
    /// </summary>
    public sealed class ResimKutusu : PictureBox
    {
        public ResimKutusu()
        {
            SizeMode = PictureBoxSizeMode.Zoom;
            BackColor = Color.FromArgb(0xE9, 0xE5, 0xDC);
            Dock = DockStyle.Fill;
        }

        /// <summary>Resmin kutu içinde çizildiği dikdörtgen.</summary>
        public RectangleF CizimAlani
        {
            get
            {
                if (Image == null) return RectangleF.Empty;
                float olcek = Math.Min(ClientSize.Width / (float)Image.Width, ClientSize.Height / (float)Image.Height);
                float w = Image.Width * olcek, h = Image.Height * olcek;
                return new RectangleF((ClientSize.Width - w) / 2, (ClientSize.Height - h) / 2, w, h);
            }
        }

        /// <summary>Kutu üzerindeki noktayı resim pikseline çevirir; resmin dışındaysa false döner.</summary>
        public bool ResimNoktasi(Point p, out int x, out int y)
        {
            x = y = -1;
            var a = CizimAlani;
            if (Image == null || a.Width <= 0) return false;
            x = (int)((p.X - a.X) * Image.Width / a.Width);
            y = (int)((p.Y - a.Y) * Image.Height / a.Height);
            return x >= 0 && y >= 0 && x < Image.Width && y < Image.Height;
        }

        /// <summary>Resim koordinatını kutu koordinatına çevirir (üzerine işaret çizmek için).</summary>
        public PointF KutuNoktasi(float x, float y)
        {
            var a = CizimAlani;
            if (Image == null) return PointF.Empty;
            return new PointF(a.X + x * a.Width / Image.Width, a.Y + y * a.Height / Image.Height);
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            // Büyütülen küçük resimler (ör. 8×8 matris) bulanık değil, piksel piksel görünsün.
            if (Image != null && CizimAlani.Width > Image.Width)
                pe.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            pe.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
            base.OnPaint(pe);
        }
    }
}
