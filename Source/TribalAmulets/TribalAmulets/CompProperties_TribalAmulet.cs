using RimWorld;
using Verse;

namespace TribalAmulets
{

    public class CompProperties_TribalAmulet : CompProperties_ApparelReloadable
    {
        public ThingDef drug;

        public CompProperties_TribalAmulet()
        {
            baseReloadTicks = 60;
            displayGizmoWhileDrafted = true;
            displayGizmoWhileUndrafted = true;
            
            compClass = typeof(CompTribalAmulet);
        }

        public override void ResolveReferences(ThingDef parentDef)
        {
            base.ResolveReferences(parentDef);
            
            soundReload ??= TribalAmuletsDefOf.Standard_Reload;
            
            if (chargeNoun == "charge")
                chargeNoun = "TribalAmulets_ChargeNoun_Default".Translate();
 
            var verbs = parentDef.Verbs;
            if (verbs == null)
                return;
 
            foreach (var verb in verbs)
            {
                if (verb is VerbProperties_TribalAmulet amuletVerb)
                    amuletVerb.ResolveDefaults();
            }
        }
 
        public override IEnumerable<string> ConfigErrors(ThingDef parentDef)
        {
            foreach (var error in base.ConfigErrors(parentDef))
                yield return error;
 
            if (drug == null)
                yield return "drug is null";
 
            if (drug is { IsIngestible: false })
                yield return $"drug {drug.defName} is not ingestible";

            if (parentDef.Verbs == null || !parentDef.Verbs.Any(v => v is VerbProperties_TribalAmulet))
                yield return "no TribalAmulets.VerbProperties_TribalAmulet in verbs, amulet has no use gizmo";
        }
    }
}
