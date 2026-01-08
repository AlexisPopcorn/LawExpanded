using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using Verse;
using HarmonyLib;
namespace LawExpanded
{
    [HarmonyPatch(typeof(TaleUtility), "Notify_PawnDied")]
    public class NotifyPawnDied_Patch
    {
        public static void Postfix(Pawn victim, DamageInfo? dinfo)
        {
            if (dinfo.HasValue==false||dinfo.Value.Instigator==null||victim.IsMutant|| !(dinfo.Value.Instigator is Pawn)
                ||!victim.RaceProps.Humanlike)
            {
                return;
            }
            Pawn culprit=dinfo.Value.Instigator as Pawn;
            if(culprit.Faction!=null&&victim.Faction!=null&&
                (culprit.Faction.AllyOrNeutralTo(victim.Faction))&&victim.guilt.IsGuilty==false)
            {
                Logg.M("pawn " + culprit.Name + " found guilty of murder!");
                CrimeEvent_WorldComponent.AllCrimeReports.Add(new CrimeReport(culprit, LawDefOf.Murder, victim: victim));
            }
        }
    }
}
