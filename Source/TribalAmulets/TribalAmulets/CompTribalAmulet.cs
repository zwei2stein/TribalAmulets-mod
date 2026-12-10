using RimWorld;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace TribalAmulets
{

    public class CompTribalAmulet : CompApparelReloadable
    {
        private const float DefaultWarmupSeconds = 3f;

        // Gizmo cooldown after any dose, 3 s. Feedback only: the AI ignores it.
        public const int GizmoCooldownTicks = 180;

        private Verb amuletVerb;

        // Not saved: the cooldown is only feedback on the gizmo.
        private int lastDoseTick = -GizmoCooldownTicks;

        public CompProperties_TribalAmulet AmuletProps => (CompProperties_TribalAmulet)props;

        // Null for amulets that give a hediff directly.
        public ThingDef Drug => AmuletProps.drug;

        public HediffDef DoseHediff => AmuletProps.hediff;

        public bool CanTakeDose => RemainingCharges > 0 && (Drug != null || DoseHediff != null);

        public bool IdeoForbidsDose(Pawn pawn) => Drug != null && IdeoRejectsDrug(pawn, Drug);

        // Same checks as vanilla drug precepts
        public static bool IdeoRejectsDrug(Pawn pawn, ThingDef drug)
        {
            if (!ModsConfig.IdeologyActive || pawn?.Ideo == null || drug == null)
                return false;

            if (!IdeoUtility.DoerWillingToDo(HistoryEventDefOf.IngestedDrug, pawn))
                return true;

            if (drug.IsNonMedicalDrug && !IdeoUtility.DoerWillingToDo(HistoryEventDefOf.IngestedRecreationalDrug, pawn))
                return true;

            return drug.ingestible?.drugCategory == DrugCategory.Hard
                   && !IdeoUtility.DoerWillingToDo(HistoryEventDefOf.IngestedHardDrug, pawn);
        }

        public Verb AmuletVerb
        {
            get
            {
                if (amuletVerb == null)
                {
                    var verbs = VerbTracker?.AllVerbs;
                    if (verbs != null)
                    {
                        foreach (var verb in verbs)
                        {
                            if (verb is Verb_UseTribalAmulet)
                            {
                                amuletVerb = verb;
                                break;
                            }
                        }
                    }
                }
                return amuletVerb;
            }
        }

        public int WarmupTicks => (AmuletVerb?.verbProps.warmupTime ?? DefaultWarmupSeconds).SecondsToTicks();

        public EffecterDef WarmupEffecter => AmuletVerb?.verbProps.warmupEffecter;

        public SoundDef WarmupSound => AmuletVerb?.verbProps.soundAiming;

        public int GizmoCooldownTicksRemaining => Math.Max(0, lastDoseTick + GizmoCooldownTicks - Find.TickManager.TicksGame);

        public void TakeDose(Pawn pawn)
        {
            if (Drug != null)
            {
                var dose = ThingMaker.MakeThing(Drug, GenStuff.DefaultStuffFor(Drug));
                dose.Ingested(pawn, 0f);
                if (!dose.Destroyed)
                    dose.Destroy();

                var sound = Drug.ingestible?.ingestSound;
                if (sound is { sustain: false } && pawn.Spawned)
                    sound.PlayOneShot(new TargetInfo(pawn.Position, pawn.Map));
            }
            else
            {
                pawn.health.AddHediff(DoseHediff);
            }

            lastDoseTick = Find.TickManager.TicksGame;
            UsedOnce();
        }

        public override IEnumerable<Gizmo> CompGetWornGizmosExtra()
        {
            foreach (var gizmo in base.CompGetWornGizmosExtra())
            {
                if (gizmo is Command_VerbTarget vanillaCommand && vanillaCommand.verb is Verb_UseTribalAmulet)
                {
                    if (!TribalAmuletsSettings.gizmoHidden)
                        yield return MakeUseCommand(vanillaCommand);

                    continue;
                }

                yield return gizmo;
            }
        }

        private Command_UseTribalAmulet MakeUseCommand(Command_VerbTarget vanillaCommand)
        {
            var command = new Command_UseTribalAmulet(this)
            {
                defaultLabel = vanillaCommand.defaultLabel,
                defaultDesc = vanillaCommand.defaultDesc,
                hotKey = vanillaCommand.hotKey,
                verb = vanillaCommand.verb
            };

            var iconDef = GizmoIconDef(AmuletProps, TribalAmuletsSettings.gizmoIcon);
            if (iconDef == null)
            {
                command.ownerThing = parent;
            }
            else
            {
                command.icon = iconDef.uiIcon;
                command.iconAngle = iconDef.uiIconAngle;
                command.iconOffset = iconDef.uiIconOffset;
                command.iconDrawScale = GenUI.IconDrawScale(iconDef);
                command.defaultIconColor = iconDef.uiIconColor;
            }

            if (vanillaCommand.Disabled)
                command.Disable(vanillaCommand.disabledReason);
            else if (!CanStartManualUse(out var reason))
                command.Disable(reason);

            return command;
        }

        public bool CanStartManualUse(out string reason)
        {
            reason = null;
            var pawn = Wearer;
            if (pawn == null)
                return false;

            if (IdeoForbidsDose(pawn))
            {
                reason = "IdeoligionForbids".Translate();
                return false;
            }

            if (pawn.jobs?.curDriver is JobDriver_UseTribalAmulet)
            {
                reason = "TribalAmulets_Gizmo_Busy".Translate();
                return false;
            }

            if (GizmoCooldownTicksRemaining > 0)
            {
                reason = "TribalAmulets_Gizmo_Cooldown".Translate();
                return false;
            }

            if (pawn.Downed && pawn.CurrentBed() == null)
            {
                reason = "TribalAmulets_Gizmo_Downed".Translate();
                return false;
            }

            return true;
        }

        public void TryStartManualUse()
        {
            var pawn = Wearer;
            if (pawn == null || !pawn.IsColonistPlayerControlled || !CanBeUsed(out _) || !CanStartManualUse(out _))
                return;

            var bed = pawn.CurrentBed();
            var job = JobDriver_UseTribalAmulet.MakeJob(pawn, this, TribalAmuletsDefOf.TribalAmulets_UseAmulet_Manual, bed);
            job.playerForced = true;

            pawn.jobs.StartJob(job, JobCondition.InterruptForced, resumeCurJobAfterwards: bed == null, keepCarryingThingOverride: true);
        }

        public static ThingDef? GizmoIconDef(CompProperties_TribalAmulet props, AmuletGizmoIcon mode)
        {
            var def = mode switch
            {
                AmuletGizmoIcon.RefillItem => props.ammoDef,
                AmuletGizmoIcon.Drug => props.drug,
                _ => null
            };

            if (def == null || def.uiIcon == null || def.uiIcon == BaseContent.BadTex)
                return null;

            return def;
        }

        public static void GetUsableWornAmulets(Pawn pawn, List<CompTribalAmulet> outAmulets)
        {
            outAmulets.Clear();
            var worn = pawn.apparel?.WornApparel;
            if (worn == null)
                return;

            foreach (var apparel in worn)
            {
                var comp = apparel.GetComp<CompTribalAmulet>();
                if (comp is { CanTakeDose: true } && !comp.IdeoForbidsDose(pawn))
                    outAmulets.Add(comp);
            }
        }
    }
}