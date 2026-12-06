using UnityEngine;
using Verse;

namespace TribalAmulets
{
    public class TribalAmuletsMod : Mod
    {
        private TribalAmuletsSettings settings;

        public TribalAmuletsMod(ModContentPack content) : base(content)
        {
            settings = GetSettings<TribalAmuletsSettings>();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            var listingStandard = new Listing_Standard();
            var gapWidth = 12f;

            listingStandard.Begin(inRect);

            listingStandard.GapLine();

            listingStandard.Label("TribalAmulets_Settings_Section_Usage".Translate());

            listingStandard.Indent(gapWidth);
            listingStandard.ColumnWidth -= gapWidth;

            listingStandard.CheckboxLabeled(
                "TribalAmulets_Settings_AutoUseOn".Translate(),
                ref TribalAmuletsSettings.autoUseOn,
                "TribalAmulets_Settings_AutoUseOn_Tooltip".Translate());

            if (TribalAmuletsSettings.autoUseOn)
            {
                listingStandard.CheckboxLabeled(
                    "TribalAmulets_Settings_AutoUseMessageOn".Translate(),
                    ref TribalAmuletsSettings.autoUseMessageOn,
                    "TribalAmulets_Settings_AutoUseMessageOn_Tooltip".Translate());
            }

            listingStandard.Outdent(gapWidth);
            listingStandard.ColumnWidth += gapWidth;

            listingStandard.GapLine();

            listingStandard.End();

            base.DoSettingsWindowContents(inRect);
        }

        public override string SettingsCategory()
        {
            return "TribalAmulets_ModName".Translate();
        }
    }
}
