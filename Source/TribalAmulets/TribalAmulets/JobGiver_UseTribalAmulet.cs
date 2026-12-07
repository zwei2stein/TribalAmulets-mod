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
            if (!TribalAmuletsSettings.autoUseOn)
                return null;

            return TryGiveAmuletJob(pawn, null);
        }

        protected static Job TryGiveAmuletJob(Pawn pawn, Building_Bed bed)
        {
            CompTribalAmulet.GetUsableWornAmulets(pawn, tmpAmulets);
            var amulet = FindAmuletToUse(pawn, out var jobDef);
            tmpAmulets.Clear();

            return amulet == null ? null : JobDriver_UseTribalAmulet.MakeJob(pawn, amulet, jobDef, bed);
        }

        private static CompTribalAmulet FindAmuletToUse(Pawn pawn, out JobDef jobDef)
        {
            jobDef = null;
            if (tmpAmulets.Count == 0)
                return null;

            foreach (var amulet in tmpAmulets)
            {
                if (amulet.Drug is not { IsDrug: true })
                    continue;

                var chemical = amulet.Drug.GetCompProperties<CompProperties_Drug>()?.chemical;
                if (chemical == null)
                    continue;

                if (SatisfiesAddiction(pawn, amulet.Drug, chemical))
                {
                    jobDef = TribalAmuletsDefOf.TribalAmulets_UseAmulet_Addiction;
                    return amulet;
                }

                if (SatisfiesDependency(pawn, amulet.Drug, chemical))
                {
                    jobDef = TribalAmuletsDefOf.TribalAmulets_UseAmulet_Dependency;
                    return amulet;
                }
            }

            if (pawn.drugs?.CurrentPolicy == null)
                return null;

            foreach (var amulet in tmpAmulets)
            {
                if (amulet.Drug != null && pawn.drugs.ShouldTryToTakeScheduledNow(amulet.Drug))
                {
                    jobDef = TribalAmuletsDefOf.TribalAmulets_UseAmulet_Schedule;
                    return amulet;
                }
            }

            return null;
        }

        // Addiction - vanilla JobGiver_SatisfyChemicalNeed.
        private static bool SatisfiesAddiction(Pawn pawn, ThingDef drug, ChemicalDef chemical)
        {
            var needs = pawn.needs?.AllNeeds;
            if (needs == null)
                return false;

            foreach (var need in needs)
            {
                if (need is Need_Chemical chemicalNeed
                    && chemicalNeed.CurCategory <= DrugDesireCategory.Desire
                    && chemicalNeed.AddictionHediff is { } addiction
                    && chemical.addictionHediff == addiction.def
                    && AllowedForAddiction(pawn, drug))
                    return true;
            }
            return false;
        }

        // Dependency genes - vanilla JobGiver_SatifyChemicalDependency.
        private static bool SatisfiesDependency(Pawn pawn, ThingDef drug, ChemicalDef chemical)
        {
            if (!ModsConfig.BiotechActive)
                return false;

            foreach (var hediff in pawn.health.hediffSet.hediffs)
            {
                if (hediff is Hediff_ChemicalDependency dependency
                    && dependency.ShouldSatify
                    && dependency.chemical == chemical
                    && AllowedForDependency(pawn, drug))
                    return true;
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
