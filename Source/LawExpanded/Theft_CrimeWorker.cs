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
    public class Theft_CrimeWorker : CrimeWorker
    {
        public override void StartCrime()
        {
            Pawn p = CrimeUtility.GetRandomValidPawn();
            Thing thing = null;
            int stacks = 1;
            TheftUtility.ItemToSteal(out thing, out stacks);
            if (thing == null)
            {
                Logg.M("Didn't find anything worth more than " + CrimeEvent_WorldComponent.amountToSteal);
                thing = TheftUtility.MostValuableThingInColony(p);
            }
            if (thing == null)
            {
                Logg.M("Couldn't find anything at all to steal");
                return;
            }
            Log.Message("Wants to steal " + thing + " with stack: " + stacks);
            if (p.Map.reservationManager.IsReservedByAnyoneOf(thing, p.Faction))
            {
                Logg.M("thing was reserved");
                return;
            }
            p.jobs.EndCurrentJob(JobCondition.Succeeded, false);

            Job job = JobMaker.MakeJob(def: JobDefOf.TakeInventory, targetA: new LocalTargetInfo(thing));
            job.count = 1;
            job.playerForced = true;
            if (stacks > 1)
            {
                Log.Message("Making the job " + stacks + " times");
                job.count = stacks;
            }
            p.jobs.StartJob(job);
            CrimeEvent_WorldComponent.AllCrimeReports.Add(new CrimeReport(p, LawDefOf.Theft, amountStolen: stacks * thing.MarketValue));
            Logg.M("Pawn " + p.Name + " stole " + stacks + " " + thing.Label);
        }
    }
}
