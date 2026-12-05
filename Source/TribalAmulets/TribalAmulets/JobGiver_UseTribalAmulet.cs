using RimWorld;
using Verse;
using Verse.AI;

namespace TribalAmulets
{
    public class JobGiver_UseTribalAmulet : ThinkNode_JobGiver
    {
        private static readonly List<CompTribalAmulet> tmpAmulets = new List<CompTribalAmulet>();

        protected override Job TryGiveJob(Pawn pawn)
        {
            CompTribalAmulet.GetUsableWornAmulets(pawn, tmpAmulets);
            var amulet = FindAmuletToUse(pawn);
            tmpAmulets.Clear();

            return amulet == null ? null : JobDriver_UseTribalAmulet.MakeJob(pawn, amulet);
        }

        private static CompTribalAmulet FindAmuletToUse(Pawn pawn)
        {
            if (tmpAmulets.Count == 0)
                return null;

            foreach (var amulet in tmpAmulets)
                if (amulet.Drug.IsDrug && SatisfiesChemicalNeed(pawn, amulet.Drug))
                    return amulet;

            if (pawn.drugs?.CurrentPolicy == null)
                return null;

            foreach (var amulet in tmpAmulets)
                if (pawn.drugs.ShouldTryToTakeScheduledNow(amulet.Drug))
                    return amulet;
            
            return null;
        }

        private static bool SatisfiesChemicalNeed(Pawn pawn, ThingDef drug)
        {
            var chemical = drug.GetCompProperties<CompProperties_Drug>()?.chemical;
            if (chemical == null)
                return false;

            // Addiction - vanilla JobGiver_SatisfyChemicalNeed.
            var needs = pawn.needs?.AllNeeds;
            if (needs != null)
            {
                foreach (var need in needs)
                {
                    if (need is Need_Chemical chemicalNeed
                        && chemicalNeed.CurCategory <= DrugDesireCategory.Desire
                        && chemicalNeed.AddictionHediff is { } addiction
                        && chemical.addictionHediff == addiction.def
                        && AllowedForAddiction(pawn, drug))
                        return true;
                }
            }

            // Dependency genes - vanilla JobGiver_SatifyChemicalDependency.
            if (ModsConfig.BiotechActive)
            {
                foreach (var hediff in pawn.health.hediffSet.hediffs)
                {
                    if (hediff is Hediff_ChemicalDependency dependency
                        && dependency.ShouldSatify
                        && dependency.chemical == chemical
                        && AllowedForDependency(pawn, drug))
                        return true;
                }
            }
            return false;
        }

        // Policy part of vanilla JobGiver_SatisfyChemicalNeed.DrugValidator.
        private static bool AllowedForAddiction(Pawn pawn, ThingDef drug)
        {
            var policy = pawn.drugs?.CurrentPolicy;
            return policy == null
                   || policy[drug].allowedForAddiction
                   || pawn.story == null
                   || pawn.story.traits.DegreeOfTrait(TraitDefOf.DrugDesire) > 0
                   || pawn.InMentalState && pawn.MentalStateDef.ignoreDrugPolicy;
        }

        // Policy part of vanilla JobGiver_SatifyChemicalDependency.DrugValidator (copied as is, incl. its mental state check).
        private static bool AllowedForDependency(Pawn pawn, ThingDef drug)
        {
            var policy = pawn.drugs?.CurrentPolicy;
            return policy == null
                   || policy[drug].allowedForAddiction
                   || pawn.InMentalState && !pawn.MentalStateDef.ignoreDrugPolicy;
        }
    }
}
