using System.Drawing;
using System.Windows.Forms;

namespace GoruntuIsleme.Arayuz
{
    /// <summary>
    /// Açıklama ve görev metinlerini RichTextBox'a biçimli yazar. Kullanılan basit işaretler:
    ///   "# Başlık"   büyük kalın başlık
    ///   "## Başlık"  kalın ara başlık
    ///   "- madde"    madde işaretli satır
    ///   "$ formül"   eşit aralıklı yazıyla formül satırı
    ///   boş satır    paragraf arası
    /// </summary>
    public static class MetinBicimi
    {
        static readonly Color Ikincil = Color.FromArgb(0x77, 0x73, 0x6b);
        static readonly Color Vurgu = Color.FromArgb(0x5b, 0x3f, 0x8c);

        public static void Yaz(RichTextBox k, string metin)
        {
            k.Clear();
            var temel = k.Font;
            using (var baslik = new Font(temel.FontFamily, temel.Size + 3, FontStyle.Bold))
            using (var araBaslik = new Font(temel.FontFamily, temel.Size + 0.5f, FontStyle.Bold))
            using (var formul = new Font("Consolas", temel.Size))
            {
                foreach (var hamSatir in (metin ?? "").Replace("\r", "").Split('\n'))
                {
                    string s = hamSatir.TrimEnd();
                    if (s.StartsWith("## ")) Ekle(k, s.Substring(3) + "\n", araBaslik, Vurgu, 0);
                    else if (s.StartsWith("# ")) Ekle(k, s.Substring(2) + "\n", baslik, Color.Black, 0);
                    else if (s.StartsWith("- ")) Ekle(k, "•  " + s.Substring(2) + "\n", temel, Color.Black, 12);
                    else if (s.StartsWith("$ ")) Ekle(k, s.Substring(2) + "\n", formul, Vurgu, 18);
                    else if (s.StartsWith("> ")) Ekle(k, s.Substring(2) + "\n", temel, Ikincil, 0);
                    else Ekle(k, s + "\n", temel, Color.Black, 0);
                }
            }
            k.SelectionStart = 0;
            k.ScrollToCaret();
        }

        static void Ekle(RichTextBox k, string s, Font f, Color c, int girinti)
        {
            k.SelectionStart = k.TextLength;
            k.SelectionLength = 0;
            k.SelectionFont = f;
            k.SelectionColor = c;
            k.SelectionIndent = girinti;
            k.SelectionHangingIndent = girinti > 0 && girinti < 18 ? 14 : 0;
            k.SelectedText = s;
        }
    }
}
