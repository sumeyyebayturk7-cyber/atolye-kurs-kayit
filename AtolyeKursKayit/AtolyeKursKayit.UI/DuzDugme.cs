namespace AtolyeKursKayit.UI
{
    // Normal düğme ile aynı; tek farkı, seçili düğmenin etrafına Windows'un çizdiği
    // beyaz noktalı çerçeveyi (odak çerçevesi) göstermemesi.
    public class DuzDugme : Button
    {
        protected override bool ShowFocusCues => false;
    }
}
