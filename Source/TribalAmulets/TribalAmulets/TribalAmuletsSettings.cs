using Verse;

namespace TribalAmulets
{
    public class TribalAmuletsSettings : ModSettings
    {
        public static bool autoUseOn = true;
        public static bool autoUseMessageOn = true;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref autoUseOn, "autoUseOn", true);
            Scribe_Values.Look(ref autoUseMessageOn, "autoUseMessageOn", true);

            base.ExposeData();
        }
    }
}
