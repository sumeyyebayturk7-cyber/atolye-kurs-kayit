using AtolyeKursKayit.BLL;

namespace AtolyeKursKayit.UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Bir ekranda beklenmeyen hata olursa (örneğin VPN koptu) program kapanmaz; uyarı gösterilir.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (gonderen, e) =>
                MessageBox.Show(Servisler.HataMesaji(e.Exception), "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            // Önce okulun MySQL veritabanına bağlanılır; bağlantı kurulmadan program açılmaz.
            Servisler? servisler;
            using (var baglanti = new BaglantiFormu())
            {
                if (baglanti.ShowDialog() != DialogResult.OK || baglanti.Servisler == null)
                    return;
                servisler = baglanti.Servisler;
            }

            Application.Run(new AcilisFormu(servisler));
        }
    }
}