using RimWorld;
using Verse;
using Verse.Sound;

namespace TribalAmulets
{

    public class CompTribalAmulet : CompApparelReloadable
    {
        private const float DefaultWarmupSeconds = 3f;

        private Verb amuletVerb;

        public CompProperties_TribalAmulet AmuletProps => (CompProperties_TribalAmulet)props;

        public ThingDef Drug => AmuletProps.drug;

        public bool CanTakeDose => RemainingCharges > 0 && Drug != null;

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

        public void TakeDose(Pawn pawn)
        {
            var dose = ThingMaker.MakeThing(Drug, GenStuff.DefaultStuffFor(Drug));
            dose.Ingested(pawn, 0f);
            if (!dose.Destroyed)
                dose.Destroy();

            var sound = Drug.ingestible?.ingestSound;
            if (sound is { sustain: false } && pawn.Spawned)
                sound.PlayOneShot(new TargetInfo(pawn.Position, pawn.Map));

            UsedOnce();
        }

        public override IEnumerable<Gizmo> CompGetWornGizmosExtra()
        {
            foreach (var gizmo in base.CompGetWornGizmosExtra())
            {
                if (gizmo is Command_VerbTarget command && command.verb is Verb_UseTribalAmulet)
                {
                    if (TribalAmuletsSettings.gizmoHidden)
                        continue;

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
                }

                yield return gizmo;
            }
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
                if (comp is { CanTakeDose: true })
                    outAmulets.Add(comp);
            }
        }
    }
}