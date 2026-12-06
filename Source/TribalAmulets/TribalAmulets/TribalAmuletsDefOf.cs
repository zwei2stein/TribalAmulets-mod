using RimWorld;
using Verse;

namespace TribalAmulets
{
    [DefOf]
    public static class TribalAmuletsDefOf
    {
        [MayRequireIdeology]
        public static MemeDef HighLife;
        
        public static EffecterDef EatVegetarian;
        public static SoundDef RawVegetable_Eat;
        public static SoundDef Standard_Reload;
        
        public static JobDef TribalAmulets_UseAmulet_Addiction;
        public static JobDef TribalAmulets_UseAmulet_Dependency;
        public static JobDef TribalAmulets_UseAmulet_Schedule;
        public static JobDef TribalAmulets_UseAmulet_Recreation;
        
        static TribalAmuletsDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(TribalAmuletsDefOf));
        }
    }
}