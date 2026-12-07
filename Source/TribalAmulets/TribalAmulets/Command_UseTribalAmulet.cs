using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace TribalAmulets
{
    [StaticConstructorOnStartup]
    public class Command_UseTribalAmulet : Command_VerbOwner
    {
        private static readonly Texture2D CooldownBarTex = SolidColorMaterials.NewSolidColorTexture(new Color32(9, 203, 4, 64));

        private readonly CompTribalAmulet amulet;

        private List<CompTribalAmulet>? groupedAmulets;

        public Command_UseTribalAmulet(CompTribalAmulet amulet) : base(amulet)
        {
            this.amulet = amulet;
        }

        public override string Label => defaultLabel;

        public override bool GroupsWith(Gizmo other)
        {
            return other is Command_UseTribalAmulet command && command.amulet.parent.def == amulet.parent.def;
        }

        public override void MergeWith(Gizmo other)
        {
            base.MergeWith(other);

            if (other is not Command_UseTribalAmulet command)
                return;

            groupedAmulets ??= new List<CompTribalAmulet>();
            groupedAmulets.Add(command.amulet);
            if (command.groupedAmulets != null)
                groupedAmulets.AddRange(command.groupedAmulets);
        }

        public override void ProcessInput(Event ev)
        {
            SoundDefOf.Tick_Tiny.PlayOneShotOnCamera();

            amulet.TryStartManualUse();

            if (groupedAmulets == null)
                return;

            foreach (var other in groupedAmulets)
                other.TryStartManualUse();
        }

        public override GizmoResult GizmoOnGUI(Vector2 topLeft, float maxWidth, GizmoRenderParms parms)
        {
            var result = base.GizmoOnGUI(topLeft, maxWidth, parms);

            var remaining = amulet.GizmoCooldownTicksRemaining;
            if (remaining > 0)
                DrawCooldown(new Rect(topLeft.x, topLeft.y, GetWidth(maxWidth), Height), remaining);

            return result;
        }

        private static void DrawCooldown(Rect rect, int remaining)
        {
            var fill = Mathf.InverseLerp(CompTribalAmulet.GizmoCooldownTicks, 0f, remaining);
            Widgets.FillableBar(rect, Mathf.Clamp01(fill), CooldownBarTex, null, false);

            Text.Font = GameFont.Tiny;
            var time = remaining.ToStringTicksToPeriod();
            var size = Text.CalcSize(time);
            size.x += 2f;

            var timeRect = new Rect(rect.x + rect.width / 2f - size.x / 2f, rect.y, size.x, size.y);
            GUI.DrawTexture(timeRect.ExpandedBy(8f, 0f), TexUI.GrayTextBG);

            Text.Anchor = TextAnchor.UpperCenter;
            Widgets.Label(timeRect, time);
            Text.Anchor = TextAnchor.UpperLeft;
            Text.Font = GameFont.Small;
        }
    }
}
