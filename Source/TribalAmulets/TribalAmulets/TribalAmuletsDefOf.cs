using RimWorld;
using Verse;

namespace TribalAmulets
{
    [DefOf]
    public static class TribalAmuletsDefOf
    {
        public static ThingDef TribalAmulets_Amulet_Psychoid;

        [MayRequireIdeology]
        public static MemeDef HighLife;
        
        public static EffecterDef EatVegetarian;
        public static SoundDef RawVegetable_Eat;
        public static SoundDef Standard_Reload;
        
        public static JobDef TribalAmulets_UseAmulet_Addiction;
        public static JobDef TribalAmulets_UseAmulet_Dependency;
        public static JobDef TribalAmulets_UseAmulet_Schedule;
        public static JobDef TribalAmulets_UseAmulet_Recreation;
        public static JobDef TribalAmulets_UseAmulet_Manual;

        public static PawnGroupKindDef TribalAmulets_MojoGatherers;

        static TribalAmuletsDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(TribalAmuletsDefOf));
        }
    }
}