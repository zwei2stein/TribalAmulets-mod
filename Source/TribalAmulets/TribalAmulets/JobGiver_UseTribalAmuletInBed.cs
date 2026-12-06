using RimWorld;
using Verse;
using Verse.AI;

namespace TribalAmulets
{
    // patients, downed  Humanlike
    public class JobGiver_UseTribalAmuletInBed : JobGiver_UseTribalAmulet
    {
        protected override Job TryGiveJob(Pawn pawn)
        {
            if (!TribalAmuletsSettings.autoUseOn || !pawn.Awake())
                return null;

            var bed = pawn.CurrentBed();
            if (bed == null)
                return null;

            // Same as vanilla JobGiver_GetJoyInBed.
            if (pawn.health.hediffSet.InLabor())
                return null;

            if (!pawn.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation))
                return null;

            return TryGiveAmuletJob(pawn, bed);
        }
    }
}
