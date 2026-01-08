using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using Verse;
using UnityEngine;
using Verse.AI;
namespace LawExpanded
{
    public class LawSettings : ModSettings
    {
        private Vector2 scrollPosition = Vector2.zero;
        //

        public static int MinimumDaysBetweenCrimes = 1;
        public static IntRange CrimeChance;
        public static bool debug = false;
        public static bool debugTime = false;
        public static bool theftNotif = false;
        //
        private string someBuffer = "";

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look<bool>(ref debug, "debug");
            Scribe_Values.Look<bool>(ref theftNotif, "theftNotif");
        }
        public void DoGeneralSettings(Rect inRect)
        {
            Rect rect = new Rect(inRect.x, inRect.y, inRect.width+15f, inRect.height);//width+15f dictates horizontal position for scrollbar
            Rect rect2 = new Rect(0f, 45f, inRect.width-5f, 54 * 24);
            Widgets.BeginScrollView(rect, ref scrollPosition, rect2, true);
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            listing.CheckboxLabeled("Debug messages", ref debug);
            listing.CheckboxLabeled("Debug speed-up time between crimes", ref debugTime);
            if(listing.ButtonText("Debug Force start Murder Crime on map now"))
            {
                Pawn p = Find.CurrentMap.mapPawns.AllHumanlike.RandomElement();
                MentalStateUtility.StartMentalState(p, LawDefOf.MurderousRage);
            }
            if (listing.ButtonText("Debug Force start Sabotage (Tantrum) Crime on map now"))
            {
                Pawn p = Find.CurrentMap.mapPawns.AllHumanlike.RandomElement();
                MentalStateUtility.StartMentalState(p, LawDefOf.Tantrum);
            }
            if (listing.ButtonText("Debug Force start Arson Crime on map now"))
            {
                Pawn p = Find.CurrentMap.mapPawns.AllHumanlike.RandomElement();
                MentalStateUtility.StartMentalState(p, LawDefOf.FireStartingSpree);
            }
            if (listing.ButtonText("Debug Force start Sabotage (Breakdown) Crime on map now"))
            {
                Building b = CrimeUtility.GetRandomBreakdownableBuilding(Find.CurrentMap);
                Pawn p = Find.CurrentMap.mapPawns.AllHumanlike.RandomElement();
                if (b != null || p != null)
                {
                    p.jobs.EndCurrentJob(JobCondition.Succeeded, false);
                    p.jobs.StartJob(JobMaker.MakeJob(def: LawDefOf.LawEx_Job_BreakdownBuilding, targetA: new LocalTargetInfo(b)));
                }
                else
                {
                    Logg.M("Building or pawn null");
                }
            }
            if (listing.ButtonText("Debug Force start Sabotage (Zzztt) Crime on map now"))
            {
                Building c = CrimeUtility.GetRandomConduit(Find.CurrentMap);
                Pawn p = Find.CurrentMap.mapPawns.AllHumanlike.RandomElement();
                if (c != null || p != null)
                {
                    p.jobs.EndCurrentJob(JobCondition.Succeeded, false);
                    p.jobs.StartJob(JobMaker.MakeJob(def: LawDefOf.LawEx_Job_BreakdownZzztt, targetA: new LocalTargetInfo(c)));
                }
                else
                {
                    Logg.M("Conduit or pawn null");
                }
            }

            listing.CheckboxLabeled("Theft Notifications", ref theftNotif);
            listing.Label("Minimum days between crimes for colonists:");
            listing.IntEntry(ref MinimumDaysBetweenCrimes,ref someBuffer);
            if (MinimumDaysBetweenCrimes == 0)
            {
                MinimumDaysBetweenCrimes = 1;
            }
            listing.End();
            Widgets.EndScrollView();
        }
        public void DoCrimeSettings(Rect inRect)
        {
            Rect rect = new Rect(inRect.x, inRect.y, inRect.width + 15f, inRect.height);
            Rect rect2 = new Rect(0f, 45f, inRect.width - 5f, 54 * 24);
            Widgets.BeginScrollView(rect, ref scrollPosition, rect2, true);
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            listing.Label("Crime List");
            foreach (CrimeDef item in DefDatabase<CrimeDef>.AllDefsListForReading.ToList())
            {
                
                listing.Label(""+item.label+". [DESC]: "+item.description+".");
                listing.Label("[SENTENCE DAYS]: " + item.sentenceMinDays + "~" + item.sentenceMaxDays);
                listing.Label(""+item.baseChance*100+"% chance.");
                listing.Gap();
            }
            listing.End();
            Widgets.EndScrollView();
        }
    }
}
