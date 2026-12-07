using Verse;

namespace TribalAmulets
{
    public enum AmuletGizmoIcon
    {
        Amulet,
        RefillItem,
        Drug
    }
    
    public class TribalAmuletsSettings : ModSettings
    {
        public static bool autoUseOn = true;
        public static bool autoUseMessageOn = true;

        public static bool gizmoHidden = false;
        public static AmuletGizmoIcon gizmoIcon = AmuletGizmoIcon.Amulet;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref autoUseOn, "autoUseOn", true);
            Scribe_Values.Look(ref autoUseMessageOn, "autoUseMessageOn", true);

            Scribe_Values.Look(ref gizmoHidden, "gizmoHidden", false);
            Scribe_Values.Look(ref gizmoIcon, "gizmoIcon", AmuletGizmoIcon.Amulet);

            base.ExposeData();
        }
    }
}
