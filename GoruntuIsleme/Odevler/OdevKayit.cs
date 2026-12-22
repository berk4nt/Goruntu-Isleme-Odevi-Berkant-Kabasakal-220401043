using System;
using System.Collections.Generic;
using GoruntuIsleme.Cekirdek;

namespace GoruntuIsleme.Odevler
{
    /// <summary>
    /// Katalogdaki madde kimliklerini (ör. "w1-o1") ödev sınıflarına bağlar.
    /// Her hafta bitince o haftanın sınıfları buraya eklenir.
    /// </summary>
    public static class OdevKayit
    {
        static readonly Dictionary<string, Func<Odev>> Kayitlar = new Dictionary<string, Func<Odev>>
        {
            // W1 – Temel Kavramlar
            { "w1-o1", () => new W1.GradyanMatrisi() },
            { "w1-o2", () => new W1.DaireMatrisi() },
            { "w1-o3", () => new W1.Ornekleme() },
            { "w1-o4", () => new W1.Mozaik() },
            { "w1-o5", () => new W1.YapayBantlar() },
            { "w1-o6", () => new W1.BantGri() },
            { "w1-o7", () => new W1.BantYerDegistirme() },
            { "w1-o8", () => new W1.BitDerinligi() },

            // W2 – Piksel İşlemleri, Histogram ve Kontrast
            { "w2-a1", () => new W2.GriSaklama() },
            { "w2-a2", () => new W2.GriRenklendirme() },
            { "w2-o1", () => new W2.Parlaklik() },
            { "w2-o2", () => new W2.CiftEsikleme() },
            { "w2-o3", () => new W2.HistogramSikistirma() },
            { "w2-o4", () => new W2.HistogramKontrast() },
            { "w2-o5", () => new W2.RenkliKontrast() },
            { "w2-o6", () => new W2.BolgeDuzenleme() },
            { "w2-o7", () => new W2.KanalHistogramlari() },
            { "w2-o8", () => new W2.NoktadanRenklendirme() },
            { "w2-o9", () => new W2.GeceGorus() },
            { "w2-o10", () => new W2.RenkPaleti() },

            // W3 – Geometrik Dönüşümler
            { "w3-e1", () => new W3.EgmeFormulleri() },
            { "w3-a1", () => new W3.ShearDondurmeIliskisi() },
            { "w3-a2", () => new W3.Alias30() },
            { "w3-o1", () => new W3.TasimaAynalama() },
            { "w3-o2", () => new W3.KenarEgme() },
            { "w3-o3", () => new W3.IkiNoktaAyna() },
            { "w3-o4", () => new W3.Buyutme() },
            { "w3-o5", () => new W3.KirpmaDikdortgen() },
            { "w3-o6", () => new W3.OranliKucultme() },
            { "w3-o7", () => new W3.NoktaDondurme() },
            { "w3-o8", () => new W3.TutamacOlcekleme() },
            { "w3-o9", () => new W3.BuyutmeKarsilastirma() },
            { "w3-o10", () => new W3.MouseDondurme() },
            { "w3-o11", () => new W3.ShearIleDondurme() },
            { "w3-o12", () => new W3.AliasDondurme() },
            { "w3-o13", () => new W3.KirpmaSurukle() },

            // W4 – Perspektif Düzeltme
            { "w4-a1", () => new W4.HomojenKoordinat() },
            { "w4-o1", () => new W4.PerspektifDuzeltme() },
            { "w4-a2", () => new W4.GaussJordan() },

            // W5 – Yumuşatma Filtreleri
            { "w5-a1", () => new W5.YerindeKonvolusyon() },
            { "w5-o1", () => new W5.FiltreKarsilastirma() },
            { "w5-o2", () => new W5.FarkliAlgoritma() },
            { "w5-o3", () => new W5.BuzluCam() },
            { "w5-o4", () => new W5.GaussSigma() },
            { "w5-o5", () => new W5.NesneNet() },
            { "w5-o6", () => new W5.BlurFirca() },
            { "w5-o7", () => new W5.ModFiltresi() },
            { "w5-o8", () => new W5.PiramitCekirdek() },

            // W6 – Netleştirme
            { "w6-o1", () => new W6.UcYontemNetlestirme() },
            { "w6-o2", () => new W6.MatrisBoyutuNetlik() },
            { "w6-o3", () => new W6.NormalizasyonOdevi() },
            { "w6-o4", () => new W6.CokgenNetBulanik() },
            { "w6-o5", () => new W6.NetlestirmeFircasi() },
            { "w6-o6", () => new W6.OtomatikBolge() },

            // W7 – Kenar Bulma
            { "w7-o1", () => new W7.KenarKarsilastirma() },
            { "w7-o2", () => new W7.AciRenklendirme() },
            { "w7-o3", () => new W7.AlgoritmaGalerisi() },
            { "w7-o4", () => new W7.CompassUcMatris() },
            { "w7-o5", () => new W7.CizgiAcisi() },
            { "w7-o6", () => new W7.MatrisDizisiProgram() },
            { "w7-a1", () => new W7.DikisOyma() },

            // W8 – Morfoloji
            { "w8-o1", () => new W8.CevizFindik() },
            { "w8-o2", () => new W8.ArkaPlan() },
            { "w8-o3", () => new W8.KareArtiSablon() },
            { "w8-o4", () => new W8.ParaSayma() },

            // W9 – Aritmetik işlemler, kamera ve hareket
            { "w9-o1", () => new W9.GeceGorus() },
            { "w9-a1", () => new W9.Gamma() },
            { "w9-o2", () => new W9.YaziOkuma() },
            { "w9-a2", () => new W9.Fourier() },
            { "w9-o3", () => new W9.IkiResimToplama() },
            { "w9-o4", () => new W9.BantUrunu() },
            { "w9-o5", () => new W9.EksenAcisi() },
            { "w9-o6", () => new W9.AgacInsan() },
            { "w9-o7", () => new W9.IsikDayanikli() },
            { "w9-o8", () => new W9.Filigran() },
            { "w9-o9", () => new W9.GelismisYazi() },
            { "w9-o10", () => new W9.FotoKapan() },
            { "w9-o11", () => new W9.Yansima() },
            { "w9-o12", () => new W9.BuyukNesne() },

            // W10 – Mantıksal operatörler
            { "w10-u1", () => new W10.IkiResimMantik() },
            { "w10-e1", () => new W10.Maskeleme() },
            { "w10-o1", () => new W10.GunlukHayat() },
            { "w10-o2", () => new W10.BitDuzlemleri() },
            { "w10-o3", () => new W10.TersBitMaske() },
            { "w10-o4", () => new W10.BitKaydirma() },

            // W11 – Hough dönüşümü
            { "w11-u1", () => new W11.DogruHough() },
            { "w11-u2", () => new W11.DaireHough() },

            // W12 – Yapay sinir ağları
            { "w12-o1", () => new W12.XorYsa() },
        };

        public static bool Yapildi(string id) { return Kayitlar.ContainsKey(id); }

        public static int YapilanSayisi { get { return Kayitlar.Count; } }

        public static Odev Olustur(Madde madde)
        {
            Func<Odev> uret;
            Odev odev = Kayitlar.TryGetValue(madde.Id, out uret) ? uret() : new Yapilmadi();
            odev.Madde = madde;
            return odev;
        }
    }

    /// <summary>Henüz C# sürümüne aktarılmamış maddeler için yer tutucu.</summary>
    sealed class Yapilmadi : Odev
    {
        public override bool GirisGerekli { get { return false; } }

        public override string Aciklama { get { return ""; } }

        public override void Calistir(Baglam b)
        {
            b.Bilgi("Bu madde henüz C# sürümüne aktarılmadı.");
            b.Bilgi("Görev sekmesinde hocanın istediği girdiler ve çıktılar listelenmiştir.");
        }
    }
}
