using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using Verse;
using RimWorld.Planet;
using Verse.AI;

namespace LawExpanded
{
    class CrimeEvent_WorldComponent : WorldComponent
    {
        public static List<CrimeReport> AllCrimeReports = new List<CrimeReport>();
        public static readonly int amountToSteal = 500;
        public CrimeEvent_WorldComponent(World world) : base(world)
        {

        }
        
       
        public override void WorldComponentTick()
        {
            base.WorldComponentTick();
            int intervalTick = 1;
            if (LawSettings.MinimumDaysBetweenCrimes != 0)
            {
                intervalTick = LawSettings.MinimumDaysBetweenCrimes * 60000;
            }
            else
            {
                Log.Warning("Minimum days between crimes cannot be zero");
                return;
            }
            if (LawSettings.debugTime)
            {
                intervalTick = 5000;
            }
            Map m = Find.AnyPlayerHomeMap;
            if (m == null)
            {
                Logg.M("Couldn't find any Player Home Map");
                m = Find.RandomPlayerHomeMap;
            }
            if (Gen.IsHashIntervalTick(Find.AnyPlayerHomeMap,intervalTick)) 
            {
                //CrimeDef def = DefDatabase<CrimeDef>.AllDefsListForReading.ToList().RandomElement();
                //def.Worker.StartCrime();
                LawDefOf.Theft.Worker.StartCrime();
            }
        }


    }
}
