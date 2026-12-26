namespace AtolyeKursKayit.UI
{
    // Normal düğme ile aynı; tek farkı, Windows'un düğme etrafına çizdiği
    // ince çerçeveleri göstermemesi:
    // 1) Seçili düğmenin odak çerçevesi
    // 2) "Enter'a basınca çalışan düğme" (varsayılan düğme) çerçevesi
    public class DuzDugme : Button
    {
        protected override bool ShowFocusCues => false;

        public override void NotifyDefault(bool value)
        {
            base.NotifyDefault(false);
        }
    }
}
