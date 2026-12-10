using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI.Group;

namespace TribalAmulets
{
    public class CompProperties_TribalAmuletAI : CompProperties_AIUSablePack
    {
        public CompProperties_TribalAmuletAI()
        {
            compClass = typeof(CompTribalAmuletAI);
        }

        public override IEnumerable<string> ConfigErrors(ThingDef parentDef)
        {
            foreach (var error in base.ConfigErrors(parentDef))
                yield return error;

            if (parentDef.tickerType != TickerType.Normal)
                yield return "needs <tickerType>Normal</tickerType>, otherwise NPCs never use the amulet";
        }
    }
    
    public class CompTribalAmuletAI : CompAIUsablePack
    {
        // vanilla JobGiver_TakeCombatEnhancingDrug
        private const int TakeEveryTicks = 20000;
        private const int HarmedRecentlyTicks = 2500;

        private CompTribalAmulet amuletComp;

        private CompTribalAmulet AmuletComp => amuletComp ??= parent.GetComp<CompTribalAmulet>();

        protected override float ChanceToUse(Pawn wearer)
        {
            return CanUseNow(wearer) ? 1f : 0f;
        }

        protected override void UsePack(Pawn wearer)
        {
            var verb = AmuletComp?.AmuletVerb;
            if (verb == null || !verb.TryStartCastOn(wearer))
                return;

            wearer.mindState.lastTakeCombatEnhancingDrugTick = Find.TickManager.TicksGame;
        }

        private bool CanUseNow(Pawn wearer)
        {
            if (wearer.Faction == Faction.OfPlayer || wearer.IsPrisoner)
                return false;

            if (AmuletComp is not { CanTakeDose: true })
                return false;

            if (Find.TickManager.TicksGame - wearer.mindState.lastTakeCombatEnhancingDrugTick < TakeEveryTicks)
                return false;

            if (!InDanger(wearer))
                return false;

            if (AmuletComp.IdeoForbidsDose(wearer))
                return false;

            return AmuletComp.Drug == null || wearer.CanTakeDrug(AmuletComp.Drug);
        }

        // Copy of vanilla JobGiver_TakeCombatEnhancingDrug
        private static bool InDanger(Pawn pawn)
        {
            Lord lord = pawn.GetLord();
            if (lord == null)
                return HarmedRecently(pawn);

            int required = Mathf.Clamp(lord.ownedPawns.Count / 2, 1, 4);
            int harmed = 0;
            for (int i = 0; i < lord.ownedPawns.Count; i++)
            {
                if (HarmedRecently(lord.ownedPawns[i]) && ++harmed >= required)
                    return true;
            }
            return false;
        }

        private static bool HarmedRecently(Pawn pawn)
        {
            return Find.TickManager.TicksGame - pawn.mindState.lastHarmTick < HarmedRecentlyTicks;
        }
    }
}