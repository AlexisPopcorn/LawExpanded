using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using RimWorld;
using Verse;
namespace LawExpanded
{
    [HarmonyPatch(typeof(Pawn_HealthTracker), "PreApplyDamage")]
    public class PreApplyDamage_Patch
    {
        public static void Postfix(DamageInfo dinfo, Pawn ___pawn)
        {
            Faction homeFaction = ___pawn.HomeFaction;
            if (dinfo.Instigator != null && homeFaction != null && homeFaction.IsPlayer && !dinfo.Def.consideredHelpful && !___pawn.IsMutant)
            {
                Pawn pawn = dinfo.Instigator as Pawn;
                if (pawn != null)
                {
                    Logg.M("Pawn found gilty of assault!");
                    CrimeReport report = new CrimeReport(pawn, LawDefOf.Assault, ___pawn);
                    CrimeEvent_WorldComponent.AllCrimeReports.Add(report);
                }
            } 
        }
    }
}
