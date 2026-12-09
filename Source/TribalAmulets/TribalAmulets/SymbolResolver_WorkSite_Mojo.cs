using RimWorld;
using RimWorld.BaseGen;
using UnityEngine;
using Verse;

namespace TribalAmulets
{
    // Vanilla farming throws exception when item is not a crop.
    public class SymbolResolver_WorkSite_Mojo : SymbolResolver_WorkSite
    {
        private static readonly SimpleCurve FieldRadiusThreatPointsCurve = new SimpleCurve
        {
            new CurvePoint(0f, 2f),
            new CurvePoint(200f, 3f),
            new CurvePoint(500f, 5f),
            new CurvePoint(1000f, 7f)
        };

        private static readonly SimpleCurve FieldCountThreatPointsCurve = new SimpleCurve
        {
            new CurvePoint(0f, 2f),
            new CurvePoint(1000f, 4f)
        };

        private const float MinDistField = 3f;
        private const float MaxDistField = 15f;

        public override void Resolve(ResolveParams rp)
        {
            var plantDef = CropFor(rp.stockpileConcreteContents);
            if (plantDef != null)
                PlaceFields(rp, plantDef);

            base.Resolve(rp);
        }

        private static ThingDef? CropFor(IList<Thing>? contents)
        {
            if (contents.NullOrEmpty())
                return null;

            foreach (var thing in contents!)
            {
                var plantDef = DefDatabase<ThingDef>.AllDefsListForReading.FirstOrDefault(def =>
                    def.plant != null
                    && def.plant.Sowable
                    && !def.plant.IsTree
                    && !def.plant.cavePlant
                    && def.plant.harvestedThingDef == thing.def);
                if (plantDef != null)
                    return plantDef;
            }
            return null;
        }

        private static void PlaceFields(ResolveParams rp, ThingDef plantDef)
        {
            var usedRects = MapGenerator.GetOrGenerateVar<List<CellRect>>("UsedRects");
            var rect = rp.rect;
            var radius = Mathf.FloorToInt(FieldRadiusThreatPointsCurve.Evaluate(rp.workSitePoints));
            var maxFields = Mathf.FloorToInt(FieldCountThreatPointsCurve.Evaluate(rp.workSitePoints));
            var map = RimWorld.BaseGen.BaseGen.globalSettings.map;
            var minDist = MinDistField + radius / 2f;
            var maxDist = MaxDistField + radius / 2f;

            var fields = new List<CellRect>();
            foreach (var cell in GenRadial.RadialCellsAround(rect.CenterCell, maxDist + Mathf.Max(rect.Width, rect.Height), false))
            {
                if (!cell.InBounds(map))
                    continue;

                var dist = Mathf.Sqrt(rect.ClosestDistSquaredTo(cell));
                if (dist < minDist || dist > maxDist)
                    continue;

                var field = CellRect.CenteredOn(cell, radius);
                if (fields.Any(other => other.Overlaps(field)))
                    continue;

                var blocked = false;
                foreach (var fieldCell in field)
                {
                    if (!fieldCell.InBounds(map) || fieldCell.GetEdifice(map) != null || !plantDef.CanEverPlantAt(fieldCell, map, true))
                    {
                        blocked = true;
                        break;
                    }
                }
                if (blocked)
                    continue;

                RimWorld.BaseGen.BaseGen.symbolStack.Push("cultivatedPlants", new ResolveParams
                {
                    rect = field,
                    cultivatedPlantDef = plantDef,
                    fixedCulativedPlantGrowth = 0.25f
                });
                fields.Add(field);
                usedRects.Add(field);
                if (fields.Count >= maxFields)
                    break;
            }
        }
    }
}
