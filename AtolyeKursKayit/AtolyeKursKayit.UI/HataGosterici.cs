using AtolyeKursKayit.BLL;

namespace AtolyeKursKayit.UI
{
    // Ekranlardaki olaylarda (düğme, açılış vb.) beklenmeyen bir hata olursa, örneğin VPN koparsa,
    // hata o olayın içinde yakalanır ve Türkçe uyarı gösterilir. Program kapanmaz.
    internal static class HataGosterici
    {
        public static void Goster(Exception ex)
        {
            MessageBox.Show(Servisler.HataMesaji(ex), "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
