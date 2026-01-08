using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using Verse;

namespace LawExpanded
{
    public static class CrimeUtility
    {
        private static bool IsValidPawn(Pawn p)
        {
            return p != null && p.Spawned && p.InBed() == false && p.InCryptosleep == false && p.Downed == false && p.InAggroMentalState == false
                ;
        }
        public static Pawn GetRandomValidPawn()
        {
            return Find.CurrentMap.mapPawns.FreeColonistsSpawned.Where(c => IsValidPawn(c)).RandomElement();
        }
        public static Building GetRandomBreakdownableBuilding(Map map)
        {
            var buildings = map.listerBuildings.allBuildingsColonist
                .Where(b => b.GetComp<CompBreakdownable>() != null && !b.GetComp<CompBreakdownable>().BrokenDown)
                .ToList();

            if (buildings.Count == 0)
                return null;

            return buildings.RandomElement();
        }
        public static Building GetRandomConduit(Map map)
        {
            var conduits = map.listerBuildings.allBuildingsColonist
                .Where(b => b.def == ThingDefOf.PowerConduit)
                .ToList();

            if (conduits.Count == 0)
                return null;

            return conduits.RandomElement();
        }
        
    }
}
