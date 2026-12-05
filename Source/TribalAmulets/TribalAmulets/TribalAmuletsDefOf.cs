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

        public static JobDef TribalAmulets_UseAmulet;

        static TribalAmuletsDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(TribalAmuletsDefOf));
        }
    }
}