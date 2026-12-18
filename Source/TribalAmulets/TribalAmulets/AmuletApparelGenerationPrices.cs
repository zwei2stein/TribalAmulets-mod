using System.Reflection;
using System.Runtime.CompilerServices;
using RimWorld;
using Verse;

namespace TribalAmulets
{

    [StaticConstructorOnStartup]
    public static class AmuletApparelGenerationPrices
    {
        static AmuletApparelGenerationPrices()
        {
            try
            {
                Apply();
            }
            catch (Exception e)
            {
                Warn(e.Message);
            }
        }

        private static void Apply()
        {
            var pairsField = typeof(PawnApparelGenerator).GetField("allApparelPairs", BindingFlags.NonPublic | BindingFlags.Static);
            var priceField = typeof(ThingStuffPair).GetField("cachedPrice", BindingFlags.NonPublic | BindingFlags.Instance);
            if (pairsField == null || priceField == null)
                throw new ArgumentNullException(null, "pairsField or priceField is null");
            
            RuntimeHelpers.RunClassConstructor(typeof(PawnApparelGenerator).TypeHandle);

            if (pairsField.GetValue(null) is not List<ThingStuffPair> pairs)
                throw new ArgumentException("pairsField invalid value");

            for (var i = 0; i < pairs.Count; i++)
            {
                var pair = pairs[i];
                var factor = pair.thing.GetCompProperties<CompProperties_TribalAmulet>()?.apparelGenerationPriceFactor ?? 1f;
                if (factor >= 1f || factor <= 0f)
                    continue;

                object boxed = pair;
                priceField.SetValue(boxed, pair.Price * factor);
                pairs[i] = (ThingStuffPair)boxed;
            }
        }

        private static void Warn(string reason)
        {
            Log.Warning($"[Tribal Amulets] priceFactor not applied ({reason}). Nothing bad is happening, but you will see fewer NPC amulets.");
        }
    }
}
