using RimWorld;
using Verse;
using Verse.AI;

namespace TribalAmulets
{

    public class JobDriver_UseTribalAmulet : JobDriver
    {
        private const TargetIndex PawnInd = TargetIndex.A;
        private const TargetIndex AmuletInd = TargetIndex.B;

        private CompTribalAmulet AmuletComp => job.GetTarget(AmuletInd).Thing?.TryGetComp<CompTribalAmulet>();

        public static Job MakeJob(Pawn pawn, CompTribalAmulet amulet)
        {
            return JobMaker.MakeJob(TribalAmuletsDefOf.TribalAmulets_UseAmulet, pawn, amulet.parent);
        }

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return true;
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOn(() => !IsStillUsable());

            var comp = AmuletComp;
            if (comp == null)
                yield break;

            var chew = Toils_General.Wait(comp.WarmupTicks);
            chew.WithProgressBarToilDelay(PawnInd);
            chew.WithEffect(() => comp.WarmupEffecter, PawnInd);
            chew.PlaySustainerOrSound(comp.WarmupSound);
            yield return chew;

            yield return Toils_General.Do(() => AmuletComp?.TakeDose(pawn));
        }

        private bool IsStillUsable()
        {
            var amulet = job.GetTarget(AmuletInd).Thing as Apparel;
            return amulet != null && amulet.Wearer == pawn && AmuletComp is { CanTakeDose: true };
        }
    }
}
