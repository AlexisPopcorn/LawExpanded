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
    [HarmonyPatch("JobGiver_FireStartingSpree", "TryGiveJob")]
    public class FireStart_Patch
    {
        public static void Postfix(Pawn pawn, Job __result)
        {
            if (__result != null)
            {
                Logg.M("pawn " + pawn.Name + " found guilty of arson! for real this time");
                CrimeEvent_WorldComponent.AllCrimeReports.Add(new CrimeReport(pawn, LawDefOf.Arson));

            }
        }
    }
}
