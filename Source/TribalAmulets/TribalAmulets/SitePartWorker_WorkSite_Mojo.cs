using RimWorld;
using RimWorld.Planet;
using RimWorld.QuestGen;
using UnityEngine;
using Verse;
using Verse.Grammar;

namespace TribalAmulets
{
    public class SitePartWorker_WorkSite_Mojo : SitePartWorker_WorkSite
    {
        private static readonly WorkSiteMojoExtension DefaultExtension = new WorkSiteMojoExtension();

        private const int LootDescriptionKinds = 3;

        // Cached mojo and amulets.
        private static List<ThingDef>? mojoDefs;
        private static Dictionary<ThingDef, List<ThingDef>>? amuletsByMojo;
        private static bool? anyFactionDefCanOwn;

        // all the mojo minus the excluded mojo
        private List<ThingDef>? availableMojo;

        private WorkSiteMojoExtension Extension => def.GetModExtension<WorkSiteMojoExtension>() ?? DefaultExtension;

        public override IEnumerable<PreceptDef> DisallowedPrecepts =>
            (IEnumerable<PreceptDef>?)Extension.disallowedPrecepts ?? Enumerable.Empty<PreceptDef>();

        public override PawnGroupKindDef WorkerGroupKind => TribalAmuletsDefOf.TribalAmulets_MojoGatherers;

        private static List<ThingDef> MojoDefs
        {
            get
            {
                if (mojoDefs == null)
                    BuildMojoCache();
                return mojoDefs!;
            }
        }

        private List<ThingDef> AvailableMojo
        {
            get
            {
                if (availableMojo == null)
                {
                    var excluded = Extension.excludedMojo;
                    availableMojo = MojoDefs.Where(mojo => excluded == null || !excluded.Contains(mojo)).ToList();
                }
                return availableMojo;
            }
        }

        private static void BuildMojoCache()
        {
            mojoDefs = new List<ThingDef>();
            amuletsByMojo = new Dictionary<ThingDef, List<ThingDef>>();

            foreach (var thingDef in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                var mojo = thingDef.GetCompProperties<CompProperties_TribalAmulet>()?.ammoDef;
                if (mojo == null || mojo.BaseMarketValue <= 0f)
                    continue;

                if (!amuletsByMojo.TryGetValue(mojo, out var amulets))
                {
                    amulets = new List<ThingDef>();
                    amuletsByMojo[mojo] = amulets;
                    mojoDefs.Add(mojo);
                }
                amulets.Add(thingDef);
            }
        }

        private bool AnyFactionDefCanOwn()
        {
            if (anyFactionDefCanOwn == null)
            {
                var workerGroupKind = WorkerGroupKind;
                anyFactionDefCanOwn = workerGroupKind != null && DefDatabase<FactionDef>.AllDefsListForReading.Any(factionDef =>
                    factionDef.humanlikeFaction
                    && !factionDef.pawnGroupMakers.NullOrEmpty()
                    && factionDef.pawnGroupMakers.Any(maker => maker.kindDef == PawnGroupKindDefOf.Settlement)
                    && factionDef.pawnGroupMakers.Any(maker => maker.kindDef == workerGroupKind));
            }
            return anyFactionDefCanOwn.Value;
        }

        public override bool CanSpawnOn(PlanetTile tile)
        {
            return AvailableMojo.Count > 0 && AnyFactionDefCanOwn();
        }

        public override IEnumerable<CampLootThingStruct> LootThings(PlanetTile tile)
        {
            foreach (var mojo in AvailableMojo)
                yield return new CampLootThingStruct { thing = mojo, weight = 1f };
        }

        public override void Init(Site site, SitePart sitePart)
        {
            var extension = Extension;
            var lootThings = new List<ThingDefCount>();
            sitePart.things = new ThingOwner<Thing>(sitePart);
            sitePart.things.dontTickContents = true;

            var kindCount = Mathf.Min(extension.mojoKindsRange.RandomInRange, AvailableMojo.Count);
            if (kindCount > 0)
            {
                var chosenMojo = AvailableMojo.InRandomOrder().Take(kindCount).ToList();

                var budget = PointsMarketValue.Evaluate(PointsMarketValue.Evaluate(sitePart.parms.threatPoints));
                var valuePerKind = budget / kindCount;

                var mojoCounts = chosenMojo
                    .Select(mojo => new ThingDefCount(mojo, Mathf.CeilToInt(valuePerKind / mojo.BaseMarketValue)))
                    .OrderByDescending(mojoCount => mojoCount.Count)
                    .ToList();
                foreach (var mojoCount in mojoCounts)
                    AddStacks(sitePart, mojoCount.ThingDef, mojoCount.Count, lootThings);

                if (Rand.Chance(extension.amuletChance))
                {
                    var amuletDefs = chosenMojo.SelectMany(mojo => amuletsByMojo![mojo]).Distinct().ToList();
                    var amuletCount = extension.amuletCountRange.RandomInRange;
                    for (var i = 0; i < amuletCount && amuletDefs.Count > 0; i++)
                        AddStacks(sitePart, amuletDefs.RandomElement(), 1, lootThings);
                }
            }

            sitePart.lootThings = lootThings;
            sitePart.expectedEnemyCount = GetEnemiesCount(site, sitePart.parms);
        }

        public override void Notify_GeneratedByQuestGen(SitePart part, Slate slate, List<Rule> outExtraDescriptionRules,
            Dictionary<string, string> outExtraDescriptionConstants)
        {
            base.Notify_GeneratedByQuestGen(part, slate, outExtraDescriptionRules, outExtraDescriptionConstants);

            if (part.lootThings.NullOrEmpty())
                return;

            var mojoLabels = part.lootThings
                .Where(lootThing => MojoDefs.Contains(lootThing.ThingDef))
                .GroupBy(lootThing => lootThing.ThingDef)
                .Take(LootDescriptionKinds)
                .Select(group => $"{group.Key.label} x{group.Sum(lootThing => lootThing.Count)}");
            var lootText = string.Join(", ", mojoLabels);
            if (!lootText.NullOrEmpty())
                outExtraDescriptionRules.Add(new Rule_String("loot(priority=1)->" + lootText));
        }

        private static void AddStacks(SitePart sitePart, ThingDef thingDef, int count, List<ThingDefCount> lootThings)
        {
            while (count > 0)
            {
                var thing = ThingMaker.MakeThing(thingDef, StuffFor(thingDef));
                thing.stackCount = Mathf.Min(count, thingDef.stackLimit);
                lootThings.Add(new ThingDefCount(thingDef, thing.stackCount));
                count -= thing.stackCount;
                sitePart.things.TryAdd(thing);
            }
        }

        // Same as vanilla trader
        private static ThingDef? StuffFor(ThingDef thingDef)
        {
            if (!thingDef.MadeFromStuff)
                return null;

            if (GenStuff.AllowedStuffsFor(thingDef, checkAllowedInStuffGeneration: true)
                .TryRandomElementByWeight(candidate => candidate.stuffProps.commonality, out var stuff))
                return stuff;

            return GenStuff.RandomStuffByCommonalityFor(thingDef);
        }
    }
}
