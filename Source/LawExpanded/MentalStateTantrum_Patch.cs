using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using Verse;
using HarmonyLib;
using Verse.AI;

namespace LawExpanded
{
    [HarmonyPatch(typeof(MentalState_Tantrum), "Notify_AttackedTarget")]
    public class MentalStateTantrum_Patch
    {
        public static void Postfix(MentalState_Tantrum __instance,LocalTargetInfo hitTarget)
        {
            if (__instance.target != null && hitTarget.Thing == __instance.target)
            {
                Logg.M("Pawn found gilty of sabotage!");
                CrimeReport report = new CrimeReport(__instance.pawn, LawDefOf.Sabotage);
                CrimeEvent_WorldComponent.AllCrimeReports.Add(report);
            }
        }
    }
}
