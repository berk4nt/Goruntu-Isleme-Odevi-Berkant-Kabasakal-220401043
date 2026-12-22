using System.Collections.Generic;
using System.Linq;

namespace GoruntuIsleme.Cekirdek
{
    /// <summary>Bir maddenin türü: hocanın verdiği ödev, araştırma sorusu ya da derste gösterilen uygulama.</summary>
    public enum MaddeTuru { Odev, Arastirma, Uygulama }

    /// <summary>Slaytlardaki tek bir ödev / araştırma / uygulama maddesi.</summary>
    public sealed class Madde
    {
        public string Id { get; private set; }
        public MaddeTuru Tur { get; private set; }
        /// <summary>Slayttaki numara: "1", "3a", "Ek" ...</summary>
        public string No { get; private set; }
        /// <summary>Slayt PDF'indeki sayfa numarası (0 = belirtilmemiş).</summary>
        public int Sayfa { get; private set; }
        public string Baslik { get; private set; }
        /// <summary>Hocanın istediği işin özeti.</summary>
        public string Gorev { get; private set; }
        public string[] Girdiler { get; private set; }
        public string[] Ciktilar { get; private set; }
        /// <summary>Yazılı kısım: formül çıkarımı, yorum, araştırma soruları.</summary>
        public string[] Yazili { get; private set; }
        public Hafta Hafta { get; internal set; }

        public Madde(string id, MaddeTuru tur, string no, int sayfa, string baslik, string gorev,
                     string[] girdiler, string[] ciktilar, string[] yazili)
        {
            Id = id; Tur = tur; No = no; Sayfa = sayfa; Baslik = baslik; Gorev = gorev;
            Girdiler = girdiler; Ciktilar = ciktilar; Yazili = yazili;
        }

        public string TurAdi
        {
            get { return Tur == MaddeTuru.Odev ? "Ödev" : Tur == MaddeTuru.Arastirma ? "Araştırma" : "Uygulama"; }
        }

        /// <summary>"Ödev 3", "Araştırma A1" gibi kısa ad.</summary>
        public string KisaAd
        {
            get { return Tur == MaddeTuru.Odev && No == "Ek" ? "Ek ödev" : TurAdi + " " + No; }
        }

        public override string ToString() { return KisaAd + " – " + Baslik; }
    }

    /// <summary>Bir haftanın konusu ve maddeleri.</summary>
    public sealed class Hafta
    {
        public int No { get; private set; }
        public string Baslik { get; private set; }
        public string Ozet { get; private set; }
        public Madde[] Maddeler { get; private set; }

        public Hafta(int no, string baslik, string ozet, Madde[] maddeler)
        {
            No = no; Baslik = baslik; Ozet = ozet; Maddeler = maddeler;
            foreach (var m in maddeler) m.Hafta = this;
        }
    }

    public static partial class Katalog
    {
        public static IEnumerable<Madde> TumMaddeler
        {
            get { return Haftalar.SelectMany(h => h.Maddeler); }
        }

        public static Madde Bul(string id)
        {
            return TumMaddeler.FirstOrDefault(m => m.Id == id);
        }
    }
}
