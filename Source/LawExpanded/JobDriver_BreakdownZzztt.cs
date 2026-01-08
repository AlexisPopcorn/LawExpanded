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
    public class JobDriver_BreakdownZzztt : JobDriver
    {
        private const int ShortCircuitDuration = 90; // Duration in ticks (1.5 seconds)

        protected Building TargetConduit => job.targetA.Thing as Building;

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOn(() => TargetConduit == null || !TargetConduit.Spawned || TargetConduit.Map != pawn.Map||
            !pawn.CanReach(TargetConduit.Position,PathEndMode.Touch,maxDanger:Danger.Unspecified));

            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);

            Toil waitToil = new Toil
            {
                initAction = () =>
                {
                    pawn.rotationTracker.FaceTarget(TargetConduit);
                },
                defaultCompleteMode = ToilCompleteMode.Delay,
                defaultDuration = ShortCircuitDuration
            };
            waitToil.WithProgressBarToilDelay(TargetIndex.A);
            yield return waitToil;

            yield return new Toil
            {
                initAction = () =>
                {
                    var map = TargetConduit.Map;
                    var net = TargetConduit.GetComp<CompPower>().PowerNet;
                    if (net != null && (net.CurrentStoredEnergy()>=0.01f||net.CurrentEnergyGainRate()>=0.01f))
                    {
                        
                        IncidentDef incidentDef = LawDefOf.ShortCircuit;
                        IncidentParms parms = StorytellerUtility.DefaultParmsNow(incidentDef.category, map);
                        incidentDef.Worker.TryExecute(parms);
                        CrimeEvent_WorldComponent.AllCrimeReports.Add(new CrimeReport(pawn, LawDefOf.Sabotage));
                    }
                },
                defaultCompleteMode = ToilCompleteMode.Instant
            };
        }
    }
}
