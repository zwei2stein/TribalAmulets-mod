using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace TribalAmulets
{
    public class TribalAmuletsMod : Mod
    {
        private const float IndentWidth = 12f;

        private const float RadioRowHeight = 28f;
        private const float RadioSize = 24f;
        private const float RadioLabelGap = 6f;

        private const float PreviewGap = 24f;
        private const float PreviewIconScale = 0.85f;
        private const string PreviewAmuletDefName = "TribalAmulets_Amulet_Psychoid";

        private static readonly AmuletGizmoIcon[] GizmoIconOptions =
        {
            AmuletGizmoIcon.Amulet,
            AmuletGizmoIcon.RefillItem,
            AmuletGizmoIcon.Drug
        };

        private TribalAmuletsSettings settings;

        public TribalAmuletsMod(ModContentPack content) : base(content)
        {
            settings = GetSettings<TribalAmuletsSettings>();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            var listingStandard = new Listing_Standard();

            listingStandard.Begin(inRect);

            listingStandard.GapLine();
            DoPawnAISection(listingStandard);

            listingStandard.GapLine();
            DoGizmoSection(listingStandard);

            listingStandard.GapLine();

            listingStandard.End();

            base.DoSettingsWindowContents(inRect);
        }

        public override string SettingsCategory()
        {
            return "TribalAmulets_ModName".Translate();
        }

        private static void DoPawnAISection(Listing_Standard listing)
        {
            listing.Label("TribalAmulets_Settings_PawnAI".Translate());
            BeginIndent(listing);

            listing.CheckboxLabeled(
                "TribalAmulets_Settings_PawnAI_AutoUse".Translate(),
                ref TribalAmuletsSettings.autoUseOn,
                "TribalAmulets_Settings_PawnAI_AutoUse_Tooltip".Translate());

            if (TribalAmuletsSettings.autoUseOn)
            {
                listing.CheckboxLabeled(
                    "TribalAmulets_Settings_PawnAI_AutoUseMessage".Translate(),
                    ref TribalAmuletsSettings.autoUseMessageOn,
                    "TribalAmulets_Settings_PawnAI_AutoUseMessage_Tooltip".Translate());
            }

            EndIndent(listing);
        }

        private static void DoGizmoSection(Listing_Standard listing)
        {
            listing.Label("TribalAmulets_Settings_Gizmo".Translate());
            BeginIndent(listing);

            listing.CheckboxLabeled(
                "TribalAmulets_Settings_Gizmo_Hidden".Translate(),
                ref TribalAmuletsSettings.gizmoHidden,
                "TribalAmulets_Settings_Gizmo_Hidden_Tooltip".Translate());

            if (TribalAmuletsSettings.gizmoHidden)
            {
                if (!TribalAmuletsSettings.autoUseOn)
                    listing.Label("TribalAmulets_Settings_Gizmo_HiddenWarning".Translate().Colorize(ColorLibrary.RedReadable));
            }
            else
            {
                DoGizmoIconOptions(listing);
            }

            EndIndent(listing);
        }

        private static void DoGizmoIconOptions(Listing_Standard listing)
        {
            var titleRect = listing.Label("TribalAmulets_Settings_Gizmo_Icon".Translate());
            TooltipHandler.TipRegion(titleRect, "TribalAmulets_Settings_Gizmo_Icon_Tooltip".Translate().Resolve());

            var labels = new string[GizmoIconOptions.Length];
            var labelWidth = 0f;
            for (var i = 0; i < GizmoIconOptions.Length; i++)
            {
                labels[i] = ("TribalAmulets_Settings_Gizmo_Icon_" + GizmoIconOptions[i]).Translate();
                labelWidth = Mathf.Max(labelWidth, Text.CalcSize(labels[i]).x);
            }

            var rowWidth = RadioSize + RadioLabelGap + labelWidth;
            var block = listing.GetRect(Mathf.Max(RadioRowHeight * GizmoIconOptions.Length, Gizmo.Height));

            for (var i = 0; i < GizmoIconOptions.Length; i++)
            {
                var rowRect = new Rect(block.x + IndentWidth, block.y + i * RadioRowHeight, rowWidth, RadioRowHeight);
                DoGizmoIconRadio(rowRect, labels[i], GizmoIconOptions[i]);
            }

            var previewRect = new Rect(block.x + IndentWidth + rowWidth + PreviewGap, block.y, Gizmo.Height, Gizmo.Height);
            DrawGizmoIconPreview(previewRect);
        }

        private static void DoGizmoIconRadio(Rect rect, string label, AmuletGizmoIcon option)
        {
            var chosen = TribalAmuletsSettings.gizmoIcon == option;

            Widgets.DrawHighlightIfMouseover(rect);

            var clicked = Widgets.RadioButton(rect.x, rect.y + (rect.height - RadioSize) / 2f, chosen);

            var labelRect = new Rect(rect.x + RadioSize + RadioLabelGap, rect.y, rect.width - RadioSize - RadioLabelGap, rect.height);
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(labelRect, label);
            Text.Anchor = TextAnchor.UpperLeft;

            if (!clicked && Widgets.ButtonInvisible(rect))
            {
                clicked = true;
                if (!chosen)
                    SoundDefOf.Tick_Tiny.PlayOneShotOnCamera();
            }

            if (clicked)
                TribalAmuletsSettings.gizmoIcon = option;
        }

        private static void DrawGizmoIconPreview(Rect rect)
        {
            var amuletDef = DefDatabase<ThingDef>.GetNamedSilentFail(PreviewAmuletDefName);
            var props = amuletDef?.GetCompProperties<CompProperties_TribalAmulet>();
            if (amuletDef == null || props == null)
                return;

            GUI.DrawTexture(rect, Command.BGTex);

            var iconDef = CompTribalAmulet.GizmoIconDef(props, TribalAmuletsSettings.gizmoIcon) ?? amuletDef;
            Widgets.ThingIcon(rect, iconDef, scale: PreviewIconScale);
        }

        private static void BeginIndent(Listing_Standard listing)
        {
            listing.Indent(IndentWidth);
            listing.ColumnWidth -= IndentWidth;
        }

        private static void EndIndent(Listing_Standard listing)
        {
            listing.Outdent(IndentWidth);
            listing.ColumnWidth += IndentWidth;
        }
    }
}
