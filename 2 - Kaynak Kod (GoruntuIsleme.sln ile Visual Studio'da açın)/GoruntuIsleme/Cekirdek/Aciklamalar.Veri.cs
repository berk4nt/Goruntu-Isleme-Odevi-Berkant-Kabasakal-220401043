// İlk sürümü web projesindeki src/modules/wN/theory.tsx açıklamalarından üretildi; artık burada düzenlenir
// (C# sürümüne özgü düzeltmeler bu dosyaya yazılır). Biçim işaretleri için bkz. Arayuz/MetinBicimi.cs
using System.Collections.Generic;

namespace GoruntuIsleme.Cekirdek
{
    public static partial class Aciklamalar
    {
        static readonly Dictionary<string, string> Metinler = new Dictionary<string, string>
        {
            { "w1-o1", @"Dijital bir gri görüntü, her elemanı bir pikselin parlaklığını tutan bir matristir. Ödevdeki A matrisinde her satır aynıdır ve sütun numarası arttıkça değer 0'dan 255'e doğru doğrusal olarak büyür:

$ A(i, j) = round( (j − 1) · Max / (n − 1) ),  j = 1 … n

Max değeri bir değişkende tutulur. Bu sayede aynı kod 255 yerine başka bir üst sınırla da çalışır. Ekranda bir piksel ancak 0…255 aralığında gösterilebildiği için, Max > 255 olduğunda değerler gösterim sırasında v · 255 / Max ile ölçeklenir. Matrisin kendisi değişmez.

Sonuçta sol kenar siyah (0), sağ kenar beyaz (255) olan yatay bir gri geçiş elde edilir. Satır sayısı yalnızca görüntünün yüksekliğini belirler." },

            { "w1-o2", @"Matrisin elemanları, merkezi (256, 256) olan bir dairenin denkleminden üretilir:

$ A(i, j) = 1  eğer  (i − 256)² + (j − 256)² < 100,  aksi halde 0

Eşitsizliğin sol tarafı (i, j) noktasının merkeze olan uzaklığının karesidir. 100 sayısı yarıçapın karesidir, yani yarıçap √100 = 10 pikseldir. 512×512'lik siyah bir zeminde çapı yaklaşık 20 piksel olan küçük beyaz bir daire oluşur. Değeri 1 olan eleman sayısı 305'tir. Bu sayı dairenin alanı πr² ≈ 314'e yakındır ama eşit değildir, çünkü yalnız tam sayı (i, j) noktaları sayılır ve eşitsizlik katıdır (<). Aynı nedenle dairenin kenarları tam yuvarlak değil, basamaklıdır.

N bir değişkene bağlandığı için merkez N/2 alınır. Böylece matris boyutu değişince daire hep ortada kalır." },

            { "w1-o3", @"Bir görüntü sayısallaştırılırken iki işlem yapılır. Örnekleme (sampling), görüntünün hangi konumlarından değer alınacağını belirler; uzamsal çözünürlüğü verir. Nicemleme (quantization), alınan her değerin hangi parlaklık seviyesine yuvarlanacağını belirler; renk derinliğini verir.

## Örnekleme

$ Yeni(x, y) = Eski(k·x, k·y)

k piksel aralıkla örneklemede her satır ve sütunda k pikselden yalnız biri alınır. 1000×1000'lik resim k=10 için 100×100 olur. Karşılaştırma kolay olsun diye her örnek k×k'lık bir blok olarak orijinal boyuta açılarak gösterilir. k büyüdükçe ayrıntılar kaybolur ve resim ""pikselli"" görünür. k=50'de yalnız 20×20 = 400 örnek kalır; nesneler zor seçilir. İnce çizgiler ve ızgaralar gibi yüksek frekanslı desenlerde örtüşme (aliasing) oluşur: desen, gerçekte olmayan kalın şeritler gibi görünür.

## Renk nicemleme

$ v' = min(255, round(v / adım) · adım)

Adım 10 iken R = 63 → 60 olur. Kanal başına 26 seviye kalır, göz farkı zor fark eder. Adım 50'de kanal başına 6 seviye (0, 50, …, 250) kalır; gökyüzü gibi yumuşak geçişlerde bantlaşma (yapay kontur çizgileri) belirgin hale gelir. Adım 100'de kanal başına yalnız 0, 100, 200, 255 seviyeleri kalır; resim posterleşir ve renkler değişir. Her sonucun altında resimdeki farklı renk sayısı gösterilir: renk sayısı hızla azalırken şekillerin hâlâ tanınabilmesi, insan gözünün şekli renkten daha önemli bulduğunu gösterir." },

            { "w1-o4", @"Önce renkli resim, insan gözünün renklere duyarlılığını hesaba katan ağırlıklı formülle griye çevrilir:

$ Gri = 0,299·R + 0,587·G + 0,114·B

Ders notlarındaki diğer formül olan basit ortalama (R+G+B)/3 da kullanılabilir. Ancak göz yeşile en duyarlı, maviye en az duyarlı olduğu için ağırlıklı formül daha doğal bir parlaklık verir.

Sonra gri resim s×s boyutlu bloklara (mozaiklere) bölünür. Her bloğun içindeki piksellerin aritmetik ortalaması alınır ve bu değer yeni resimde tek bir piksel olur:

$ M(i, j) = (1 / s²) · Σ Gri(x, y),  x ∈ [i·s, i·s+s), y ∈ [j·s, j·s+s)

Bu nedenle yeni resim s kat daha küçüktür. 640×480'lik resim s=10 için 64×48 olur. Kenarda tam dolmayan bloklar yalnız içindeki pikselleri ortalar. Mozaik resmine tıklayınca bloğun (i, j) indisi ve gri değeri görünür. Bu, slayttaki ""(4, 11) koordinatındaki mozaiğin gri değeri 110"" örneğinin aynısıdır.

Ödev 3'teki örneklemeden farkı şudur: örneklemede bloktan tek bir piksel seçilir, mozaikte bloğun ortalaması alınır. Ortalama gürültüyü ve örtüşmeyi azaltır, bu yüzden mozaik daha yumuşak görünür." },

            { "w1-o5", @"Renkli bir piksel kırmızı, yeşil ve mavi olmak üzere üç bant değeriyle saklanır. Bir bandın etkisini tek başına görmek için diğer iki bant sıfırlanır:

$ R00 = (R, 0, 0)
$ 0G0 = (0, G, 0)
$ 00B = (0, 0, B)

Kırmızı bant görüntüsü siyahtan saf kırmızıya (0,0,0)…(255,0,0) uzanan tonlardan oluşur. Bir nesne hangi bant görüntüsünde parlaksa o renk bileşenini o kadar çok içerir. Örnek manzarada gökyüzü 00B'de parlak, R00'da koyudur; kırmızı ev ise R00'da parlaktır. Beyaz bulutlar üç bantta da parlaktır, çünkü beyaz üç bileşeni de tam içerir." },

            { "w1-o6", @"Bir bandın değeri üç kanalın hepsine yazılınca o bant gri tonlarda görülür:

$ RRR = (R, R, R)
$ GGG = (G, G, G)
$ BBB = (B, B, B)

Ödev 5'teki yapay renkli görüntüyle aynı bilgiyi taşır, fakat göz parlaklık farklarını griyi renkten daha kolay ayırt eder. Bu yüzden bir bandın içeriğini incelemek için gri gösterim daha kullanışlıdır. Uydu ve tıbbi görüntülerde de her spektral bant bu şekilde ayrı bir gri görüntü olarak incelenir.

Bir nesnenin üç gri bant görüntüsündeki parlaklıklarını karşılaştırarak rengini tahmin edebilirsiniz: yeşil ağaçlar GGG'de açık, RRR ve BBB'de koyu görünür." },

            { "w1-o7", @"Bantların yerleri değiştirilirse her pikselin rengi değişir ama parlaklık yapısı ve şekiller korunur. Buna yapay renkli (false color) görüntü denir. Örneğin GRB sırasında:

$ Yeni R ← Eski G,
$ Yeni G ← Eski R,
$ Yeni B ← Eski B

Üç bandın 3! = 6 farklı sıralaması vardır (RGB orijinaldir). GRB'de yeşil ağaçlar bordoya, kırmızı ev yeşile döner. Mavi bant değişmediği halde gökyüzü mora döner, çünkü gökyüzündeki orta düzey yeşil bileşen kırmızı kanala geçer: (30, 95, 180) → (95, 30, 180). BGR'de kırmızı ile mavi yer değiştirir; mavi gökyüzü turuncu-kahverengiye, kırmızı ev maviye döner. Beyaz, siyah ve gri pikseller hiç değişmez, çünkü üç bant değeri zaten eşittir.

Uzaktan algılamada bu yöntem, gözün göremediği kızılötesi bandı görünür bir kanala yerleştirip bitki örtüsünü belirgin hale getirmek için kullanılır." },

            { "w1-o8", @"m bitlik bir piksel 2ᵐ farklı değer alabilir. 8 bitte 256 gri seviye vardır. Bit sayısını azaltmak için en anlamsız bitler atılır; seviye, sağa kaydırmayla bulunur. Ekranda göstermek için tekrar 0–255 aralığına ölçeklenir:

$ seviye = v >> (8 − m)
$ gösterim = seviye · 255 / (2ᵐ − 1)

8 ve 7 bit arasında fark gözle seçilemez. 5–6 bitte yumuşak geçişlerde ince çizgiler belirmeye başlar. 4 bit ve altında slaytta söz edilen yapay çizgisel hatlar (yanlış konturlar) açıkça görülür, çünkü komşu tonlar aynı seviyeye düşer ve geçiş basamaklara dönüşür. 1 bitte yalnız siyah ve beyaz kalır; bu, 128 eşiğiyle eşiklemeye eşdeğerdir.

Renkli görüntüde aynı işlem her kanala ayrı ayrı uygulanır. Kanal başına m bit, toplam 2³ᵐ renk demektir: 8 bitte 16,7 milyon, 4 bitte 4096, 2 bitte 64, 1 bitte 8 renk kalır. 1 bitlik RGB'de yalnız siyah, beyaz, kırmızı, yeşil, mavi, camgöbeği, eflatun ve sarı bulunur." },

            { "w2-a1", @"Gri bir resim R=G=B olacak şekilde 24 bit saklandığında her piksel için aynı değer üç kez yazılır. Bilginin üçte ikisi gereksizdir. Bunu önlemenin yolu paletli (indeksli) renk formatıdır.

8 bit BMP dosyasında başlıktan sonra 256 satırlık bir renk tablosu (palet) bulunur. Her satır 4 bayttır (B, G, R, boş). Piksel verisinde her piksel için yalnız 1 bayt tutulur ve bu bayt, paletteki rengin sıra numarasıdır. Gri resim için palet i → (i, i, i) olarak doldurulur, böylece bayt doğrudan gri değeri olur.

$ 24 bit: 54 + ⌈3·W/4⌉·4·H bayt
$ 8 bit: 54 + 1024 + ⌈W/4⌉·4·H bayt

BMP'de her satır 4 baytın katına tamamlanır (dolgu, padding). Palet sabit 1 KB yer kapladığından büyük resimlerde 8 bit dosya, 24 bit dosyanın yaklaşık üçte biri kadardır; tablodaki oran bunu doğrular. İndirilen iki dosya herhangi bir resim görüntüleyicide açılınca birebir aynı görünür. C#'ta aynı sonuç PixelFormat.Format8bppIndexed ve Bitmap.Palette ile elde edilir." },

            { "w2-a2", @"Griye çevirme, üç kanalı tek bir sayıya indirir: Gri = 0,299R + 0,587G + 0,114B. Bu işlem geri alınamaz, çünkü çok farklı renkler aynı griyi verebilir. Örneğin (255, 0, 0) kırmızı ile (0, 130, 0) yeşilin gri değerleri neredeyse aynıdır (76). Gri resimden gerçek renkleri kesin olarak bulmak mümkün değildir; yalnız tahmin edilebilir.

## 1. Sahte renk (pseudo-color)

Her gri tona sabit bir renk atanır (256 satırlık tablo). Isı kameraları ve tıbbi görüntüler bu yöntemi kullanır. Göz gri tonlar arasındaki küçük farkları zor seçer, ama renk farklarını kolay seçer. Bu yüzden sahte renk ayrıntıyı görünür kılar; yine de gerçek renkleri vermez. Sepya tablosu eski fotoğraf etkisi verir.

## 2. Kullanıcı yönlendirmeli renklendirme

Kullanıcı birkaç noktaya renk verir; algoritma bu renkleri benzer tonlu komşu bölgelere yayar. Ödev 8'de bu yöntem programlandı.

## 3. Öğrenen yöntemler (daha iyi algoritma için fikir)

Bağlantıdaki demo gibi sistemler milyonlarca renkli fotoğrafla eğitilmiş derin sinir ağları kullanır. Ağ; gökyüzü, ağaç, yüz gibi nesneleri tanır ve her nesne için en olası rengi tahmin eder. Geliştirme fikirleri: (a) resmi önce bölgelere ayırıp her bölgeye nesne türüne göre renk atamak, (b) dokuyu da hesaba katmak (çim ile asfalt aynı griyi verse de dokuları farklıdır), (c) kullanıcı noktalarını sinir ağının tahminiyle birleştirmek. Kullanıcının bir iki noktayla ağın yanlış tahminlerini düzeltebilmesi en iyi sonucu verir." },

            { "w2-o1", @"Parlaklık değişimi her kanala aynı sabitin eklenmesidir:

$ R' = R + d,
$ G' = G + d,
$ B' = B + d
$ (0'ın altı 0'a, 255'in üstü 255'e kesilir)

Histogramda bu işlem tüm grafiği d kadar sağa (d > 0) ya da sola (d < 0) kaydırır. Grafiğin şekli değişmez, yani kontrast artmaz. Taşan değerler sınırda kesildiği için 255'e ya da 0'a yığılma oluşur: açık bölgeler tamamen beyaza, koyu bölgeler siyaha döner ve oradaki ayrıntı kaybolur. Bu kayıp geri alınamaz; +100 yapıp sonra −100 yapmak orijinali vermez.

Sürgü her hareket ettiğinde 256 elemanlı bir dönüşüm tablosu (LUT) yeniden hesaplanır ve her piksel bu tablodan okunur. Böylece toplama ve sınır kontrolü piksel başına değil, ton başına bir kez yapılır; resim sürgüyle akıcı biçimde değişir." },

            { "w2-o2", @"Klasik eşiklemede tek bir eşik vardır: değer eşikten büyükse beyaz, değilse siyah. Bu ödevdeki bant eşiklemede iki sınır kullanılır ve aradaki değerler korunur:

$ f(x, y) = g(x, y)  eğer  Alt ≤ g(x, y) ≤ Üst,
$ aksi halde 0

Sürgüler histogramın altına aynı ölçekte yerleştirildi. Böylece hangi tepenin (hangi nesnenin tonlarının) dışarıda bırakıldığı doğrudan görülür. Histogram, sınırın nereye konacağına karar vermemizi sağlar: iki tepe arasındaki çukura konan sınır, iki nesne grubunu birbirinden ayırır.

Renkli modda aynı işlem her kanala kendi sınırlarıyla ayrı ayrı uygulanır. Bir pikselin kırmızısı sınırlar içindeyse kırmızı bileşeni kalır, dışındaysa yalnız o bileşen sıfırlanır. Bu nedenle sonuçta renkler değişebilir; örneğin mavi sınırı daraltılınca gökyüzü koyulaşırken kırmızı ev olduğu gibi kalır. Üç kanal histogramı, belirli bir renk aralığındaki nesneyi ayırmak için gri histogramdan daha fazla bilgi verir." },

            { "w2-o3", @"Sıkıştırma, kontrast germenin tersidir: 0–255 aralığının tamamı daha dar bir [Alt, Üst] aralığına doğrusal olarak ölçeklenir.

$ Y = X · (Üst − Alt) / 255 + Alt

a) Tek sürgü (Alt = 0): sürgü 180'e çekilince eski 255 artık 180 olur, 128 ise 90'a iner. Beyazlar griye döner ve resim koyulaşır. b) Çift sürgü: resim hem alttan hem üstten sıkışır. Siyahlar da griye döner ve tüm tonlar orta bölgede toplanır, yani resmin kontrastı düşer.

Yenilenen histogramda çubukların daralan aralığa sıkıştığı ve sayılarının azaldığı görülür, çünkü 256 farklı ton daha az sayıda tona eşlenir. Bu nedenle sıkıştırılmış resmi tekrar germek orijinali tam olarak geri getirmez. c) Sonuç resmine tıklayınca noktanın X, Y koordinatı ve R, G, B değeri (MouseDown/MouseMove olayları) ile işlemden önceki değeri gösterilir. Örneğin tek sürgüde 180 seçiliyken önceki değeri 200 olan bir piksel 200 · 180/255 ≈ 141 olur." },

            { "w2-o4", @"Düşük kontrastlı bir resmin histogramı dar bir aralıkta toplanır. Kontrastı artırmak için bu aralık [X1, X2], tüm ton aralığına [0, 255] gerilir (ders notu s.46):

$ Y = (X − X1)(Y2 − Y1) / (X2 − X1) + Y1,
$ Y1 = 0, Y2 = 255

Histogram grafiği 512 piksel genişliğinde çizildi ve ekranda kutuya sığacak biçimde ölçeklendi. Tıklanan noktanın x koordinatı, ton değerine çevrilmeden önce ölçeklenir: ton = x · 256 / genişlik. Slayttaki ""Ölçek = 255/400"" uyarısı bu yüzden önemlidir; bu programda genişlik ne olursa olsun ölçek otomatik hesaplanır.

Gerilen histogramda çubuklar arasında boşluklar oluşur. Bunun nedeni, dar aralıktaki az sayıda tonun geniş aralığa dağılmasıdır. Örneğin 60 ile 199 arasındaki 140 ton 256 tona yayılınca bazı tonlar hiç kullanılmaz; slaytta bunun resmi ""noktalı"" gösterebileceği belirtilir.

Otomatik sınır (s.44): uçlarda birkaç tane aykırı piksel varsa sınırlar 0 ve 255'e dayanır ve germe etkisiz kalır. Bu yüzden piksel sayısı en yüksek tepenin 1/100'ünden az olan tonlar sınır hesabında sayılmaz." },

            { "w2-o5", @"## a) Kanal bazlı histogram kontrastı

Her kanalın histogramı ayrı çizilir ve her kanal kendi [alt, üst] sınırlarıyla 0–255'e gerilir (6 değer). Kontrast artar; ancak her kanal farklı oranda gerildiği için kanalların birbirine oranı, yani renk tonu da değişir. Örneğin mavi kanalı dar bir aralıktaysa en çok o gerilir ve resim maviye kayar ya da mevcut mavi kayması düzelir. Bu, fotoğrafçılıktaki otomatik beyaz dengesinin temelidir. Resmin renk kayması varsa bunu düzeltir, yoksa yeni bir renk kayması oluşturabilir.

İyi bir renkli kontrast için ne yapılabilir? (1) Üç kanala ortak sınır uygulamak (galerideki ""ortak sınırlarla"" sonucu): tonlar ve renk dengesi korunur, yalnız kontrast artar. (2) Daha iyisi, rengi parlaklıktan ayırmaktır. Resim parlaklık–renk uzayına (YCbCr veya HSV) çevrilir, yalnız parlaklık (Y veya V) kanalı gerilir ve geri çevrilir. Böylece renkler kaymadan kontrast artar. (3) Aykırı piksellerin sınırları bozmaması için otomatik sınırda yüzdelik kesme kullanılmalıdır.

## b) Hazır formül (ders notu s.53)

$ F = 259(C + 255) / (255(259 − C)),
$ R' = F(R − 128) + 128 (G, B için aynı)

Formül her tonu 128'den uzaklaştırır (C > 0) ya da 128'e yaklaştırır (C < 0). Histograma bakmadığı için resmin gerçek ton aralığını bilmez. Karanlık örnek resimde tonlar zaten 128'in altında olduğundan formül onları daha da 0'a iter; resim kararır ve ayrıntı kaybolur. Histogram yöntemi ise tonları resmin gerçek aralığına göre gerdiği için karanlık resimde çok daha iyi sonuç verir. Formül, tonları ortada toplanmış resimler için hızlı ve pratik bir çözümdür. Slayttaki uyarıyla aynı sonuca ulaşıyoruz: sınırların grafikle belirlenmesi daha iyi sonuç verir." },

            { "w2-o6", @"a) Resme tıklanan her nokta çokgenin bir köşesi olur. Köşeler kesikli çizgiyle birleştirilir; siyah ve beyaz kesikler iç içe çizildiği için çizgi her renkli zeminde görünür. İlk noktaya tekrar tıklamak ya da sağ tıklamak bölgeyi kapatır. Ardından bölgenin içi için 1, dışı için 0 olan bir maske üretilir ve parlaklık, kontrast ve R/G/B değişimi yalnız maskesi 1 olan piksellere uygulanır.

Kontrastın histogram yönteminde yalnız bölgenin içindeki piksellerin histogramı çizilir. Bu yüzden sınırlar tüm resme değil, seçilen bölgenin tonlarına göre belirlenir.

## b) Nokta çokgenin içinde mi? Işın atma (ray casting) yöntemi

Noktadan sağa doğru sonsuza giden yatay bir ışın düşünelim. Bu ışın çokgenin kenarlarını kaç kez keser? Çokgen kapalı olduğu için, ışın her kenarı geçtiğinde içeriden dışarıya ya da dışarıdan içeriye geçer. Işının sonu kesinlikle dışarıdadır. Bu yüzden:

$ Kesişme sayısı TEK ise nokta İÇERİDE, ÇİFT ise DIŞARIDA

Her kenar (A, B) için iki kontrol yapılır. Önce kenarın noktanın y seviyesini kesip kesmediğine bakılır: A ile B'den biri noktanın üstünde, diğeri altında olmalıdır (A.y > py ≠ B.y > py). Kesiyorsa, kesişme noktasının x koordinatı iki noktadan geçen doğru denkleminden bulunur:

$ x_kesişme = A.x + (py − A.y) · (B.x − A.x) / (B.y − A.y)

Eğer px < x_kesişme ise kesişme noktanın sağındadır, yani ışın bu kenarı keser ve sayaç bir artar. Kontrolde bir uçta ≤, diğer uçta < kullanıldığı için ışın tam bir köşeden geçtiğinde o köşe iki kez sayılmaz. Yöntem içbükey (girintili) çokgenlerde de doğru çalışır. Bölge kapandıktan sonra resme tıklayarak noktanın içeride mi dışarıda mı olduğunu deneyebilirsiniz." },

            { "w2-o7", @"Renkli resmin her kanalı ayrı bir gri resim gibi düşünülüp histogramı çıkarılır. Üç histogram üst üste çizilince çakışan bölgeler (ekleyici karışım) beyaz, sarı veya camgöbeği görünür.

## Bu bilgiler nerelerde kullanılır?
- Pozlama kontrolü: histogram sola yığılmışsa resim karanlık (az pozlanmış), sağa yığılmışsa patlamış; 255'te yığılma varsa o bölgede ayrıntı yok.
- Beyaz dengesi ve renk kayması: R, G, B ortalamaları belirgin farklıysa resimde renk kayması vardır (akkor ışıkta sarı, gölgede mavi). Kanal ortalamalarını eşitlemek kaymayı düzeltir (gri dünya varsayımı).
- Kontrast ayarı: histogram genişliği kontrastı gösterir; Ödev 4 ve 5'teki germe sınırları buradan seçilir.
- Eşik seçimi ve bölütleme: iki tepe arasındaki çukur, nesneyi zeminden ayıran eşiktir.
- Renge göre nesne bulma: yeşil kanalda yüksek, diğerlerinde düşük değerler bitki örtüsünü; mavi kanalda yüksek değerler gökyüzü ve suyu gösterir.
- Resim karşılaştırma ve arama: histogramlar konumdan bağımsızdır; benzer histogramlı resimler benzer içeriklidir (W8'deki yazı-tura tespiti bu fikre dayanır).

Sonuç bilgisindeki ""otomatik yorum"", tablodaki istatistiklerden bu kurallara göre üretilir." },

            { "w2-o8", @"Bir pikselin rengi iki bileşene ayrılabilir: parlaklık (Y) ve renk farkları (Cb, Cr). Eski fotoğrafta parlaklık zaten vardır, eksik olan yalnız Cb ve Cr'dir. Algoritma bu yüzden parlaklığı resmin kendisinden alır, renk farklarını ise kullanıcının verdiği noktalardan tahmin eder. Böylece resmin tüm ayrıntıları korunur.

$ Y = 0,299R + 0,587G + 0,114B,
$ Cb = 0,5B − 0,1687R − 0,3313G,
$ Cr = 0,5R − 0,4187G − 0,0813B

Her piksel için her noktanın bir etki ağırlığı hesaplanır:

$ w_k = 1 / [ (d_k / S)² + (Δgri_k / T)² ]²

Burada d_k piksel ile k. nokta arasındaki uzaklık, Δgri_k ise ikisinin gri tonları arasındaki farktır. Pikselin Cb ve Cr değeri, noktaların Cb ve Cr değerlerinin bu ağırlıklarla ortalamasıdır. Ardından (Y, Cb, Cr) tekrar RGB'ye çevrilir.
- Konum etkisi (S): büyük seçilirse bir noktanın rengi resmin uzak yerlerine de ulaşır.
- Ton benzerliği (T): küçük seçilirse renk yalnız noktayla aynı tondaki bölgelere yayılır. Bu, nesne sınırlarında renklerin birbirine taşmasını önler: koyu ağaçtan alınan yeşil, açık gökyüzüne geçmez.

Sınırlamalar: aynı gri tonda fakat farklı renkte iki komşu nesne (yeşil yaprak ile benzer parlaklıktaki kırmızı meyve) ayrılamaz. Bu durumda o bölgeye ayrıca nokta konmalıdır. Örnek resimlerle denerken ""Orijinalden 10 nokta"" düğmesi gerçek renkleri kullanır ve ortalama hata, algoritmanın gerçeğe ne kadar yaklaştığını gösterir." },

            { "w2-o9", @"Gece çekiminde histogram 0'a yakın dar bir aralıkta toplanır. Yalnız parlaklık eklemek histogramı sağa kaydırır ama tonlar yine birbirine yakın kalır; resim gri ve soluk görünür. Bu yüzden önce tonları birbirinden uzaklaştırmak, yani kontrastı artırmak gerekir. Algoritma üç adımdan oluşur.

## 1. Otomatik kontrast sınırları

Tepenin 1/100'ünden az pikseli olan uç tonlar atlanarak X1 ve X2 bulunur. [X1, X2] aralığı [0, 255]'e gerilir. Sınırlar histograma tıklanarak ya da sürgülerle elle de değiştirilebilir.

## 2. Ortadan bükme (çoklu doğrusal germe)

Eğri üç noktadan geçen iki doğru parçasıdır (ders notu s.51):

$ (X1, 0) → (M, M') → (X2, 255),
$ y = (b_(i+1) − b_i)/(a_(i+1) − a_i) · (x − a_i) + b_i

M' > M seçilince, yani orta nokta yukarı kaydırılınca, sol parçanın eğimi artar: karanlık tonlar açılır ve birbirinden uzaklaşır. Sağ parçanın eğimi azalır: zaten açık olan tonlar birbirine yaklaşır. Ödevde istenen ""aşağıdaki renkleri açma, yukarıdakileri birbirine yaklaştırma"" işlemi budur. Başlangıçta M histogramın medyanına, M' ise 150'ye konur. Mavi eğri histogramın üzerinde gösterilir.

## 3. Bölgesel ışık artırma

Resmin bazı bölgeleri diğerlerinden daha karanlık olabilir; örneğin pencereden ışık alan oda köşesine göre diğer köşe. Sürüklenerek seçilen bölgede pikseller (1 + kazanç) ile çarpılır. Toplama yerine çarpma kullanıldığı için renk oranları korunur ve siyah gerçekten siyah kalır. Kenarlarda 25 piksellik geçiş bölgesinde etki yavaş yavaş azalır, böylece bölge sınırı görünmez.

Sınırlama: çok karanlık resimde az sayıda ton olduğundan germe sonrası bantlaşma ve gürültü artar. Gerçek gece görüş cihazları bu yüzden ışığı elektronik olarak yükseltir (ışık çoğaltıcı tüp). Yazılımla iyileştirmenin sınırı, sensörün yakaladığı bilgi kadardır." },

            { "w2-o10", @"24 bit renkte her kanal 256 değer alır, toplam 256 × 256 × 256 = 16.777.216 renk vardır. (Slayttaki 255³ = 16.581.375 sayısı 0 değerini saymaz; 0 da bir değer olduğundan doğrusu 256³'tür.) Bu renklerin her birini tam bir kez göstermek için üç boyutlu renk küpü iki boyuta açılır. Mavi değerinin her biri için 256×256'lık bir karo çizilir (yatay R, dikey G) ve 256 karo 16×16 ızgaraya dizilir:

$ x = (B mod 16)·256 + R,
$ y = ⌊B / 16⌋·256 + G
$ →
$ 4096 × 4096 = 16.777.216 piksel

Tersine, tıklanan (x, y) noktasından renk doğrudan bulunur: R = x mod 256, G = y mod 256, B = ⌊y/256⌋·16 + ⌊x/256⌋. Büyük resim ekranda küçültülerek gösterildiği için hassas seçim yan taraftaki tek karodan yapılır. Mavi sürgüsü karoyu değiştirir.

Ton şeridi, seçilen rengi beyaz ve siyahla karıştırarak açıktan koyuya tüm tonlarını üretir:

$ t < ½:  C' = 255 + (C − 255)·2t
$ t ≥ ½:  C' = C·(1 − (2t − 1))

""Bu rengi kaydet"" seçilen rengi kişisel palete ekler. Palet %APPDATA%\GoruntuIsleme\kisisel_palet.txt dosyasında tutulduğu için program kapatılsa da kaybolmaz. Palet kutusuna tıklamak rengi tekrar seçer, sağ tık siler." },

            { "w3-e1", @"Eğme (shear) işleminde bir eksendeki kayma miktarı, diğer eksendeki konumla doğru orantılıdır. Sabit kalan kenar, kaymanın sıfır olduğu doğrudur. Bu yüzden formüle o kenarın koordinatı referans olarak girer. Resim koordinatlarında y aşağı doğru arttığı için üst kenar y = 0, alt kenar y = H − 1 satırıdır.

$ Üst kenar sabit:  x2 = x1 + b·y1
$ y2 = y1
$ Alt kenar sabit:  x2 = x1 + b·(y1 − (H − 1))
$ y2 = y1
$ Sol kenar sabit:  x2 = x1
$ y2 = b·x1 + y1
$ Sağ kenar sabit:  x2 = x1
$ y2 = b·(x1 − (W − 1)) + y1

b'nin işareti kayma yönünü belirler: +X için b > 0, −X için b < 0 (slayttaki x2 = x1 − b·y1 formülü). Eğilen resim tuvalden taşar. Tuval genişletilmezse taşan pikseller kaybolur. Genişletilirse yeni genişlik W + |b|·(H − 1) olur. Uygulama hedef pikselden kaynağa doğru ters formülle çalışır (x1 = x2 − b·y2), böylece hiç boşluk kalmaz." },

            { "w3-a1", @"Slayttaki üç adım matris olarak yazılabilir:

$ A = [1  −tan(θ/2); 0  1]
$ (x yönünde kaydırma)
$ B = [1  0; sinθ  1]
$ (y yönünde kaydırma)
$ A·B·A = R(θ) = [cosθ  −sinθ; sinθ  cosθ]

Çarpımı açalım (t = tan(θ/2), s = sinθ):

$ B·A = [1  −t; s  1 − s·t]
$ A·(B·A) = [1 − s·t
$ −t − t(1 − s·t);
$ s
$ 1 − s·t]

Yarım açı özdeşlikleri kullanılır: s = 2·sin(θ/2)cos(θ/2) ve t = sin(θ/2)/cos(θ/2). Buradan:

$ s·t = 2·sin²(θ/2) = 1 − cosθ
$ ⇒  1 − s·t = cosθ
$ −t − t·cosθ = −t(1 + cosθ) = −tan(θ/2)·2cos²(θ/2) = −sinθ

Dolayısıyla A·B·A tam olarak döndürme matrisidir. Bağlantı şöyle bulunur: döndürme matrisinin determinantı 1'dir. Bu matris, determinantı 1 olan üç üçgen matrisin çarpımına ayrılabilir. Bunun için çarpım R(θ)'ya eşitlenir ve bilinmeyen kaydırma katsayıları (a, b, a) çözülür. Köşegen elemandan 1 + a·b = cosθ, alt sol elemandan b = sinθ bulunur. Buradan a = (cosθ − 1)/sinθ = −tan(θ/2) çıkar.

Avantajı şudur: her kaydırma adımında bir satır (ya da sütun) yalnız kaydırılır, sıkıştırılmaz. Kaynak satırın her pikseli hedefte ayrı bir piksele düşer. Bu yüzden ileri eşlemede bile boşluk oluşmaz. Matris kutularında çarpımın, seçilen her açıda döndürme matrisiyle aynı çıktığı görülebilir. Açı ±90°'yi geçerse tan(θ/2) çok büyür. Bu durumda önce 90°'lik tam bir çevirme yapılıp kalan açı kaydırmayla döndürülür." },

            { "w3-a2", @"Üç kaydırma yöntemi kuramsal olarak boşluksuzdur, çünkü her adımda bir satırın bütün pikselleri aynı miktarda kayar. Kayma miktarı tam sayıya yuvarlanınca da satırdaki pikseller yan yana kalır. Boşluk, ancak iki farklı kaynak piksel aynı hedefe düşerse oluşur. Slayttaki kodda bunun nedeni yuvarlamadır.

Kod her adımdan sonra Convert.ToInt16(double) çağırıyor. Bu fonksiyon .NET'te bankacı yuvarlaması (round half to even) yapar: 2,5 → 2, 3,5 → 4. Ayrıca 2. adımda kayma, satır numarasına değil yuvarlanmış x2'ye bağlıdır. Böylece aynı sütundaki pikseller farklı miktarlarda kayar ve düzen bozulur.

$ θ = 30°  ⇒  sin θ = 0,5
$ (tam olarak)

30°'de sinθ tam olarak 0,5'tir. Bu yüzden 2. adımda sinθ·(x2 − x0) değerinin yarısı tam ,5 ile biter. Bu değerler bankacı yuvarlamasıyla bir aşağı, bir yukarı yuvarlanır. Yan yana iki sütun aynı kaymayı alıp üst üste biner, bir sonraki sıra ise boş kalır. Başka açılarda değerler ,5'e tam denk gelmez; bu yüzden sorun görünmez ya da birkaç pikselle sınırlı kalır.

Uygulamadaki tablo bunu sayılarla gösterir. 30° satırında yalnız Convert.ToInt16 sütununda binlerce boşluk vardır. Yuvarlama ⌊v + 0,5⌋ (hep yukarı) yapılınca boşluklar neredeyse sıfıra iner. Kesin çözüm ters eşleme kullanmaktır. Diğer bir çözüm, her kaydırmada kaymayı pikselin x'ine değil yalnız satır numarasına bağlamaktır." },

            { "w3-o1", @"Taşımada her piksel aynı vektörle kaydırılır: x2 = x1 + Tx, y2 = y1 + Ty. Fareyle yapılan iki tıklama bu vektörü verir: Tx = x_(ikinci) − x_(birinci). Sürüklemede ise basılan nokta ile farenin o anki konumu arasındaki fark her harekette yeniden hesaplanır. Resim her seferinde orijinalden çizilir. Böylece tuval dışına çıkıp geri gelen kısımlar kaybolmaz.

Açılı eksene göre aynalama formülü (s.14) şöyle çıkarılır. Eksen (x0, y0)'dan geçer ve x ekseniyle θ açısı yapar.

$ Eksen yön vektörü: u = (cosθ, sinθ)
$ normal: n = (sinθ, −cosθ)
$ Noktanın eksene işaretli uzaklığı:  Δ = (x1 − x0)·sinθ − (y1 − y0)·cosθ
$ Yansıma = noktayı normal boyunca 2Δ geri götürmek:  P2 = P1 − 2Δ·n
$ x2 = x1 − 2Δ·sinθ
$ y2 = y1 + 2Δ·cosθ

Kontrol: θ = 90° iken (dikey eksen) Δ = x1 − x0 ve x2 = −x1 + 2x0 olur. θ = 0° iken Δ = −(y1 − y0) ve y2 = −y1 + 2y0 olur. İkisi de slayttaki dikey ve yatay aynalama formülleriyle aynıdır." },

            { "w3-o2", @"Hangi kenarın tutulduğu, farenin basıldığı noktanın en yakın kenarına göre bulunur. Kenar bölgesi resmin kısa kenarının %14'ü kadardır. Üst/alt kenar yatay sürüklenince x yönünde, sol/sağ kenar dikey sürüklenince y yönünde eğme yapılır. Karşı kenar sabit kalır. Fare d piksel hareket ettiyse katsayı b = d / H (ya da d / W) olur.

Kayıpsız ardışık işlem: her eğme bir 3×3 afin matrisle gösterilir. Yeni işlem önceki matrisle çarpılır: M = Eᵧₑₙᵢ · Mₑₛₖᵢ. Ekrandaki resim her seferinde orijinal resim ve birikmiş M kullanılarak yeniden üretilir. Önceki adımda tuvalden taşan pikseller, eğilmiş resimden değil orijinalden okunduğu için sonraki adımlarda geri gelebilir. Ardışık interpolasyon bulanıklığı da birikmez." },

            { "w3-o3", @"Tıklanan P1(x1, y1) ve P2(x2, y2) noktalarından geçen doğrunun açısı ve eğimi (s.15–20):

$ m = (y2 − y1) / (x2 − x1)
$ θ = atan2(y2 − y1, x2 − x1)
$ Δ = (x − x1)·sinθ − (y − y1)·cosθ
$ x' = x − 2Δ·sinθ
$ y' = y + 2Δ·cosθ

Eğim yerine atan2 kullanılır. Böylece dikey doğrularda (x2 = x1) sıfıra bölme hatası oluşmaz. Eksen olarak P1 noktası kullanılır, açılı eksen formülü aynen uygulanır. Uygulama, her hedef piksel için kaynak pikseli aynı formülle bulur (aynalama kendi tersidir, M⁻¹ = M). Bu yüzden sonuçta delik oluşmaz. Eksenin dışında kalan bölgeler tuval dışına taşabilir. ""Tuvali genişlet"" seçeneği bunları da gösterir." },

            { "w3-o4", @"Slayttaki büyütme kodu ileri eşleme yapar: x2 = x1·k. k = 2,5 iken kaynak pikseller hedefte 0, 2,5 → 3, 5, 7,5 → 8 … konumlarına düşer. Aradaki sütun ve satırlara hiç değer atanmaz, yani resim ızgara şeklinde boşluklu görünür. Boşluk oranı yaklaşık 1 − 1/k² kadardır.

Çözüm 1 – ters eşleme: döngü hedef resmin pikselleri üzerinde kurulur ve her hedef piksel için kaynak hesaplanır.

$ x1 = x2 / k,
$ y1 = y2 / k
$ →
$ en yakın kaynak piksel

Her hedef pikselin bir değeri olur. Bu, slayttaki tam sayı katlı piksel çoğaltmanın (x2 = x1·k + i) her oran için geçerli genellemesidir.

Çözüm 2 – çift doğrusal interpolasyon: kaynak konum ondalıklı kalır. Hedef değer, çevresindeki dört pikselin uzaklıkla ters orantılı ağırlıklı ortalamasıdır. Basamaklanma yerine yumuşak geçişler oluşur." },

            { "w3-o5", @"Kırpma algoritması (slayt s.61'de geliştirilmesi istenen):
- 1. İki köşe (xa, ya), (xb, yb) alınır. Hangisinin önce tıklandığı önemli değildir: x0 = min(xa, xb), x1 = max(xa, xb). y için de aynı işlem yapılır.
- 2. Koordinatlar resim sınırlarına kırpılır: x0 ≥ 0, x1 ≤ W − 1.
- 3. Yeni resim (x1 − x0 + 1) × (y1 − y0 + 1) boyutunda oluşturulur.
- 4. Her hedef piksel için Çıkış(x, y) = Giriş(x + x0, y + y0) atanır. Bu, −x0, −y0 kadar bir taşımadır; dışarıda kalanlar atılır.

$ x2 = x1 − x0,
$ y2 = y1 − y0
$ (0 ≤ x2 < genişlik, 0 ≤ y2 < yükseklik)

Uygulamada satırlar tek tek kopyalanır (her satır bellekte ardışık olduğu için). Ekrandaki gösterim ölçeklendiği için fare koordinatları önce ölçek oranıyla resim koordinatına çevrilir." },

            { "w3-o6", @"Oran r (örneğin %70 → r = 0,7) için yeni boyut W' = round(W·r), H' = round(H·r) olur.

Piksel değiştirme: her hedef piksel için tek bir kaynak piksel seçilir: x1 = ⌊x2 / r⌋. r = 0,5 iken bu ""bir piksel atla"" yöntemidir. Kesirli oranda bazen 1, bazen 2 piksel atlanır. İnce çizgiler kaybolabilir ya da kesik kesik görünebilir (ızgara örneğinde açıkça görülür).

Piksel interpolasyonu (alan ortalaması): her hedef piksel, kaynakta 1/r × 1/r boyutunda bir kareyi temsil eder. %70'te bu 1,43 × 1,43 pikseldir. Bu karenin üzerine düşen kaynak piksellerin, kareye giren alanlarıyla ağırlıklandırılmış ortalaması alınır.

$ Çıkış(x2, y2) = Σ Giriş(i, j)·A(i, j) / Σ A(i, j)
$ A = piksel ile karenin kesişim alanı

r = 0,5'te bu, slayttaki 2×2 bloğun ortalamasıyla aynıdır. Hiçbir kaynak piksel atlanmadığı için ince çizgiler kaybolmaz, gri tonla temsil edilir." },

            { "w3-o7", @"Tıklanan (x0, y0) noktası etrafında θ açısıyla döndürme (s.46):

$ x2 = (x1 − x0)·cosθ − (y1 − y0)·sinθ + x0
$ y2 = (x1 − x0)·sinθ + (y1 − y0)·cosθ + y0

y ekseni aşağı baktığı için pozitif açı ekranda saat yönünde döndürür. Uygulama bu formülün tersini kullanır. Her hedef piksel −θ ile döndürülerek kaynaktaki karşılığı bulunur, böylece alias boşlukları oluşmaz. Döndürme sonrası işaret kalkar. Yeni bir döndürme için tekrar tıklanır. Art arda döndürmeler, bir öncekinin sonucuna uygulanır." },

            { "w3-o8", @"Seçim çerçevesinin 8 tutamacı vardır. Sürükleme sırasında tutulan tutamacın karşısındaki kenar ya da köşe sabit kalır.
- Kenar ortaları: yalnız bir eksen değişir. Örneğin sağ kenarda sx = (x_(fare) − xₛₒₗ) / W, sy = 1.
- Köşeler: orantı korunur: s = max(yeniW / W, yeniH / H), sx = sy = s.

$ x2 = x_(sabit) + (x1 − x_(sabit))·sx
$ y2 = y_(sabit) + (y1 − y_(sabit))·sy

Sürükleme sırasında yalnız çerçeve çizilir. Bırakınca resim, çift doğrusal interpolasyonla yeni boyuta ölçeklenir. Ölçekleme her seferinde orijinal resimden yapılır, kalite kaybı birikmez." },

            { "w3-o9", @"Piksel değiştirme (çoğaltma) her pikseli k×k'lık aynı renkte bloğa çevirir: x2 = x1·k + i, i = 0…k−1. Hesaplama çok hızlıdır, renkler aynen korunur ve yeni renk oluşmaz. Ancak büyüdükçe kenarlar basamaklı (merdiven, ""pikselleşme"") görünür. Eğik çizgiler testere dişine döner.

Piksel interpolasyonu blokların arasında renkleri doğrusal olarak geçirir. Kenarlar yumuşaktır, basamak görünmez. Fakat keskin kenarlar bulanıklaşır ve orijinalde olmayan ara renkler oluşur. Hesaplama daha uzundur (her piksel için 4 komşu ve 3 çarpma).

Sonuç: grafik/metin gibi keskin kenarlı ve az renkli resimlerde piksel değiştirme, fotoğraflarda interpolasyon daha iyi sonuç verir. Yakın plan kutularında aynı bölge yan yana gösterilir. Bu, sonuç resimlerini Paint'te büyütüp incelemenin karşılığıdır." },

            { "w3-o10", @"Farenin basıldığı nokta ile resim merkezi arasındaki açı atan2 ile bulunur. Her harekette fark açı hesaplanır:

$ θ = atan2(y − y0, x − x0) − atan2(y_(bas) − y0, x_(bas) − x0)

Sürükleme sırasında yalnız resmin dört köşesi döndürülür ve sarı çerçeve olarak çizilir. Bu, her harekette milyonlarca pikseli döndürmekten çok daha hızlıdır. Fare bırakılınca resim aynı açıyla döndürülür. Tuval boyutu değişmediğinden köşeler dışarıda kalır ve görünmez." },

            { "w3-o11", @"İlk kaydırma adımında resmin üst kenarı (y − y0 = −H/2) sağa doğru tan(θ/2)·H/2 kadar kayar, alt kenar aynı miktarda sola kayar. Köşelerdeki kayma miktarı d olarak verilirse açı buradan bulunur:

$ d = tan(θ/2)·H/2
$ ⇒
$ θ = 2·atan(2d / H)

H = 400 piksel ve d = 50 iken θ ≈ 28,07°'dir. Kullanıcı açı girmez. Köşelerin kaç piksel kayacağını seçer ve resim üç kaydırma adımıyla (sağa → aşağı → sağa) döndürülür. Resim önce köşegeni kadar büyük bir tuvalin ortasına yerleştirilir. Böylece tekrar tekrar döndürüldüğünde hiçbir parça tuval dışına taşmaz. Butona basıldıkça dönüş birikir." },

            { "w3-o12", @"a) Alias giderme: önce slayttaki geometrik (ileri) döndürme yapılır. Sonra hiç yazılmamış hedef pikseller bulunur. Boşluk sayılan piksel, saydam kalmış ve 8 komşusundan en az 5'i dolu olandır. Böylece resmin dışındaki zemin boşluk sayılmaz. Her boşluğa dolu komşularının ortalama rengi atanır. Bu, slayttaki ikinci yöntemin (komşu piksellerin ağırlıklı ortalaması) basit bir uygulamasıdır. Karşılaştırma için ters eşleme ve çift doğrusal interpolasyon sonucu da gösterilir.

b) Köşeden kaydırmayla döndürme: üç kaydırma formülünde x0 = y0 = 0 alınır, yani dönme sol üst köşe etrafında olur.

$ x' = x − tan(θ/2)·y
$ y' = sinθ·x' + y
$ x'' = x' − tan(θ/2)·y'

Köşe etrafındaki dönüşte resmin büyük kısmı negatif koordinatlara gider. Taşanların kaybolmaması için önce dört köşenin her adımdaki konumları hesaplanır. Bunların en küçük x ve y değerleri kadar bir taşıma (ofset) eklenir. Tuval de en büyük değerlere göre büyütülür. Sonuçta resmin tamamı görünür." },

            { "w3-o13", @"Fare basıldığında başlangıç köşesi kaydedilir. Hareket ettikçe karşı köşe farenin konumuna güncellenir ve seçim çerçevesi her harekette yeniden çizilir. Çerçevenin dışı karartılır. Fare bırakılınca Ödev 5'teki kırpma algoritması bu iki köşeyle çalışır.

Fare tuvalin dışına çıksa bile işaretçi yakalama (pointer capture) sayesinde olaylar gelmeye devam eder. Koordinatlar resim sınırlarına kırpılır." },

            { "w4-a1", @"2×2 matrisle yalnız doğrusal dönüşümler yazılabilir: döndürme, ölçekleme, eğme, aynalama. Hepsi orijini yerinde bırakır (A·0 = 0). Taşıma ise doğrusal değildir; x′ = x + t bir toplamadır, çarpma ile yazılamaz. Bu yüzden 2×2 ile genel bir afin dönüşüm şöyle yazılır:

$ x′ = A·x + t
$ (matris VE ayrı bir vektör)

İki dönüşüm art arda uygulanınca ifade büyür:

$ x″ = A2·(A1·x + t1) + t2 = (A2·A1)·x + (A2·t1 + t2)

Her yeni adımda matris çarpılır, vektör ayrıca güncellenir. Merkez etrafında döndürmede de (taşı → döndür → geri taşı) aynı karmaşa yaşanır. Homojen koordinatlarda noktaya üçüncü bileşen eklenir: (x, y) → (x, y, 1). Taşıma da 3×3 bir matris olur:

$ [x′]
$ [1 0 tx] [x]
$ [y′] = [0 1 ty] [y]
$ [1 ]
$ [0 0 1 ] [1]

Böylece:
- Her dönüşüm (taşıma dahil) bir matris çarpımıdır. Zincir tek bir matrise indirgenir: M = T·R·S·T⁻¹. Milyonlarca piksele tek matris uygulanır.
- Ters alma tek adımdır: M⁻¹. Sorudaki ""bu sistem olmadan matris tersini alamaz mıyız?"" sorusunun cevabı: 2×2 kısım (A) tek başına ters alınabilir. Fakat afin dönüşümün tamamı tek bir kare matris değildir. Bu yüzden tersi elle iki parça olarak çıkarılır: x = A⁻¹·(x′ − t). Homojen gösterimde M⁻¹ ters dönüşümün tamamıdır ve genel matris ters alma algoritmaları (Gauss–Jordan) doğrudan uygulanır.
- Son satır (0 0 1) yerine (a20 a21 1) yazılınca perspektif dönüşüm elde edilir. Sonuç z = a20·x + a21·y + 1'e bölünerek kartezyene döndürülür. Bu bölme 2×2 + vektör biçiminde hiç yazılamaz. Perspektif düzeltme bu yüzden homojen koordinat gerektirir.
- (x, y, h) ile (kx, ky, kh) aynı noktadır. h = 0 sonsuzdaki noktaları (paralel doğruların kesiştiği kaçış noktalarını) gösterir." },

            { "w4-o1", @"Dönüşüm denklemleri (s.9–10). Payda z'ye bölünüp içler dışlar çarpımı yapılınca 8 bilinmeyenli doğrusal hale gelir:

$ X = (a00·x + a01·y + a02) / (a20·x + a21·y + 1)
$ Y = (a10·x + a11·y + a12) / (a20·x + a21·y + 1)
$ X = a00·x + a01·y + a02 − a20·x·X − a21·y·X
$ Y = a10·x + a11·y + a12 − a20·x·Y − a21·y·Y

Her nokta çifti 2 denklem verir, 4 nokta 8 denklem yapar. [C] = [B]·[A] sistemi [A] = [B⁻¹]·[C] ile çözülür. Bu yüzden 4 noktadan hiçbir üçü aynı doğru üzerinde olmamalıdır, aksi halde B tekil olur.

Uygulama: giriş resmine önce 1–4 (sol üst, sağ üst, sol alt, sağ alt), sonra a–d noktaları tıklanır. Noktalar sürüklenerek düzeltilebilir. ""a–d: tüm resim"" seçilen dörtgeni (örnekte satranç tahtası) resmin tamamına yayar (slayttaki ilk deneme, oranlar bozulur). ""a–d: oranlı"" ise kaynak dörtgenin ortalama kenar uzunluklarından en-boy oranını tahmin eder (slayttaki 800×200 çözümü).

Alias: slayttaki kod her giriş pikselini dönüştürüp (int) ile keser (ileri eşleme). Dörtgen küçükten büyüğe gerilince hedefte bazı pikseller hiç yazılmaz. Ödevde istenen düzeltme şudur: boşluk pikselinin etrafındaki 3×3 = 9 piksele bakılır, dolu olanların ortalaması atanır. Ortadaki boş (siyah) piksel ve boş komşular ortalamaya katılmaz, aksi halde sonuç kararır. Gerilme 3 kattan fazlaysa boşluklar 2–3 piksel genişliğe ulaşır. Tek geçişte yalnız kenarları dolar, geçiş sayısı artırılınca içe doğru dolar.

Daha iyi yöntem: döngü çıkış pikselleri üzerinde kurulur. Her (X, Y) için kaynak, ters matrisle bulunur: (x, y, z) = A⁻¹·(X, Y, 1). Böylece hiç boşluk kalmaz. Kaynak konumu ondalıklı olduğu için en yakın 4 pikselin ağırlıklı ortalaması (çift doğrusal interpolasyon) alınır. Bu, hem boşluğu hem de basamaklanmayı giderir. OpenCV'nin warpPerspective fonksiyonu da bu şekilde çalışır." },

            { "w4-a2", @"Gauss–Jordan yöntemi, [A | I] (ya da slayttaki gösterimle [C | A]) blok matrisine yalnız satır işlemleri uygular. İzinli işlemler şunlardır: satırı sabitle çarpmak, iki satırın yerini değiştirmek, bir satırın katını başka satıra eklemek. Amaç A'yı birim matrise dönüştürmektir. Aynı işlemler diğer bloğa da uygulandığı için orada A⁻¹ (ya da çözüm x = A⁻¹·C) oluşur. Köşegenin altını sıfırlama kısmı Gauss eliminasyonu, üstünü de sıfırlayıp birim matrise ulaşma kısmı Jordan adımıdır. Maliyeti n³ mertebesindedir.

Slayttaki kodun zayıf noktası: pivot seçimi yok. Köşegen 0 çıkınca 0,0001 ile değiştiriliyor.

$ 8×8 B'nin 2. satırı: [0, 0, 0, x1, y1, 1, −x1·Y1, −y1·Y1]  →  köşegen elemanı b22 = 0

Bu yüzden 8×8 perspektif matrisinde en az bir sıfır köşegen her zaman çıkar. 0,0001'e bölmek satırı 10 000 ile çarpar ve yuvarlama hatalarını büyütür. Slayttaki noktalarda hata küçük kalır (yaklaşık 10⁻⁷). Ama 1. nokta x = 0 seçilince katsayılar 0,2'ye varan farkla bulunur. Tablo bunu gösterir.

Programlamada gerçekte kullanılanlar:
- Kısmi pivotlama: her sütunda mutlak değeri en büyük eleman pivot yapılır ve satırlar yer değiştirir. Sıfıra bölme olmaz, hata 10⁻¹⁵ civarındadır. Gauss–Jordan bu haliyle güvenlidir.
- LU ayrıştırma (PA = LU): LAPACK, NumPy (numpy.linalg.solve/inv), MATLAB (\, inv) ve OpenCV (DECOMP_LU) bunu kullanır. Ters matris hiç hesaplanmaz. A·x = b doğrudan çözülür, çünkü A⁻¹·b hesaplamak hem daha yavaş hem daha az kararlıdır. LU yaklaşık n³/3 işlem gerektirir, Gauss–Jordan ile tersi almak n³ işlem. Aynı A ile çok sayıda sistem çözülecekse ayrıştırma bir kez yapılır.
- Gürültülü ölçümlerde (4'ten fazla nokta) en küçük kareler çözümü için QR ya da SVD kullanılır. OpenCV'nin findHomography fonksiyonu DLT + SVD kullanır.

Sonuç: Gauss–Jordan öğretim ve küçük matrisler için uygundur, ancak mutlaka pivotlu yazılmalıdır. Kütüphaneler ters almak yerine pivotlu LU ile sistemi çözer. Süre sütunu 8×8'de üçünün de mikrosaniyeler sürdüğünü gösterir." },

            { "w5-a1", @"Slayttaki kod sonucu ayrı bir resme (CikisResmi) yazar. Çekirdek her konumda giriş resmindeki eski değerleri okur. Böylece her pikselin sonucu tarama sırasından bağımsızdır.

Sonuç aynı resme yazılırsa (yerinde konvolüsyon), tarama soldan sağa ve yukarıdan aşağıya ilerlediği için pencerenin üst ve sol kısmındaki pikseller zaten bulanıklaşmış değerlerdir. Bunun sonuçları:
- Bulanıklık daha güçlüdür. Bulanık değerler tekrar ortalamaya girer, yani küçük bir çekirdek kendini birkaç kez uygulamış gibi davranır.
- Etki yönlüdür (simetrik değil). Değerler tarama yönünde sağa ve aşağı doğru ""sürüklenir"". Kenarların sağ/alt tarafında kuyruk (iz) oluşur, sol/üst tarafı daha keskin kalır. Fark resmi bu asimetriyi gösterir.
- Sonuç tarama sırasına bağlıdır: resim sağdan sola taranırsa farklı bir resim çıkar.

Bu, yinelemeli (IIR) bir filtredir: çıkış, önceki çıkışlara bağlıdır. Ek bellek gerektirmemesi tek avantajıdır. Doğru bir konvolüsyon (FIR) için her zaman ayrı tampon kullanılır.

Alttaki karşılaştırma slayttaki gözlemi doğrular: üç kez 3×3 Mean uygulamak, 5×5 Mean'e çok yakın bir sonuç verir. Üç kutu filtresinin art arda uygulanması 7×7'lik, tepeye benzeyen bir çekirdeğe eşdeğerdir. Bu da Gauss'a yaklaşır (merkezi limit teoremi)." },

            { "w5-o1", @"Tablodaki RMSE (kök ortalama kare hata) objektif bir ölçüttür. Tuz-biber resminde sonuç gürültüsüz orijinalle, diğer resimlerde girişle karşılaştırılır. Diğer resimlerde küçük hata az ayrıntı kaybı demektir.
- Tuz-biber: açık ara en iyisi Median 3×3 (gürültü oranı arttıkça 5×5). Siyah/beyaz noktalar sıralı dizinin uçlarına düşer ve hiçbir zaman ortanca olamaz. Mean ve Gauss ise bu aşırı değerleri komşulara yayar: noktalar kaybolmaz, gri lekelere dönüşür. Büyük matris gürültüyü azaltır ama resmi de bozar. 7×7 ve 9×9'da Median bile hatayı artırır.
- Yüz (saç, kirpik): ince çizgiler 1–2 piksel genişliğinde. Median ince çizgiyi ""gürültü"" sanıp siler: kirpikler 5×5'te kaybolur. Gauss en az ayrıntı kaybeden filtredir, çünkü merkez ağırlığı büyüktür. Mean ise çizgileri yayar.
- Izgara: düzenli ince çizgiler. Matris boyutu çizgi aralığına yaklaşınca Mean çizgileri tamamen gri bir yüzeye çevirir. Median çizgileri koparır, köşeleri yuvarlar. En iyi sonucu yine küçük Gauss verir.
- Manzara: geniş düz bölgeler olduğu için üç filtre de iyi sonuç verir. Kenar keskinliğini Median en iyi korur.

Süre: Mean ve Gauss n² çarpma-toplama yapar. Median'da ayrıca pencere sıralanır (burada quickselect ile yalnız ortanca bulunur). 9×9'da en yavaş olan Median'dır. Gauss ayrılabilir olduğundan iki 1B geçişle n² yerine 2n işlemle yapılabilir." },

            { "w5-o2", @"Conservative smoothing (koruyucu yumuşatma): merkez pikselin komşuları (merkez hariç) için en küçük ve en büyük değer bulunur. Merkez bu aralığın içindeyse hiç değiştirilmez. Dışındaysa (yani komşularının hepsinden daha aydınlık ya da karanlıksa) en yakın sınıra çekilir.

$ b′ = min(max(b, min komşu), max komşu)

Yalnız tekil aykırı pikseller değiştiği için kenarlar ve dokular neredeyse hiç bozulmaz. Bu yüzden Mean'den çok daha az bulanıklık yaratır. Ancak iki tuz noktası yan yana gelirse birbirlerini ""korurlar"" ve temizlenmezler. Yoğun gürültüde Median daha başarılıdır.

Crimmins benek giderme: 4 yönde (yatay, dikey, iki çapraz) ardışık üç piksel (a, b, c) karşılaştırılır. Ortadaki b, komşularından belirgin farklıysa her adımda yalnız 1 gri seviye yaklaştırılır:

$ karanlık benek: a ≥ b + 2 ⇒ b++ ;  a > b ve b ≤ c ⇒ b++ ;  c > b ve b ≤ a ⇒ b++ ;  c ≥ b + 2 ⇒ b++
$ aydınlık benek: a ≤ b − 2 ⇒ b−− ;  a < b ve b ≥ c ⇒ b−− ;  c < b ve b ≥ a ⇒ b−− ;  c ≤ b − 2 ⇒ b−−

Radar ve ultrason görüntülerindeki küçük, düşük genlikli benekler için tasarlanmıştır. Her iterasyon en çok birkaç seviyelik düzeltme yapar. Bu yüzden 0/255'lik tuz-biber noktalarını tamamen silmek yüzlerce iterasyon gerektirir. Uygulamada az iterasyonla noktaların yalnız söndüğü görülür. Ama ince ayrıntıyı hiç bozmaz, en korumacı yöntemdir. Hesaplama 32 tam resim taraması gerektirdiğinden yavaştır.

Özet: gürültü temizliğinde Median, ayrıntı korumada Conservative ve Crimmins, genel yumuşatmada Gauss önde gelir. Süre ve RMSE değerleri her resimde altta görülür." },

            { "w5-o3", @"Tıklanan 4 köşe bir çokgen oluşturur. Köşeler hangi sırayla tıklanırsa tıklansın, merkeze göre açılarına göre sıralanır. Böylece çokgen kendini kesmez. Çokgenin içi ışın atma yöntemiyle (W2) bir maskeye dönüştürülür. Filtre tüm resme uygulanır, ama yalnız maskenin içindeki pikseller bulanık resimden alınır.

Buzlu cam: gerçek buzlu camda yüzeydeki pürüzler ışığı rastgele saptırır. Benzetim için her piksel, yarıçap içindeki rastgele bir komşunun rengini alır. Ardından küçük bir Gauss ile kumlu görünüm yumuşatılır. Yazı, şekli ve rengi hiçbir şekilde okunamaz hale gelir. Normal Gauss ya da Mean ile karşılaştırma için etkiler değiştirilebilir." },

            { "w5-o4", @"$ G(x, y) = 1 / (2πσ²) · e^(−(x² + y²) / (2σ²))

σ (standart sapma) çanın genişliğini belirler. Ağırlığın yaklaşık %68'i merkezden σ, %99,7'si 3σ uzaklık içindedir.
- Küçük σ (0,5): ağırlık neredeyse tamamen merkezde. Çekirdek birim matrise yaklaşır, resim çok az değişir.
- σ = 1: slayttaki 5×5 çekirdek (toplam 273). Hafif yumuşatma, kenarlar korunur.
- Büyük σ (2–4): çan yayvanlaşır, uzak komşular da ağırlık alır. Bulanıklık artar, ince ayrıntı (saç, kirpik) kaybolur.

Matris boyutu ile σ ilişkisi: matris çanın yaklaşık ±3σ'sını kapsamalıdır: n = 2·⌈3σ⌉ + 1. Küçük matriste büyük σ seçilirse çan kenarlarda kesilir. Köşe/merkez oranı büyür ve çekirdek giderek Mean'e benzer (düz bir kutuya döner). ""Boyutu σ'ya göre seç"" kapatılıp 5×5'te σ = 4 denendiğinde bu görülür: sonuç 5×5 Mean ile neredeyse aynıdır. Uyarı satırı bu durumu belirtir.

Tam sayılı çekirdek slayttaki gibi elde edilir: değerler köşedeki en küçük eleman 1 olacak şekilde ölçeklenip yuvarlanır. Toplamları bölen olur." },

            { "w5-o5", @"Nesnenin çevresine tıklanan noktalar kapalı bir çokgen oluşturur. Her piksel için çokgenin içinde mi dışında mı olduğu ışın atma ile bulunur. Bu, W2'de kullanılan yöntemdir: pikselden sağa doğru bir ışın çizilir ve çokgenin kaç kenarını kestiği sayılır. Tek sayıda kesişme içeride demektir.

Tarama sırasında piksel çokgenin içindeyse orijinal değeri kopyalanır. Dışındaysa Mean çekirdeğiyle ortalaması alınır. Uygulamada Mean bir kez bütün resim için hesaplanır, maske iki resmi birleştirir. Bu, her pikselde koşul kontrolüyle aynı sonucu verir. Dikkat: içerideki bir kenar pikseli ortalama alınırken dışarıdaki pikselleri okumaz, çünkü içeride ortalama hiç alınmaz. Dışarıdaki pikseller ise nesnenin kenarındaki renkleri okur. Bu yüzden nesnenin çevresinde ince bir ""hale"" görülebilir.

Dikdörtgen seçim daha basittir: x0 ≤ x ≤ x1 ve y0 ≤ y ≤ y1 koşulu yeterlidir. Ancak binanın çevresindeki gök de net kalır. Çok noktalı seçim nesnenin gerçek sınırını izler. Bu, fotoğraflardaki ""alan derinliği"" (portre modu) etkisinin basit bir taklididir." },

            { "w5-o6", @"Fırça her fare hareketinde, imlecin etrafındaki bölgeye bir ağırlık uygular:

$ d = Öklid uzaklığı (daire)  ya da  max(|dx|, |dy|) (kare)
$ w = 1
$ d ≤ r·(1 − geçiş)
$ w = (r − d) / (r·geçiş)
$ aradaki bölge (doğrusal azalma)
$ çıkış = orijinal + w·(bulanık − orijinal)

- Boyut: açılır menüden seçilir. 50 seçilince imlecin çevresinde 50×50'lik bölge etkilenir.
- Kenar geçişi: %0'da keskin kenarlı fırça. %100'de merkezden kenara kadar yavaşça azalır. %50'de yarıçapın yarısından sonra azalır.
- Yoğunluk: çekirdek matris boyutudur. 7×7, 3×3'ten daha güçlü bulanıklık verir.
- Algoritma: Mean, Median ya da Gauss.

Performans: fare her hareket ettiğinde bölgeyi yeniden filtrelemek yavaş olurdu (özellikle Median). Bu yüzden seçili algoritma ve yoğunlukla bulanık resim bir kez hesaplanır. Fırça yalnız iki resmi karıştırır. Her piksel için şimdiye kadarki en büyük ağırlık tutulur. Böylece aynı yere tekrar gelmek fazladan koyulaşma yapmaz, sonuç tutarlı kalır." },

            { "w5-o7", @"Mod (en sık değer) filtresi, pencere içindeki gri değerlerin histogramını çıkarır ve en çok tekrarlanan değeri alır. Renkli resimde Median'da olduğu gibi gri tona göre karar verilir ve o gri değere sahip pikselin rengi atanır. Eşitlik varsa merkez piksele en yakın gri değer seçilir.

Sorun: fotoğraflarda 256 gri seviye olduğundan 3×3 penceredeki 9 değerin çoğu farklıdır. Tekrar olmayınca mod anlamsızlaşır, sonuç neredeyse orijinal kalır. Bu yüzden ""gri seviye sayısı"" seçeneği eklenmiştir. 16 ya da 64 kutu kullanılınca benzer tonlar aynı sayılır ve filtre çalışmaya başlar.

Hangi resimlerde mantıklı?
- Az renkli, düz bölgelerden oluşan resimlerde: çizim, logo, harita, ekran görüntüsü ya da ""Şekiller"" örneği. Mod daima mevcut bir rengi seçer, ara renk üretmez. Kenarlar Median kadar keskin kalır, gürültü noktaları kaybolur.
- Etiket/bölge haritalarında (her pikselin bir sınıf numarası taşıdığı resimler) ortalama anlamsızdır, mod tek doğru seçimdir.
- Yumuşak geçişli fotoğraflarda ise bölgeler düz renk lekelerine (posterleşme) dönüşür. Bu, Mean ve Median'dan daha kötü ama ilginç, ""yağlı boya"" benzeri bir sonuç verir.

Süre olarak mod, Median'a yakındır: her piksel için n² değer sayılır. Sıralama yerine sayım yapıldığından büyük pencerelerde Median'dan hızlı olabilir." },

            { "w5-o8", @"Gauss çekirdeği bir çan (tepe) yüzeyinin yüksekliklerinden alınır. Piramit çekirdekte yüzey düz yüzlü bir piramittir. Merkezden uzaklaştıkça yükseklik doğrusal azalır, iç içe kare halkalar aynı değeri alır:

$ d = max(|i|, |j|)
$ (halka numarası)
$ değer = 2·(r − d) + 1
$ →  7×7 için dıştan içe 1, 3, 5, 7

Koni seçeneği aynı fikrin dairesel halidir: değer = r + 1 − √(i² + j²). Böylece köşeler kenar ortalarından daha az ağırlık alır (Mısır piramidinin yuvarlak tabanlı benzeri).

Karşılaştırma:
- Piramidin ağırlıkları kenara kadar doğrusal azalır, sıfıra yaklaşmaz. Gauss ise üstel olarak hızla düşer. Aynı boyutta piramit, Gauss'tan daha çok bulanıklaştırır ve Mean ile Gauss arasında kalır.
- Piramit, iki kutu (Mean) filtresinin art arda uygulanmasına eşittir. Bu yüzden tam sayılarla ve ayrılabilir şekilde çok hızlı hesaplanabilir. Bu, ""üçgen/çadır filtresi"" (tent filter) olarak bilinir.
- Fark resmi, iki yöntemin özellikle kenarlarda ayrıldığını gösterir. Görsel olarak sonuçlar benzerdir, Mean'deki kutu benzeri izler oluşmaz." },

            { "w6-o1", @"$ g(x, y) = f(x, y) − f_yumuşak(x, y)
$ (kenar görüntüsü)
$ f_net(x, y) = f(x, y) + k · g(x, y)

Bulanıklaştırma alçak geçiren bir filtredir. Orijinalden çıkarılınca geriye yüksek frekanslar (kenarlar, ince ayrıntılar) kalır. Bu kenar görüntüsü k ile ölçeklenip orijinale eklenince kenarlardaki geçiş dikleşir. Kenarın iki yanında hafif bir taşma (aydınlık/karanlık hale) oluşur ve göz bunu ""daha net"" algılar.
- Mean: slayttaki yöntem. Kutu filtrenin frekans tepkisi salınımlıdır. Bu yüzden kenar görüntüsünde istenmeyen ikincil halkalar oluşabilir.
- Gauss: salınımsız alçak geçiren filtre. Kenar görüntüsü en ""temiz"" haldedir. Profesyonel yazılımlardaki ""Unsharp Mask"" aracı budur (yarıçap = σ, miktar = k).
- Median: kenarları korur. Bu yüzden f − Median(f) kenarlarda küçük, ince çizgi ve noktalarda büyük çıkar. Sonuç olarak keskin kenarları değil ince dokuyu (saç, kirpik, gözenek) vurgular. Gürültüyü de büyütür. Doğrusal olmadığı için hale etkisi yoktur.

Netlik ölçüsü olarak Laplace yanıtının varyansı verilmiştir. Bu, otomatik odaklamada kullanılan yaygın bir ölçüttür. Değer büyüdükçe resimde daha çok keskin geçiş vardır. k çok büyütülürse ölçü artmaya devam eder, ama görüntü gürültülü ve yapay görünür. Makul aralık slaytta belirtildiği gibi 0,2–0,7'dir." },

            { "w6-o2", @"Netleştirmede bulanıklaştırma matrisinin boyutu, hangi büyüklükteki ayrıntıların ""kenar"" sayılacağını belirler. g = f − f_yumuşak yalnız matrisin bastırdığı frekansları içerir.
- Küçük matris (3×3): f_yumuşak orijinale çok yakındır, g yalnız 1–2 piksellik ayrıntıları içerir. Zaten bulanık bir resimde bu kadar ince ayrıntı kalmamıştır. Bu yüzden netleştirme neredeyse hiç etki etmez.
- Büyüyen matris: bulanıklığın genişliği kadar (σ ≈ birkaç piksel) yayılmış kenarlar da g'ye girer. Netlik ölçüsü belirgin şekilde artar, kenarlar toparlanır.
- Çok büyük matris (15×15, 21×21): geniş bölgelerin parlaklık farkları da ""kenar"" sayılır. Netlikten çok yerel kontrast artar. Kenarların çevresinde geniş haleler oluşur.

Grafik, bulanıklığın derecesine uygun bir matris boyutunda netliğin hızla arttığını gösterir. Bu boyut σ ile bağlantılıdır, yaklaşık 2·3σ + 1'dir. Daha sonra artış yavaşlar ve resim yapaylaşır. Unsharp masking kaybolan bilgiyi geri getiremez, yalnız kalan geçişleri dikleştirir. Bu yüzden sonuç hiçbir zaman orijinal kadar net olmaz." },

            { "w6-o3", @"Netleştirme sonrası değerler 0–255 dışına taşabilir. Benzer üçgenlerden (s.6) doğrusal gerdirme formülü elde edilir:

$ (Pout − c) / (d − c) = (Pin − a) / (b − a)
$ Pout = (Pin − a)·(d − c)/(b − a) + c
$ Örnek: a = −30, b = 330, c = 0, d = 255, Pin = 120  ⇒  Pout = 150·255/360 = 106,25

- Kırpma: taşan değerler 0'a ya da 255'e eşitlenir. Bu, slayttaki kodlarda kullanılan yöntemdir. Taşan bölgelerin hepsi aynı değeri alır, oralardaki ayrıntı kaybolur (histogramın uçlarında yığılma görülür).
- Tam normalizasyon: [a, b] aralığı [0, 255]'e gerilir. Tüm değerler korunur, ama resmin kontrastı biraz düşer. Ayrıca girişte hiç siyah ya da beyaz yoksa (30–230 örneği) ve yalnız bir uç taştıysa, diğer uç yapay olarak 0'a ya da 255'e çekilir.
- Ödevdeki kural (s.8): sınırı aşmayan uç olduğu gibi bırakılır. Örneğin a = 10 ise c = 10 alınır, gerdirme 10–330 → 10–255 olur. Böylece orijinalde olmayan siyah ya da beyaz bölgeler üretilmez.

Tüm kanallar aynı a ve b ile gerilir (resmin tamamı aynı orana tabi tutulur). Kanallar ayrı ayrı gerilseydi renk dengesi bozulurdu.

Not: slayttaki koddaki toplu en küçük değer seçimi (if (EnKucukR > EnKucuk)) üç kanalın en küçüğünü değil, sıfıra en yakınını bulur. Doğrusu < karşılaştırmasıdır. Uygulamada en küçük değer tüm kanallar üzerinden doğru alınır." },

            { "w6-o4", @"Tıklanan her nokta bir öncekine çizgiyle bağlanır. Bölge kapanınca her piksel için çokgenin içinde mi dışında mı olduğu ışın atma yöntemiyle bulunur ve bir maske oluşturulur.

Netleştirilmiş ve bulanıklaştırılmış resimler bir kez, resmin tamamı için hesaplanır. Çıkışta maskenin içindeki pikseller netleştirilmiş resimden, dışındakiler bulanık resimden alınır. Algoritmalar radyo düğmelerle seçilir. Netleştirme sonucu ""aşmayan uç korunur"" kuralıyla normalize edilir.

$ çıkış(x, y) = maske(x, y) ? net(x, y) : bulanık(x, y)" },

            { "w6-o5", @"W5'teki bulanıklaştırma fırçasıyla aynı yapıdadır (ortak kod). Fark, karıştırılan resmin netleştirilmiş resim olmasıdır:

$ çıkış = orijinal + w·(net − orijinal),
$ w: fırça ağırlığı (merkezde 1, kenarda 0)

- Kenar bulma algoritması: unsharp masking, f + k·(f − Gauss(f)).
- Matris algoritması: [0 −a 0; −a 1+4a −a; 0 −a 0] çekirdeği. a = 2/3 iken slayttaki [0 −2 0; −2 11 −2; 0 −2 0]/3 çekirdeğidir.
- Yoğunluk: k ya da a değeridir. Büyüdükçe netleştirme güçlenir.
- Kenar geçişi: %100'de netlik merkezden kenara doğru azalır, %0'da keskin sınırlıdır.

Etkinin rahat görülmesi için giriş varsayılan olarak hafifçe bulanıklaştırılır. Fırçayla geçilen yerler belirgin şekilde netleşir." },

            { "w6-o6", @"Bölge otomatik olarak resmin ortasında oluşturulur (elips ya da dikdörtgen). Fareyle sürüklenerek yeniden çizilebilir ya da çokgen olarak tıklanabilir. Elipsin içi şu koşulla bulunur:

$ ((x − cx)/rx)² + ((y − cy)/ry)² ≤ 1

Kenar geçişi: sert bir maske, net ve bulanık bölge arasında göze batan bir sınır bırakır. Bunu önlemek için 0/1 maske iki geçişli kutu ortalamasıyla yumuşatılır. Böylece sınırda iki resim doğrusal olarak karışır. Fotoğrafçılıktaki ""tilt-shift"" ya da ""portre"" etkisi buna benzer.

""Yer değiştir"" seçeneği karıştırma ağırlığını tersine çevirir: içerisi bulanık, dışı net olur. Örneğin bir yüzü ya da plakayı gizlemek için kullanılabilir. Sınır çizgisi bölgeyi gösterir." },

            { "w7-o1", @"$ Sobel:
$ Gx = −P1 + P3 − 2P4 + 2P6 − P7 + P9,
$ Gy = P1 + 2P2 + P3 − P7 − 2P8 − P9
$ Prewitt: Gx = −P1 + P3 − P4 + P6 − P7 + P9,
$ Gy = P1 + P2 + P3 − P7 − P8 − P9
$ |G| = |Gx| + |Gy|  (hızlı)
$ ya da
$ √(Gx² + Gy²)
$ Bulanıklık farkı: |f − Mean₃ₓ₃(f)|
$ Aşındırma: f − min₃ₓ₃(f)

Canny (ders notlarında yok, kendimiz yazdık) dört adımdan oluşur: 1) Gauss ile yumuşatma (σ gürültüye duyarlılığı ve ayrıntı miktarını belirler), 2) Sobel ile gradyan büyüklüğü ve yönü, 3) maksimum olmayanları bastırma: her piksel gradyan yönündeki iki komşusundan küçükse silinir, kenar tek piksel kalınlığa iner, 4) histerezis: üst eşiği (T1) geçen piksellerden başlanır, alt eşiği (T2) geçen komşular üzerinden kenar takip edilir. Böylece zayıf ama güçlü bir kenara bağlı parçalar korunur, tek başına duran gürültü atılır.

## Resim türüne göre yorum
- Manzara: en iyi sonucu Canny veriyor. Ağaç, tepe ve ev sınırları kesintisiz ve ince çizgiler halinde çıkıyor; gökyüzündeki yumuşak geçiş kenar sayılmıyor. Sobel/Prewitt aynı sınırları kalın şeritler halinde gösteriyor.
- Yüz: Aşındırma en doğal sonucu veriyor. Yalnız koyu tarafa doğru bir piksellik bir sınır çizdiği için göz, kaş, dudak ve saç hatları çizim gibi görünüyor; Sobel ise ten üzerindeki gölgeleri de kenar sayıyor.
- Şekiller ve yazı: yüksek kontrastlı, gürültüsüz resimde Sobel yeterli ve en hızlı; eşiklenince harfler ve şekil sınırları temiz çıkıyor. Canny de iyi ama köşelerde bazen kopuyor (Y bağlantı etkisi).
- Çelik yapı: düz kirişlerde Sobel ve Canny eşit derecede iyi; kenar açısı da gerekiyorsa Sobel tercih edilir. Bulanıklık farkı ince kirişlerin iki kenarını ayırt edemiyor.
- Satranç tahtası / kendi resminiz: ince ayrıntılı bölgeler (taşlar, kareler) için bulanıklık farkı şaşırtıcı derecede iyi: yalnız ince ayrıntıyı yakaladığı için düz zemini yok sayıyor.

Genel kural: tek bir ""en iyi"" algoritma yok. Gürültülü ve doğal resimlerde Canny, hızlı ve basit işlerde Sobel, insan yüzü gibi yumuşak resimlerde morfolojik (aşındırma) kenar daha iyi sonuç verir." },

            { "w7-o2", @"$ θ = arctan(Gy / Gx)
$ →
$ programda atan2(Gy, Gx) − 90°  (0–360°)
$ 0°: yatay kenar, üstü beyaz altı siyah
$ 180°: yatay kenar, üstü siyah altı beyaz
$ 90° / 270°: dikey kenar

Slayttaki koddaki Math.Atan(Gx / Gy) iki sorun taşır: tamsayı bölmesi açıyı bozar ve arctan yalnız −90…90° aralığını verir; hangi tarafın açık olduğu kaybolur. atan2 iki işareti birlikte kullandığı için tam 360°'yi verir. Ayrıca Gx/Gy oranı yatay kenarda sıfıra bölünür.
- Sobel: açı Gx ve Gy oranından sürekli olarak hesaplanır; 10°'lik adımlara yuvarlanıp renklendirilir. Her kiriş boyunca renk sabit kalır, farklı eğimdeki kirişler farklı renk alır.
- Compass: 8 matristen en büyük yanıtı veren seçilir; açı yalnız 45°'nin katlarından biri olabilir. 30° eğimli kiriş 45° ya da 0° rengini alır; ara açılar ayırt edilemez.
- Bir kirişin iki kenarı ters işaretli geçiş gösterir (biri açıktan koyuya, diğeri koyudan açığa); bu yüzden iki kenar θ ve θ + 180° renklerini alır. ""Yalnız doğrultu"" seçeneği iki kenarı aynı renge getirir.

Histogram, kenar piksellerinin açılara dağılımını gösterir; kafes kirişte 0°, 90° ve çaprazların açıları belirgin tepeler oluşturur." },

            { "w7-o3", @"6. ve 7. haftalarda kodu verilen algoritmalar her biri için en iyi sonuç verdiği tarzda bir örnek resimle gösterilmiştir. Her kartın altında nedenini açıklayan bir cümle vardır. ""Hepsi kendi resmimde"" seçeneği tüm algoritmaları aynı resme uygular; böylece bir algoritmanın neden belirli bir resimde daha iyi olduğu karşılaştırılabilir.

Robert Cross notu (s.26): zemin ile nesne arasındaki fark arttıkça kenar belirginleşir, çünkü 2×2 pencere yalnız iki komşu piksel arasındaki farkı ölçer; düşük kontrastlı ya da bulanık geçişte bu fark birkaç piksele bölünür ve küçük kalır." },

            { "w7-o4", @"$ G = max |Gᵢ|,  i = 1 … 8
$ kenar yönü = en büyük yanıtı veren matrisin yönü

Her set tek bir temel matristen üretilir: 3×3 matrisin dış halkasındaki 8 eleman saat yönünde bir adım kaydırılınca matris 45° döner. Sekiz kaydırma 8 yönü verir.
- Compass (Prewitt pusula): [−1 −1 −1; 1 −2 1; 1 1 1]. Toplamı 0; yanıtı küçük, gürültüye orta duyarlı.
- Kirsch: [5 5 5; −3 0 −3; −3 −3 −3]. Ağırlıklar büyük olduğundan zayıf kenarları da güçlü gösterir; en kalın ve en parlak çizgileri verir.
- Robinson: [1 1 1; 0 0 0; −1 −1 −1]. Yalnız −1, 0, 1 kullanır; hesaplaması en ucuz, sonuçları Compass'a yakın.

""Kaliteli"" çizgi için iki ekleme yapıldı: Gauss ön yumuşatma gürültüden gelen rastgele renkli noktaları azaltır; inceltme (maksimum olmayanları bastırma) her kenarı tek piksele indirir, böylece renkler birbirine karışmaz. Eşik setler arasında karşılaştırılabilir olsun diye en büyük yanıtın yüzdesi olarak verilir (Kirsch'ün değerleri diğerlerinin yaklaşık 5 katıdır).

Not: slayttaki matris açı etiketleri (s.31) ile s.5'teki açı tanımı uyuşmuyor; burada her matrisin açısı ağırlıklarından hesaplanır, böylece aynı kenar her yöntemde aynı açıyı alır." },

            { "w7-o5", @"Çizginin açısı, eşiği geçen tüm kenar piksellerinin açılarının ağırlıklı ortalamasıdır (ağırlık = kenar gücü). Bir çizginin iki kenarı θ ve θ + 180° verir; düz ortalama bunları birbirine karıştırır. Bunun yerine açılar iki katına çıkarılıp birim vektör olarak toplanır:

$ θ̄ = ½ · atan2( Σ wᵢ sin 2θᵢ ,  Σ wᵢ cos 2θᵢ )
$ (sonuç 0–180°)

- Sobel (2 matris): her piksel için sürekli bir açı verir. Düz çizgide ortalama hata 1°'nin altındadır (ölçümde ortalama 0,7°, en çok 1°); kalan hata 3×3 matrisin köşegen yönlerdeki küçük yanlılığından gelir.
- Compass (8 matris): piksel başına yalnız 45°'nin katlarını verir. En sık yön ölçülürse sonuç hep 45°'nin bir katıdır; hata en az 0, çoğu zaman 20°'den fazladır (düz çizgide ortalama yaklaşık 13°). Ağırlıklı ortalama, çizgi kenarındaki piksellerin farklı matrislere dağılmasından dolayı ara açıları kısmen yakalar, ama Sobel'den belirgin şekilde daha az hassastır (ortalama yaklaşık 10°, en çok 26°; Sobel'in 10 katından fazla).
- Dağınık çizgi: parçaların kendi eğimleri rastgele olduğu için tek tek pikseller yanlış açı verir; ancak ortalama, parçaların dizildiği genel doğrultuya yaklaşır. Dağılma arttıkça ve gürültü eklendikçe hata büyür.

Alt tablo her iki yöntemi aynı ayarlarla 0–175° arasında 36 açıda dener ve ortalama/en büyük hatayı verir." },

            { "w7-o6", @"Programın mantığı: slayttaki kod Compass mantığıyla çalışır. Her piksel için 3×3 komşuluğun gri değerleri P1…P9 okunur (gri = (R + G + B) / 3). Bu dokuz değer 8 matrisin her biriyle ayrı ayrı çarpılıp toplanır, mutlak değerlerin en büyüğü GM'de tutulur. GM eşikten (50) büyükse piksel kenar sayılır.

Veri yapısı: int[,] Matris 8 satır × 9 sütunluk iki boyutlu bir dizidir. Her satır bir 3×3 matrisin satır satır açılmış halidir: Matris[i, 0..2] üst satır, [i, 3..5] orta, [i, 6..8] alt satır. Slayttaki ""9×9 boyutunda 8 matris"" ifadesi aslında 8 adet 9 elemanlı (3×3) matris demektir. 8 ayrı kod bloğu yazmak yerine for (i = 0; i < 8; i++) döngüsü Matris[i, k] ile her matrise erişir; matris seti değiştirmek için yalnız dizinin içeriğini değiştirmek yeterlidir. C# List<int[]> kullanılsaydı her eleman bir 9'luk dizi olur, Liste[i][k] ile erişilir ve listeye istenildiği kadar matris eklenebilirdi.

Slayttaki dizilerde bulunan hatalar: Kirsch dizisinin 5. matrisinde bir eleman 3 yazılmış (doğrusu −3; matris toplamı 0 yerine 6 olur ve düz bölgelerde de yanıt verir). Ayrıca ""Robinson"" diye yorum satırına alınmış ilk dizi Kirsch'ün aynısıdır; gerçek Robinson dizisi sonraki satırdadır. Uygulamada hatalı eleman tabloda vurgulanır ve düzeltme seçeneği vardır.

Sağdaki sütun, her matrisin kaç pikselde en büyük yanıtı verdiğini (o yöndeki kenar miktarını) gösterir." },

            { "w7-a1", @"İçerik tabanlı ölçekleme, resmi daraltırken her satırdan bir piksel atar; ama atılan pikseller düz bir sütun değil, resmin en ""önemsiz"" yerlerinden geçen kıvrımlı bir yoldur (dikiş). Önem ölçüsü Sobel enerjisidir:

$ e(x, y) = |Gx| + |Gy|
$ M(x, 0) = e(x, 0)
$ M(x, y) = e(x, y) + min( M(x−1, y−1), M(x, y−1), M(x+1, y−1) )

Dinamik programlama: M(x, y), üst satırdan (x, y)'ye gelen en ucuz dikişin toplam enerjisidir. Her satır yalnız bir önceki satıra bağlı olduğundan tablo yukarıdan aşağıya tek geçişte doldurulur (O(W·H)). Son satırdaki en küçük M değerinden başlanıp her adımda üstteki üç komşudan en küçüğüne çıkılarak dikiş geri izlenir. Dikiş kaldırılır, enerji yeniden hesaplanır ve işlem istenen sayıda tekrarlanır.

Yatay dikişler için resim çevrilir (transpoz), aynı işlem uygulanır ve geri çevrilir. Sonuçta gökyüzü ve düz zemin gibi düşük enerjili bölgeler daralır, ev ve ağaçlar gibi ayrıntılı nesneler orantısını korur. Düz ölçeklemede ise tüm nesneler aynı oranda basıklaşır. Kaldırılacak miktar düşük enerjili alanı aşarsa dikişler nesnelerin içinden geçmeye başlar ve bozulma görülür." },

            { "w8-o1", @"İşlem hattı ders notundaki adımları izler:
- 1. Eşikleme: gri = 0,3R + 0,6G + 0,1B; beyaz zeminden koyu pikseller nesne sayılır.
- 2. Açma (aşındır + genişlet): zemindeki küçük kir noktaları ve gölge kırıntıları silinir.
- 3. Delik doldurma: kenardan başlayan zemin taraması ile ulaşılamayan zemin pikselleri (cevizin içindeki açık lekeler) nesneye katılır.
- 4. Bitişik nesneleri ayırma: birbirine değen iki cisim tek bölge çıkar. Maske birkaç kez aşındırılınca ince bağlantı kopar; etiketleme bu aşındırılmış maskede yapılır, sonra her etiket asıl maske içinde kalarak geri büyütülür. Böylece alanlar küçülmez.
- 5. Bağlantılı bileşen etiketleme (8 komşu) ve her bölgenin piksel sayısı (alan).
- 6. Sınıflama: alanlar sıralanır, iki gruba en iyi ayıran sınır (Otsu: gruplar arası fark en büyük) otomatik seçilir. Sınırın üstü ceviz, altı fındıktır. Sınır elle de verilebilir.

## Slayttaki etiketleme algoritması

$ tekrarla:
$ her nesne pikseli p için:  L(p) = min( L(p), komşuların sıfır olmayan etiketleri )
$ hiç etiketli komşu yoksa ve L(p) = 0:  L(p) = yeni etiket
$ hiçbir L değişmeyene kadar

Bu yöntem yalnız soldan sağa, yukarıdan aşağıya tarar; U biçimli bir bölgenin iki kolu ilk geçişte farklı etiket alır ve küçük etiketin öbür kola yayılması birkaç geçiş sürer. Geçiş sayısı bölgelerin şekline bağlıdır (ekranda gösterilir). İki geçişli yöntem eşdeğer etiketleri bir birleşim tablosunda tutar ve ikinci geçişte hepsini tek seferde düzeltir; sonuç aynıdır ama çok daha hızlıdır.

Sahneler gerçek ceviz ve fındık fotoğraflarından kesilen nesnelerin kâğıda rastgele yerleştirilmesiyle üretildiği için gerçek sayılar bilinir; tablo 5 fotoğrafın hepsinde programın bulduğu sayıyı gerçeğiyle karşılaştırır. Kendi fotoğrafınızda zeminin düz ve açık renkli olması, gölgenin az olması gerekir." },

            { "w8-o2", @"Düz bir duvarın rengi resmin her yerinde hemen hemen aynıdır. Bu yüzden kişi, duvar renginden uzak pikseller olarak bulunur:

$ maske(p) = 1
$ eğer
$ √((R − Rd)² + (G − Gd)² + (B − Bd)²) > tolerans

- 1. Duvar rengi (Rd, Gd, Bd): üst kenar ve iki yan kenar şeridinin ortalaması; istenirse duvara tıklanarak seçilir.
- 2. Açma + kapama: duvar dokusundan gelen tek tük pikseller silinir, kişi üzerindeki küçük boşluklar kapanır.
- 3. En büyük bölge: etiketlemeyle bulunan bölgelerden en büyüğü kişi kabul edilir; geri kalan parçalar atılır.
- 4. Delik doldurma: kişinin içinde duvara benzeyen renkler (ör. gözlerin akı) arka plana karışmaz.
- 5. Birleştirme: maskenin kenarı birkaç piksel yumuşatılır ve çıkış = w·kişi + (1 − w)·manzara olarak karıştırılır; böylece kenarda testere dişi görünmez.

Bu yöntem ""chroma key"" (yeşil perde) tekniğinin basit halidir. Kıyafetin rengi duvara yakınsa o bölgeler de silinir; tolerans düşürülerek ya da duvar rengi tıklanarak düzeltilebilir." },

            { "w8-o3", @"$ Aşındırma (fit):
$ şablonun tüm pikselleri nesne üzerindeyse merkez nesne kalır
$ Genişletme (hit):  şablonun herhangi bir pikseli nesneye değiyorsa merkez nesne olur
$ Açma = aşındır → genişlet
$ Kapama = genişlet → aşındır

Bir pikselin ""nesne"" sayılması için R, G ve B değerlerinin üçünün de verilen aralıkta olması gerekir (ör. 50 < R < 120, 0 < G < 200, 150 < B < 180). Böylece birbirine yakın tonlar aynı nesneye ait komşu olarak görülür. Her işlem yeni bir tampona yazılır; aynı tampon üzerinde işlem yapılsaydı değişen pikseller bir sonraki satırı da etkiler ve nesne her yöne yayılırdı (s.24).
- a) Tuz-biber: zemindeki mavi noktalar açmayla, nesne içindeki beyaz noktalar kapamayla silinir; ikisi birden için ""aç + kapa"" kullanılır. Örnek resimde ölçülen hatalı piksel sayıları (aç + kapa, 1 tekrar):

$ Gürültü  │  İşlem öncesi  │  9'luk kare  │  5'lik artı
$ %3  │  2627  │  106  │  124
$ %6  │  5273  │  268  │  281
$ %12  │  10485  │  887  │  554
$ %20  │  17338  │  3900  │  1278

Az gürültüde kare şablon biraz daha iyidir: köşegen komşu duran iki üç piksellik kümeleri de görür. Gürültü arttıkça artı şablon belirgin şekilde üstündür: kare şablonla genişletme sırasında birbirine köşegen yakın gürültü noktaları birleşip büyük lekelere dönüşür ve aşındırma bunları silemez; artı şablon köşegen komşuluğu saymadığı için noktaları birleştirmez. Kare şablon ayrıca şekillerin köşelerini daha çok yuvarlar.
- b) Kenar açıklıkları: 4 kesik şekilde kapama ile ölçülen kapanan şekil sayısı: kare şablonla 1 tekrarda 2, 2–3 tekrarda 3; artı şablonla 1. Kare şablon yatay, dikey ve çember üzerindeki 2–3 piksellik boşlukları kapatır; artı şablon çember ve köşelerde zayıf kalır. Üçgenin eğik kenarlarındaki boşluklar kapamayla hiç kapanmaz: genişletme boşluğu doldurur, ama ardından gelen aşındırmada şablon ince eğik çizginin yanına çizgiye değmeden sığabildiği için boşluk yeniden açılır. Bu tür boşluklar için yalnız genişletme (çizgiyi kalınlaştırma pahasına) ya da daha büyük şablon gerekir. ""Genişlet"" işlemi 2 tekrarla seçilince iki şablonla da 4 şeklin hepsi kapanır (1 tekrarda 2)." },

            { "w8-o4", @"a) Para sayma: eşik + açma + delik doldurma ile her para bir bölge olur. İpucundaki gibi bölgenin en küçük ve en büyük koordinatlarından çap bulunur:

$ d = ((xmax − xmin + 1) + (ymax − ymin + 1)) / 2
$ mm = d / k
$ k: mm başına piksel

Fotoğrafın ölçeği bilinmediği için k otomatik bulunur: k değeri taranır, her çap en yakın paranın gerçek çapına (20,5 / 23,85 / 26,15 mm) bölünüp bağıl hataların karelerinin toplamı en küçük olan k seçilir. Paralar arasındaki çap farkı yalnız %10–15 olduğu için gölge ve kenar yansımaları birkaç piksellik hataya yol açar; kâğıt ve ışığın düzgün olması önemlidir. Tüm paralar aynı türdeyse ölçek belirsizdir; o zaman k elle (ör. bir cetvelle) verilmelidir.

b) Yazı / tura: ipucundaki kenar deseni histogramı kullanılır. Her paranın içindeki pikseller için Sobel kenar gücü iki histograma eklenir:
- Halka histogramı: kenar gücünün merkezden kenara doğru dağılımı (büyük rakam merkezde, çevre yazısı kenarda yoğunlaşır).
- Açı histogramı: gradyanın yarıçap doğrultusuyla yaptığı açı (çember şeklindeki yazılar ve halkalar 0°'ye, ışınsal çizgiler 90°'ye yığılır).

İki histogram da para döndürüldüğünde değişmez ve paranın büyüklüğünden bağımsızdır (normalize edilir). Böylece aynı yüzler benzer histogram verir. Paralar bu özelliklerle iki kümeye ayrılır (k-ortalamalar, k = 2). Hangi kümenin ""tura"" olduğu, aynı paranın gerçek yazı ve tura fotoğraflarından hazırlanan şablonların histogramına yakınlığa göre belirlenir; gerçek fotoğraflarda adlar ters çıkarsa ""ters çevir"" seçeneği kullanılır." },

            { "w9-o1", @"$ Sabit ekleme:
$ Q(x, y) = P(x, y) + C
$ (255'i aşan değer 255'e kırpılır)
$ Normalizasyon:
$ Q = (P − Pmin)·(255 − A)/(Pmax − Pmin) + A
$ (en küçük → A, en büyük → 255)

Gece görüntüsünde tüm tonlar 0–40 arasına sıkışmıştır. Sabit ekleme histogramı sağa kaydırır: görüntü aydınlanır ama kontrast değişmez ve siyahlar griye döner (sis gibi bir görüntü). Normalizasyon ise dar aralığı A–255 aralığına gerer: hem aydınlatır hem kontrastı artırır. A sürgüsü en koyu tonun ne kadar açık olacağını belirler; A küçüldükçe kontrast artar. İkisi de gürültüyü de büyütür; çok karanlık sahnede kamera gürültüsü belirgin hale gelir.

Bu bir termal kamera değildir: yalnız görülebilir ışığın küçük farklarını büyütür.

> Kaynak seçimi: ""Webcam"" bilgisayarın kamerasını Windows'un Video for Windows arayüzüyle (avicap32) açar; kareler saniyede yaklaşık 12 kez alınır ve yalnız bu bilgisayarda işlenir. Kamera yoksa kodla üretilen canlı sahne kullanılır; bu sahnede nesnelerin gerçek yeri bilindiği için sonuçlar ölçülebilir. Her kare giriş resmi olur; ""Boş sahneyi al"" düğmesi arka plan karesini yakalar." },

            { "w9-a1", @"$ Q = 255 · (P / 255)^(1/γ)
$ γ > 1: koyu tonlar açılır,  γ < 1: koyulaşır

Gamma düzeltme doğrusal olmayan bir ton eğrisidir. Eğri koyu tonlarda dik, açık tonlarda yataydır. Bu yüzden karanlık bölgelerdeki küçük farklar büyütülürken, zaten aydınlık olan bölgeler (sokak lambası, araba farı) 255'e taşmaz. Sabit eklemede ise lamba çevresi hemen beyazlar ve karanlık bölgelerin kontrastı artmaz.

Gamma adı ekranların ve kameraların ışık–sinyal ilişkisinden gelir: insan gözü koyu tonlardaki farklara daha duyarlıdır; bu yüzden görüntüler genelde γ ≈ 2,2 ile kodlanır. Gece görüşünde γ = 2–3 en doğal sonucu verir. Grafikte gri çubuklar giriş histogramı, mavi çizgi dönüşüm eğrisidir.

> Kaynak seçimi: ""Webcam"" bilgisayarın kamerasını Windows'un Video for Windows arayüzüyle (avicap32) açar; kareler saniyede yaklaşık 12 kez alınır ve yalnız bu bilgisayarda işlenir. Kamera yoksa kodla üretilen canlı sahne kullanılır; bu sahnede nesnelerin gerçek yeri bilindiği için sonuçlar ölçülebilir. Her kare giriş resmi olur; ""Boş sahneyi al"" düğmesi arka plan karesini yakalar." },

            { "w9-o2", @"$ Fark = Boş − Yazılı
$ (yazı pikselleri pozitif, gölgeli zemin ≈ 0)
$ Negatif = 255 − Fark
$ (yazı koyu, zemin beyaz)
$ Sonuç = Negatif > eşik ? beyaz : siyah

Doğrudan eşiklemede tek bir eşik hem aydınlık hem gölgeli bölgeye uymaz: gölge tümüyle siyah çıkar. Boş kâğıt aynı ışıkta çekildiği için gölgeyi içerir; çıkarınca gölge büyük ölçüde yok olur. Çıkarma sonucu negatif olabilir (s.28): burada negatif değerler sıfıra eşitlenir; mutlak değer, 255'ten geri sayma ve normalizasyon seçenekleri çekirdek kütüphanede vardır.

Kalan sorun: gölgede yazı ile zemin farkı da küçülür (fark = ışık × yüzey farkı). Bu yüzden koyu bölgede yazılar silikleşir. Ödev 9 bu sorunu bölme ve yerel eşikle çözer. Örnek çiftte doğru yazı maskesi bilindiği için F1 puanı verilir (kesinlik ve duyarlılığın uyumlu ortalaması)." },

            { "w9-a2", @"## Fourier dönüşümü

$ F(u, v) = Σx Σy f(x, y) · e^(−j2π(ux/N + vy/N))

Resmi farklı frekans ve yöndeki sinüs dalgalarının toplamı olarak yazar. Genlik spektrumunda merkez sıfır frekanstır (ortalama parlaklık); merkezden uzaklaştıkça frekans artar. Değerler çok geniş aralıkta olduğu için log(1 + |F|) ile gösterilir. Izgara deseninde düzenli noktalar, yazı ve kenarlarda kenara dik çizgiler görülür. Hesap hızlı Fourier dönüşümü (FFT) ile yapılır: N log N işlem; bu yüzden resim 256×256'ya getirilir. Ters dönüşüm resmi kayıpsız geri verir.

## Logaritma operatörü

$ Q = c · log(1 + P),
$ c = 255 / log(1 + Pmax)

Koyu tonları çok, açık tonları az açar; çok geniş aralıklı verileri (ör. Fourier spektrumu, çok parlak ışık kaynağı olan sahne) görünür kılar.

## Histogram eşitleme

$ Q = round( (CDF(P) − CDFmin) / (N − CDFmin) · 255 )

Birikimli histogram dönüşüm eğrisi olarak kullanılır: sık görülen tonlar arasına daha çok ton aralığı düşer, histogram 0–255'e yayılır. Renkli resimde yalnız parlaklık eşitlenir, renk oranları korunur. Otomatiktir ama gürültüyü de büyütebilir.

## Frekans filtresi

$ G(u, v) = F(u, v) · H(u, v)
$ →
$ g = ters FFT(G)

Alçak geçiren filtre merkeze yakın frekansları tutar (bulanıklaştırma), yüksek geçiren uzak frekansları tutar (kenarlar). İdeal filtre keskin kesimi yüzünden kenarlarda halka (ringing) oluşturur; Butterworth ve Gauss filtreleri yumuşak geçişli olduğundan halka oluşmaz. Spektrum üzerinde kırmızı bölge filtrenin geçirdiği frekanslardır." },

            { "w9-o3", @"$ Q = k1·P1 + k2·P2
$ Otomatik: k_i = s / ortalama(P_i)
$ (k1·m1 = k2·m2: iki resim eşit katkı verir)
$ Ham + normalizasyon: Q = (P1 + P2 − min) · 255 / (max − min)

Örnek: ortalamalar 65 ve 130 ise k1 : k2 = 2 : 1 olur; slayttaki ""birinci resmi 2, ikinciyi 1 ile çarp"" önerisiyle aynıdır. Ortak çarpan s, beyazlayan piksel oranı %1'i geçmeyecek en büyük değer olarak seçilir. Yalnız ortalamaya bakmak yetmez: s, ortalamaların toplamı 255 olacak şekilde seçilirse piksellerin yaklaşık yarısı 255'i aşar (örnek resimlerde %77).
- Manuel: en iyi sonucu verebilir ama her resim çifti için elle ayar gerekir.
- Otomatik: iki resmi eşit ağırlıkta karıştırır, koyu resmi kaybetmez ve beyazlamayı %1 ile sınırlar. Koyu resimde küçük ama çok parlak bölgeler (lamba) varsa s küçülür ve sonuç biraz koyu kalabilir.
- Ham toplam + normalizasyon: beyazlama hiç olmaz, ama koyu resmin katkısı küçük kalır: sonuç açık resme benzer ve genel olarak biraz soluk görünür.

Yorum: iki resmi ""aynı oranda göstermek"" amacına en uygun yöntem otomatik ölçeklemedir: hem eşit katkı sağlar hem de beyazlamayı denetler. Normalizasyon taşmayı önler ama oranları düzeltmez; manuel ayar en iyi sonucu verebilir ama her resim çifti için yeniden yapılmalıdır." },

            { "w9-o4", @"Işık ve gölge resmin her yerinde farklı olduğundan tek bir eşik nesneyi zeminden ayıramaz: gölgeli zemin de koyu olduğu için nesne sanılır. Kamera ve ışık sabitken boş zemin çekilir; nesneli resimden çıkarılınca zemin ≈ 0 olur ve yalnız nesne kalır:

$ Maske = |Nesneli − Arka plan| > eşik  →  beyaz (nesne), değilse siyah

Sonuç iki renkli olduğundan doğrudan yapay sinir ağına giriş olabilir. Işık yavaşça değişiyorsa arka planın da güncellenmesi gerekir (Ödev 7). Nesnenin rengi zemine yakınsa (ör. parlak kaşığın ışığı yansıtan kısmı) fark küçük kalır ve maskede delik oluşabilir; morfolojik kapama ile kapatılabilir." },

            { "w9-o5", @"Hareketli cisim boş sahneden farkla bulunur; en büyük bölgenin ağırlık merkezi (x, y koordinatlarının ortalaması) hedef noktadır. Kameranın görüş açısı (FOV) biliniyorsa, merkezden u piksel uzaklıktaki noktanın açısı iğne deliği kamera modeliyle hesaplanır:

$ θyatay = atan( (cx − W/2) / (W/2) · tan(FOVyatay / 2) )
$ θdikey = atan( (H/2 − cy) / (H/2) · tan(FOVdikey / 2) )

Bu açılar kameranın (ya da kameraya bağlı eksenin) hedefi görüntünün merkezine getirmek için ne kadar dönmesi gerektiğini verir. Basit oran (θ = u/(W/2) · FOV/2) kenarlara doğru hatalıdır; arctan formülü merkezden uzak noktalarda da doğrudur. Kamera döndükçe arka plan değişeceği için gerçek bir sistemde her dönüşten sonra boş sahne yeniden alınmalı ya da kareler arası fark kullanılmalıdır.

> Kaynak seçimi: ""Webcam"" bilgisayarın kamerasını Windows'un Video for Windows arayüzüyle (avicap32) açar; kareler saniyede yaklaşık 12 kez alınır ve yalnız bu bilgisayarda işlenir. Kamera yoksa kodla üretilen canlı sahne kullanılır; bu sahnede nesnelerin gerçek yeri bilindiği için sonuçlar ölçülebilir. Her kare giriş resmi olur; ""Boş sahneyi al"" düğmesi arka plan karesini yakalar." },

            { "w9-o6", @"Hareket bölgeleri her karede bulunur ve karelar arası en yakın merkez eşleştirmesiyle izlenir (takip). Her iz için son 2 saniyelik geçmişten üç ölçüt çıkarılır:
- Yer değiştirme: ağaç rüzgârda yerinde sallanır; merkezi ileri geri oynar ama net yer değiştirmesi küçüktür. İnsan ve araç bir yöne ilerler.
- Renk: ağaç bölgesinde yeşil kanal baskındır (G − (R + B)/2 > 0).
- En/boy oranı: ilerleyen cisimlerden dik duranlar insan, yatık olanlar araç sayılır.

Yaprak hareketleri birçok küçük parça üretir; kapama (genişlet + aşındır) bunları tek bölgede birleştirir. Artı işareti her izin güncel merkezinde durur ve iz çizgisi cismin yolunu gösterir. Gerçek ortamda rüzgârın şiddeti, insanın bir süre durması ya da yeşil giysi bu kuralları yanıltabilir; daha güvenilir ayrım için izin hareket düzeni (salınım frekansı) ve şekil özellikleri birlikte kullanılmalıdır.

> Kaynak seçimi: ""Webcam"" bilgisayarın kamerasını Windows'un Video for Windows arayüzüyle (avicap32) açar; kareler saniyede yaklaşık 12 kez alınır ve yalnız bu bilgisayarda işlenir. Kamera yoksa kodla üretilen canlı sahne kullanılır; bu sahnede nesnelerin gerçek yeri bilindiği için sonuçlar ölçülebilir. Her kare giriş resmi olur; ""Boş sahneyi al"" düğmesi arka plan karesini yakalar." },

            { "w9-o7", @"$ Uyarlamalı arka plan:  B ← (1 − a)·B + a·F
$ (yalnız nesne olmayan piksellerde)
$ Nesne = |F − B| > eşik

- Sabit arka plan: ışık değişince tüm zemin farklı görünür; maske zeminle dolar.
- Parlaklık düzeltmeli: kare, arka planla arasındaki medyan parlaklık oranıyla ölçeklenir (medyan, nesne piksellerinden etkilenmez). Genel ışık değişimini düzeltir ama yerinden oynayan gölgeyi düzeltemez.
- Uyarlamalı: arka plan her karede yeni kareye doğru az miktarda yaklaşır, yavaş ışık ve gölge değişimlerini izler. Nesne piksellerinde güncelleme 20 kat yavaştır: duran nesne hemen arka plana karışmaz, ama yanlışlıkla nesne sayılan bir bölge de zamanla düzelir (tamamen dondurulursa ışık değişince maske kilitlenir). a büyükse ışığa hızlı uyar ama yavaş hareket eden nesneyi de ""öğrenir""; küçükse hızlı ışık değişimine yetişemez.

Maskeler açma ve küçük bölge eleme ile temizlenir. Üretilen sahnede gerçek nesne maskesi bilindiği için her yöntemin F1 puanı son karelerin ortalaması olarak verilir.

Örnek bantta ölçülen F1 (20 saniye boyunca): sabit arka plan ışık değiştikçe %53'ten %8'e düşer; parlaklık düzeltmeli yöntem genel ışık değişimini telafi ettiği için başta %84'tür ama gölge yer değiştirdikçe %16'ya iner; uyarlamalı arka plan %65–86 arasında kalır. Uyarlamalı yöntemde kalan hatalar ışığın en düşük olduğu anlarda görülür: ürün ile bant arasındaki gri fark da ışıkla birlikte küçülür ve eşiğin altına iner.

> Kaynak seçimi: ""Webcam"" bilgisayarın kamerasını Windows'un Video for Windows arayüzüyle (avicap32) açar; kareler saniyede yaklaşık 12 kez alınır ve yalnız bu bilgisayarda işlenir. Kamera yoksa kodla üretilen canlı sahne kullanılır; bu sahnede nesnelerin gerçek yeri bilindiği için sonuçlar ölçülebilir. Her kare giriş resmi olur; ""Boş sahneyi al"" düğmesi arka plan karesini yakalar." },

            { "w9-o8", @"$ Q = (1 − α·m)·P + α·m·Renk
$ m: yazı maskesi (0–1), α: opaklık

Yazının hangi piksellere düştüğü, yazı istenen açıyla döndürülerek çizilen bir maskeden bulunur; maskenin kenar pikselleri 0 ile 1 arasında değer alır, böylece harf kenarları pürüzsüz olur. Karıştırma (alfa harmanlama) her piksel ve kanal için elle yapılır: α = 0 iken yazı görünmez, α = 1 iken tam örtücüdür. Filigranın kaldırılmasını zorlaştırmak için yazı resmin tamamına tekrarlanabilir." },

            { "w9-o9", @"Görüntü = ışık × yüzey yansıtma oranı olduğundan, çıkarma işlemi ışıktan bağımsız değildir:

$ Boş − Yazılı = I(x, y) · (r_kâğıt − r_mürekkep)
$ ← gölgede I küçük, fark da küçük
$ Yazılı / Boş = r(x, y) / r_kâğıt
$ ← I sadeleşir, gölge tamamen kaybolur

- 1. Bölme (düz alan düzeltmesi): oran görüntüsünde gölgeli ve aydınlık bölgedeki harfler aynı kontrastta olur.
- 2. Otsu eşiği: eşik histogramdan otomatik seçilir (iki sınıf arası varyans en büyük).
- 3. Sauvola yerel eşiği: her piksel çevresindeki pencerenin ortalaması m ve standart sapması s ile eşiklenir: T = m·(1 + k(s/128 − 1)). Düz zeminde (s küçük) eşik ortalamanın altına iner, gürültü yazı sayılmaz; harflerin yanında eşik yerel olarak ayarlanır, harf araları dolmaz.

Örnek kâğıtta ölçülen F1 puanları (pencere yarıçapı 6, k = 0,5): basit çıkarma %79, bölme + Otsu %92, bölme + Sauvola %92, yalnız Sauvola %98. Basit çıkarma gölgedeki harflerin üçte birini kaybeder (duyarlılık %67). Bölme yöntemleri hiçbir harfi kaybetmez (duyarlılık %100) ama harf kenarındaki yarı dolu pikselleri de yazı saydığı için çizgiler bir piksel kalınlaşır (kesinlik %85). Yerel eşik, kenar piksellerini çevresine göre değerlendirdiği için en dengeli sonucu verir; ayrıca boş kâğıt resmi gerektirmez. Işık çok düzensizse (pencereden büyük gölge geçişleri) bölmeden sonra yerel eşik uygulamak en güvenli yoldur." },

            { "w9-o10", @"$ Fark(x, y) = |gri(F) − gri(B)| > eşik ? 255 : 0
$ (siyah-beyaz fark)
$ Merkez = ( Σx / n , Σy / n )
$ hareketli n piksel üzerinden

Slaytta önerildiği gibi fark gri değerlerle değil siyah-beyaz olarak hesaplanır; böylece renk derinliği sonucu etkilemez, yalnız değişen pikseller sayılır. Hareketli piksel sayısı eşikten büyükse hareket var kabul edilir. Pikselin en küçük/en büyük koordinatlarından çerçeve çizilir; çerçeve kenar payıyla kesilip ekran oranında büyütülür (otomatik yakınlaştırma). Hareket olduğunda en fazla 2 saniyede bir kare kaydedilir.

Tüm hareketli pikseller tek merkezde toplandığından aynı anda iki cisim varsa merkez aralarına düşer; ayrı ayrı izlemek için bölge etiketleme gerekir (Ödev 12).

> Kaynak seçimi: ""Webcam"" bilgisayarın kamerasını Windows'un Video for Windows arayüzüyle (avicap32) açar; kareler saniyede yaklaşık 12 kez alınır ve yalnız bu bilgisayarda işlenir. Kamera yoksa kodla üretilen canlı sahne kullanılır; bu sahnede nesnelerin gerçek yeri bilindiği için sonuçlar ölçülebilir. Her kare giriş resmi olur; ""Boş sahneyi al"" düğmesi arka plan karesini yakalar." },

            { "w9-o11", @"$ Işık açık (cam bölgesi) = Dışarısı + Yansıma
$ Işık kapalı (cam bölgesi) ≈ Dışarısı
$ Yansıma ≈ Açık − Kapalı
$ →
$ Temiz = Açık − k · Yansıma

Cam, içerideki ışık açıkken odanın görüntüsünü yansıtır; dışarıdan gelen ışık iki fotoğrafta da aynıdır. İki fotoğrafın farkı cam bölgesinde yalnız yansımayı bırakır. Cam dışındaki alanda ışık açık fotoğraf kullanılır, böylece oda aydınlık, cam ise yansımasız olur. Kamera iki çekim arasında oynamamalı ve pozlama (ISO, enstantane) sabit olmalıdır; aksi halde k katsayısıyla fark ölçeklenerek düzeltilir. Cam bölgesi fareyle seçilir." },

            { "w9-o12", @"- 1. Fark ve eşik: boş sahneden siyah-beyaz fark maskesi.
- 2. Açma: aşındırma tek piksellik ve ince parçaları (sinek, yaprak kenarları, gürültü) siler; genişletme büyük nesnelerin boyutunu geri getirir.
- 3. Bağlantılı bileşen etiketleme: kalan pikseller ayrı bölgelere ayrılır.
- 4. Alan filtresi: alanı eşikten küçük bölgeler elenir. İnsan ve araba yüzlerce piksel, sinek birkaç piksel tutar.
- 5. Her büyük bölgenin ağırlık merkezine artı işareti konur.

Alan eşiği kameranın uzaklığına göre ayarlanmalıdır. Rüzgârdaki ağaç büyük bir bölge oluşturabilir; bunu ayırmak için Ödev 6'daki zamana dayalı ölçütler (yerinde salınım, renk) eklenir.

> Kaynak seçimi: ""Webcam"" bilgisayarın kamerasını Windows'un Video for Windows arayüzüyle (avicap32) açar; kareler saniyede yaklaşık 12 kez alınır ve yalnız bu bilgisayarda işlenir. Kamera yoksa kodla üretilen canlı sahne kullanılır; bu sahnede nesnelerin gerçek yeri bilindiği için sonuçlar ölçülebilir. Her kare giriş resmi olur; ""Boş sahneyi al"" düğmesi arka plan karesini yakalar." },

            { "w10-u1", @"$ Her piksel 8 bitlik ikili sayıdır; karşılıklı bitler işlenir:
$ 45 = 00101101,  255 = 11111111  →  45 XOR 255 = 11010010 = 210
$ NAND = NOT(AND),  NOR = NOT(OR),  XNOR = NOT(XOR),  NOT P = 255 − P

- AND – kesişim: iki resimde aynı yerde duran nesneleri bulur. Örnekte nesneler koyu (≈ 0), zemin açık (≈ 255) olduğundan doğrudan AND, taşınan daireyi hem eski hem yeni yerinde gösterir: aslında negatiflerin NOR'u alınmıştır. Önce iki resmin tersi alınırsa (nesne = 1) yalnız yerinde duran kare kalır.
- Gri resimde bitsel işlem güvenilmez: 128 AND 127 = 0 (10000000 ile 01111111'in ortak biti yok), 127 OR 128 = 255 ama 127 OR 126 = 127. İki benzer parlaklık çok farklı sonuç verebilir. Bu yüzden önce eşiklenip siyah-beyaz yapmak en güvenli yoldur. Hesap makinesiyle deneyin.
- Açık + koyu nesne: biri zeminden açık, biri koyu iki nesne tek bir eşikle birlikte ayrılamaz; eşik ya açık nesneyi ya koyu nesneyi kaybettirir.
- OR: beyaz zeminde siyah nesnelerde OR, iki resimden birinde beyaz olan her yeri beyaz yapar: taşınan nesne kaybolur, yerinde duran kalır. Hareket edenleri görmek için NOR (ya da terslerin OR'u) kullanılır.
- XOR: iki resmin farklı olduğu yerleri verir; ikili resimde değişim (hareket) tespitidir.

Mantıksal işlemlerde değer taşması olmaz: sonuç her zaman 0–255 arasındadır." },

            { "w10-e1", @"$ Klasik maske:
$ Q = P AND M
$ (M = 255 hedefte, 0 dışında)
$ Dışı bulanık:
$ Q = w·P + (1 − w)·Gauss(P)
$ w: maske (kenarı yumuşatılmış)
$ Büyüteç:
$ Q(x) = P( c + (x − c) / z )
$ hedef içinde,  c: merkez, z: büyütme

Klasik maskelemede 255 = 11111111 ile AND pikseli değiştirmez, 0 ile AND siyah yapar; böylece yalnız hedef bölge görünür. Ek ödevde dış kısım silinmek yerine bulanıklaştırılır (portre modu ya da kimlik gizleme gibi). Maske kenarı yumuşatılırsa net bölgeden bulanık bölgeye geçiş görünmez olur.

Büyüteç modunda hedef içindeki her çıkış pikseli, merkeze z kat daha yakın olan giriş pikselinden okunur (ters eşleme, en yakın komşu). Bu yüzden boşluk oluşmaz. Maske fareyle taşınabilir; iki mod birlikte kullanılabilir." },

            { "w10-o1", @"## Senaryo 1: Optik form okuma

Sınav kâğıtları mantıksal işlemlerle okunur. Cevap anahtarı ve öğrenci formu eşiklenir; işaretler koyu olduğundan ters çevrilir (işaret = 1, kâğıt ve pembe daireler = 0). Sonra:

$ Doğru işaretler
$ = Anahtar AND Öğrenci
$ Yanlış işaretler  = Öğrenci AND NOT Anahtar
$ Kaçırılanlar
$ = Anahtar AND NOT Öğrenci
$ Tüm farklar
$ = Anahtar XOR Öğrenci

Her şık dairesinin içindeki beyaz piksel oranı %50'yi geçerse işaretli sayılır. Bir soruda yanlış bir şık işaretlenmişse (çift işaret dahil) soru yanlıştır. Net = Doğru − Yanlış / 4. Eşik pembe daire çizgilerinin griliğinden (≈ 140) küçük seçilmelidir, yoksa daireler de işaret sanılır.

## Senaryo 2: Fotoğrafa çıkartma (oyunlarda sprite)

$ Q = (P AND NOT M) OR (S AND M)

Oyunlarda karakterler ve telefon uygulamalarındaki çıkartmalar bu iki adımla yerleştirilir: maskenin tersiyle AND, arka planda çıkartmanın yerini siyaha (00000000) boşaltır; çıkartmanın dışı da siyahtır. Siyah ile OR değeri değiştirmediği için OR iki resmi birleştirir. Boşaltma yapılmadan doğrudan OR yapılırsa (s.54) bitler karışır: çıkartmanın renkleri arka planla birleşip açılır." },

            { "w10-o2", @"$ k. bit düzlemi:  B_k = P AND 2^k
$ (bit 1 ise 2^k, değilse 0)
$ P = B_7 + B_6 + … + B_1 + B_0

Görüntü bilgisinin çoğu yüksek bitlerdedir: 7. düzlem kabaca 128'lik eşikleme gibidir, 0. düzlem neredeyse rastgele gürültüdür (tek/çift değer). ""Bit değeri"" gösteriminde 0. düzlem 0 ya da 1, 5. düzlem 0 ya da 32 değerini alır; görmek için ölçeklenir (slaytta 1×–100×).
- Toplam B_0 + B_5: değer 0, 1, 32 ya da 33 olur. İki düzlemin bitleri çakışmadığı için toplam OR ile aynıdır: resim 0. ve 5. bit dışındaki bitler silinmiş halidir. Görüntü büyük ölçüde 5. düzlemden gelir, 0. düzlem üzerine ince bir gürültü ekler.
- Fark B_5 − B_0: 5. bitin 1 olduğu yerlerde 31 ya da 32, değilse 0 (−1 değerleri 0'a kırpılır). Görüntü 5. düzleme benzer. B_0 − B_5 yalnız 5. bitin 0, 0. bitin 1 olduğu yerlerde 1 olur: gürültülü bir desen.
- Düzlem (0/255) gösterimi: düzlemler siyah-beyaz resim gibi işlenir. Toplam 255'te kırpılır ve OR'a dönüşür; mutlak fark XOR'a eşittir (yalnız bir düzlemde 1 olan yerler)." },

            { "w10-o3", @"$ Slayttaki:  P AND 00000001 (= 1)
$ → yalnız 0. bit
$ Ödev:
$ P AND 11111110 (= 254)
$ → 0. bit atılır, diğer 7 bit yansıtılır

0. bit atılınca her piksel en fazla 1 azalır (tek sayılar bir alttaki çift sayıya iner). Fark gözle görülmez: resim orijinalle aynı görünür. Bu, en az anlamlı bitin görüntü içeriğine katkısının yok denecek kadar az olduğunu gösterir; steganografi (resme gizli mesaj saklama) bu yüzden 0. biti kullanır.

Tabloda her bit için iki durumun PSNR değeri verilir (yüksek PSNR = orijinale yakın). ""Bu bit hariç"" sütununda bit büyüdükçe kayıp hızla artar: 7. bit atılırsa açık tonlar 128 birim koyulaşır. Atılan kısım (P AND NOT maske) görünür olsun diye ayrıca ölçeklenerek gösterilir. Bit düğmeleriyle istenen maske oluşturulabilir.

Örnek manzara resminde (gri) ölçülen: 0. bit atılınca ortalama fark 0,59, en büyük fark 1, PSNR 50,4 dB (40 dB üstü gözle ayırt edilemez kabul edilir). Tek bir bit atıldığında PSNR: 1. bit 45,9; 3. bit 33,4; 5. bit 20,3; 7. bit 10,0 dB." },

            { "w10-o4", @"$ Sola n bit:  P << n = P × 2^n
$ (8 bit dışına taşan bitler atılır: (P × 2^n) mod 256)
$ Sağa n bit:  P >> n = ⌊P / 2^n⌋
$ (sağdan düşen bitler atılır)

Çarpma ve bölmeyle ilişkisi: ikili sayıda her basamak bir öncekinin 2 katı olduğundan bitleri bir sola kaydırmak 2 ile çarpmak, bir sağa kaydırmak 2'ye bölüp aşağı yuvarlamaktır. Örnek: 45 = 00101101, 45 << 1 = 01011010 = 90, 45 >> 1 = 00010110 = 22. İşlemciler için kaydırma çarpma ve bölmeden çok daha hızlıdır.
- Sağa kaydırma her zaman ⌊P / 2^n⌋ ile birebir aynıdır: resim koyulaşır ve ton sayısı 2^n kat azalır (256 → 256 / 2^n seviye). Histogram sola sıkışır.
- Sola kaydırma yalnız P < 256 / 2^n olan piksellerde çarpmayla aynıdır. Daha büyük değerlerde en yüksek bitler 8 bitin dışına taşar ve atılır: 200 << 1 = 400 − 256 = 144. Bu yüzden açık bölgeler aniden koyulaşır ve resimde kontur benzeri bantlar oluşur. Çarpma gibi davranması için sonuç 255'te doyurulmalıdır.
- Döndürme (rotate): dışarı taşan bitler diğer uçtan geri girer; bilgi kaybolmaz, 8 kez döndürmek resmi geri getirir. Görüntüde anlamlı bir parlaklık değişimi oluşturmaz.

Sonuç bilgisindeki oran, kaydırma sonucunun aritmetik karşılığıyla aynı olan piksellerin yüzdesidir. Örnek manzara resminde (gri) ölçülen: sağa 1 ve 2 bit → %100; sola 1 bit → %60,5, sola 2 bit → %4, sola 3 bit → %0. Resmin çoğu orta-açık tonlarda olduğundan sola kaydırmada taşma hızla her pikseli etkiler." },

            { "w11-u1", @"$ Kartezyen:  y = m·x + c
$ →  parametre uzayında c = −x·m + y
$ (her nokta bir doğru)
$ Polar:
$ x·cosθ + y·sinθ = ρ
$ →  her nokta (θ, ρ) uzayında bir sinüs eğrisi

Bir doğru üzerindeki tüm noktalar aynı (θ, ρ) değerini paylaşır: ρ doğrunun orijine dik uzaklığı, θ bu dikmenin x ekseniyle açısıdır. Her kenar pikseli θ = 0…180° için ρ'yu hesaplayıp akümülatörde A[θ, ρ] hücresine bir oy ekler. Aynı doğrudaki noktaların sinüsleri tek bir hücrede kesişir; en çok oy alan hücreler resimdeki doğrulardır. ""Nokta deneyi"" modunda bu kesişim adım adım görülebilir.

Slayttaki (m, c) gösterimi sezgiseldir ama dikey doğrularda m sonsuza gider ve sınırlı bir dizide tutulamaz. (θ, ρ) gösteriminde iki parametre de sınırlıdır: θ ∈ [0, 180°), |ρ| ≤ resmin köşegeni. Bu yüzden uygulamada polar gösterim kullanılır.
- Ön işlem: gri → Gauss → Canny. Canny ince (1 piksel) kenar verdiği için her doğru az ama net oy üretir.
- Tepe seçimi: oy eşiğini geçen ve komşuluğunda en büyük olan hücreler alınır. Kalın kenarlar komşu hücrelere de oy verdiği için komşuluk bastırması yapılmazsa aynı doğru birkaç kez bulunur.
- Avantajı: boşluklara ve gürültüye dayanıklıdır. Kesik çizgi ya da üstü kapanmış doğru da tek bir tepe oluşturur, çünkü yalnız oy sayısı önemlidir, noktaların bitişik olması gerekmez. Bulunan doğrular bu yüzden resmin bir ucundan öbür ucuna çizilir (doğru parçası değil).
- Örnek resimde ölçülen: biri kesik çizgi, biri noktalı, biri kısmen kapalı 5 doğrunun 5'i de bulundu. θ hatası 0°, ρ hatası 1–2 piksel: 2 piksel kalın çizginin iki kenarı ayrı kenar çizgisi olduğundan tepe ikisinin arasına düşer. Oylama ≈ 10 ms sürdü. Nokta deneyindeki 4 doğrusal nokta θ = 56°, ρ = 125 hücresinde 4 oy topladı (elle hesap: 56,3°, 124,6).
- Çözünürlük: θ adımı küçüldükçe açı hassasiyeti artar ama akümülatör ve hesap süresi büyür." },

            { "w11-u2", @"$ (x − a)² + (y − b)² = r²
$ Kenar pikseli (x, y), her r için olası merkezlere oy verir:  a = x − r·cosφ,  b = y − r·sinφ

Dairenin üç parametresi (a, b, r) olduğundan akümülatör üç boyutludur: A[a, b, r]. Her kenar pikseli, kendisini merkez kabul eden r yarıçaplı bir daire boyunca oy dağıtır; gerçek dairenin kenarındaki tüm piksellerin oy daireleri gerçek merkezde kesişir. Akümülatör katmanı görüntüsünde bu kesişim parlak bir nokta olarak görülür.
- Hesap yükü: parametre sayısı arttıkça olası çözüm sayısı üstel artar. Slayttaki tam yöntemde işlem sayısı kenar sayısı × yarıçap sayısı × açı sayısı kadardır.
- Gradyan yönü ile hızlandırma: merkez, kenara dik doğrultu (gradyan yönü) üzerindedir. Her piksel bütün daire yerine yalnız ±r uzaklıktaki iki noktaya oy verir (açık ve koyu daireler için iki yön). İşlem yaklaşık 2πr / 6 kat azalır, yanlış oy da azalır.
- Eşik: büyük daireler daha çok oy toplar; bu yüzden ham oy yerine oy / çevre (2πr) oranı kullanılır. Merkez yuvarlama yüzünden tek hücreye değil 3×3 hücreye dağılır; puan bu 9 hücrenin toplamıyla hesaplanır. Tüm açılar yönteminde her kenar pikselinin oy dairesi 3×3 bloğu yaklaşık 3 hücrede keser, bu yüzden toplam 3'e bölünür.
- Örnek resimde ölçülen (r = 15–50, σ = 1,5):
- Gradyan yönünde oylama 5 dairenin 5'ini buldu (puanlar %21–63). En iyi yanlış aday %11 aldı. Yarısı kapalı daire %21 ile en düşük puanı aldı ama yine de ayrıldı. Oylama 20–30 ms sürdü.
- Tüm açılar yönteminde dairelerin puanı %56–71, karenin köşelerinden gelen yanlış aday ise %57. Yarısı kapalı daire ilk 12 aday arasına giremedi. Süre 185–265 ms, yani yaklaşık 10 kat yavaş.
- Çizgi (halka) şeklindeki dairelerde Canny iç ve dış kenarı ayrı bulur. Bulunan yarıçap gerçek yarıçaptan ≈ 2 piksel küçük çıkar, yani iç kenar seçilir.
- Tekrarları bastırma: aynı merkezde birkaç yarıçap (kalın kenar) yüksek oy alabilir. En iyi aday seçilip merkezi yakın olan diğerleri atılır. Bu yüzden iç içe (eş merkezli) daireler ayrı bulunamaz; bunun için en az uzaklık küçültülmelidir." },

            { "w12-o1", @"XOR doğrusal olarak ayrılamaz: (0,1) ve (1,0) noktalarını (0,0) ve (1,1)'den tek bir doğru ayıramaz. Bu yüzden tek katmanlı algılayıcı XOR'u öğrenemez. Ara katmanlı (2-2-1) ağda her ara nöron bir doğru çizer, çıktı nöronu bu iki bölgeyi birleştirir. Karar yüzeyinde bu iki sınır şerit şeklinde görülür.

## İleri hesaplama

$ NET_j = Σ Ç_i · A_ij
$ (eşik nöronlarının çıkışı her zaman 1)
$ Ç_j = F(NET_j) = 1 / (1 + e^(−NET_j))
$ (sigmoid)

## Geri yayılım

$ Çıktı hatası:
$ Em = B − Ç7
$ (B: beklenen çıktı)
$ Çıktı değişim miktarı:
$ δm = Ç7 · (1 − Ç7) · Em
$ (sigmoidin türevi F' = F(1 − F))
$ Ara katman:
$ δa_k = Ç_k · (1 − Ç_k) · δm · A_k1(t − 1)
$ Ağırlık değişimi:
$ ΔA(t) = λ · δ · Ç_kaynak + α · ΔA(t − 1)
$ Yeni ağırlık:
$ A(t) = A(t − 1) + ΔA(t)

Çıktının hatası, ağırlıklar üzerinden ara katmana geri dağıtılır. Bir ara nöron çıktıya büyük ağırlıkla bağlıysa hatadan daha büyük pay alır. Ara katmanın değişim miktarları eski (güncellenmemiş) çıkış ağırlıklarıyla hesaplanır. λ (öğrenme katsayısı) adım büyüklüğüdür. α (momentum) bir önceki değişimin bir kısmını ekler: aynı yönde süren değişimler hızlanır, yön değiştiren salınımlar söner. Yerel çözümlerden kurtulmaya da yardım eder.

## Slayttaki örnekle karşılaştırma

Slayttaki ağırlıklarla ""1 örnek (adım)"" düğmesine basıldığında (0, 0) girişi için slayttaki değerler aynen elde edilir: NET1 = 0,341232; NET2 = −0,115223; Ç4 = 0,584490; Ç5 = 0,471226; NET3 = −0,542484; Ç7 = 0,367610; δm = −0,085459; ΔA41 = −0,024975; ΔA51 = −0,020135; ΔA61 = −0,042730; δa4 = −0,003419; δa5 = −0,016026; ΔA31 = −0,001710; ΔA32 = −0,008013.

Slaytta iki küçük hata var. ΔA41 −0,024875 yazılmış; doğrusu 0,5 × (−0,085459) × 0,584490 = −0,024975'tir. Slaytın verdiği yeni A41 = 0,139757 ise doğru değerle hesaplanmış, yani bu yalnız bir yazım hatası. Ayrıca slayttaki son tabloda yeni A32 = −0,1072098 yazıyor. Doğrusu −0,115223 + (−0,008013) = −0,123236'dır; slaytta değişim miktarı çıkarılmış. Program doğru değeri verir. Girişler 0 olduğu için A11, A12, A21, A22 bu adımda değişmez (ΔA = λ·δ·0).

## Katsayıların etkisi

Slayttaki ağırlıklar ve λ = 0,5, α = 0,8 ile sıralı eğitimde 2000 epok sonunda MSE ≈ 3·10⁻⁴ olur, dört örneğin dördü de doğrudur (çıktılar 0,017; 0,980; 0,984; 0,015). Karşılaştırma tablosu (20 rastgele başlangıç, hedef MSE < 0,01) şu sonuçları verdi:

$ λ \ α  │  0  │  0,5  │  0,8  │  0,95
$ 0,2  │  20/20 · 3715  │  20/20 · 1861  │  20/20 · 747  │  20/20 · 203
$ 0,5  │  20/20 · 1518  │  19/20 · 697  │  19/20 · 283  │  18/20 · 85
$ 0,9  │  16/20 · 880  │  16/20 · 458  │  16/20 · 188  │  14/20 · 71

> Hücre: başarılı başlangıç sayısı · ortanca epok sayısı.

Momentum her λ için gereken epok sayısını büyük ölçüde azaltır (λ = 0,2'de 3715'ten 203'e). Büyük λ ve büyük α ise hızlıdır ama bazı başlangıçlarda ağ yerel çözüme takılır (λ = 0,9, α = 0,95: 20'de 14). Slayttaki öneriler (λ ≈ 0,2–0,6, α ≈ 0,6–0,8) hız ile güvenilirlik arasında dengeli bir seçimdir.
- Ağırlıklar çok büyük başlatılırsa sigmoid doyuma girer (türev ≈ 0) ve öğrenme durur; çok küçük başlatılırsa öğrenme yavaşlar.
- λ büyük seçilirse salınım ve yerel çözümler arasında sıçrama görülür; küçük seçilirse öğrenme uzar.
- α büyüdükçe öğrenme hızlanır, ama 1'e çok yakınsa değişimler birikerek kararsızlaşır.
- Hata grafiğinde uzun düz bir bölge görülüyorsa ağ bir yerel çözüme takılmıştır: genellikle dört örnekten üçü doğru, biri ≈ 0,5 olur. Başka bir başlangıç ağırlığı ya da daha büyük momentum denenmelidir." },

        };
    }
}
