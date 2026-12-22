using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GoruntuIsleme.Arayuz;
using GoruntuIsleme.Cekirdek;
using GoruntuIsleme.Odevler;

namespace GoruntuIsleme
{
    /// <summary>
    /// Ana pencere. Hocanın W2 slaytındaki altyapı: üstte menü çubuğu (MenuStrip), altında araç çubuğu (ToolStrip),
    /// ortada iki PictureBox (giriş ve çıkış resmi). Menüde her hafta ve altında o haftanın ödevleri vardır;
    /// soldaki sekmelerde seçilen ödevin görevi, ayarları ve açıklaması gösterilir.
    /// </summary>
    [System.ComponentModel.DesignerCategory("")]
    public sealed class AnaForm : Form
    {
        static readonly string[,] Ogrenciler = { { "Berkant Kabasakal", "220401043" }, { "Batuhan Mert Duyar", "220401031" } };
        static readonly Color Zemin = Tema.Zemin;
        static readonly Color Vurgu = Tema.Vurgu;
        static readonly Color Ikincil = Tema.Ikincil;
        const int AzamiKenar = 1600;

        readonly MenuStrip menu = new MenuStrip();
        readonly ToolStrip arac = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden, Padding = new Padding(10, 6, 10, 6), AutoSize = false, Height = 48, ImageScalingSize = new Size(16, 16) };
        readonly StatusStrip durum = new StatusStrip();
        readonly ToolStripStatusLabel durumMesaj = new ToolStripStatusLabel { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
        readonly ToolStripStatusLabel durumPiksel = new ToolStripStatusLabel { AutoSize = false, Width = 280, TextAlign = ContentAlignment.MiddleLeft };
        readonly ToolStripStatusLabel durumSure = new ToolStripStatusLabel { AutoSize = false, Width = 110 };
        readonly ToolStripLabel aracOdev = new ToolStripLabel { ForeColor = Tema.Metin, Font = Tema.YaziKalin, Tag = "etiket", Padding = new Padding(10, 0, 10, 0), Margin = new Padding(6, 0, 0, 0) };
        readonly ToolStripLabel aracIlerleme = new ToolStripLabel { Alignment = ToolStripItemAlignment.Right, ForeColor = Tema.Ikincil };

        readonly TabControl sekmeler = new SayfaKutusu { Dock = DockStyle.Fill };
        readonly TabPage sekmeGorev = new TabPage("Görev");
        readonly TabPage sekmeAyar = new TabPage("Ayarlar");
        readonly TabPage sekmeAciklama = new TabPage("Açıklama");
        readonly RichTextBox gorevKutusu = MetinKutusu();
        readonly RichTextBox aciklamaKutusu = MetinKutusu();
        readonly AyarPaneli ayarPaneli = new AyarPaneli { Dock = DockStyle.Fill, BackColor = Tema.Kart };

        readonly ResimKutusu girisKutusu = new ResimKutusu();
        readonly ResimKutusu cikisKutusu = new ResimKutusu();
        Label girisBaslik, cikisBaslik;
        readonly FlowLayoutPanel kucukResimler = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, WrapContents = false, BackColor = Tema.Kart, Padding = new Padding(6, 4, 6, 4) };
        readonly TextBox bilgiKutusu = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, WordWrap = false, ScrollBars = ScrollBars.Both, Font = new Font("Consolas", 9), BackColor = Tema.Kart, ForeColor = Tema.Metin, BorderStyle = BorderStyle.None };

        readonly Timer gecikme = new Timer { Interval = 120 };
        TableLayoutPanel resimler;

        Resim giris;
        string girisAdi;
        Odev odev;
        Sonuc[] sonuclar = new Sonuc[0];
        int seciliSonuc;

        public AnaForm()
        {
            Text = "Görüntü İşleme Dersi Ödev Laboratuvarı";
            Font = new Font("Segoe UI", 9);
            BackColor = Zemin;
            Size = new Size(1360, 860);
            MinimumSize = new Size(1000, 640);
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Dpi;
            KeyPreview = true;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            ForeColor = Tema.Metin;
            var cizici = new TemaCizici();
            menu.Renderer = cizici; arac.Renderer = cizici; durum.Renderer = cizici;
            menu.Padding = new Padding(8, 4, 0, 4);
            menu.Font = new Font("Segoe UI", 9.5f);
            durum.SizingGrip = false;
            durumMesaj.ForeColor = durumPiksel.ForeColor = durumSure.ForeColor = Tema.Ikincil;
            MenuyuKur();
            AracCubugunuKur();
            durum.Items.AddRange(new ToolStripItem[] { durumMesaj, durumPiksel, durumSure });
            GovdeyiKur();

            gecikme.Tick += (s, e) => { gecikme.Stop(); Calistir(); };
            girisKutusu.MouseMove += (s, e) => PikselBilgisi(girisKutusu, e.Location, "Giriş");
            cikisKutusu.MouseMove += (s, e) => PikselBilgisi(cikisKutusu, e.Location, "Çıkış");
            girisKutusu.MouseDown += (s, e) =>
            {
                int x, y;
                if (odev != null && odev.GirisGerekli && girisKutusu.ResimNoktasi(e.Location, out x, out y) && odev.GirisTiklandi(x, y, e.Button)) Calistir();
            };
            cikisKutusu.MouseDown += (s, e) =>
            {
                int x, y;
                if (odev != null && cikisKutusu.ResimNoktasi(e.Location, out x, out y) && odev.CikisTiklandi(seciliSonuc, x, y, e.Button)) Calistir();
            };
            girisKutusu.MouseMove += (s, e) =>
            {
                int x, y;
                if (odev == null || e.Button == MouseButtons.None || !odev.GirisGerekli) return;
                girisKutusu.ResimNoktasi(e.Location, out x, out y);
                SinirlaNokta(girisKutusu, ref x, ref y);
                bool yeniden = odev.GirisSurukle(x, y, e.Button);
                girisKutusu.Invalidate();
                if (yeniden) GecikmeliCalistir();
            };
            girisKutusu.MouseUp += (s, e) =>
            {
                int x, y;
                if (odev == null || !odev.GirisGerekli) return;
                girisKutusu.ResimNoktasi(e.Location, out x, out y);
                SinirlaNokta(girisKutusu, ref x, ref y);
                if (odev.GirisBirak(x, y, e.Button)) Calistir();
            };
            cikisKutusu.MouseMove += (s, e) =>
            {
                int x, y;
                if (odev == null || e.Button == MouseButtons.None) return;
                cikisKutusu.ResimNoktasi(e.Location, out x, out y);
                SinirlaNokta(cikisKutusu, ref x, ref y);
                if (odev.CikisSurukle(seciliSonuc, x, y, e.Button)) GecikmeliCalistir();
            };
            cikisKutusu.MouseUp += (s, e) =>
            {
                int x, y;
                if (odev == null || cikisKutusu.Image == null) return;
                cikisKutusu.ResimNoktasi(e.Location, out x, out y);
                SinirlaNokta(cikisKutusu, ref x, ref y);
                if (odev.CikisBirak(seciliSonuc, x, y, e.Button)) { gecikme.Stop(); Calistir(); }
            };
            girisKutusu.Paint += (s, e) =>
            {
                if (odev != null && odev.GirisGerekli && girisKutusu.Image != null)
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    odev.GirisUzerineCiz(e.Graphics, girisKutusu);
                }
            };
            girisKutusu.MouseLeave += (s, e) => durumPiksel.Text = "";
            cikisKutusu.MouseLeave += (s, e) => durumPiksel.Text = "";

            GirisiAyarla(Ornekler.Al("manzara"), "Manzara (fotoğraf)", false);
            KarsilamaGoster();
        }

        // ───────────────────────────── Kurulum ─────────────────────────────

        static RichTextBox MetinKutusu()
        {
            return new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true, BorderStyle = BorderStyle.None, BackColor = Color.White, Font = new Font("Segoe UI", 9.5f), DetectUrls = false };
        }

        static Label Baslik(string metin)
        {
            return new Label { Text = metin, Dock = DockStyle.Top, Height = 24, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9, FontStyle.Bold), Padding = new Padding(2, 0, 0, 0) };
        }

        void MenuyuKur()
        {
            var dosya = new ToolStripMenuItem("&Dosya");
            dosya.DropDownItems.Add(new ToolStripMenuItem("Resim &Aç...", null, (s, e) => ResimAc(), Keys.Control | Keys.O));
            var ornek = new ToolStripMenuItem("Örnek Resimler");
            foreach (var o in Ornekler.Liste.Where(x => !x.Gizli))
            {
                var t = o;
                ornek.DropDownItems.Add(t.Ad, null, (s, e) => { GirisiAyarla(Ornekler.Al(t.Id), t.Ad, true); });
            }
            dosya.DropDownItems.Add(ornek);
            dosya.DropDownItems.Add(new ToolStripMenuItem("Çıkışı &Kaydet...", null, (s, e) => CikisiKaydet(), Keys.Control | Keys.S));
            dosya.DropDownItems.Add(new ToolStripMenuItem("Çıkışı Girişe Aktar", null, (s, e) => CikisiGiriseAktar(), Keys.Control | Keys.T));
            dosya.DropDownItems.Add(new ToolStripSeparator());
            dosya.DropDownItems.Add(new ToolStripMenuItem("Çı&kış", null, (s, e) => Close(), Keys.Alt | Keys.F4));
            menu.Items.Add(dosya);

            // Başlangıç ekranı (hazırlayanlar, kullanım, haftalar) haftaların hemen önünde tek tıkla açılır
            menu.Items.Add(new ToolStripMenuItem("Ana Sayfa", Tema.Ikon('\uE80F', Tema.KoyuMetin), (s, e) => KarsilamaGoster()) { ToolTipText = "Hazırlayanlar, kullanım ve haftaların listesi" });

            foreach (var h in Katalog.Haftalar)
            {
                var hm = new ToolStripMenuItem("Hafta " + h.No);
                hm.DropDownItems.Add(new ToolStripMenuItem("W" + h.No + " · " + h.Baslik) { Enabled = false, Font = new Font(Font, FontStyle.Bold) });
                hm.DropDownItems.Add(new ToolStripSeparator());
                foreach (var m in h.Maddeler)
                {
                    var madde = m;
                    bool yapildi = OdevKayit.Yapildi(m.Id);
                    var item = new ToolStripMenuItem(m.KisaAd + " – " + m.Baslik + (yapildi ? "" : "   (yakında)"), null, (s, e) => OdevSec(madde));
                    if (!yapildi) item.ForeColor = Ikincil;
                    hm.DropDownItems.Add(item);
                }
                menu.Items.Add(hm);
            }

            var yardim = new ToolStripMenuItem("&Yardım");
            yardim.DropDownItems.Add("Örnek fotoğrafların kaynakları", null, (s, e) => KaynaklariGoster());
            yardim.DropDownItems.Add("Hakkında", null, (s, e) => Hakkinda());
            menu.Items.Add(yardim);
            MainMenuStrip = menu;
        }

        void AracCubugunuKur()
        {
            arac.Items.Add(AracDugmesi("Resim Aç", '\uE8E5', "Bilgisayardan resim yükle (Ctrl+O)", ResimAc));
            arac.Items.Add(AracDugmesi("Kaydet", '\uE74E', "Gösterilen çıkış resmini kaydet (Ctrl+S)", CikisiKaydet));
            arac.Items.Add(AracDugmesi("Çıkışı Girişe Aktar", '\uE72A', "Çıkış resmini yeni giriş yap; işlemleri art arda uygulamak için (Ctrl+T)", CikisiGiriseAktar));
            arac.Items.Add(new ToolStripSeparator { Margin = new Padding(6, 0, 6, 0) });
            arac.Items.Add(AracDugmesi("Uygula (F5)", '\uE768', "Seçili ödevi yeniden çalıştır", Calistir, true));
            arac.Items.Add(new ToolStripSeparator { Margin = new Padding(6, 0, 2, 0) });
            arac.Items.Add(aracOdev);
            arac.Items.Add(aracIlerleme);
        }

        static ToolStripButton AracDugmesi(string metin, char ikon, string ipucu, Action eylem, bool birincil = false)
        {
            var b = new ToolStripButton(metin, Tema.Ikon(ikon, birincil ? Color.White : Tema.Vurgu), (s, e) => eylem())
            {
                ToolTipText = ipucu,
                DisplayStyle = ToolStripItemDisplayStyle.ImageAndText,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                Font = Tema.YaziKalin,
                Padding = new Padding(10, 4, 12, 4),
                Margin = new Padding(0, 0, 8, 0),
                Tag = birincil ? "birincil" : null,
            };
            return b;
        }

        void GovdeyiKur()
        {
            sekmeGorev.Controls.Add(gorevKutusu);
            sekmeAyar.Controls.Add(ayarPaneli);
            sekmeAciklama.Controls.Add(aciklamaKutusu);
            foreach (var p in new[] { sekmeGorev, sekmeAyar, sekmeAciklama }) { p.Padding = new Padding(10, 8, 6, 8); p.BackColor = Tema.Kart; }
            sekmeler.TabPages.AddRange(new[] { sekmeGorev, sekmeAyar, sekmeAciklama });

            var ana = new SplitContainer { Dock = DockStyle.Fill, FixedPanel = FixedPanel.Panel1, BackColor = Zemin, SplitterWidth = 6 };
            ana.Panel1.Padding = new Padding(10, 4, 2, 10);
            var solKart = new Kart(null, sekmeler, 1);
            ana.Panel1.Controls.Add(solKart);
            ana.Panel1.Controls.Add(new SekmeSecici(sekmeler));

            var girisKart = new Kart("Giriş resmi", girisKutusu, 6);
            var cikisKart = new Kart("Çıkış resmi", cikisKutusu, 6);
            girisBaslik = girisKart.BaslikEtiketi; cikisBaslik = cikisKart.BaslikEtiketi;
            girisKart.Margin = new Padding(0, 0, 5, 0); cikisKart.Margin = new Padding(5, 0, 0, 0);
            resimler = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, 10, 0, 0) };
            resimler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            resimler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            resimler.Controls.Add(girisKart, 0, 0);
            resimler.Controls.Add(cikisKart, 1, 0);

            var alt = new SplitContainer { Dock = DockStyle.Bottom, Height = 186, FixedPanel = FixedPanel.Panel2, SplitterWidth = 10, BackColor = Zemin };
            alt.Panel1.Padding = new Padding(0, 10, 0, 0);
            alt.Panel2.Padding = new Padding(0, 10, 0, 0);
            alt.Panel1.Controls.Add(new Kart("Çıkışlar  ·  büyütmek için tıklayın", kucukResimler, 0));
            alt.Panel2.Controls.Add(new Kart("Sonuç bilgisi", bilgiKutusu, 8));

            ana.Panel2.Padding = new Padding(4, 4, 10, 10);
            ana.Panel2.Controls.Add(resimler);
            ana.Panel2.Controls.Add(alt);

            Controls.Add(ana);
            Controls.Add(arac);
            Controls.Add(menu);
            Controls.Add(durum);

            Load += (s, e) =>
            {
                ana.SplitterDistance = 370;
                alt.SplitterDistance = Math.Max(200, alt.Width - 500);
            };
        }

        // ───────────────────────────── Ödev seçimi ve çalıştırma ─────────────────────────────

        /// <summary>
        /// Test için tıklama dizisi: "g:x,y" giriş resmine, "c:x,y" gösterilen çıkışa, "s:n" n. çıkışı seç;
        /// sonuna "r" eklenirse sağ tık (ör. "g:120,80;g:300,90r;c:40,20"). Koordinatlar resim pikselidir.
        /// </summary>
        public void TestTikla(string dizi)
        {
            foreach (var parca in dizi.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (odev == null) return;
                string t = parca.Trim();
                var tus = t.EndsWith("r") ? MouseButtons.Right : MouseButtons.Left;
                if (tus == MouseButtons.Right) t = t.Substring(0, t.Length - 1);
                var xy = t.Substring(2).Split(',');
                if (t[0] == 's') { SonucSec(int.Parse(xy[0])); continue; }
                int x = int.Parse(xy[0]), y = int.Parse(xy[1]);
                bool yeniden;
                switch (t[0])
                {
                    case 'g': yeniden = odev.GirisTiklandi(x, y, tus) | odev.GirisBirak(x, y, tus); break;
                    case 'G': yeniden = odev.GirisTiklandi(x, y, tus); break;          // yalnız basma
                    case 'm': odev.GirisSurukle(x, y, tus); yeniden = odev.GirisBirak(x, y, tus); break; // sürükleyip bırakma
                    case 'C': yeniden = odev.CikisTiklandi(seciliSonuc, x, y, tus); break;
                    case 'd': odev.CikisSurukle(seciliSonuc, x, y, tus); yeniden = odev.CikisBirak(seciliSonuc, x, y, tus); break;
                    default: yeniden = odev.CikisTiklandi(seciliSonuc, x, y, tus) | odev.CikisBirak(seciliSonuc, x, y, tus); break;
                }
                if (yeniden) Calistir();
                Application.DoEvents();
                if (gecikme.Enabled) { gecikme.Stop(); Calistir(); }
            }
        }

        public void SekmeSec(int i) { sekmeler.SelectedIndex = Math.Max(0, Math.Min(2, i)); }

        /// <summary>Kimliği verilen ödevi açar (ör. "w1-o4").</summary>
        public void OdevAc(string id)
        {
            var m = Katalog.Bul(id);
            if (m != null) OdevSec(m);
        }

        void OdevSec(Madde m)
        {
            gecikme.Stop();
            if (odev != null) odev.Kapat();
            odev = OdevKayit.Olustur(m);
            odev.GirisIstegi = (r, ad) => GirisiAyarla(r, ad, true);
            bool yapildi = OdevKayit.Yapildi(m.Id);

            aracOdev.Text = "W" + m.Hafta.No + " · " + m.KisaAd + " – " + m.Baslik;
            MetinBicimi.Yaz(gorevKutusu, GorevMetni(m, yapildi));

            ayarPaneli.Temizle();
            ayarPaneli.SuspendLayout();
            odev.AyarlariKur(ayarPaneli);
            ayarPaneli.ResumeLayout();
            ayarPaneli.Genislikleri();
            if (ayarPaneli.Controls.Count == 0) ayarPaneli.Not(yapildi ? "Bu ödevin ayarı yok; giriş resmi değişince sonuç yenilenir." : "Bu madde henüz C# sürümüne aktarılmadı.");
            ayarPaneli.Degisti += () => { gecikme.Stop(); gecikme.Interval = 120; gecikme.Start(); };

            string aciklama = odev.Aciklama;
            if (string.IsNullOrWhiteSpace(aciklama))
                aciklama = m.Yazili.Length == 0 ? "> Bu maddede yazılı bir kısım istenmiyor." : "> Bu maddenin açıklaması henüz yazılmadı.";
            MetinBicimi.Yaz(aciklamaKutusu, aciklama);

            if (odev.GirisGerekli && (giris == null || odev.VarsayilanOrnek != "manzara" && girisOrnekten))
            {
                var t = Ornekler.Liste.FirstOrDefault(o => o.Id == odev.VarsayilanOrnek);
                GirisiAyarla(Ornekler.Al(odev.VarsayilanOrnek), t != null ? t.Ad : "Örnek resim", false);
            }
            if (odev.GirisGerekli && giris != null) odev.GirisDegisti(giris.Kopya());
            GirisGorunsun(odev.GirisGerekli);
            sekmeler.SelectedTab = yapildi ? sekmeAyar : sekmeGorev;
            Calistir();
        }

        void GecikmeliCalistir() { gecikme.Stop(); gecikme.Interval = 40; gecikme.Start(); }

        static void SinirlaNokta(ResimKutusu k, ref int x, ref int y)
        {
            if (k.Image == null) return;
            x = Math.Max(0, Math.Min(k.Image.Width - 1, x));
            y = Math.Max(0, Math.Min(k.Image.Height - 1, y));
        }

        /// <summary>Giriş resmi kullanmayan ödevlerde (ör. matris üretenler) giriş kutusu gizlenir, çıkış tüm genişliği kullanır.</summary>
        void GirisGorunsun(bool gorunsun)
        {
            resimler.ColumnStyles[0].Width = gorunsun ? 50 : 0;
            resimler.ColumnStyles[1].Width = gorunsun ? 50 : 100;
            resimler.GetControlFromPosition(0, 0).Visible = gorunsun;
        }

        static string GorevMetni(Madde m, bool yapildi)
        {
            var s = new StringBuilder();
            s.AppendLine("# " + m.KisaAd + " – " + m.Baslik);
            s.AppendLine("> Hafta " + m.Hafta.No + " · " + m.Hafta.Baslik + (m.Sayfa > 0 ? " · ES_ImageProcessing_W" + m.Hafta.No + ".pdf, sayfa " + m.Sayfa : ""));
            if (!yapildi) s.AppendLine("> Durum: henüz C# sürümüne aktarılmadı.");
            s.AppendLine();
            s.AppendLine("## Görev");
            s.AppendLine(m.Gorev);
            s.AppendLine();
            s.AppendLine("## Girdiler");
            foreach (var g in m.Girdiler) s.AppendLine("- " + g);
            s.AppendLine();
            s.AppendLine("## Çıktılar");
            foreach (var c in m.Ciktilar) s.AppendLine("- " + c);
            if (m.Yazili.Length > 0)
            {
                s.AppendLine();
                s.AppendLine("## Yazılı kısım (Açıklama sekmesinde)");
                foreach (var y in m.Yazili) s.AppendLine("- " + y);
            }
            return s.ToString();
        }

        void Calistir()
        {
            if (odev == null) return;
            var b = new Baglam(odev.GirisGerekli && giris != null ? giris.Kopya() : null);
            var sure = Stopwatch.StartNew();
            Cursor = Cursors.WaitCursor;
            try
            {
                odev.Calistir(b);
            }
            catch (Exception ex)
            {
                b.Bilgi("HATA: " + ex.Message);
                b.Bilgi(ex.StackTrace);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            sure.Stop();
            SonuclariGoster(b.Sonuclar.ToArray());
            bilgiKutusu.Text = b.BilgiMetni.ToString().TrimEnd().Replace("\n", "\r\n").Replace("\r\r", "\r");
            // Test için: GI_BILGI ortam değişkeni bir dosya yolu ise sonuç bilgisi oraya da yazılır
            var bilgiDosya = Environment.GetEnvironmentVariable("GI_BILGI");
            if (!string.IsNullOrEmpty(bilgiDosya)) try { File.WriteAllText(bilgiDosya, bilgiKutusu.Text); } catch (IOException) { }
            durumSure.Text = sure.ElapsedMilliseconds + " ms";
            girisKutusu.Invalidate();
            durumMesaj.Text = sonuclar.Length == 0 ? "" : sonuclar.Length + " çıkış resmi üretildi.";
        }

        void SonuclariGoster(Sonuc[] yeni)
        {
            int onceki = seciliSonuc;
            foreach (var s in sonuclar) if (!s.Kalici && yeni.All(y => y.Resim != s.Resim)) s.Resim.Dispose();
            sonuclar = yeni;
            kucukResimler.SuspendLayout();
            while (kucukResimler.Controls.Count > 0) { var c = kucukResimler.Controls[0]; kucukResimler.Controls.RemoveAt(0); c.Dispose(); }
            for (int i = 0; i < sonuclar.Length; i++) kucukResimler.Controls.Add(KucukResim(i));
            kucukResimler.ResumeLayout();
            SonucSec(onceki < sonuclar.Length ? onceki : 0);
        }

        Control KucukResim(int i)
        {
            var p = new Panel { Width = 136, Height = 114, Margin = new Padding(3), Padding = new Padding(3), Tag = i, Cursor = Cursors.Hand };
            var r = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, Image = sonuclar[i].Resim, BackColor = Tema.ResimZemin, Cursor = Cursors.Hand };
            var l = new Label { Dock = DockStyle.Bottom, Height = 30, Text = sonuclar[i].Baslik, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 8), Cursor = Cursors.Hand, AutoEllipsis = true };
            p.Controls.Add(r);
            p.Controls.Add(l);
            EventHandler tik = (s, e) => SonucSec(i);
            p.Click += tik; r.Click += tik; l.Click += tik;
            return p;
        }

        void SonucSec(int i)
        {
            seciliSonuc = i;
            foreach (Control c in kucukResimler.Controls) c.BackColor = (int)c.Tag == i ? Vurgu : Tema.Kenar;
            foreach (Control c in kucukResimler.Controls) foreach (Control a in c.Controls) if (a is Label) { a.ForeColor = (int)c.Tag == i ? Color.White : Tema.Metin; a.BackColor = (int)c.Tag == i ? Vurgu : Tema.Kart; }
            if (i < sonuclar.Length)
            {
                cikisKutusu.Image = sonuclar[i].Resim;
                cikisBaslik.Text = "Çıkış resmi · " + sonuclar[i].Baslik + "  (" + sonuclar[i].Resim.Width + "×" + sonuclar[i].Resim.Height + ")";
            }
            else
            {
                cikisKutusu.Image = null;
                cikisBaslik.Text = "Çıkış resmi";
            }
        }

        // ───────────────────────────── Dosya işlemleri ─────────────────────────────

        bool girisOrnekten = true;

        void GirisiAyarla(Resim r, string ad, bool calistir, bool ornek = true)
        {
            girisOrnekten = ornek;
            var eski = girisKutusu.Image;
            giris = r;
            girisAdi = ad;
            girisKutusu.Image = r.Bitmap();
            if (eski != null) eski.Dispose();
            girisBaslik.Text = "Giriş resmi · " + ad + "  (" + r.Genislik + "×" + r.Yukseklik + ")";
            if (odev != null && odev.GirisGerekli && calistir) odev.GirisDegisti(r.Kopya());
            if (calistir) Calistir();
        }

        void ResimAc()
        {
            using (var d = new OpenFileDialog
            {
                DefaultExt = ".jpg",
                Filter = "Resim Dosyaları (*.BMP;*.JPG;*.JPEG;*.GIF;*.PNG)|*.BMP;*.JPG;*.JPEG;*.GIF;*.PNG|Tüm dosyalar (*.*)|*.*",
                Title = "Giriş resmini seçin",
            })
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    Bitmap yuklenen;
                    // Dosya kilitli kalmasın diye akıştan okunup kopyalanır.
                    using (var akis = File.OpenRead(d.FileName))
                    using (var img = Image.FromStream(akis))
                        yuklenen = Kucult(img);
                    string ad = Path.GetFileName(d.FileName);
                    using (yuklenen) GirisiAyarla(Resim.Bitmaptan(yuklenen), ad, true, false);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "Resim açılamadı: " + ex.Message, "Resim Aç", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        /// <summary>Çok büyük fotoğrafları, işlemler akıcı kalsın diye en uzun kenarı AzamiKenar olacak şekilde küçültür.</summary>
        Bitmap Kucult(Image img)
        {
            double oran = Math.Min(1.0, AzamiKenar / (double)Math.Max(img.Width, img.Height));
            int w = Math.Max(1, (int)Math.Round(img.Width * oran)), h = Math.Max(1, (int)Math.Round(img.Height * oran));
            var b = new Bitmap(w, h, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(b))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(img, 0, 0, w, h);
            }
            if (oran < 1) durumMesaj.Text = "Resim " + img.Width + "×" + img.Height + " boyutundan " + w + "×" + h + " boyutuna küçültüldü.";
            return b;
        }

        void CikisiKaydet()
        {
            if (cikisKutusu.Image == null) { durumMesaj.Text = "Kaydedilecek çıkış resmi yok."; return; }
            using (var d = new SaveFileDialog
            {
                Filter = "Jpeg Resmi|*.jpg|Bitmap Resmi|*.bmp|Gif Resmi|*.gif|PNG Resmi|*.png",
                FilterIndex = 4,
                Title = "Çıkış resmini kaydet",
                FileName = "cikis",
            })
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                var bicim = d.FilterIndex == 1 ? ImageFormat.Jpeg : d.FilterIndex == 2 ? ImageFormat.Bmp : d.FilterIndex == 3 ? ImageFormat.Gif : ImageFormat.Png;
                cikisKutusu.Image.Save(d.FileName, bicim);
                durumMesaj.Text = "Kaydedildi: " + d.FileName;
            }
        }

        void CikisiGiriseAktar()
        {
            if (cikisKutusu.Image == null) { durumMesaj.Text = "Aktarılacak çıkış resmi yok."; return; }
            GirisiAyarla(Resim.Bitmaptan((Bitmap)cikisKutusu.Image), "önceki çıkış", true, false);
        }

        void PikselBilgisi(ResimKutusu kutu, Point p, string ad)
        {
            int x, y;
            if (!kutu.ResimNoktasi(p, out x, out y)) { durumPiksel.Text = ""; return; }
            var c = ((Bitmap)kutu.Image).GetPixel(x, y);
            durumPiksel.Text = ad + " (" + x + ", " + y + ")   R " + c.R + "  G " + c.G + "  B " + c.B;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (odev != null) odev.Kapat();
            base.OnFormClosing(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5) { Calistir(); e.Handled = true; }
            base.OnKeyDown(e);
        }

        // ───────────────────────────── Bilgi ekranları ─────────────────────────────

        void KarsilamaGoster()
        {
            odev = null;
            GirisGorunsun(true);
            ayarPaneli.Temizle();
            aracOdev.Text = "Menüden bir hafta ve ödev seçin";
            int toplam = Katalog.TumMaddeler.Count();
            aracIlerleme.Text = OdevKayit.YapilanSayisi + " / " + toplam + " madde hazır";

            var s = new StringBuilder();
            s.AppendLine("# Görüntü İşleme Dersi Ödev Laboratuvarı");
            s.AppendLine("> Dr. Engin Şahin · ders slaytlarındaki (ES_ImageProcessing_W1–W12) ödev, araştırma ve uygulamalar");
            s.AppendLine();
            s.AppendLine("## Hazırlayanlar");
            for (int i = 0; i < Ogrenciler.GetLength(0); i++) s.AppendLine("- " + Ogrenciler[i, 0] + "   " + Ogrenciler[i, 1]);
            s.AppendLine();
            s.AppendLine("## Kullanım");
            s.AppendLine("- Üstteki menüden haftayı, açılan listeden ödevi seçin.");
            s.AppendLine("- Görev sekmesi hocanın istediğini, Ayarlar sekmesi ödevin parametrelerini, Açıklama sekmesi formül çıkarımı ve yorumları gösterir.");
            s.AppendLine("- Dosya › Resim Aç ile kendi resminizi, Dosya › Örnek Resimler ile hazır test resimlerini yükleyebilirsiniz.");
            s.AppendLine("- Ayar değişince sonuç kendiliğinden yenilenir; F5 ödevi yeniden çalıştırır.");
            s.AppendLine("- Birden çok çıkış üreten ödevlerde alttaki küçük resimlere tıklayarak büyük görünüme geçebilirsiniz.");
            s.AppendLine();
            s.AppendLine("## Haftalar");
            foreach (var h in Katalog.Haftalar)
                s.AppendLine("- W" + h.No + " · " + h.Baslik + "   (" + h.Maddeler.Count(m => OdevKayit.Yapildi(m.Id)) + "/" + h.Maddeler.Length + ")");
            s.AppendLine();
            s.AppendLine("> Tüm algoritmalar C# ile piksel düzeyinde yazılmıştır; hazır görüntü işleme kütüphanesi kullanılmamıştır.");
            MetinBicimi.Yaz(gorevKutusu, s.ToString());
            MetinBicimi.Yaz(aciklamaKutusu, "> Bir ödev seçildiğinde formül çıkarımı ve yorumlar burada görünür.");
            ayarPaneli.Not("Bir ödev seçildiğinde ayarları burada görünür.");
            sekmeler.SelectedTab = sekmeGorev;
            SonuclariGoster(new Sonuc[0]);
            bilgiKutusu.Text = "";
            durumSure.Text = "";
        }

        /// <summary>Gömülü KAYNAKLAR.txt dosyasını (fotoğrafların yazar ve lisansları) eş aralıklı yazıyla gösterir.</summary>
        void KaynaklariGoster()
        {
            string metin;
            using (var st = typeof(AnaForm).Assembly.GetManifestResourceStream("GoruntuIsleme.Resimler.KAYNAKLAR.txt"))
            using (var r = new System.IO.StreamReader(st, Encoding.UTF8)) metin = r.ReadToEnd();
            using (var f = new Form { Text = "Örnek fotoğrafların kaynakları", Width = 960, Height = 620, StartPosition = FormStartPosition.CenterParent, ShowIcon = false, MinimizeBox = false })
            {
                f.Controls.Add(new TextBox { Multiline = true, ReadOnly = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Both, WordWrap = false, Font = new Font("Consolas", 9.5f), Text = metin.Replace("\r\n", "\n").Replace("\n", "\r\n"), BackColor = SystemColors.Window });
                f.ShowDialog(this);
            }
        }

        void Hakkinda()
        {
            var s = new StringBuilder("Görüntü İşleme Dersi Ödev Laboratuvarı\nDr. Engin Şahin\n\nHazırlayanlar:\n");
            for (int i = 0; i < Ogrenciler.GetLength(0); i++) s.AppendLine("   " + Ogrenciler[i, 0] + "  –  " + Ogrenciler[i, 1]);
            s.AppendLine("\nC# · Windows Forms · .NET Framework 4.8");
            s.AppendLine("Örnek fotoğraflar serbest lisanslıdır; kaynaklar Yardım menüsünde.");
            MessageBox.Show(this, s.ToString(), "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
