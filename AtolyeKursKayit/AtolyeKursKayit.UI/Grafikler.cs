using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace AtolyeKursKayit.UI
{
    // İstatistik ekranının grafikleri. Hazır bir grafik aracı kullanılmadı;
    // grafikler Panel'den türetilen sınıfların OnPaint metodunda Graphics ile çiziliyor.
    // Renkler 60-30-10 kuralına göre: koyu zemin, mavi -> mor -> bordo geçiş, neon camgöbeği vurgu.
    internal static class Renkler
    {
        public static readonly Color Mavi = Color.FromArgb(46, 120, 255);
        public static readonly Color Mor = Color.FromArgb(112, 72, 235);
        public static readonly Color Bordo = Color.FromArgb(150, 24, 66);
        public static readonly Color Vurgu = Color.FromArgb(0, 229, 255);
        public static readonly Color Zemin = Color.FromArgb(14, 16, 24);
        public static readonly Color Iz = Color.FromArgb(32, 36, 52);
        public static readonly Color Cizgi = Color.FromArgb(38, 42, 58);
        public static readonly Color Gri = Color.FromArgb(154, 160, 174);
        public static readonly Color Beyaz = Color.FromArgb(245, 247, 255);

        // t = 0 ise mavi, 0.5 ise mor, 1 ise bordo; aradaki değerler karışım.
        public static Color Gecis(double t)
        {
            t = Math.Max(0, Math.Min(1, t));
            return t < 0.5 ? Karistir(Mavi, Mor, t * 2) : Karistir(Mor, Bordo, (t - 0.5) * 2);
        }

        private static Color Karistir(Color a, Color b, double t)
        {
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }
    }

    // Ekranda değişen değerler (Oran, yazılar, seriler) kodla verilir; tasarım ekranı bunları kaydetmez (Hidden).
    // Halka ya da pasta grafiği. Dolu kısım, doldukça maviden bordoya geçen renkle çizilir.
    public class HalkaGrafik : Panel
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double Oran { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string OrtaYazi { get; set; } = "";
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string AltYazi { get; set; } = "";
        [DefaultValue(false)]
        public bool Pasta { get; set; }          // true: dolu pasta, false: ortası boş halka
        [DefaultValue(30F)]
        public float OrtaYaziBoyutu { get; set; } = 30F;

        public HalkaGrafik()
        {
            DoubleBuffered = true;
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int cap = Math.Min(Width, Height) - 4;
            Rectangle kare = new Rectangle((Width - cap) / 2, (Height - cap) / 2, cap, cap);
            float kalinlik = cap * 0.17F;
            double oran = Math.Max(0, Math.Min(1, Oran));

            if (Pasta)
            {
                using (var iz = new SolidBrush(Renkler.Iz))
                    g.FillEllipse(iz, kare);
            }
            else
            {
                Rectangle halka = Rectangle.Inflate(kare, -(int)(kalinlik / 2), -(int)(kalinlik / 2));
                using (var iz = new Pen(Renkler.Iz, kalinlik))
                    g.DrawEllipse(iz, halka);
            }

            // Dolu kısım küçük dilimler halinde çizilir; her dilimin rengi biraz daha bordoya yakındır.
            int dilimSayisi = Math.Max(1, (int)(120 * oran));
            float dilim = (float)(360 * oran / dilimSayisi);
            for (int i = 0; i < dilimSayisi && oran > 0; i++)
            {
                Color renk = Renkler.Gecis(dilimSayisi == 1 ? 0 : (double)i / (dilimSayisi - 1) * oran);
                float baslangic = -90 + i * dilim;
                if (Pasta)
                {
                    using var firca = new SolidBrush(renk);
                    g.FillPie(firca, kare, baslangic, dilim + 0.8F);
                }
                else
                {
                    Rectangle halka = Rectangle.Inflate(kare, -(int)(kalinlik / 2), -(int)(kalinlik / 2));
                    using var kalem = new Pen(renk, kalinlik);
                    g.DrawArc(kalem, halka, baslangic, dilim + 0.8F);
                }
            }

            if (Pasta)
            {
                // Pastanın ortasına yazı için koyu bir daire.
                int ic = (int)(cap * 0.46);
                using var zemin = new SolidBrush(Renkler.Zemin);
                g.FillEllipse(zemin, kare.X + (cap - ic) / 2, kare.Y + (cap - ic) / 2, ic, ic);
            }

            using var ortaFont = new Font("Segoe UI Semibold", OrtaYaziBoyutu, FontStyle.Bold);
            using var altFont = new Font("Segoe UI Semibold", Math.Max(8F, OrtaYaziBoyutu * 0.36F), FontStyle.Bold);
            var ortala = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            Color ortaRenk = OrtaYazi == "DOLU" ? Renkler.Vurgu : Renkler.Beyaz;
            float kayma = string.IsNullOrEmpty(AltYazi) ? 0 : OrtaYaziBoyutu * 0.45F;

            using (var b = new SolidBrush(ortaRenk))
                g.DrawString(OrtaYazi, ortaFont, b, new RectangleF(0, -kayma, Width, Height), ortala);
            if (!string.IsNullOrEmpty(AltYazi))
            {
                using var b = new SolidBrush(Renkler.Vurgu);
                g.DrawString(AltYazi, altFont, b, new RectangleF(0, OrtaYaziBoyutu * 0.95F, Width, Height), ortala);
            }
        }
    }

    // İki çizgili alan grafiği: mavi-mor-bordo geçişli seri ve camgöbeği seri.
    public class AlanGrafik : Panel
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<int> Seri1 { get; set; } = new List<int>();
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<int> Seri2 { get; set; } = new List<int>();
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<string> Etiketler { get; set; } = new List<string>();

        public AlanGrafik()
        {
            DoubleBuffered = true;
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int n = Math.Max(Seri1.Count, Seri2.Count);
            if (n < 2)
                return;

            Rectangle alan = new Rectangle(34, 22, Width - 56, Height - 52);
            // Eksenin üst değeri: en az 4 ve 4'ün katı (kılavuz çizgileri 0, yarısı ve tamamı tam sayı olsun).
            int enBuyuk = Math.Max(4, Seri1.Concat(Seri2).DefaultIfEmpty(0).Max());
            enBuyuk = (int)Math.Ceiling(enBuyuk / 4.0) * 4;

            using var kucukFont = new Font("Segoe UI", 8F);
            using var degerFont = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            using var griFirca = new SolidBrush(Renkler.Gri);
            using var cizgiKalem = new Pen(Renkler.Cizgi, 1);
            var sagaYasla = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
            var ortala = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            // Yatay kılavuz çizgileri: 0, yarı ve en büyük değer.
            foreach (int deger in new[] { 0, enBuyuk / 2, enBuyuk })
            {
                float y = alan.Bottom - alan.Height * deger / (float)enBuyuk;
                g.DrawLine(cizgiKalem, alan.Left, y, alan.Right, y);
                g.DrawString(deger.ToString(), kucukFont, griFirca, new RectangleF(0, y - 10, alan.Left - 6, 20), sagaYasla);
            }

            PointF[] Noktalar(List<int> seri) => seri
                .Select((v, i) => new PointF(alan.Left + alan.Width * i / (float)(n - 1), alan.Bottom - alan.Height * v / (float)enBuyuk))
                .ToArray();

            SeriCiz(g, Noktalar(Seri2), Seri2, alan, Renkler.Vurgu, Renkler.Vurgu, degerFont, ustte: false);
            SeriCiz(g, Noktalar(Seri1), Seri1, alan, Renkler.Mavi, Renkler.Bordo, degerFont, ustte: true);

            for (int i = 0; i < Etiketler.Count && i < n; i++)
            {
                float x = alan.Left + alan.Width * i / (float)(n - 1);
                g.DrawString(Etiketler[i], kucukFont, griFirca, new RectangleF(x - 40, alan.Bottom + 10, 80, 18), ortala);
            }
        }

        private static void SeriCiz(Graphics g, PointF[] noktalar, List<int> degerler, Rectangle alan, Color sol, Color sag, Font font, bool ustte)
        {
            if (noktalar.Length < 2)
                return;

            // Çizginin altı: yukarıdan aşağı saydamlaşan renkli alan.
            using (var yol = new GraphicsPath())
            {
                yol.AddCurve(noktalar, 0.5F);
                yol.AddLine(noktalar[^1], new PointF(noktalar[^1].X, alan.Bottom));
                yol.AddLine(new PointF(noktalar[^1].X, alan.Bottom), new PointF(noktalar[0].X, alan.Bottom));
                yol.CloseFigure();
                using var alanFircasi = new LinearGradientBrush(new Rectangle(alan.Left, alan.Top - 1, alan.Width, alan.Height + 2),
                    Color.FromArgb(110, sol), Color.FromArgb(0, sol), LinearGradientMode.Vertical);
                g.FillPath(alanFircasi, yol);
            }

            // Soldan sağa renk geçişli kalem; altında hafif bir ışıltı.
            using var gecis = new LinearGradientBrush(new Rectangle(alan.Left - 1, 0, alan.Width + 2, 10), sol, sag, LinearGradientMode.Horizontal);
            if (sol != sag)
            {
                gecis.InterpolationColors = new ColorBlend
                {
                    Colors = new[] { Renkler.Mavi, Renkler.Mor, Renkler.Bordo },
                    Positions = new[] { 0F, 0.5F, 1F }
                };
            }
            using (var isilti = new Pen(Color.FromArgb(45, sol), 12) { LineJoin = LineJoin.Round })
                g.DrawCurve(isilti, noktalar, 0.5F);
            using (var kalem = new Pen(gecis, 4) { LineJoin = LineJoin.Round })
                g.DrawCurve(kalem, noktalar, 0.5F);

            using var zemin = new SolidBrush(Renkler.Zemin);
            for (int i = 0; i < noktalar.Length; i++)
            {
                PointF p = noktalar[i];
                Color renk = sol == sag ? sol : Renkler.Gecis((double)i / (noktalar.Length - 1));
                using var nokta = new Pen(renk, 3);
                using var yazi = new SolidBrush(renk);
                g.FillEllipse(zemin, p.X - 6, p.Y - 6, 12, 12);
                g.DrawEllipse(nokta, p.X - 6, p.Y - 6, 12, 12);
                // 0 değerleri yazılmaz; grafiğin altı kalabalık olmasın.
                if (degerler[i] == 0)
                    continue;
                float y = ustte ? p.Y - 22 : p.Y + 8;
                var ortala = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString(degerler[i].ToString(), font, yazi, new RectangleF(p.X - 20, y, 40, 18), ortala);
            }
        }
    }
}
