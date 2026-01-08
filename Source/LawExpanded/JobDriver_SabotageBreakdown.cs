using RimWorld;
using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace LawExpanded
{
    public class JobDriver_BreakdownBuilding : JobDriver
    {
        private const int BreakdownDuration = 60; // ticks

        protected Building TargetBuilding => job.targetA.Thing as Building;

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOn(() => TargetBuilding == null || !TargetBuilding.Spawned || TargetBuilding.Map != pawn.Map);
            this.FailOn(() =>
            {
                var comp = TargetBuilding.GetComp<CompBreakdownable>();
                return comp == null || comp.BrokenDown||!pawn.CanReach((TargetBuilding.Position),PathEndMode.Touch,maxDanger:Danger.Unspecified);
            });

            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);

            Toil breakdownToil = new Toil();
            breakdownToil.initAction = () =>
            {
                pawn.rotationTracker.FaceTarget(TargetBuilding);
            };
            breakdownToil.defaultCompleteMode = ToilCompleteMode.Delay;
            breakdownToil.defaultDuration = BreakdownDuration;

            breakdownToil.WithProgressBarToilDelay(TargetIndex.A);

            yield return breakdownToil;

            yield return new Toil
            {
                initAction = () =>
                {
                    var comp = TargetBuilding.GetComp<CompBreakdownable>();
                    if (comp != null && !comp.BrokenDown)
                    {
                        comp.DoBreakdown();
                    }
                },
                defaultCompleteMode = ToilCompleteMode.Instant
            };
        }
    }
}