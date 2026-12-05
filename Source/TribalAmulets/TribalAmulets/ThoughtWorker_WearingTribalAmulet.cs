using RimWorld;
using Verse;

namespace TribalAmulets
{
    public class ThoughtWorker_WearingTribalAmulet : ThoughtWorker
    {
        protected override ThoughtState CurrentStateInternal(Pawn p)
        {
            return WornAmulet(p) != null ? ThoughtState.ActiveAtStage(0) : ThoughtState.Inactive;
        }

        protected static CompProperties_TribalAmulet WornAmulet(Pawn p)
        {
            var worn = p.apparel?.WornApparel;
            if (worn == null)
                return null;

            foreach (var t in worn)
            {
                var props = t.def.GetCompProperties<CompProperties_TribalAmulet>();
                if (props != null)
                    return props;
            }
            return null;
        }
    }
    

    public class ThoughtWorker_WearingTribalAmuletIdeo : ThoughtWorker_WearingTribalAmulet
    {
        private const int ApprovedStage = 0;
        private const int DisapprovedStage = 1;
 
        protected override ThoughtState CurrentStateInternal(Pawn p)
        {
            if (!ModsConfig.IdeologyActive || p.Ideo == null)
                return ThoughtState.Inactive;
 
            var amulet = WornAmulet(p);
            if (amulet?.drug == null)
                return ThoughtState.Inactive;
 
            if (TribalAmuletsDefOf.HighLife != null && p.Ideo.HasMeme(TribalAmuletsDefOf.HighLife))
                return ThoughtState.ActiveAtStage(ApprovedStage);
 
            if (IdeoRejectsDrug(p, amulet.drug))
                return ThoughtState.ActiveAtStage(DisapprovedStage);
 
            return ThoughtState.Inactive;
        }
 
        private static bool IdeoRejectsDrug(Pawn p, ThingDef drug)
        {
            if (!IdeoUtility.DoerWillingToDo(HistoryEventDefOf.IngestedDrug, p))
                return true;
 
            if (drug.IsNonMedicalDrug && !IdeoUtility.DoerWillingToDo(HistoryEventDefOf.IngestedRecreationalDrug, p))
                return true;
 
            return drug.ingestible?.drugCategory == DrugCategory.Hard
                   && !IdeoUtility.DoerWillingToDo(HistoryEventDefOf.IngestedHardDrug, p);
        }
    }
}