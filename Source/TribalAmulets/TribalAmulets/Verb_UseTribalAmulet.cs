using RimWorld;
using Verse;

namespace TribalAmulets
{
    
    public class VerbProperties_TribalAmulet : VerbProperties
    {
        public VerbProperties_TribalAmulet()
        {
            verbClass = typeof(Verb_UseTribalAmulet);
            hasStandardCommand = true;
            violent = false;
            onlyManualCast = true;
            drawAimPie = false;
            targetable = false;
            nonInterruptingSelfCast = true;
            warmupTime = 3f;
            targetParams = new TargetingParameters { canTargetSelf = true };
        }
        
        public void ResolveDefaults()
        {
            warmupEffecter ??= TribalAmuletsDefOf.EatVegetarian;
            soundAiming ??= TribalAmuletsDefOf.RawVegetable_Eat;
        }
    }

    public class Verb_UseTribalAmulet : Verb
    {
        protected override bool TryCastShot()
        {
            var pawn = CasterPawn;

            if (pawn == null)
                return false;

            if (DirectOwner is not CompTribalAmulet comp || !comp.CanTakeDose)
                return false;

            comp.TakeDose(pawn);
            return true;
        }
    }
}
