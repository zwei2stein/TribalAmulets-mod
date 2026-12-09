using RimWorld;
using Verse;

namespace TribalAmulets
{
    public class WorkSiteMojoExtension : DefModExtension
    {
        public IntRange mojoKindsRange = new IntRange(3, 6);

        public float amuletChance = 0.75f;
        public IntRange amuletCountRange = new IntRange(1, 3);

        public List<ThingDef>? excludedMojo;

        public List<PreceptDef>? disallowedPrecepts;

        public override IEnumerable<string> ConfigErrors()
        {
            foreach (var error in base.ConfigErrors())
                yield return error;

            if (mojoKindsRange.min < 1)
                yield return "mojoKindsRange must be at least 1";
        }
    }
}
