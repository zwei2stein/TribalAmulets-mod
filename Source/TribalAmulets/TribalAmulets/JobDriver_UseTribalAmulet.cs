using RimWorld;
using Verse;
using Verse.AI;

namespace TribalAmulets
{

    public class JobDriver_UseTribalAmulet : JobDriver
    {
        private const TargetIndex PawnInd = TargetIndex.A;
        private const TargetIndex AmuletInd = TargetIndex.B;
        private const TargetIndex BedInd = TargetIndex.C;

        private CompTribalAmulet AmuletComp => job.GetTarget(AmuletInd).Thing?.TryGetComp<CompTribalAmulet>();

        private Building_Bed Bed => job.GetTarget(BedInd).Thing as Building_Bed;

        public static Job MakeJob(Pawn pawn, CompTribalAmulet amulet, JobDef jobDef, Building_Bed bed = null)
        {
            return JobMaker.MakeJob(jobDef, pawn, amulet.parent, bed);
        }

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return Bed == null || pawn.Reserve(job.targetC, job, Bed.SleepingSlotsCount, 0, errorOnFailed: errorOnFailed);
        }

        public override bool CanBeginNowWhileLyingDown()
        {
            return Bed != null && JobInBedUtility.InBedOrRestSpotNow(pawn, TargetC);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOn(() => !IsStillUsable());

            var comp = AmuletComp;
            if (comp == null)
                yield break;

            Toil chew;
            if (Bed != null)
            {
                this.KeepLyingDown(BedInd);
                yield return Toils_Bed.GotoBed(BedInd);
                chew = Toils_LayDown.LayDown(BedInd, hasBed: true, lookForOtherJobs: false, canSleep: false);
                chew.defaultCompleteMode = ToilCompleteMode.Delay;
                chew.defaultDuration = comp.WarmupTicks;
            }
            else
            {
                chew = Toils_General.Wait(comp.WarmupTicks);
            }

            chew.WithProgressBarToilDelay(PawnInd);
            chew.WithEffect(() => comp.WarmupEffecter, PawnInd);
            chew.PlaySustainerOrSound(comp.WarmupSound);
            yield return chew;

            yield return Toils_General.Do(() =>
            {
                var amulet = AmuletComp;
                if (amulet == null)
                    return;

                amulet.TakeDose(pawn);
                SendAutoUseMessage(amulet);
            });
        }

        private bool IsStillUsable()
        {
            var amulet = job.GetTarget(AmuletInd).Thing as Apparel;
            return amulet != null && amulet.Wearer == pawn && AmuletComp is { CanTakeDose: true };
        }

        private void SendAutoUseMessage(CompTribalAmulet amulet)
        {
            if (!TribalAmuletsSettings.autoUseMessageOn)
                return;

            if (pawn.Faction != Faction.OfPlayer && pawn.HostFaction != Faction.OfPlayer)
                return;

            var messageKey = job.def.GetModExtension<AmuletJobExtension>()?.messageKey;
            if (messageKey.NullOrEmpty())
                return;

            var noun = Find.ActiveLanguageWorker.WithIndefiniteArticle(amulet.AmuletProps.chargeNoun);

            Messages.Message(
                messageKey.Translate(pawn.Named("PAWN"), noun.Named("NOUN"), amulet.parent.Named("AMULET")),
                pawn,
                MessageTypeDefOf.SilentInput,
                historical: false);
        }
    }
}
