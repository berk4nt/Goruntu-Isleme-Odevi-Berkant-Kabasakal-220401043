using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using GoruntuIsleme.Arayuz;

namespace GoruntuIsleme.Cekirdek
{
    /// <summary>
    /// Her ödev bu sınıftan türer. Ana form, menüden seçilen ödevin ayar panelini kurar,
    /// giriş resmini verip Calistir'i çağırır ve üretilen çıkış resimlerini gösterir.
    /// </summary>
    public abstract class Odev
    {
        public Madde Madde { get; internal set; }

        /// <summary>Ödev bir giriş resmi istiyor mu? (Kendi matrisini üreten ödevlerde false.)</summary>
        public virtual bool GirisGerekli { get { return true; } }

        /// <summary>Ödevin giriş resmini değiştirmesi için (ör. "Fotoğraf 1" düğmesi). Ana form bağlar.</summary>
        public Action<Resim, string> GirisIstegi { get; internal set; }

        /// <summary>Başka bir ödeve geçilirken ya da program kapanırken çağrılır (zamanlayıcı, kamera gibi kaynakları bırakır).</summary>
        public virtual void Kapat() { }

        /// <summary>Giriş yokken yüklenecek örnek resmin kimliği (Ornekler sınıfı).</summary>
        public virtual string VarsayilanOrnek { get { return "manzara"; } }

        /// <summary>Ayar paneline kaydırıcı, seçim kutusu, düğme gibi denetimleri ekler.</summary>
        public virtual void AyarlariKur(AyarPaneli panel) { }

        /// <summary>Asıl işlem: giriş resmini okuyup çıkışları üretir.</summary>
        public abstract void Calistir(Baglam b);

        /// <summary>Giriş resmi değişince (yeni dosya, örnek resim, ödev ilk açıldığında) çağrılır; otomatik ayarlar burada yapılır.</summary>
        public virtual void GirisDegisti(Resim giris) { }

        /// <summary>Giriş resmi üzerinde fare basılıyken sürüklenince çağrılır. true dönerse ödev (kısa gecikmeyle) yeniden çalıştırılır.</summary>
        public virtual bool GirisSurukle(int x, int y, System.Windows.Forms.MouseButtons tus) { return false; }

        /// <summary>Giriş resmi üzerinde fare bırakılınca çağrılır.</summary>
        public virtual bool GirisBirak(int x, int y, System.Windows.Forms.MouseButtons tus) { return false; }

        /// <summary>Çıkış resmi üzerinde fare basılıyken sürüklenince çağrılır.</summary>
        public virtual bool CikisSurukle(int sonuc, int x, int y, System.Windows.Forms.MouseButtons tus) { return false; }

        /// <summary>Çıkış resminde fare bırakıldı (sürüklemenin sonu). true → ödev yeniden çalışır.</summary>
        public virtual bool CikisBirak(int sonuc, int x, int y, System.Windows.Forms.MouseButtons tus) { return false; }

        /// <summary>Giriş kutusunun üzerine işaret çizer (çokgen, seçim dikdörtgeni, noktalar). k.KutuNoktasi ile resim koordinatı kutuya çevrilir.</summary>
        public virtual void GirisUzerineCiz(Graphics g, ResimKutusu k) { }

        /// <summary>Giriş resmine tıklanınca çağrılır (x, y resim pikseli). true dönerse ödev yeniden çalıştırılır.</summary>
        public virtual bool GirisTiklandi(int x, int y, System.Windows.Forms.MouseButtons tus) { return false; }

        /// <summary>Büyük çıkış kutusundaki resme tıklanınca çağrılır (sonuc: gösterilen çıkışın sırası). true dönerse yeniden çalıştırılır.</summary>
        public virtual bool CikisTiklandi(int sonuc, int x, int y, System.Windows.Forms.MouseButtons tus) { return false; }

        /// <summary>Formül çıkarımı, yorum ve araştırma metni (Açıklama sekmesinde gösterilir).</summary>
        public virtual string Aciklama { get { return Aciklamalar.Al(Madde.Id); } }
    }

    /// <summary>Bir çıkış resmi ve başlığı.</summary>
    public sealed class Sonuc
    {
        public string Baslik { get; private set; }
        public Bitmap Resim { get; private set; }
        /// <summary>true ise resim ödevde önbellekte tutulur, ana form onu atmaz (Dispose etmez).</summary>
        public bool Kalici { get; private set; }

        public Sonuc(string baslik, Bitmap resim, bool kalici = false) { Baslik = baslik; Resim = resim; Kalici = kalici; }
    }

    /// <summary>Calistir'a verilen ortam: giriş resmi ve çıkışların toplandığı yer.</summary>
    public sealed class Baglam
    {
        /// <summary>Giriş resmi (GirisGerekli false ise null olabilir).</summary>
        public Resim Giris { get; private set; }

        internal readonly List<Sonuc> Sonuclar = new List<Sonuc>();
        internal readonly StringBuilder BilgiMetni = new StringBuilder();

        internal Baglam(Resim giris) { Giris = giris; }

        /// <summary>Bir çıkış resmi ekler; ilki büyük çıkış kutusunda gösterilir.</summary>
        public void Sonuc(string baslik, Resim resim) { Sonuclar.Add(new Sonuc(baslik, resim.Bitmap())); }

        public void Sonuc(string baslik, Bitmap resim) { Sonuclar.Add(new Sonuc(baslik, resim)); }

        /// <summary>Ödevin önbellekte tuttuğu (her çalıştırmada yeniden üretilmeyen) büyük bir resmi gösterir.</summary>
        public void KaliciSonuc(string baslik, Bitmap resim) { Sonuclar.Add(new Sonuc(baslik, resim, true)); }

        /// <summary>Sonuç bilgisi kutusuna bir satır yazar (ölçümler, matris değerleri vb.).</summary>
        public void Bilgi(string satir) { BilgiMetni.AppendLine(satir); }
    }
}
