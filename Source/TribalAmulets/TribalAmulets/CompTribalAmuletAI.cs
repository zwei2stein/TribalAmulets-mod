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
    }
    
    public class CompTribalAmuletAI : CompAIUsablePack
    {
        // vanilla JobGiver_TakeCombatEnhancingDrug
        private const int TakeEveryTicks = 20000;
        private const int HarmedRecentlyTicks = 2500;

        private CompApparelReloadable amuletComp;

        private CompApparelReloadable AmuletComp => amuletComp ??= parent.GetComp<CompApparelReloadable>();

        protected override float ChanceToUse(Pawn wearer)
        {
            return CanUseNow(wearer) ? 1f : 0f;
        }

        protected override void UsePack(Pawn wearer)
        {
            var verb = FindAmuletVerb();
            if (verb == null || !verb.TryStartCastOn(wearer))
                return;

            wearer.mindState.lastTakeCombatEnhancingDrugTick = Find.TickManager.TicksGame;
        }

        private bool CanUseNow(Pawn wearer)
        {
            if (wearer.Faction == Faction.OfPlayer || wearer.IsPrisoner)
                return false;

            if (AmuletComp == null || AmuletComp.RemainingCharges <= 0)
                return false;

            if (!(AmuletComp.props is CompProperties_TribalAmulet props) || props.drug == null)
                return false;

            if (Find.TickManager.TicksGame - wearer.mindState.lastTakeCombatEnhancingDrugTick < TakeEveryTicks)
                return false;

            if (!InDanger(wearer))
                return false;

            return wearer.CanTakeDrug(props.drug);
        }

        private Verb FindAmuletVerb()
        {
            var verbs = AmuletComp?.VerbTracker?.AllVerbs;
            if (verbs == null)
                return null;

            foreach (var t in verbs)
                if (t is Verb_UseTribalAmulet verb)
                    return verb;

            return null;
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