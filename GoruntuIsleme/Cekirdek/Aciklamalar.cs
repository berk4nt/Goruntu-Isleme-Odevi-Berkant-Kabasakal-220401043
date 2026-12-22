namespace GoruntuIsleme.Cekirdek
{
    /// <summary>Her maddenin formül çıkarımı, yorum ve araştırma metni (Açıklama sekmesi).</summary>
    public static partial class Aciklamalar
    {
        public static string Al(string maddeId)
        {
            string metin;
            return Metinler.TryGetValue(maddeId, out metin) ? metin : "";
        }
    }
}
