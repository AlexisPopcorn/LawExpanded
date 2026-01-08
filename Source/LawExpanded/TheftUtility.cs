using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using Verse;
using Verse.AI;

namespace LawExpanded
{
    public static class TheftUtility
    {
        public static int HowManyStackCounts(int totalStack, float value)
        {
            for (int i = 1; i < totalStack + 1; i++)
            {
                if (i * value >= CrimeEvent_WorldComponent.amountToSteal)
                {
                    return i;
                }
            }
            return totalStack;
        }
        public static void ItemToSteal(out Thing t, out int stack)
        {
            t = null;
            stack = 1;
            List<Thing> colonyThings = TheftUtility.GetAllItemContainersInHomeArea(Find.CurrentMap);
            foreach (Thing thing in colonyThings)
            {
                if (TheftUtility.IsValidThing(thing) == false || thing.Position.InBounds(thing.Map) == false)
                {
                    continue;
                }
                if (thing.stackCount * thing.MarketValue >= CrimeEvent_WorldComponent.amountToSteal)
                {

                    t = thing;

                    stack = HowManyStackCounts(thing.stackCount, thing.MarketValue);
                    Logg.M("Stacks needed of " + thing.Label + "; are " + stack);
                    break;
                }
            }
        }

        public static List<int> PawnsWithLineOfSight(Pawn target, Map map, float radius = 3f)
        {
            List<int> pawnsIds = new List<int>();
            IntVec3 center = target.Position;
            foreach (IntVec3 cell in GenRadial.RadialCellsAround(center, radius, useCenter: true))
            {
                if (!cell.InBounds(map)) continue;

                Pawn potentialViewer = cell.GetFirstPawn(map);
                if (potentialViewer == null || potentialViewer == target) continue;
                if (GenSight.LineOfSight(cell, center, map))
                {
                    pawnsIds.Add(potentialViewer.thingIDNumber);
                    Logg.M("Added " + potentialViewer.Name + " as witness");
                }
            }
            return pawnsIds;
        }
        public static bool IsValidThing(Thing t)
        {
            if (!t.Spawned || !t.def.EverHaulable || t.def.IsFilth || t.def.thingCategories.Contains(ThingCategoryDefOf.StoneChunks)
                || t.def.thingCategories.Contains(ThingCategoryDefOf.StoneBlocks))
            {
                return false;
            }
            return true;
        }
        public static List<Thing> GetAllItemContainersInHomeArea(Map map)
        {
            List<Thing> thingList = new List<Thing>();
            foreach (Building building in map.listerBuildings.AllBuildingsColonistOfGroup(ThingRequestGroup.ThingHolder).Where(x => map.areaManager.Home[x.Position]))
            {
                if (building is Building_Storage && building.GetSlotGroup() != null)
                {
                    thingList.AddRange(building.GetSlotGroup().HeldThings);
                }
            }
            foreach (Thing t in map.listerThings.AllThings.Where(x => map.areaManager.Home[x.Position]))
            {
                if (IsValidThing(t))
                {
                    thingList.Add(t);
                }

            }
            return thingList;
        }
        public static Thing MostValuableThingInColony(Pawn p)
        {
            List<Thing> list = GetAllItemContainersInHomeArea(Find.CurrentMap);
            if (list.NullOrEmpty())
            {
                return null;
            }
            Thing maxValuableItem = list.RandomElement();
            foreach (Thing item in list)
            {
                if (IsValidThing(item) == false)
                {
                    continue;
                }
                if (p.CanReserve(item) == false)
                {
                    Logg.M("cannot reserve " + item.def.label);
                    continue;
                }

                if (item.stackCount * item.MarketValue >= maxValuableItem.stackCount * maxValuableItem.MarketValue)
                {
                    maxValuableItem = item;
                }
            }
            return maxValuableItem;
        }
    }
}
