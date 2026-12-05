using RimWorld;
using Verse;
using Verse.Sound;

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
                    
            if (DirectOwner is not CompApparelReloadable comp)
                return false;
                    
            if (comp.props is not CompProperties_TribalAmulet props)
                return false;
            
            if (comp.RemainingCharges <= 0)
                return false;
            
            var dose = ThingMaker.MakeThing(props.drug, GenStuff.DefaultStuffFor(props.drug));
            dose.Ingested(pawn, 0f);
            if (!dose.Destroyed)
                dose.Destroy();

            var sound = props.drug.ingestible?.ingestSound;
            if (sound is { sustain: false } && pawn.Spawned)
                sound.PlayOneShot(new TargetInfo(pawn.Position, pawn.Map));

            comp.UsedOnce();
            return true;
        }
    }
}
