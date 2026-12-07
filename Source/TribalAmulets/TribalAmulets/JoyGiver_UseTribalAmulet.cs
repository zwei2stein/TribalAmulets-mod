using RimWorld;
using Verse;
using Verse.AI;

namespace TribalAmulets
{
    public class JoyGiver_UseTribalAmulet : JoyGiver
    {
        private static readonly List<CompTribalAmulet> tmpAmulets = new List<CompTribalAmulet>();

        public override float GetChance(Pawn pawn)
        {
            if (!TribalAmuletsSettings.autoUseOn)
                return 0f;

            var drugDesire = pawn.story?.traits.DegreeOfTrait(TraitDefOf.DrugDesire) ?? 0;
            if (drugDesire < 0 || FindAmuletForJoy(pawn) == null)
                return 0f;

            var chance = def.baseChance;
            switch (drugDesire)
            {
                case 1:
                    chance *= 2f;
                    break;
                case 2:
                    chance *= 5f;
                    break;
            }
            return chance;
        }

        public override Job TryGiveJob(Pawn pawn)
        {
            if (!TribalAmuletsSettings.autoUseOn)
                return null;

            var amulet = FindAmuletForJoy(pawn);
            return amulet == null ? null : JobDriver_UseTribalAmulet.MakeJob(pawn, amulet, TribalAmuletsDefOf.TribalAmulets_UseAmulet_Recreation);
        }

        public override Job TryGiveJobWhileInBed(Pawn pawn)
        {
            if (!TribalAmuletsSettings.autoUseOn)
                return null;

            var bed = pawn.CurrentBed();
            if (bed == null)
                return null;

            var amulet = FindAmuletForJoy(pawn);
            return amulet == null ? null : JobDriver_UseTribalAmulet.MakeJob(pawn, amulet, TribalAmuletsDefOf.TribalAmulets_UseAmulet_Recreation, bed);
        }

        private static CompTribalAmulet FindAmuletForJoy(Pawn pawn)
        {
            CompTribalAmulet.GetUsableWornAmulets(pawn, tmpAmulets);
            CompTribalAmulet found = null;
            foreach (var amulet in tmpAmulets)
            {
                if (amulet.Drug != null && CanUseForJoy(pawn, amulet.Drug))
                {
                    found = amulet;
                    break;
                }
            }
            tmpAmulets.Clear();
            return found;
        }

        private static bool CanUseForJoy(Pawn pawn, ThingDef drug)
        {
            var ingestible = drug.ingestible;
            if (ingestible?.joyKind == null || ingestible.joy <= 0f || ingestible.drugCategory == DrugCategory.None)
                return false;

            if (!pawn.WillEat(drug))
                return false;

            if (drug.IsNonMedicalDrug && !pawn.CanTakeDrug(drug))
                return false;

            var policy = pawn.drugs?.CurrentPolicy;
            return policy == null
                   || policy[drug].allowedForJoy
                   || pawn.story == null
                   || pawn.story.traits.DegreeOfTrait(TraitDefOf.DrugDesire) > 0
                   || pawn.InMentalState;
        }
    }
}
